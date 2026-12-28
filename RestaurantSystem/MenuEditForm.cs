using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace RestaurantSystem
{
    /// <summary>메뉴 정보 + 레시피(메뉴 1인분에 필요한 식자재와 사용량) 입력 화면</summary>
    public partial class MenuEditForm : Form
    {
        private readonly DataTable ingredients;
        private readonly DataTable recipe;

        public string MenuName { get { return txtName.Text.Trim(); } }
        public decimal Price { get; private set; }
        public string SaleStatus { get { return cboStatus.Text; } }

        /// <summary>저장할 레시피 목록</summary>
        public List<RecipeItem> Recipe
        {
            get
            {
                List<RecipeItem> list = new List<RecipeItem>();
                foreach (DataRow r in recipe.Rows)
                    list.Add(new RecipeItem(Convert.ToInt32(r["INGREDIENT_ID"]), Convert.ToDecimal(r["사용량"])));
                return list;
            }
        }

        /// <param name="menuId">0 이면 신규 (번호는 저장 시 시퀀스로 부여)</param>
        /// <param name="ingredientTable">DbHelper.Ingredient</param>
        /// <param name="recipeRows">DbHelper.Recipe 중 이 메뉴의 행 (신규면 null)</param>
        public MenuEditForm(int menuId, string name, decimal price, string status,
                            DataTable ingredientTable, DataRow[] recipeRows)
        {
            InitializeComponent();
            UiStyle.ApplyGrid(grdRecipe);

            txtId.Text = menuId > 0 ? menuId.ToString() : "(자동 부여)";
            txtName.Text = name;
            txtPrice.Text = price == 0 ? "" : price.ToString("0");
            cboStatus.SelectedItem = string.IsNullOrEmpty(status) ? "판매중" : status;
            if (cboStatus.SelectedIndex < 0) cboStatus.SelectedIndex = 0;

            ingredients = ingredientTable.Copy();
            cboIng.DisplayMember = "INGREDIENT_NAME";
            cboIng.ValueMember = "INGREDIENT_ID";
            cboIng.DataSource = ingredients;

            recipe = new DataTable("Recipe");
            recipe.Columns.Add("INGREDIENT_ID", typeof(int));
            recipe.Columns.Add("식자재명", typeof(string));
            recipe.Columns.Add("사용량", typeof(decimal));
            recipe.Columns.Add("단위", typeof(string));
            if (recipeRows != null)
            {
                foreach (DataRow r in recipeRows)
                    recipe.Rows.Add(Convert.ToInt32(r["INGREDIENT_ID"]), r["INGREDIENT_NAME"],
                                    Convert.ToDecimal(r["USE_QTY"]), r["UNIT_NAME"]);
            }
            grdRecipe.DataSource = recipe;
            if (grdRecipe.Columns.Contains("INGREDIENT_ID"))
                grdRecipe.Columns["INGREDIENT_ID"].Visible = false;
            grdRecipe.Columns["사용량"].DefaultCellStyle.Format = "#,0.###";

            UpdateUnitLabel();

            // 사용량 입력 중 Enter → 재료 추가 (폼 저장이 아니라)
            txtUseQty.Enter += delegate { AcceptButton = btnRecipeAdd; };
            txtUseQty.Leave += delegate { AcceptButton = btnOk; };
        }

        private void cboIng_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateUnitLabel();
        }

        private void UpdateUnitLabel()
        {
            DataRow ing = SelectedIngredient();
            lblUnit.Text = ing == null ? "" : Convert.ToString(ing["UNIT_NAME"]);
        }

        private DataRow SelectedIngredient()
        {
            DataRowView v = cboIng.SelectedItem as DataRowView;
            return v == null ? null : v.Row;
        }

        /// <summary>레시피에 재료 추가 (이미 있는 재료면 사용량 변경)</summary>
        private void btnRecipeAdd_Click(object sender, EventArgs e)
        {
            DataRow ing = SelectedIngredient();
            if (ing == null)
            {
                MessageBox.Show("식자재를 선택하세요.");
                return;
            }
            decimal qty;
            if (!decimal.TryParse(txtUseQty.Text.Replace(",", ""), out qty) || qty <= 0)
            {
                MessageBox.Show("사용량을 0보다 큰 숫자로 입력하세요.");
                return;
            }
            int ingId = Convert.ToInt32(ing["INGREDIENT_ID"]);
            DataRow[] exist = recipe.Select("INGREDIENT_ID = " + ingId);
            if (exist.Length > 0)
                exist[0]["사용량"] = qty;
            else
                recipe.Rows.Add(ingId, ing["INGREDIENT_NAME"], qty, ing["UNIT_NAME"]);
            txtUseQty.Clear();
        }

        private void btnRecipeDel_Click(object sender, EventArgs e)
        {
            if (grdRecipe.CurrentRow == null || grdRecipe.CurrentRow.Index >= recipe.Rows.Count)
            {
                MessageBox.Show("삭제할 재료를 선택하세요.");
                return;
            }
            recipe.Rows[grdRecipe.CurrentRow.Index].Delete();
            recipe.AcceptChanges();
        }

        /// <summary>레시피 행 클릭 → 위 입력칸에 채워서 사용량 수정하기 쉽게</summary>
        private void grdRecipe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= recipe.Rows.Count) return;
            DataRow r = recipe.Rows[e.RowIndex];
            int ingId = Convert.ToInt32(r["INGREDIENT_ID"]);
            for (int i = 0; i < ingredients.Rows.Count; i++)
            {
                if (Convert.ToInt32(ingredients.Rows[i]["INGREDIENT_ID"]) == ingId)
                {
                    cboIng.SelectedIndex = i;
                    break;
                }
            }
            txtUseQty.Text = Convert.ToDecimal(r["사용량"]).ToString("0.###");
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("메뉴명을 입력하세요.");
                return;
            }
            decimal p;
            if (!decimal.TryParse(txtPrice.Text.Replace(",", ""), out p) || p < 0)
            {
                MessageBox.Show("가격을 숫자로 입력하세요.");
                return;
            }
            if (recipe.Rows.Count == 0 &&
                MessageBox.Show("레시피(필요 재료)가 비어 있습니다.\n이 메뉴는 주문해도 재고가 차감되지 않습니다. 저장할까요?",
                                "레시피 확인", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            Price = p;
            DialogResult = DialogResult.OK;
        }
    }
}
