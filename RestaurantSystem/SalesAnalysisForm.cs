using System;
using System.Data;
using System.Windows.Forms;

namespace RestaurantSystem
{
    public partial class SalesAnalysisForm : Form
    {
        private readonly DbHelper db;

        public SalesAnalysisForm(DbHelper helper)
        {
            db = helper;
            InitializeComponent();
        }

        private void SalesAnalysisForm_Load(object sender, EventArgs e)
        {
            UiStyle.ApplyGrid(grdPeriod);
            UiStyle.ApplyGrid(grdMenu);
            UiStyle.ApplyGrid(grdLow);
            DateTime today = DateTime.Today;
            dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
            dtpTo.Value = today;
            rdoDay.Checked = true;
            LoadAnalysis();
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            LoadAnalysis();
        }

        private void LoadAnalysis()
        {
            try
            {
                DateTime start = dtpFrom.Value.Date;
                DateTime endExclusive = dtpTo.Value.Date.AddDays(1);
                if (endExclusive <= start)
                {
                    MessageBox.Show("종료일은 시작일보다 같거나 늦어야 합니다.");
                    return;
                }

                DataTable period = rdoDay.Checked
                    ? db.DailySales(start, endExclusive)
                    : db.MonthlySales(start, endExclusive);
                BindPeriod(period);
                BindMenu(db.MenuSales(start, endExclusive));
                BindLow(db.LowStock());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "매출 분석", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BindPeriod(DataTable t)
        {
            grdPeriod.DataSource = t;
            bool daily = rdoDay.Checked;
            lblPeriod.Text = daily ? "일별 매출 (결제일 기준)" : "월별 매출 (TRUNC(PAID_AT, 'MM'))";
            if (grdPeriod.Columns.Contains("SALE_DATE"))
            {
                grdPeriod.Columns["SALE_DATE"].HeaderText = "매출일";
                grdPeriod.Columns["SALE_DATE"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
            if (grdPeriod.Columns.Contains("SALE_MONTH"))
            {
                grdPeriod.Columns["SALE_MONTH"].HeaderText = "매출월";
                grdPeriod.Columns["SALE_MONTH"].DefaultCellStyle.Format = "yyyy-MM";
            }
            if (grdPeriod.Columns.Contains("SALES"))
            {
                grdPeriod.Columns["SALES"].HeaderText = "매출";
                grdPeriod.Columns["SALES"].DefaultCellStyle.Format = "#,0";
                grdPeriod.Columns["SALES"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            decimal sum = 0;
            foreach (DataRow r in t.Rows)
                sum += Convert.ToDecimal(r["SALES"]);
            lblTotalSales.Text = "기간 합계 : " + sum.ToString("#,0") + "원";
        }

        private void BindMenu(DataTable t)
        {
            grdMenu.DataSource = t;
            if (grdMenu.Columns.Contains("MENU_ID"))
                grdMenu.Columns["MENU_ID"].HeaderText = "메뉴번호";
            if (grdMenu.Columns.Contains("MENU_NAME"))
                grdMenu.Columns["MENU_NAME"].HeaderText = "메뉴명";
            if (grdMenu.Columns.Contains("QTY"))
            {
                grdMenu.Columns["QTY"].HeaderText = "판매량";
                grdMenu.Columns["QTY"].DefaultCellStyle.Format = "#,0";
                grdMenu.Columns["QTY"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (grdMenu.Columns.Contains("SALES"))
            {
                grdMenu.Columns["SALES"].HeaderText = "매출";
                grdMenu.Columns["SALES"].DefaultCellStyle.Format = "#,0";
                grdMenu.Columns["SALES"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void BindLow(DataTable t)
        {
            grdLow.DataSource = t;
            if (grdLow.Columns.Contains("INGREDIENT_ID"))
                grdLow.Columns["INGREDIENT_ID"].Visible = false;
            if (grdLow.Columns.Contains("INGREDIENT_NAME"))
                grdLow.Columns["INGREDIENT_NAME"].HeaderText = "식자재명";
            if (grdLow.Columns.Contains("UNIT_NAME"))
                grdLow.Columns["UNIT_NAME"].HeaderText = "단위";
            if (grdLow.Columns.Contains("CURRENT_QTY"))
            {
                grdLow.Columns["CURRENT_QTY"].HeaderText = "현재 수량";
                grdLow.Columns["CURRENT_QTY"].DefaultCellStyle.Format = "#,0.###";
                grdLow.Columns["CURRENT_QTY"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (grdLow.Columns.Contains("MIN_QTY"))
            {
                grdLow.Columns["MIN_QTY"].HeaderText = "최소 재고량";
                grdLow.Columns["MIN_QTY"].DefaultCellStyle.Format = "#,0.###";
                grdLow.Columns["MIN_QTY"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            lblLow.Text = t.Rows.Count == 0
                ? "부족 식자재 (현재수량 ≤ 최소재고량) — 없음"
                : "부족 식자재 (현재수량 ≤ 최소재고량) — " + t.Rows.Count + "건";
        }

        private void grdLow_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            grdLow.Rows[e.RowIndex].DefaultCellStyle.BackColor = UiStyle.LowStock;
            grdLow.Rows[e.RowIndex].DefaultCellStyle.ForeColor = UiStyle.LowStockText;
        }
    }
}
