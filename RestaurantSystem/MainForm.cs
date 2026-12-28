using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RestaurantSystem
{
    public partial class MainForm : Form
    {
        private readonly DbHelper db = new DbHelper();
        private DataTable cart;
        private int currentOrderId;   // 0 = 신규 주문

        public string MenuSearchText
        {
            get { return txtMenuSearch.Text; }
            set { txtMenuSearch.Text = value; }
        }

        public MainForm()
        {
            InitializeComponent();
            db.Open();
            InitCart();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            UiStyle.ApplyGrid(grdOrder);
            InitMenuListView();
            UiStyle.ApplyGrid(grdStock);
            cboPayMethod.SelectedIndex = 0;
            BindMenus();
            BindStock();
            BindCart();
            SetCurrentOrder(0);
            RefreshTotal();
        }

        // ListView 초기 설정
        private void InitMenuListView()
        {
            lvMenu.View = View.Details;

            lvMenu.FullRowSelect = true;
            lvMenu.GridLines = true;
            lvMenu.MultiSelect = false;
            lvMenu.HideSelection = false;

            // 열 너비 설정
            lvMenu.Columns[0].Width = 80;   // 메뉴 번호
            lvMenu.Columns[1].Width = 90;   // 메뉴 명
            lvMenu.Columns[2].Width = 75;   // 가격
            lvMenu.Columns[3].Width = 75;   // 상태
            lvMenu.Columns[4].Width = 220;  // 레시피
        }

        private void InitCart()
        {
            cart = new DataTable("Cart");
            cart.Columns.Add("MENU_ID", typeof(int));
            cart.Columns.Add("메뉴명", typeof(string));
            cart.Columns.Add("수량", typeof(int));
            cart.Columns.Add("단가", typeof(decimal));
            cart.Columns.Add("금액", typeof(decimal));
        }

        // ------------------------------------------------------------------
        // 바인딩
        // ------------------------------------------------------------------

        /// <summary>메뉴 그리드: 메뉴 정보 + 레시피(필요 재료와 양)</summary>
        private DataTable MenuView(string keyword)
        {
            DataTable view = db.Menu.Clone();
            view.Columns.Add("RECIPE", typeof(string));
            string filter = string.IsNullOrWhiteSpace(keyword)
                ? ""
                : "MENU_NAME like '%" + keyword.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]") + "%'";
            foreach (DataRow r in db.Menu.Select(filter, "MENU_ID"))
            {
                DataRow v = view.NewRow();
                v.ItemArray = r.ItemArray;
                v["RECIPE"] = db.RecipeText(Convert.ToInt32(r["MENU_ID"]));
                view.Rows.Add(v);
            }
            return view;
        }

        private void BindMenuGrid(string keyword)
        {
            // 기존 메뉴 목록 초기화
            lvMenu.Items.Clear();

            // DB에서 메뉴 데이터 가져오기
            DataTable menuTable = MenuView(keyword);

            // 메뉴 데이터를 ListView에 하나씩 추가
            foreach (DataRow row in menuTable.Rows)
            {
                // 첫 번째 열 : 메뉴 번호
                ListViewItem item = new ListViewItem(
                    row["MENU_ID"].ToString()
                );

                // 두 번째 열 : 메뉴명
                item.SubItems.Add(
                    Convert.ToString(row["MENU_NAME"])
                );

                // 세 번째 열 : 가격
                item.SubItems.Add(
                    Convert.ToDecimal(row["PRICE"]).ToString("#,0")
                );

                // 네 번째 열 : 판매 상태
                item.SubItems.Add(
                    Convert.ToString(row["SALE_STATUS"])
                );

                // 다섯 번째 열 : 레시피
                item.SubItems.Add(
                    Convert.ToString(row["RECIPE"])
                );

                // 메뉴 ID 저장 (수정 및 삭제 시 사용)
                item.Tag = row["MENU_ID"];

                // ListView에 추가
                lvMenu.Items.Add(item);
            }
        }

        private void BindMenus()
        {
            BindMenuGrid(txtMenuSearch.Text);

            object keep = cboMenu.SelectedValue;
            DataView sale = new DataView(db.Menu);
            sale.RowFilter = "SALE_STATUS = '판매중'";
            sale.Sort = "MENU_ID";
            cboMenu.DataSource = null;
            cboMenu.DisplayMember = "MENU_NAME";
            cboMenu.ValueMember = "MENU_ID";
            cboMenu.DataSource = sale;
            if (keep != null) SelectMenuInCombo(Convert.ToInt32(keep));
        }

        private void BindStock()
        {
            int keepIdx = grdStock.CurrentRow == null ? -1 : grdStock.CurrentRow.Index;

            DataTable view = db.Ingredient.Copy();
            view.Columns.Add("상태", typeof(string));
            foreach (DataRow row in view.Rows)
            {
                decimal cur = Convert.ToDecimal(row["CURRENT_QTY"]);
                decimal min = Convert.ToDecimal(row["MIN_QTY"]);
                row["상태"] = cur <= min ? "부족" : "정상";   // 정의서: CURRENT_QTY <= MIN_QTY
            }
            grdStock.DataSource = view;
            HideColumn(grdStock, "INGREDIENT_ID");
            Rename(grdStock, "INGREDIENT_NAME", "식자재명");
            Rename(grdStock, "CURRENT_QTY", "현재 수량");
            Rename(grdStock, "MIN_QTY", "최소 재고량");
            Rename(grdStock, "UNIT_NAME", "단위");
            FormatQty(grdStock, "CURRENT_QTY");
            FormatQty(grdStock, "MIN_QTY");

            if (keepIdx >= 0 && keepIdx < grdStock.Rows.Count)
                grdStock.CurrentCell = grdStock.Rows[keepIdx].Cells["INGREDIENT_NAME"];
        }

        private void BindCart()
        {
            grdOrder.DataSource = cart;
            HideColumn(grdOrder, "MENU_ID");
            FormatMoney(grdOrder, "단가");
            FormatMoney(grdOrder, "금액");
        }

        public void RefreshAll()
        {
            if (db.Connected)
                db.FillAll();
            BindMenus();
            BindStock();
        }

        private void SetCurrentOrder(int orderId)
        {
            currentOrderId = orderId;
            txtCustomer.Text = orderId > 0 ? orderId.ToString() : "신규";
        }

        // ------------------------------------------------------------------
        // 주문
        // ------------------------------------------------------------------
        private void btnAddLine_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboMenu.SelectedValue == null)
                {
                    MessageBox.Show("메뉴를 선택하세요.");
                    return;
                }
                DataRow menu = FindRow(db.Menu, "MENU_ID", Convert.ToInt32(cboMenu.SelectedValue));
                if (menu == null)
                {
                    MessageBox.Show("메뉴 정보가 없습니다.");
                    return;
                }
                if (Convert.ToString(menu["SALE_STATUS"]) != "판매중")
                {
                    MessageBox.Show("판매 중지된 메뉴입니다.");
                    return;
                }

                int id = Convert.ToInt32(menu["MENU_ID"]);
                int qty = Convert.ToInt32(nudQty.Value);
                decimal price = Convert.ToDecimal(menu["PRICE"]);
                DataRow exist = null;
                foreach (DataRow r in cart.Rows)
                {
                    if (Convert.ToInt32(r["MENU_ID"]) == id)
                    {
                        exist = r;
                        break;
                    }
                }
                if (exist != null)
                {
                    int newQty = Convert.ToInt32(exist["수량"]) + qty;
                    exist["수량"] = newQty;
                    exist["금액"] = newQty * price;
                }
                else
                {
                    cart.Rows.Add(id, Convert.ToString(menu["MENU_NAME"]), qty, price, qty * price);
                }
                RefreshTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void grdOrder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= cart.Rows.Count) return;
            DataRow row = cart.Rows[e.RowIndex];
            SelectMenuInCombo(Convert.ToInt32(row["MENU_ID"]));
            nudQty.Value = Convert.ToInt32(row["수량"]);
        }

        /// <summary>주문 등록 → 레시피 기준으로 재고 즉시 차감 (부족하면 전체 취소)</summary>
        private void btnOrderSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cart.Rows.Count == 0)
                {
                    MessageBox.Show("주문 상세 내역이 없습니다.");
                    return;
                }
                if (currentOrderId > 0 &&
                    MessageBox.Show("현재 화면은 이미 등록된 주문 " + currentOrderId + "번입니다.\n" +
                                    "지금 내역을 새 주문으로 한 번 더 등록할까요?\n(기존 주문 변경은 [주문 수정])",
                                    "주문 등록", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                int orderId = db.CreateOrder(dtpOrder.Value, CartLines());
                RefreshAll();
                ClearOrder();
                MessageBox.Show("주문이 등록되었습니다. 주문번호: " + orderId + "\n사용한 식자재만큼 재고가 차감되었습니다.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "주문 등록", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnOrderEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdOrder.CurrentRow == null)
                {
                    MessageBox.Show("수정할 주문 행을 선택하세요.");
                    return;
                }
                int idx = grdOrder.CurrentRow.Index;
                if (idx < 0 || idx >= cart.Rows.Count) return;

                DataRow line = cart.Rows[idx];
                int oldQty = Convert.ToInt32(line["수량"]);
                decimal price = Convert.ToDecimal(line["단가"]);
                int qty = Convert.ToInt32(nudQty.Value);
                line["수량"] = qty;
                line["금액"] = qty * price;
                RefreshTotal();

                if (currentOrderId > 0)
                {
                    try
                    {
                        db.UpdateOrder(currentOrderId, dtpOrder.Value, CartLines());
                    }
                    catch
                    {
                        // DB 반영 실패 시 화면도 원래대로
                        line["수량"] = oldQty;
                        line["금액"] = oldQty * price;
                        RefreshTotal();
                        throw;
                    }
                    RefreshAll();
                    LoadOrder(currentOrderId);
                    MessageBox.Show("주문 번호 " + currentOrderId + "가 수정되었습니다. 재고도 다시 계산되었습니다.");
                }
                else
                {
                    MessageBox.Show("현재 주문 내역 수량을 수정했습니다. 등록 버튼을 누르면 저장됩니다.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "주문 수정", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnOrderCancel_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentOrderId > 0)
                {
                    if (MessageBox.Show("저장된 주문을 취소할까요?\n차감된 재고가 복구됩니다.", "주문 취소",
                            MessageBoxButtons.YesNo) != DialogResult.Yes)
                        return;
                    db.CancelOrder(currentOrderId);
                    RefreshAll();
                }
                ClearOrder();
                MessageBox.Show("주문을 취소했습니다.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "주문 취소", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnOrderPay_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentOrderId <= 0)
                {
                    MessageBox.Show("먼저 주문을 등록하거나 주문 내역에서 불러오세요.");
                    return;
                }
                string method = Convert.ToString(cboPayMethod.SelectedItem);
                db.CompleteOrder(currentOrderId, method);
                int done = currentOrderId;
                RefreshAll();
                ClearOrder();
                MessageBox.Show("주문 " + done + " 결제(" + method + ")가 완료되었습니다.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "결제", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnOrderList_Click(object sender, EventArgs e)
        {
            if (db.Connected) db.FillAll();
            OrderHistoryForm frm = new OrderHistoryForm(db);
            frm.Owner = this;
            if (frm.ShowDialog() == DialogResult.OK)
                LoadOrder(frm.SelectedOrderId);
            frm.Dispose();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            SalesAnalysisForm frm = new SalesAnalysisForm(db);
            frm.ShowDialog(this);
            frm.Dispose();
        }

        public void LoadOrder(int orderId)
        {
            DataRow order = FindRow(db.Orders, "ORDER_ID", orderId);
            if (order == null) return;
            SetCurrentOrder(orderId);
            if (order["ORDER_AT"] != DBNull.Value)
                dtpOrder.Value = Convert.ToDateTime(order["ORDER_AT"]);
            cart.Rows.Clear();
            foreach (DataRow d in db.OrderDetail.Select("ORDER_ID = " + orderId, "DETAIL_ID"))
            {
                int qty = Convert.ToInt32(d["QTY"]);
                decimal amount = Convert.ToDecimal(d["SALE_AMOUNT"]);
                cart.Rows.Add(
                    Convert.ToInt32(d["MENU_ID"]),
                    Convert.ToString(d["MENU_NAME"]),
                    qty,
                    qty == 0 ? 0 : amount / qty,
                    amount);
            }
            RefreshTotal();
        }

        private void ClearOrder()
        {
            SetCurrentOrder(0);
            cart.Rows.Clear();
            dtpOrder.Value = DateTime.Now;
            RefreshTotal();
        }

        private List<OrderLine> CartLines()
        {
            List<OrderLine> lines = new List<OrderLine>();
            foreach (DataRow r in cart.Rows)
                lines.Add(new OrderLine(Convert.ToInt32(r["MENU_ID"]), Convert.ToInt32(r["수량"])));
            return lines;
        }

        // ------------------------------------------------------------------
        // 메뉴 (레시피 포함)
        // ------------------------------------------------------------------
        private void btnMenuSearch_Click(object sender, EventArgs e)
        {
            try
            {
                BindMenuGrid(txtMenuSearch.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMenuAdd_Click(object sender, EventArgs e)
        {
            MenuEditForm dlg = new MenuEditForm(0, "", 0, "판매중", db.Ingredient, null);
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                int id = db.AddMenu(dlg.MenuName, dlg.Price, dlg.SaleStatus, dlg.Recipe);
                RefreshAll();
                MessageBox.Show("메뉴가 추가되었습니다. 메뉴번호: " + id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "메뉴 추가", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMenuEdit_Click(object sender, EventArgs e)
        {
            DataRow row = CurrentMenuRow();
            if (row == null)
            {
                MessageBox.Show("수정할 메뉴를 선택하세요.");
                return;
            }
            int menuId = Convert.ToInt32(row["MENU_ID"]);
            MenuEditForm dlg = new MenuEditForm(
                menuId,
                Convert.ToString(row["MENU_NAME"]),
                Convert.ToDecimal(row["PRICE"]),
                Convert.ToString(row["SALE_STATUS"]),
                db.Ingredient,
                db.Recipe.Select("MENU_ID = " + menuId, "INGREDIENT_ID"));
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                db.UpdateMenu(menuId, dlg.MenuName, dlg.Price, dlg.SaleStatus, dlg.Recipe);
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "메뉴 수정", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMenuDel_Click(object sender, EventArgs e)
        {
            DataRow row = CurrentMenuRow();
            if (row == null)
            {
                MessageBox.Show("삭제할 메뉴를 선택하세요.");
                return;
            }
            if (MessageBox.Show("선택한 메뉴를 삭제할까요? (레시피도 함께 삭제됩니다)", "삭제",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                db.DeleteMenu(Convert.ToInt32(row["MENU_ID"]));
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "메뉴 삭제", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ------------------------------------------------------------------
        // 재고 / 입고
        // ------------------------------------------------------------------
        private void btnInbound_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdStock.CurrentRow == null)
                {
                    MessageBox.Show("입고할 식자재를 선택하세요.");
                    return;
                }
                decimal addQty;
                if (!decimal.TryParse(txtInbound.Text.Replace(",", ""), out addQty) || addQty <= 0)
                {
                    MessageBox.Show("입고 수량을 숫자로 입력하세요.");
                    return;
                }
                int ingId = Convert.ToInt32(grdStock.CurrentRow.Cells["INGREDIENT_ID"].Value);
                string name = Convert.ToString(grdStock.CurrentRow.Cells["INGREDIENT_NAME"].Value);
                db.Inbound(ingId, addQty);
                txtInbound.Clear();
                RefreshAll();
                MessageBox.Show(name + " 입고가 등록되었습니다.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "입고", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void grdStock_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = grdStock.Rows[e.RowIndex];
            if (!grdStock.Columns.Contains("상태")) return;
            if (row.Cells["상태"].Value == null) return;
            if (Convert.ToString(row.Cells["상태"].Value) == "부족")
            {
                row.DefaultCellStyle.BackColor = UiStyle.LowStock;
                if (grdStock.Columns[e.ColumnIndex].Name == "상태")
                {
                    e.CellStyle.ForeColor = UiStyle.LowStockText;
                    e.CellStyle.Font = new Font("맑은 고딕", 9.5F, FontStyle.Bold);
                }
            }
        }

        // ------------------------------------------------------------------
        // 탭
        // ------------------------------------------------------------------
       




        // ------------------------------------------------------------------
        // 유틸
        // ------------------------------------------------------------------
        private DataRow CurrentMenuRow()
        {
            // 선택된 메뉴가 없는 경우
            if (lvMenu.SelectedItems.Count == 0)
                return null;

            // 선택한 메뉴의 번호 가져오기
            int menuId = Convert.ToInt32(lvMenu.SelectedItems[0].Tag
            );

            // DB에서 해당 메뉴 찾기
            return FindRow(db.Menu, "MENU_ID", menuId);
        }

        /// <summary>Oracle NUMBER 컬럼 타입(Int32/Int64/Decimal)에 상관없이 행 찾기</summary>
        private static DataRow FindRow(DataTable t, string column, int id)
        {
            DataRow[] rows = t.Select(column + " = " + id);
            return rows.Length > 0 ? rows[0] : null;
        }

        /// <summary>콤보박스에서 메뉴번호로 선택 (NUMBER → Int64/Decimal 타입 차이 회피)</summary>
        private void SelectMenuInCombo(int menuId)
        {
            for (int i = 0; i < cboMenu.Items.Count; i++)
            {
                DataRowView v = cboMenu.Items[i] as DataRowView;
                if (v != null && Convert.ToInt32(v["MENU_ID"]) == menuId)
                {
                    cboMenu.SelectedIndex = i;
                    return;
                }
            }
        }

        private decimal CartTotal()
        {
            decimal sum = 0;
            foreach (DataRow r in cart.Rows)
                sum += Convert.ToDecimal(r["금액"]);
            return sum;
        }

        private void RefreshTotal()
        {
            lblTotal.Text = "총 금액 : " + CartTotal().ToString("#,0") + "원";
        }

        private static void HideColumn(DataGridView grid, string name)
        {
            if (grid.Columns.Contains(name))
                grid.Columns[name].Visible = false;
        }

        private static void Rename(DataGridView grid, string name, string header)
        {
            if (grid.Columns.Contains(name))
                grid.Columns[name].HeaderText = header;
        }

        private static void FormatMoney(DataGridView grid, string name)
        {
            if (!grid.Columns.Contains(name)) return;
            grid.Columns[name].DefaultCellStyle.Format = "#,0";
            grid.Columns[name].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private static void FormatQty(DataGridView grid, string name)
        {
            if (!grid.Columns.Contains(name)) return;
            grid.Columns[name].DefaultCellStyle.Format = "#,0.###";
            grid.Columns[name].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void 추가ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MenuEditForm dlg = new MenuEditForm(0, "", 0, "판매중", db.Ingredient, null);
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                int id = db.AddMenu(dlg.MenuName, dlg.Price, dlg.SaleStatus, dlg.Recipe);
                RefreshAll();
                MessageBox.Show("메뉴가 추가되었습니다. 메뉴번호: " + id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "메뉴 추가", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void 수정ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataRow row = CurrentMenuRow();
            if (row == null)
            {
                MessageBox.Show("수정할 메뉴를 선택하세요.");
                return;
            }
            int menuId = Convert.ToInt32(row["MENU_ID"]);
            MenuEditForm dlg = new MenuEditForm(
                menuId,
                Convert.ToString(row["MENU_NAME"]),
                Convert.ToDecimal(row["PRICE"]),
                Convert.ToString(row["SALE_STATUS"]),
                db.Ingredient,
                db.Recipe.Select("MENU_ID = " + menuId, "INGREDIENT_ID"));
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                db.UpdateMenu(menuId, dlg.MenuName, dlg.Price, dlg.SaleStatus, dlg.Recipe);
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "메뉴 수정", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void 삭제ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataRow row = CurrentMenuRow();
            if (row == null)
            {
                MessageBox.Show("삭제할 메뉴를 선택하세요.");
                return;
            }
            if (MessageBox.Show("선택한 메뉴를 삭제할까요? (레시피도 함께 삭제됩니다)", "삭제",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                db.DeleteMenu(Convert.ToInt32(row["MENU_ID"]));
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "메뉴 삭제", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void lvMenu_SelectedIndexChanged(object sender,EventArgs e)
        {
            if (lvMenu.SelectedItems.Count == 0)
                return;

            int menuId = Convert.ToInt32(lvMenu.SelectedItems[0].Tag);

            SelectMenuInCombo(menuId);
        }
    }
}
