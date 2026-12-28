namespace RestaurantSystem
{
    partial class SalesAnalysisForm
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
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.rdoDay = new System.Windows.Forms.RadioButton();
            this.rdoMonth = new System.Windows.Forms.RadioButton();
            this.btnQuery = new System.Windows.Forms.Button();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.grdPeriod = new System.Windows.Forms.DataGridView();
            this.lblMenu = new System.Windows.Forms.Label();
            this.grdMenu = new System.Windows.Forms.DataGridView();
            this.lblLow = new System.Windows.Forms.Label();
            this.grdLow = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grdPeriod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdLow)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(18, 20);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(42, 21);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "기간";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(66, 16);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(130, 29);
            this.dtpFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(202, 20);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(22, 21);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "~";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(228, 16);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(130, 29);
            this.dtpTo.TabIndex = 3;
            // 
            // rdoDay
            // 
            this.rdoDay.AutoSize = true;
            this.rdoDay.Location = new System.Drawing.Point(380, 18);
            this.rdoDay.Name = "rdoDay";
            this.rdoDay.Size = new System.Drawing.Size(61, 25);
            this.rdoDay.TabIndex = 4;
            this.rdoDay.TabStop = true;
            this.rdoDay.Text = "일별";
            this.rdoDay.UseVisualStyleBackColor = true;
            // 
            // rdoMonth
            // 
            this.rdoMonth.AutoSize = true;
            this.rdoMonth.Location = new System.Drawing.Point(450, 18);
            this.rdoMonth.Name = "rdoMonth";
            this.rdoMonth.Size = new System.Drawing.Size(61, 25);
            this.rdoMonth.TabIndex = 5;
            this.rdoMonth.Text = "월별";
            this.rdoMonth.UseVisualStyleBackColor = true;
            // 
            // btnQuery
            // 
            this.btnQuery.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.btnQuery.FlatAppearance.BorderSize = 0;
            this.btnQuery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuery.ForeColor = System.Drawing.Color.White;
            this.btnQuery.Location = new System.Drawing.Point(530, 14);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(90, 32);
            this.btnQuery.TabIndex = 6;
            this.btnQuery.Text = "조회";
            this.btnQuery.UseVisualStyleBackColor = false;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(100)))), ((int)(((byte)(110)))));
            this.lblHint.Location = new System.Drawing.Point(18, 52);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(400, 21);
            this.lblHint.TabIndex = 7;
            this.lblHint.Text = "완료된 주문만 집계합니다. 취소 주문은 결제 이력이 있어도 제외됩니다.";
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(18, 82);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(154, 21);
            this.lblPeriod.TabIndex = 8;
            this.lblPeriod.Text = "일별 매출 (결제일 기준)";
            // 
            // lblTotalSales
            // 
            this.lblTotalSales.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalSales.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalSales.Location = new System.Drawing.Point(430, 78);
            this.lblTotalSales.Name = "lblTotalSales";
            this.lblTotalSales.Size = new System.Drawing.Size(352, 24);
            this.lblTotalSales.TabIndex = 9;
            this.lblTotalSales.Text = "기간 합계 : 0원";
            this.lblTotalSales.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grdPeriod
            // 
            this.grdPeriod.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdPeriod.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdPeriod.Location = new System.Drawing.Point(18, 108);
            this.grdPeriod.Name = "grdPeriod";
            this.grdPeriod.RowHeadersWidth = 51;
            this.grdPeriod.RowTemplate.Height = 27;
            this.grdPeriod.Size = new System.Drawing.Size(764, 150);
            this.grdPeriod.TabIndex = 10;
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Location = new System.Drawing.Point(18, 270);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(314, 21);
            this.lblMenu.TabIndex = 11;
            this.lblMenu.Text = "메뉴별 판매량 (판매량 · 매출 순, 0건 메뉴 포함)";
            // 
            // grdMenu
            // 
            this.grdMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdMenu.Location = new System.Drawing.Point(18, 296);
            this.grdMenu.Name = "grdMenu";
            this.grdMenu.RowHeadersWidth = 51;
            this.grdMenu.RowTemplate.Height = 27;
            this.grdMenu.Size = new System.Drawing.Size(764, 150);
            this.grdMenu.TabIndex = 12;
            // 
            // lblLow
            // 
            this.lblLow.AutoSize = true;
            this.lblLow.Location = new System.Drawing.Point(18, 458);
            this.lblLow.Name = "lblLow";
            this.lblLow.Size = new System.Drawing.Size(278, 21);
            this.lblLow.TabIndex = 13;
            this.lblLow.Text = "부족 식자재 (현재수량 ≤ 최소재고량)";
            // 
            // grdLow
            // 
            this.grdLow.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdLow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdLow.Location = new System.Drawing.Point(18, 484);
            this.grdLow.Name = "grdLow";
            this.grdLow.RowHeadersWidth = 51;
            this.grdLow.RowTemplate.Height = 27;
            this.grdLow.Size = new System.Drawing.Size(764, 130);
            this.grdLow.TabIndex = 14;
            this.grdLow.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.grdLow_CellFormatting);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(668, 628);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(114, 36);
            this.btnClose.TabIndex = 15;
            this.btnClose.Text = "닫기";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // SalesAnalysisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(800, 678);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grdLow);
            this.Controls.Add(this.lblLow);
            this.Controls.Add(this.grdMenu);
            this.Controls.Add(this.lblMenu);
            this.Controls.Add(this.grdPeriod);
            this.Controls.Add(this.lblTotalSales);
            this.Controls.Add(this.lblPeriod);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnQuery);
            this.Controls.Add(this.rdoMonth);
            this.Controls.Add(this.rdoDay);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblFrom);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SalesAnalysisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "매출 분석";
            this.Load += new System.EventHandler(this.SalesAnalysisForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdPeriod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdLow)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.RadioButton rdoDay;
        private System.Windows.Forms.RadioButton rdoMonth;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.DataGridView grdPeriod;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.DataGridView grdMenu;
        private System.Windows.Forms.Label lblLow;
        private System.Windows.Forms.DataGridView grdLow;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblHint;
    }
}
