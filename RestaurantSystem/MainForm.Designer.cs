namespace RestaurantSystem
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.btnOrderList = new System.Windows.Forms.Button();
            this.cboPayMethod = new System.Windows.Forms.ComboBox();
            this.btnOrderPay = new System.Windows.Forms.Button();
            this.btnOrderCancel = new System.Windows.Forms.Button();
            this.btnOrderEdit = new System.Windows.Forms.Button();
            this.btnOrderSave = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.grdOrder = new System.Windows.Forms.DataGridView();
            this.lblOrderLines = new System.Windows.Forms.Label();
            this.btnAddLine = new System.Windows.Forms.Button();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.lblQty = new System.Windows.Forms.Label();
            this.cboMenu = new System.Windows.Forms.ComboBox();
            this.lblMenuPick = new System.Windows.Forms.Label();
            this.dtpOrder = new System.Windows.Forms.DateTimePicker();
            this.lblOrderDt = new System.Windows.Forms.Label();
            this.txtCustomer = new System.Windows.Forms.TextBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.pnlOrderHead = new System.Windows.Forms.Panel();
            this.lblOrderHead = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.lvMenu = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.추가ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.수정ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.삭제ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnMenuSearch = new System.Windows.Forms.Button();
            this.txtMenuSearch = new System.Windows.Forms.TextBox();
            this.lblMenuSearch = new System.Windows.Forms.Label();
            this.pnlMenuHead = new System.Windows.Forms.Panel();
            this.lblMenuHead = new System.Windows.Forms.Label();
            this.pnlStock = new System.Windows.Forms.Panel();
            this.btnInbound = new System.Windows.Forms.Button();
            this.txtInbound = new System.Windows.Forms.TextBox();
            this.lblInbound = new System.Windows.Forms.Label();
            this.grdStock = new System.Windows.Forms.DataGridView();
            this.pnlStockHead = new System.Windows.Forms.Panel();
            this.lblStockHead = new System.Windows.Forms.Label();
            this.pnlOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdOrder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            this.pnlOrderHead.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.pnlMenuHead.SuspendLayout();
            this.pnlStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdStock)).BeginInit();
            this.pnlStockHead.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlOrder
            // 
            this.pnlOrder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlOrder.BackColor = System.Drawing.Color.White;
            this.pnlOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrder.Controls.Add(this.btnOrderList);
            this.pnlOrder.Controls.Add(this.cboPayMethod);
            this.pnlOrder.Controls.Add(this.btnOrderPay);
            this.pnlOrder.Controls.Add(this.btnOrderCancel);
            this.pnlOrder.Controls.Add(this.btnOrderEdit);
            this.pnlOrder.Controls.Add(this.btnOrderSave);
            this.pnlOrder.Controls.Add(this.lblTotal);
            this.pnlOrder.Controls.Add(this.grdOrder);
            this.pnlOrder.Controls.Add(this.lblOrderLines);
            this.pnlOrder.Controls.Add(this.btnAddLine);
            this.pnlOrder.Controls.Add(this.nudQty);
            this.pnlOrder.Controls.Add(this.lblQty);
            this.pnlOrder.Controls.Add(this.cboMenu);
            this.pnlOrder.Controls.Add(this.lblMenuPick);
            this.pnlOrder.Controls.Add(this.dtpOrder);
            this.pnlOrder.Controls.Add(this.lblOrderDt);
            this.pnlOrder.Controls.Add(this.txtCustomer);
            this.pnlOrder.Controls.Add(this.lblCustomer);
            this.pnlOrder.Controls.Add(this.pnlOrderHead);
            this.pnlOrder.Location = new System.Drawing.Point(12, 12);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.Size = new System.Drawing.Size(560, 609);
            this.pnlOrder.TabIndex = 1;
            // 
            // btnOrderList
            // 
            this.btnOrderList.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOrderList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnOrderList.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(210)))), ((int)(((byte)(224)))));
            this.btnOrderList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrderList.Location = new System.Drawing.Point(401, 549);
            this.btnOrderList.Name = "btnOrderList";
            this.btnOrderList.Size = new System.Drawing.Size(100, 38);
            this.btnOrderList.TabIndex = 16;
            this.btnOrderList.Text = "주문 내역 조회";
            this.btnOrderList.UseVisualStyleBackColor = false;
            this.btnOrderList.Click += new System.EventHandler(this.btnOrderList_Click);
            // 
            // cboPayMethod
            // 
            this.cboPayMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cboPayMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPayMethod.Items.AddRange(new object[] {
            "카드",
            "현금"});
            this.cboPayMethod.Location = new System.Drawing.Point(136, 505);
            this.cboPayMethod.Name = "cboPayMethod";
            this.cboPayMethod.Size = new System.Drawing.Size(70, 29);
            this.cboPayMethod.TabIndex = 18;
            // 
            // btnOrderPay
            // 
            this.btnOrderPay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOrderPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnOrderPay.FlatAppearance.BorderSize = 0;
            this.btnOrderPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrderPay.ForeColor = System.Drawing.Color.White;
            this.btnOrderPay.Location = new System.Drawing.Point(18, 501);
            this.btnOrderPay.Name = "btnOrderPay";
            this.btnOrderPay.Size = new System.Drawing.Size(110, 32);
            this.btnOrderPay.TabIndex = 17;
            this.btnOrderPay.Text = "결제 완료";
            this.btnOrderPay.UseVisualStyleBackColor = false;
            this.btnOrderPay.Click += new System.EventHandler(this.btnOrderPay_Click);
            // 
            // btnOrderCancel
            // 
            this.btnOrderCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOrderCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnOrderCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(210)))), ((int)(((byte)(224)))));
            this.btnOrderCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrderCancel.Location = new System.Drawing.Point(269, 549);
            this.btnOrderCancel.Name = "btnOrderCancel";
            this.btnOrderCancel.Size = new System.Drawing.Size(100, 38);
            this.btnOrderCancel.TabIndex = 15;
            this.btnOrderCancel.Text = "주문 취소";
            this.btnOrderCancel.UseVisualStyleBackColor = false;
            this.btnOrderCancel.Click += new System.EventHandler(this.btnOrderCancel_Click);
            // 
            // btnOrderEdit
            // 
            this.btnOrderEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOrderEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnOrderEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(210)))), ((int)(((byte)(224)))));
            this.btnOrderEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrderEdit.Location = new System.Drawing.Point(143, 549);
            this.btnOrderEdit.Name = "btnOrderEdit";
            this.btnOrderEdit.Size = new System.Drawing.Size(100, 38);
            this.btnOrderEdit.TabIndex = 14;
            this.btnOrderEdit.Text = "주문 수정";
            this.btnOrderEdit.UseVisualStyleBackColor = false;
            this.btnOrderEdit.Click += new System.EventHandler(this.btnOrderEdit_Click);
            // 
            // btnOrderSave
            // 
            this.btnOrderSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOrderSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.btnOrderSave.FlatAppearance.BorderSize = 0;
            this.btnOrderSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrderSave.ForeColor = System.Drawing.Color.White;
            this.btnOrderSave.Location = new System.Drawing.Point(18, 549);
            this.btnOrderSave.Name = "btnOrderSave";
            this.btnOrderSave.Size = new System.Drawing.Size(100, 38);
            this.btnOrderSave.TabIndex = 13;
            this.btnOrderSave.Text = "주문 등록";
            this.btnOrderSave.UseVisualStyleBackColor = false;
            this.btnOrderSave.Click += new System.EventHandler(this.btnOrderSave_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(230, 501);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(310, 32);
            this.lblTotal.TabIndex = 12;
            this.lblTotal.Text = "총 금액 : 0원";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grdOrder
            // 
            this.grdOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdOrder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdOrder.Location = new System.Drawing.Point(18, 162);
            this.grdOrder.Name = "grdOrder";
            this.grdOrder.RowHeadersWidth = 51;
            this.grdOrder.RowTemplate.Height = 27;
            this.grdOrder.Size = new System.Drawing.Size(522, 329);
            this.grdOrder.TabIndex = 11;
            this.grdOrder.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdOrder_CellClick);
            // 
            // lblOrderLines
            // 
            this.lblOrderLines.AutoSize = true;
            this.lblOrderLines.Location = new System.Drawing.Point(18, 140);
            this.lblOrderLines.Name = "lblOrderLines";
            this.lblOrderLines.Size = new System.Drawing.Size(118, 21);
            this.lblOrderLines.TabIndex = 10;
            this.lblOrderLines.Text = "주문 상세 내역";
            // 
            // btnAddLine
            // 
            this.btnAddLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.btnAddLine.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(210)))), ((int)(((byte)(224)))));
            this.btnAddLine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddLine.Location = new System.Drawing.Point(386, 94);
            this.btnAddLine.Name = "btnAddLine";
            this.btnAddLine.Size = new System.Drawing.Size(70, 30);
            this.btnAddLine.TabIndex = 9;
            this.btnAddLine.Text = "추가";
            this.btnAddLine.UseVisualStyleBackColor = false;
            this.btnAddLine.Click += new System.EventHandler(this.btnAddLine_Click);
            // 
            // nudQty
            // 
            this.nudQty.Location = new System.Drawing.Point(305, 96);
            this.nudQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(60, 29);
            this.nudQty.TabIndex = 8;
            this.nudQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(262, 100);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(42, 21);
            this.lblQty.TabIndex = 7;
            this.lblQty.Text = "수량";
            // 
            // cboMenu
            // 
            this.cboMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMenu.FormattingEnabled = true;
            this.cboMenu.Location = new System.Drawing.Point(102, 96);
            this.cboMenu.Name = "cboMenu";
            this.cboMenu.Size = new System.Drawing.Size(140, 29);
            this.cboMenu.TabIndex = 6;
            // 
            // lblMenuPick
            // 
            this.lblMenuPick.AutoSize = true;
            this.lblMenuPick.Location = new System.Drawing.Point(18, 100);
            this.lblMenuPick.Name = "lblMenuPick";
            this.lblMenuPick.Size = new System.Drawing.Size(80, 21);
            this.lblMenuPick.TabIndex = 5;
            this.lblMenuPick.Text = "메뉴 선택";
            // 
            // dtpOrder
            // 
            this.dtpOrder.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpOrder.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpOrder.Location = new System.Drawing.Point(310, 54);
            this.dtpOrder.Name = "dtpOrder";
            this.dtpOrder.Size = new System.Drawing.Size(160, 29);
            this.dtpOrder.TabIndex = 4;
            // 
            // lblOrderDt
            // 
            this.lblOrderDt.AutoSize = true;
            this.lblOrderDt.Location = new System.Drawing.Point(230, 58);
            this.lblOrderDt.Name = "lblOrderDt";
            this.lblOrderDt.Size = new System.Drawing.Size(74, 21);
            this.lblOrderDt.TabIndex = 3;
            this.lblOrderDt.Text = "주문일시";
            // 
            // txtCustomer
            // 
            this.txtCustomer.Location = new System.Drawing.Point(99, 54);
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.ReadOnly = true;
            this.txtCustomer.Size = new System.Drawing.Size(120, 29);
            this.txtCustomer.TabIndex = 2;
            this.txtCustomer.Text = "신규";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(18, 58);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(74, 21);
            this.lblCustomer.TabIndex = 1;
            this.lblCustomer.Text = "주문번호";
            // 
            // pnlOrderHead
            // 
            this.pnlOrderHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(110)))), ((int)(((byte)(168)))));
            this.pnlOrderHead.Controls.Add(this.lblOrderHead);
            this.pnlOrderHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrderHead.Location = new System.Drawing.Point(0, 0);
            this.pnlOrderHead.Name = "pnlOrderHead";
            this.pnlOrderHead.Size = new System.Drawing.Size(558, 40);
            this.pnlOrderHead.TabIndex = 0;
            // 
            // lblOrderHead
            // 
            this.lblOrderHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblOrderHead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOrderHead.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderHead.ForeColor = System.Drawing.Color.White;
            this.lblOrderHead.Location = new System.Drawing.Point(0, 0);
            this.lblOrderHead.Name = "lblOrderHead";
            this.lblOrderHead.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblOrderHead.Size = new System.Drawing.Size(558, 40);
            this.lblOrderHead.TabIndex = 0;
            this.lblOrderHead.Text = "🛒   주문 관리";
            this.lblOrderHead.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlMenu
            // 
            this.pnlMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMenu.BackColor = System.Drawing.Color.White;
            this.pnlMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMenu.Controls.Add(this.lvMenu);
            this.pnlMenu.Controls.Add(this.btnMenuSearch);
            this.pnlMenu.Controls.Add(this.txtMenuSearch);
            this.pnlMenu.Controls.Add(this.lblMenuSearch);
            this.pnlMenu.Controls.Add(this.pnlMenuHead);
            this.pnlMenu.Location = new System.Drawing.Point(584, 12);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(588, 359);
            this.pnlMenu.TabIndex = 2;
            // 
            // lvMenu
            // 
            this.lvMenu.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader4,
            this.columnHeader3,
            this.columnHeader5});
            this.lvMenu.ContextMenuStrip = this.contextMenuStrip1;
            this.lvMenu.HideSelection = false;
            this.lvMenu.Location = new System.Drawing.Point(12, 87);
            this.lvMenu.Name = "lvMenu";
            this.lvMenu.Size = new System.Drawing.Size(571, 256);
            this.lvMenu.TabIndex = 4;
            this.lvMenu.UseCompatibleStateImageBehavior = false;
            this.lvMenu.View = System.Windows.Forms.View.Details;
            this.lvMenu.SelectedIndexChanged += new System.EventHandler(this.lvMenu_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "메뉴번호";
            this.columnHeader1.Width = 80;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "메뉴명";
            this.columnHeader2.Width = 90;
            // 
            // columnHeader4
            // 
            this.columnHeader4.DisplayIndex = 3;
            this.columnHeader4.Text = "상태";
            // 
            // columnHeader3
            // 
            this.columnHeader3.DisplayIndex = 2;
            this.columnHeader3.Text = "가격";
            this.columnHeader3.Width = 75;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "레시피";
            this.columnHeader5.Width = 220;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.추가ToolStripMenuItem,
            this.수정ToolStripMenuItem,
            this.삭제ToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(109, 76);
            // 
            // 추가ToolStripMenuItem
            // 
            this.추가ToolStripMenuItem.Name = "추가ToolStripMenuItem";
            this.추가ToolStripMenuItem.Size = new System.Drawing.Size(108, 24);
            this.추가ToolStripMenuItem.Text = "추가";
            this.추가ToolStripMenuItem.Click += new System.EventHandler(this.추가ToolStripMenuItem_Click);
            // 
            // 수정ToolStripMenuItem
            // 
            this.수정ToolStripMenuItem.Name = "수정ToolStripMenuItem";
            this.수정ToolStripMenuItem.Size = new System.Drawing.Size(108, 24);
            this.수정ToolStripMenuItem.Text = "수정";
            this.수정ToolStripMenuItem.Click += new System.EventHandler(this.수정ToolStripMenuItem_Click);
            // 
            // 삭제ToolStripMenuItem
            // 
            this.삭제ToolStripMenuItem.Name = "삭제ToolStripMenuItem";
            this.삭제ToolStripMenuItem.Size = new System.Drawing.Size(108, 24);
            this.삭제ToolStripMenuItem.Text = "삭제";
            this.삭제ToolStripMenuItem.Click += new System.EventHandler(this.삭제ToolStripMenuItem_Click);
            // 
            // btnMenuSearch
            // 
            this.btnMenuSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMenuSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.btnMenuSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(210)))), ((int)(((byte)(224)))));
            this.btnMenuSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuSearch.Location = new System.Drawing.Point(478, 50);
            this.btnMenuSearch.Name = "btnMenuSearch";
            this.btnMenuSearch.Size = new System.Drawing.Size(90, 30);
            this.btnMenuSearch.TabIndex = 3;
            this.btnMenuSearch.Text = "검색";
            this.btnMenuSearch.UseVisualStyleBackColor = false;
            this.btnMenuSearch.Click += new System.EventHandler(this.btnMenuSearch_Click);
            // 
            // txtMenuSearch
            // 
            this.txtMenuSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMenuSearch.Location = new System.Drawing.Point(104, 52);
            this.txtMenuSearch.Name = "txtMenuSearch";
            this.txtMenuSearch.Size = new System.Drawing.Size(362, 29);
            this.txtMenuSearch.TabIndex = 2;
            // 
            // lblMenuSearch
            // 
            this.lblMenuSearch.AutoSize = true;
            this.lblMenuSearch.Location = new System.Drawing.Point(8, 56);
            this.lblMenuSearch.Name = "lblMenuSearch";
            this.lblMenuSearch.Size = new System.Drawing.Size(106, 21);
            this.lblMenuSearch.TabIndex = 1;
            this.lblMenuSearch.Text = "메뉴명 검색 :";
            // 
            // pnlMenuHead
            // 
            this.pnlMenuHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(110)))), ((int)(((byte)(168)))));
            this.pnlMenuHead.Controls.Add(this.lblMenuHead);
            this.pnlMenuHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuHead.Location = new System.Drawing.Point(0, 0);
            this.pnlMenuHead.Name = "pnlMenuHead";
            this.pnlMenuHead.Size = new System.Drawing.Size(586, 40);
            this.pnlMenuHead.TabIndex = 0;
            // 
            // lblMenuHead
            // 
            this.lblMenuHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblMenuHead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMenuHead.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblMenuHead.ForeColor = System.Drawing.Color.White;
            this.lblMenuHead.Location = new System.Drawing.Point(0, 0);
            this.lblMenuHead.Name = "lblMenuHead";
            this.lblMenuHead.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblMenuHead.Size = new System.Drawing.Size(586, 40);
            this.lblMenuHead.TabIndex = 0;
            this.lblMenuHead.Text = "🍳   메뉴 관리";
            this.lblMenuHead.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStock
            // 
            this.pnlStock.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStock.BackColor = System.Drawing.Color.White;
            this.pnlStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStock.Controls.Add(this.btnInbound);
            this.pnlStock.Controls.Add(this.txtInbound);
            this.pnlStock.Controls.Add(this.lblInbound);
            this.pnlStock.Controls.Add(this.grdStock);
            this.pnlStock.Controls.Add(this.pnlStockHead);
            this.pnlStock.Location = new System.Drawing.Point(584, 389);
            this.pnlStock.Name = "pnlStock";
            this.pnlStock.Size = new System.Drawing.Size(588, 232);
            this.pnlStock.TabIndex = 3;
            // 
            // btnInbound
            // 
            this.btnInbound.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnInbound.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.btnInbound.FlatAppearance.BorderSize = 0;
            this.btnInbound.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInbound.ForeColor = System.Drawing.Color.White;
            this.btnInbound.Location = new System.Drawing.Point(454, 182);
            this.btnInbound.Name = "btnInbound";
            this.btnInbound.Size = new System.Drawing.Size(114, 36);
            this.btnInbound.TabIndex = 4;
            this.btnInbound.Text = "입고 등록";
            this.btnInbound.UseVisualStyleBackColor = false;
            this.btnInbound.Click += new System.EventHandler(this.btnInbound_Click);
            // 
            // txtInbound
            // 
            this.txtInbound.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtInbound.Location = new System.Drawing.Point(166, 188);
            this.txtInbound.Name = "txtInbound";
            this.txtInbound.Size = new System.Drawing.Size(180, 29);
            this.txtInbound.TabIndex = 3;
            // 
            // lblInbound
            // 
            this.lblInbound.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblInbound.AutoSize = true;
            this.lblInbound.Location = new System.Drawing.Point(16, 192);
            this.lblInbound.Name = "lblInbound";
            this.lblInbound.Size = new System.Drawing.Size(144, 21);
            this.lblInbound.TabIndex = 2;
            this.lblInbound.Text = "식자재 입고 수량 :";
            // 
            // grdStock
            // 
            this.grdStock.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdStock.Location = new System.Drawing.Point(16, 52);
            this.grdStock.Name = "grdStock";
            this.grdStock.RowHeadersWidth = 51;
            this.grdStock.RowTemplate.Height = 27;
            this.grdStock.Size = new System.Drawing.Size(552, 124);
            this.grdStock.TabIndex = 1;
            this.grdStock.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.grdStock_CellFormatting);
            // 
            // pnlStockHead
            // 
            this.pnlStockHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(110)))), ((int)(((byte)(168)))));
            this.pnlStockHead.Controls.Add(this.lblStockHead);
            this.pnlStockHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStockHead.Location = new System.Drawing.Point(0, 0);
            this.pnlStockHead.Name = "pnlStockHead";
            this.pnlStockHead.Size = new System.Drawing.Size(586, 40);
            this.pnlStockHead.TabIndex = 0;
            // 
            // lblStockHead
            // 
            this.lblStockHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(54)))), ((int)(((byte)(75)))));
            this.lblStockHead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStockHead.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblStockHead.ForeColor = System.Drawing.Color.White;
            this.lblStockHead.Location = new System.Drawing.Point(0, 0);
            this.lblStockHead.Name = "lblStockHead";
            this.lblStockHead.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblStockHead.Size = new System.Drawing.Size(586, 40);
            this.lblStockHead.TabIndex = 0;
            this.lblStockHead.Text = "📦   재고 관리";
            this.lblStockHead.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(239)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1184, 633);
            this.Controls.Add(this.pnlStock);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlOrder);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1100, 680);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "음식점 통합 관리 시스템";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlOrder.ResumeLayout(false);
            this.pnlOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdOrder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            this.pnlOrderHead.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.pnlMenuHead.ResumeLayout(false);
            this.pnlStock.ResumeLayout(false);
            this.pnlStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdStock)).EndInit();
            this.pnlStockHead.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlOrder;
        private System.Windows.Forms.Panel pnlOrderHead;
        private System.Windows.Forms.Label lblOrderHead;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.TextBox txtCustomer;
        private System.Windows.Forms.Label lblOrderDt;
        private System.Windows.Forms.DateTimePicker dtpOrder;
        private System.Windows.Forms.Label lblMenuPick;
        private System.Windows.Forms.ComboBox cboMenu;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.Button btnAddLine;
        private System.Windows.Forms.Label lblOrderLines;
        private System.Windows.Forms.DataGridView grdOrder;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnOrderSave;
        private System.Windows.Forms.Button btnOrderEdit;
        private System.Windows.Forms.Button btnOrderCancel;
        private System.Windows.Forms.Button btnOrderList;
        private System.Windows.Forms.Button btnOrderPay;
        private System.Windows.Forms.ComboBox cboPayMethod;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlMenuHead;
        private System.Windows.Forms.Label lblMenuHead;
        private System.Windows.Forms.Label lblMenuSearch;
        private System.Windows.Forms.TextBox txtMenuSearch;
        private System.Windows.Forms.Button btnMenuSearch;
        private System.Windows.Forms.Panel pnlStock;
        private System.Windows.Forms.Panel pnlStockHead;
        private System.Windows.Forms.Label lblStockHead;
        private System.Windows.Forms.DataGridView grdStock;
        private System.Windows.Forms.Label lblInbound;
        private System.Windows.Forms.TextBox txtInbound;
        private System.Windows.Forms.Button btnInbound;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 추가ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 수정ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 삭제ToolStripMenuItem;
        private System.Windows.Forms.ListView lvMenu;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader5;
    }
}
