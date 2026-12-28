namespace RestaurantSystem
{
    partial class MenuEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblRecipe = new System.Windows.Forms.Label();
            this.cboIng = new System.Windows.Forms.ComboBox();
            this.txtUseQty = new System.Windows.Forms.TextBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.btnRecipeAdd = new System.Windows.Forms.Button();
            this.btnRecipeDel = new System.Windows.Forms.Button();
            this.grdRecipe = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.grdRecipe)).BeginInit();
            this.SuspendLayout();
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(24, 28);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(74, 21);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "메뉴번호";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(110, 24);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(180, 29);
            this.txtId.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(24, 68);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(58, 21);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "메뉴명";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(110, 64);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(180, 29);
            this.txtName.TabIndex = 3;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(24, 108);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(42, 21);
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "가격";
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(110, 104);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(180, 29);
            this.txtPrice.TabIndex = 5;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(24, 148);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(74, 21);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "판매상태";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "판매중",
            "판매중지"});
            this.cboStatus.Location = new System.Drawing.Point(110, 144);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(180, 29);
            this.cboStatus.TabIndex = 7;
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.btnOk.FlatAppearance.BorderSize = 0;
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOk.ForeColor = System.Drawing.Color.White;
            this.btnOk.Location = new System.Drawing.Point(270, 432);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(100, 34);
            this.btnOk.TabIndex = 8;
            this.btnOk.Text = "저장";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(376, 432);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 34);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "닫기";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // lblRecipe
            // 
            this.lblRecipe.AutoSize = true;
            this.lblRecipe.Font = new System.Drawing.Font("맑은 고딕", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRecipe.Location = new System.Drawing.Point(24, 188);
            this.lblRecipe.Name = "lblRecipe";
            this.lblRecipe.Size = new System.Drawing.Size(301, 21);
            this.lblRecipe.TabIndex = 10;
            this.lblRecipe.Text = "레시피 (메뉴 1인분에 필요한 재료와 양)";
            // 
            // cboIng
            // 
            this.cboIng.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIng.FormattingEnabled = true;
            this.cboIng.Location = new System.Drawing.Point(24, 214);
            this.cboIng.Name = "cboIng";
            this.cboIng.Size = new System.Drawing.Size(160, 29);
            this.cboIng.TabIndex = 11;
            this.cboIng.SelectedIndexChanged += new System.EventHandler(this.cboIng_SelectedIndexChanged);
            // 
            // txtUseQty
            // 
            this.txtUseQty.Location = new System.Drawing.Point(192, 214);
            this.txtUseQty.Name = "txtUseQty";
            this.txtUseQty.Size = new System.Drawing.Size(80, 29);
            this.txtUseQty.TabIndex = 12;
            this.txtUseQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblUnit
            // 
            this.lblUnit.Location = new System.Drawing.Point(276, 218);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(40, 17);
            this.lblUnit.TabIndex = 13;
            // 
            // btnRecipeAdd
            // 
            this.btnRecipeAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.btnRecipeAdd.FlatAppearance.BorderSize = 0;
            this.btnRecipeAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecipeAdd.ForeColor = System.Drawing.Color.White;
            this.btnRecipeAdd.Location = new System.Drawing.Point(312, 211);
            this.btnRecipeAdd.Name = "btnRecipeAdd";
            this.btnRecipeAdd.Size = new System.Drawing.Size(90, 30);
            this.btnRecipeAdd.TabIndex = 14;
            this.btnRecipeAdd.Text = "추가/변경";
            this.btnRecipeAdd.UseVisualStyleBackColor = false;
            this.btnRecipeAdd.Click += new System.EventHandler(this.btnRecipeAdd_Click);
            // 
            // btnRecipeDel
            // 
            this.btnRecipeDel.Location = new System.Drawing.Point(408, 211);
            this.btnRecipeDel.Name = "btnRecipeDel";
            this.btnRecipeDel.Size = new System.Drawing.Size(74, 30);
            this.btnRecipeDel.TabIndex = 15;
            this.btnRecipeDel.Text = "삭제";
            this.btnRecipeDel.UseVisualStyleBackColor = true;
            this.btnRecipeDel.Click += new System.EventHandler(this.btnRecipeDel_Click);
            // 
            // grdRecipe
            // 
            this.grdRecipe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdRecipe.Location = new System.Drawing.Point(24, 250);
            this.grdRecipe.Name = "grdRecipe";
            this.grdRecipe.RowHeadersWidth = 51;
            this.grdRecipe.Size = new System.Drawing.Size(452, 166);
            this.grdRecipe.TabIndex = 16;
            this.grdRecipe.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdRecipe_CellClick);
            // 
            // MenuEditForm
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(500, 486);
            this.Controls.Add(this.grdRecipe);
            this.Controls.Add(this.btnRecipeDel);
            this.Controls.Add(this.btnRecipeAdd);
            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.txtUseQty);
            this.Controls.Add(this.cboIng);
            this.Controls.Add(this.lblRecipe);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.lblId);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MenuEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "메뉴 정보 / 레시피";
            ((System.ComponentModel.ISupportInitialize)(this.grdRecipe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblRecipe;
        private System.Windows.Forms.ComboBox cboIng;
        private System.Windows.Forms.TextBox txtUseQty;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Button btnRecipeAdd;
        private System.Windows.Forms.Button btnRecipeDel;
        private System.Windows.Forms.DataGridView grdRecipe;
    }
}
