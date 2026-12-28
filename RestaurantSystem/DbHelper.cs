using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace RestaurantSystem
{
    /// <summary>주문 1줄 (메뉴번호 + 수량)</summary>
    public class OrderLine
    {
        public int MenuId;
        public int Qty;
        public OrderLine(int menuId, int qty) { MenuId = menuId; Qty = qty; }
    }

    /// <summary>레시피 1줄 (식자재번호 + 사용량)</summary>
    public class RecipeItem
    {
        public int IngredientId;
        public decimal UseQty;
        public RecipeItem(int ingredientId, decimal useQty) { IngredientId = ingredientId; UseQty = useQty; }
    }

    /// <summary>
    /// 조회는 OracleDataAdapter + DataSet,
    /// 저장(주문/재고/메뉴)은 OracleTransaction 으로 한 번에 COMMIT / ROLLBACK 합니다.
    /// 테이블 구조는 기획서 3차 "14. DataBase 구축 자료"와 동일합니다.
    /// </summary>
    public class DbHelper
    {
        public const string ConnectionString =
            "User Id=hong1; Password=1111; Data Source=(DESCRIPTION =   (ADDRESS = (PROTOCOL = TCP)(HOST = localhost)(PORT = 1521))   (CONNECT_DATA =     (SERVER = DEDICATED)     (SERVICE_NAME = xe)   ) );";

        public const string StatusReceived = "접수";
        public const string StatusDone = "완료";
        public const string StatusCanceled = "취소";

        public DataSet DS = new DataSet();
        public bool Connected;

        public DataTable Menu { get { return DS.Tables["Menu"]; } }
        public DataTable Ingredient { get { return DS.Tables["Ingredient"]; } }   // INGREDIENT + STOCK
        public DataTable Recipe { get { return DS.Tables["Recipe"]; } }           // MENU_INGREDIENT + 식자재명
        public DataTable Orders { get { return DS.Tables["Orders"]; } }
        public DataTable OrderDetail { get { return DS.Tables["OrderDetail"]; } } // ORDER_DETAIL + 메뉴명

        // ------------------------------------------------------------------
        // 조회
        // ------------------------------------------------------------------
        public void Open()
        {
            try
            {
                FillAll();
                Connected = true;
            }
            catch (Exception ex)
            {
                Connected = false;
                CreateEmptyTables();
                MessageBox.Show(
                    "Oracle 연결에 실패했습니다.\n" +
                    "restaurant.sql을 hong1 계정에서 실행한 뒤 다시 시작하세요.\n\n" + ex.Message,
                    "DB 연결", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void FillAll()
        {
            DataSet ds = new DataSet();
            Fill(ds, "Menu",
                "SELECT MENU_ID, MENU_NAME, PRICE, SALE_STATUS FROM MENU ORDER BY MENU_ID");
            Fill(ds, "Ingredient",
                "SELECT I.INGREDIENT_ID, I.INGREDIENT_NAME, NVL(S.CURRENT_QTY, 0) AS CURRENT_QTY, " +
                "       I.MIN_QTY, I.UNIT_NAME " +
                "  FROM INGREDIENT I LEFT JOIN STOCK S ON S.INGREDIENT_ID = I.INGREDIENT_ID " +
                " ORDER BY I.INGREDIENT_ID");
            Fill(ds, "Recipe",
                "SELECT MI.MENU_ID, MI.INGREDIENT_ID, I.INGREDIENT_NAME, MI.USE_QTY, I.UNIT_NAME " +
                "  FROM MENU_INGREDIENT MI JOIN INGREDIENT I ON I.INGREDIENT_ID = MI.INGREDIENT_ID " +
                " ORDER BY MI.MENU_ID, MI.INGREDIENT_ID");
            Fill(ds, "Orders",
                "SELECT ORDER_ID, ORDER_AT, ORDER_STATUS, TOTAL_AMOUNT FROM ORDERS ORDER BY ORDER_ID DESC");
            Fill(ds, "OrderDetail",
                "SELECT D.DETAIL_ID, D.ORDER_ID, D.MENU_ID, M.MENU_NAME, D.QTY, D.SALE_AMOUNT " +
                "  FROM ORDER_DETAIL D JOIN MENU M ON M.MENU_ID = D.MENU_ID " +
                " ORDER BY D.DETAIL_ID");

            SetPk(ds.Tables["Menu"], "MENU_ID");
            SetPk(ds.Tables["Ingredient"], "INGREDIENT_ID");
            SetPk(ds.Tables["Orders"], "ORDER_ID");
            SetPk(ds.Tables["OrderDetail"], "DETAIL_ID");
            DS = ds;
        }

        /// <summary>메뉴의 레시피를 "김치 200g, 돼지고기 100g" 형태 문자열로</summary>
        public string RecipeText(int menuId)
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataRow r in Recipe.Select("MENU_ID = " + menuId, "INGREDIENT_ID"))
            {
                if (sb.Length > 0) sb.Append(", ");
                sb.Append(r["INGREDIENT_NAME"]).Append(' ')
                  .Append(Convert.ToDecimal(r["USE_QTY"]).ToString("0.###"))
                  .Append(r["UNIT_NAME"]);
            }
            return sb.ToString();
        }

        // ------------------------------------------------------------------
        // 주문 : 등록 / 수정 / 취소 (재고 자동 차감·복구)
        // ------------------------------------------------------------------

        /// <summary>
        /// 주문 등록. 주문 + 주문상세 저장 후 레시피 기준으로 재고를 바로 차감.
        /// 재고가 하나라도 부족하면 전체 ROLLBACK 하고 예외를 던집니다.
        /// </summary>
        public int CreateOrder(DateTime orderAt, IList<OrderLine> lines)
        {
            if (lines == null || lines.Count == 0)
                throw new InvalidOperationException("주문 상세 내역이 없습니다.");

            return InTransaction(conn =>
            {
                int orderId = Convert.ToInt32(Scalar(conn, "SELECT SQ_ORDER.NEXTVAL FROM DUAL"));
                Exec(conn,
                    "INSERT INTO ORDERS (ORDER_ID, ORDER_AT, ORDER_STATUS, TOTAL_AMOUNT) " +
                    "VALUES (:oid, :oat, :st, 0)",
                    P("oid", orderId), P("oat", orderAt), P("st", StatusReceived));

                InsertDetails(conn, orderId, lines);
                DeductStock(conn, orderId);
                return orderId;
            });
        }

        /// <summary>
        /// 접수 상태 주문의 수량/메뉴 변경. 기존 주문만큼 재고를 되돌리고 새 내역으로 다시 차감합니다.
        /// </summary>
        public void UpdateOrder(int orderId, DateTime orderAt, IList<OrderLine> lines)
        {
            if (lines == null || lines.Count == 0)
                throw new InvalidOperationException("주문 상세 내역이 없습니다.");

            InTransaction(conn =>
            {
                LockReceivedOrder(conn, orderId);
                RestoreStock(conn, orderId);
                Exec(conn, "DELETE FROM ORDER_DETAIL WHERE ORDER_ID = :oid", P("oid", orderId));
                Exec(conn, "UPDATE ORDERS SET ORDER_AT = :oat WHERE ORDER_ID = :oid",
                    P("oat", orderAt), P("oid", orderId));
                InsertDetails(conn, orderId, lines);
                DeductStock(conn, orderId);
                return 0;
            });
        }

        /// <summary>접수 상태 주문 취소. 차감했던 재고를 되돌립니다.</summary>
        public void CancelOrder(int orderId)
        {
            InTransaction(conn =>
            {
                LockReceivedOrder(conn, orderId);
                RestoreStock(conn, orderId);
                Exec(conn, "UPDATE ORDERS SET ORDER_STATUS = :st WHERE ORDER_ID = :oid",
                    P("st", StatusCanceled), P("oid", orderId));
                return 0;
            });
        }

        /// <summary>
        /// 결제 완료 처리 (정의서의 "주문 완료 처리 절차").
        /// 재고는 주문 등록 시 이미 차감되었으므로 결제 저장 + 상태 변경만 합니다.
        /// 같은 주문을 두 번 완료하면 상태 검증 / PAYMENT.ORDER_ID UNIQUE 로 차단됩니다.
        /// </summary>
        public void CompleteOrder(int orderId, string method)
        {
            InTransaction(conn =>
            {
                LockReceivedOrder(conn, orderId);
                decimal total = Convert.ToDecimal(Scalar(conn,
                    "SELECT TOTAL_AMOUNT FROM ORDERS WHERE ORDER_ID = :oid", P("oid", orderId)));
                decimal sum = Convert.ToDecimal(Scalar(conn,
                    "SELECT NVL(SUM(SALE_AMOUNT), 0) FROM ORDER_DETAIL WHERE ORDER_ID = :oid", P("oid", orderId)));
                if (total != sum)
                    throw new InvalidOperationException("주문 총금액과 상세 합계가 일치하지 않습니다.");

                Exec(conn,
                    "INSERT INTO PAYMENT (PAYMENT_ID, ORDER_ID, AMOUNT, PAID_AT, METHOD) " +
                    "VALUES (SQ_PAYMENT.NEXTVAL, :oid, :amt, SYSDATE, :m)",
                    P("oid", orderId), P("amt", total), P("m", method));
                Exec(conn, "UPDATE ORDERS SET ORDER_STATUS = :st WHERE ORDER_ID = :oid",
                    P("st", StatusDone), P("oid", orderId));
                return 0;
            });
        }

        private void InsertDetails(OracleConnection conn, int orderId, IList<OrderLine> lines)
        {
            foreach (OrderLine line in lines)
            {
                if (line.Qty <= 0)
                    throw new InvalidOperationException("수량은 1 이상이어야 합니다.");

                // 판매금액 = 현재 메뉴 가격 × 수량 (접수 시점에 확정)
                int n = Exec(conn,
                    "INSERT INTO ORDER_DETAIL (DETAIL_ID, ORDER_ID, MENU_ID, QTY, SALE_AMOUNT) " +
                    "SELECT SQ_DETAIL.NEXTVAL, :oid, MENU_ID, :qty, PRICE * :qty2 " +
                    "  FROM MENU WHERE MENU_ID = :mid AND SALE_STATUS = '판매중'",
                    P("oid", orderId), P("qty", line.Qty), P("qty2", line.Qty), P("mid", line.MenuId));
                if (n != 1)
                    throw new InvalidOperationException("판매중지되었거나 없는 메뉴가 포함되어 있습니다. (메뉴번호 " + line.MenuId + ")");
            }

            Exec(conn,
                "UPDATE ORDERS SET TOTAL_AMOUNT = " +
                "  (SELECT NVL(SUM(SALE_AMOUNT), 0) FROM ORDER_DETAIL WHERE ORDER_ID = :oid) " +
                "WHERE ORDER_ID = :oid2",
                P("oid", orderId), P("oid2", orderId));
        }

        /// <summary>주문에 필요한 식자재별 총량 (정의서 p.26 쿼리)</summary>
        private DataTable NeedQty(OracleConnection conn, int orderId)
        {
            return Query(conn,
                "SELECT MI.INGREDIENT_ID, SUM(MI.USE_QTY * D.QTY) AS NEED_QTY " +
                "  FROM ORDER_DETAIL D JOIN MENU_INGREDIENT MI ON MI.MENU_ID = D.MENU_ID " +
                " WHERE D.ORDER_ID = :oid " +
                " GROUP BY MI.INGREDIENT_ID ORDER BY MI.INGREDIENT_ID",
                P("oid", orderId));
        }

        /// <summary>식자재번호 순으로 조건부 차감. 1행이 갱신되지 않으면 재고 부족 → 예외(ROLLBACK)</summary>
        private void DeductStock(OracleConnection conn, int orderId)
        {
            foreach (DataRow need in NeedQty(conn, orderId).Rows)
            {
                int ingId = Convert.ToInt32(need["INGREDIENT_ID"]);
                decimal qty = Convert.ToDecimal(need["NEED_QTY"]);
                int n = Exec(conn,
                    "UPDATE STOCK SET CURRENT_QTY = CURRENT_QTY - :need " +
                    " WHERE INGREDIENT_ID = :ing AND CURRENT_QTY >= :need2",
                    P("need", qty), P("ing", ingId), P("need2", qty));
                if (n != 1)
                {
                    DataTable info = Query(conn,
                        "SELECT I.INGREDIENT_NAME, I.UNIT_NAME, NVL(S.CURRENT_QTY, 0) AS CUR " +
                        "  FROM INGREDIENT I LEFT JOIN STOCK S ON S.INGREDIENT_ID = I.INGREDIENT_ID " +
                        " WHERE I.INGREDIENT_ID = :ing", P("ing", ingId));
                    DataRow r = info.Rows[0];
                    string unit = Convert.ToString(r["UNIT_NAME"]);
                    throw new InvalidOperationException(string.Format(
                        "재고가 부족하여 주문할 수 없습니다.\n{0} : 필요 {1}{3} / 현재 {2}{3}",
                        r["INGREDIENT_NAME"], qty.ToString("#,0.###"),
                        Convert.ToDecimal(r["CUR"]).ToString("#,0.###"), unit));
                }
            }
        }

        private void RestoreStock(OracleConnection conn, int orderId)
        {
            foreach (DataRow need in NeedQty(conn, orderId).Rows)
            {
                Exec(conn,
                    "UPDATE STOCK SET CURRENT_QTY = CURRENT_QTY + :need WHERE INGREDIENT_ID = :ing",
                    P("need", Convert.ToDecimal(need["NEED_QTY"])),
                    P("ing", Convert.ToInt32(need["INGREDIENT_ID"])));
            }
        }

        /// <summary>주문 행을 잠그고 '접수' 상태인지 확인</summary>
        private void LockReceivedOrder(OracleConnection conn, int orderId)
        {
            object st = Scalar(conn,
                "SELECT ORDER_STATUS FROM ORDERS WHERE ORDER_ID = :oid FOR UPDATE", P("oid", orderId));
            if (st == null)
                throw new InvalidOperationException("주문이 존재하지 않습니다.");
            if (Convert.ToString(st) != StatusReceived)
                throw new InvalidOperationException("'" + st + "' 상태의 주문은 변경할 수 없습니다. (접수 상태만 가능)");
        }

        // ------------------------------------------------------------------
        // 메뉴 + 레시피
        // ------------------------------------------------------------------
        public int AddMenu(string name, decimal price, string status, IList<RecipeItem> recipe)
        {
            return InTransaction(conn =>
            {
                int menuId = Convert.ToInt32(Scalar(conn, "SELECT SQ_MENU.NEXTVAL FROM DUAL"));
                Exec(conn,
                    "INSERT INTO MENU (MENU_ID, MENU_NAME, PRICE, SALE_STATUS) VALUES (:id, :nm, :pr, :st)",
                    P("id", menuId), P("nm", name), P("pr", price), P("st", status));
                InsertRecipe(conn, menuId, recipe);
                return menuId;
            });
        }

        public void UpdateMenu(int menuId, string name, decimal price, string status, IList<RecipeItem> recipe)
        {
            InTransaction(conn =>
            {
                Exec(conn,
                    "UPDATE MENU SET MENU_NAME = :nm, PRICE = :pr, SALE_STATUS = :st WHERE MENU_ID = :id",
                    P("nm", name), P("pr", price), P("st", status), P("id", menuId));

                if (RecipeChanged(conn, menuId, recipe))
                {
                    // 정의서 추가 업무 규칙: 접수 주문이 있는 메뉴는 배합(레시피) 수정 제한
                    decimal pending = Convert.ToDecimal(Scalar(conn,
                        "SELECT COUNT(*) FROM ORDER_DETAIL D JOIN ORDERS O ON O.ORDER_ID = D.ORDER_ID " +
                        " WHERE D.MENU_ID = :id AND O.ORDER_STATUS = '접수'", P("id", menuId)));
                    if (pending > 0)
                        throw new InvalidOperationException(
                            "접수 상태 주문이 있는 메뉴는 레시피를 수정할 수 없습니다.\n주문을 완료/취소한 뒤 수정하세요.");

                    Exec(conn, "DELETE FROM MENU_INGREDIENT WHERE MENU_ID = :id", P("id", menuId));
                    InsertRecipe(conn, menuId, recipe);
                }
                return 0;
            });
        }

        public void DeleteMenu(int menuId)
        {
            InTransaction(conn =>
            {
                decimal used = Convert.ToDecimal(Scalar(conn,
                    "SELECT COUNT(*) FROM ORDER_DETAIL WHERE MENU_ID = :id", P("id", menuId)));
                if (used > 0)
                    throw new InvalidOperationException(
                        "주문 이력이 있는 메뉴는 삭제할 수 없습니다.\n대신 '판매중지'로 변경하세요.");
                Exec(conn, "DELETE FROM MENU_INGREDIENT WHERE MENU_ID = :id", P("id", menuId));
                Exec(conn, "DELETE FROM MENU WHERE MENU_ID = :id", P("id", menuId));
                return 0;
            });
        }

        private void InsertRecipe(OracleConnection conn, int menuId, IList<RecipeItem> recipe)
        {
            if (recipe == null) return;
            foreach (RecipeItem item in recipe)
            {
                if (item.UseQty <= 0)
                    throw new InvalidOperationException("레시피 사용량은 0보다 커야 합니다.");
                Exec(conn,
                    "INSERT INTO MENU_INGREDIENT (MENU_ID, INGREDIENT_ID, USE_QTY) VALUES (:m, :i, :q)",
                    P("m", menuId), P("i", item.IngredientId), P("q", item.UseQty));
            }
        }

        private bool RecipeChanged(OracleConnection conn, int menuId, IList<RecipeItem> recipe)
        {
            DataTable cur = Query(conn,
                "SELECT INGREDIENT_ID, USE_QTY FROM MENU_INGREDIENT WHERE MENU_ID = :id", P("id", menuId));
            int newCount = recipe == null ? 0 : recipe.Count;
            if (cur.Rows.Count != newCount) return true;
            Dictionary<int, decimal> old = new Dictionary<int, decimal>();
            foreach (DataRow r in cur.Rows)
                old[Convert.ToInt32(r["INGREDIENT_ID"])] = Convert.ToDecimal(r["USE_QTY"]);
            foreach (RecipeItem item in recipe)
            {
                decimal q;
                if (!old.TryGetValue(item.IngredientId, out q) || q != item.UseQty) return true;
            }
            return false;
        }

        // ------------------------------------------------------------------
        // 매출 분석 : 완료 주문만 (취소는 결제 이력이 있어도 제외)
        // ------------------------------------------------------------------
        /// <summary>일별 매출. 결제일 기준 TRUNC(PAID_AT), 종료일(endExclusive)은 미포함.</summary>
        public DataTable DailySales(DateTime startDate, DateTime endExclusive)
        {
            return QueryTable(
                "SELECT TRUNC(P.PAID_AT) AS SALE_DATE, SUM(P.AMOUNT) AS SALES " +
                "  FROM PAYMENT P JOIN ORDERS O ON O.ORDER_ID = P.ORDER_ID " +
                " WHERE O.ORDER_STATUS = '완료' " +
                "   AND P.PAID_AT >= :startDate AND P.PAID_AT < :endExclusive " +
                " GROUP BY TRUNC(P.PAID_AT) ORDER BY SALE_DATE",
                P("startDate", startDate), P("endExclusive", endExclusive));
        }

        /// <summary>월별 매출. TRUNC(PAID_AT, 'MM')</summary>
        public DataTable MonthlySales(DateTime startDate, DateTime endExclusive)
        {
            return QueryTable(
                "SELECT TRUNC(P.PAID_AT, 'MM') AS SALE_MONTH, SUM(P.AMOUNT) AS SALES " +
                "  FROM PAYMENT P JOIN ORDERS O ON O.ORDER_ID = P.ORDER_ID " +
                " WHERE O.ORDER_STATUS = '완료' " +
                "   AND P.PAID_AT >= :startDate AND P.PAID_AT < :endExclusive " +
                " GROUP BY TRUNC(P.PAID_AT, 'MM') ORDER BY SALE_MONTH",
                P("startDate", startDate), P("endExclusive", endExclusive));
        }

        /// <summary>메뉴별 판매량·매출. 인기/비인기 비교용으로 판매량·매출 순.</summary>
        public DataTable MenuSales(DateTime startDate, DateTime endExclusive)
        {
            return QueryTable(
                "SELECT M.MENU_ID, M.MENU_NAME, NVL(SUM(X.QTY), 0) AS QTY, NVL(SUM(X.SALE_AMOUNT), 0) AS SALES " +
                "  FROM MENU M " +
                "  LEFT JOIN ( " +
                "        SELECT D.MENU_ID, D.QTY, D.SALE_AMOUNT " +
                "          FROM ORDER_DETAIL D " +
                "          JOIN ORDERS O ON O.ORDER_ID = D.ORDER_ID " +
                "          JOIN PAYMENT P ON P.ORDER_ID = O.ORDER_ID " +
                "         WHERE O.ORDER_STATUS = '완료' " +
                "           AND P.PAID_AT >= :startDate AND P.PAID_AT < :endExclusive " +
                "      ) X ON X.MENU_ID = M.MENU_ID " +
                " GROUP BY M.MENU_ID, M.MENU_NAME " +
                " ORDER BY QTY DESC, SALES DESC, M.MENU_ID",
                P("startDate", startDate), P("endExclusive", endExclusive));
        }

        /// <summary>현재수량 &lt;= 최소재고량인 식자재</summary>
        public DataTable LowStock()
        {
            return QueryTable(
                "SELECT I.INGREDIENT_ID, I.INGREDIENT_NAME, I.UNIT_NAME, S.CURRENT_QTY, I.MIN_QTY " +
                "  FROM INGREDIENT I JOIN STOCK S ON S.INGREDIENT_ID = I.INGREDIENT_ID " +
                " WHERE S.CURRENT_QTY <= I.MIN_QTY " +
                " ORDER BY I.INGREDIENT_ID");
        }

        private DataTable QueryTable(string sql, params OracleParameter[] ps)
        {
            if (!Connected)
                throw new InvalidOperationException("DB에 연결되어 있지 않아 조회할 수 없습니다.");
            using (OracleConnection conn = new OracleConnection(ConnectionString))
            {
                conn.Open();
                return Query(conn, sql, ps);
            }
        }

        // ------------------------------------------------------------------
        // 입고 : RECEIPT 저장 + STOCK 증가 (한 트랜잭션)
        // ------------------------------------------------------------------
        public void Inbound(int ingredientId, decimal qty)
        {
            if (qty <= 0) throw new InvalidOperationException("입고 수량은 0보다 커야 합니다.");
            InTransaction(conn =>
            {
                Exec(conn,
                    "INSERT INTO RECEIPT (RECEIPT_ID, INGREDIENT_ID, RECEIVED_QTY, RECEIVED_AT) " +
                    "VALUES (SQ_RECEIPT.NEXTVAL, :i, :q, SYSDATE)",
                    P("i", ingredientId), P("q", qty));
                int n = Exec(conn,
                    "UPDATE STOCK SET CURRENT_QTY = CURRENT_QTY + :q WHERE INGREDIENT_ID = :i",
                    P("q", qty), P("i", ingredientId));
                if (n == 0)
                    Exec(conn,
                        "INSERT INTO STOCK (STOCK_ID, INGREDIENT_ID, CURRENT_QTY) VALUES (SQ_STOCK.NEXTVAL, :i, :q)",
                        P("i", ingredientId), P("q", qty));
                return 0;
            });
        }

        // ------------------------------------------------------------------
        // 공통 유틸
        // ------------------------------------------------------------------
        private T InTransaction<T>(Func<OracleConnection, T> work)
        {
            if (!Connected)
                throw new InvalidOperationException("DB에 연결되어 있지 않아 저장할 수 없습니다.");

            using (OracleConnection conn = new OracleConnection(ConnectionString))
            {
                conn.Open();
                OracleTransaction tx = conn.BeginTransaction();
                try
                {
                    T result = work(conn);
                    tx.Commit();
                    return result;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        private static OracleParameter P(string name, object value)
        {
            return new OracleParameter(name, value);
        }

        private static OracleCommand Cmd(OracleConnection conn, string sql, OracleParameter[] ps)
        {
            OracleCommand cmd = new OracleCommand(sql, conn);
            cmd.BindByName = true;
            foreach (OracleParameter p in ps) cmd.Parameters.Add(p);
            return cmd;
        }

        private static int Exec(OracleConnection conn, string sql, params OracleParameter[] ps)
        {
            using (OracleCommand cmd = Cmd(conn, sql, ps))
                return cmd.ExecuteNonQuery();
        }

        private static object Scalar(OracleConnection conn, string sql, params OracleParameter[] ps)
        {
            using (OracleCommand cmd = Cmd(conn, sql, ps))
            {
                object v = cmd.ExecuteScalar();
                return v == DBNull.Value ? null : v;
            }
        }

        private static DataTable Query(OracleConnection conn, string sql, params OracleParameter[] ps)
        {
            using (OracleCommand cmd = Cmd(conn, sql, ps))
            using (OracleDataAdapter da = new OracleDataAdapter(cmd))
            {
                DataTable t = new DataTable();
                da.Fill(t);
                return t;
            }
        }

        private static void Fill(DataSet ds, string table, string sql)
        {
            using (OracleDataAdapter da = new OracleDataAdapter(sql, ConnectionString))
                da.Fill(ds, table);
        }

        private static void SetPk(DataTable t, string column)
        {
            t.PrimaryKey = new DataColumn[] { t.Columns[column] };
        }

        /// <summary>DB 연결 실패 시 화면이 깨지지 않도록 빈 테이블만 만들어 둡니다.</summary>
        private void CreateEmptyTables()
        {
            DS = new DataSet();
            DataTable menu = DS.Tables.Add("Menu");
            menu.Columns.Add("MENU_ID", typeof(decimal));
            menu.Columns.Add("MENU_NAME", typeof(string));
            menu.Columns.Add("PRICE", typeof(decimal));
            menu.Columns.Add("SALE_STATUS", typeof(string));
            SetPk(menu, "MENU_ID");

            DataTable ing = DS.Tables.Add("Ingredient");
            ing.Columns.Add("INGREDIENT_ID", typeof(decimal));
            ing.Columns.Add("INGREDIENT_NAME", typeof(string));
            ing.Columns.Add("CURRENT_QTY", typeof(decimal));
            ing.Columns.Add("MIN_QTY", typeof(decimal));
            ing.Columns.Add("UNIT_NAME", typeof(string));
            SetPk(ing, "INGREDIENT_ID");

            DataTable rec = DS.Tables.Add("Recipe");
            rec.Columns.Add("MENU_ID", typeof(decimal));
            rec.Columns.Add("INGREDIENT_ID", typeof(decimal));
            rec.Columns.Add("INGREDIENT_NAME", typeof(string));
            rec.Columns.Add("USE_QTY", typeof(decimal));
            rec.Columns.Add("UNIT_NAME", typeof(string));

            DataTable ord = DS.Tables.Add("Orders");
            ord.Columns.Add("ORDER_ID", typeof(decimal));
            ord.Columns.Add("ORDER_AT", typeof(DateTime));
            ord.Columns.Add("ORDER_STATUS", typeof(string));
            ord.Columns.Add("TOTAL_AMOUNT", typeof(decimal));
            SetPk(ord, "ORDER_ID");

            DataTable det = DS.Tables.Add("OrderDetail");
            det.Columns.Add("DETAIL_ID", typeof(decimal));
            det.Columns.Add("ORDER_ID", typeof(decimal));
            det.Columns.Add("MENU_ID", typeof(decimal));
            det.Columns.Add("MENU_NAME", typeof(string));
            det.Columns.Add("QTY", typeof(decimal));
            det.Columns.Add("SALE_AMOUNT", typeof(decimal));
            SetPk(det, "DETAIL_ID");
        }
    }
}
