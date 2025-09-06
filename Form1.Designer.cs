namespace WinFormsAppFinal0906_2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            tabMain = new System.Windows.Forms.TabControl();
            tabDashboard = new System.Windows.Forms.TabPage();
            tabItems = new System.Windows.Forms.TabPage();
            tabLoans = new System.Windows.Forms.TabPage();
            tabReturns = new System.Windows.Forms.TabPage();
            tabReservations = new System.Windows.Forms.TabPage();

            // Dashboard controls
            flpStats = new System.Windows.Forms.FlowLayoutPanel();
            panelDueToday = new System.Windows.Forms.Panel();
            panelOverdue = new System.Windows.Forms.Panel();
            panelAvailable = new System.Windows.Forms.Panel();
            lblDueToday = new System.Windows.Forms.Label();
            lblOverdue = new System.Windows.Forms.Label();
            lblAvailable = new System.Windows.Forms.Label();
            lblDueTodayCount = new System.Windows.Forms.Label();
            lblOverdueCount = new System.Windows.Forms.Label();
            lblAvailableCount = new System.Windows.Forms.Label();
            dgvDashboardLoans = new System.Windows.Forms.DataGridView();

            // Items controls
            pnlItemsTop = new System.Windows.Forms.Panel();
            txtItemSearch = new System.Windows.Forms.TextBox();
            cboCategoryFilter = new System.Windows.Forms.ComboBox();
            cboStatusFilter = new System.Windows.Forms.ComboBox();
            lblItemSearch = new System.Windows.Forms.Label();
            lblCategoryFilter = new System.Windows.Forms.Label();
            lblStatusFilter = new System.Windows.Forms.Label();
            btnAddItem = new System.Windows.Forms.Button();
            btnEditItem = new System.Windows.Forms.Button();
            btnRetireItem = new System.Windows.Forms.Button();
            dgvItems = new System.Windows.Forms.DataGridView();

            // Loans controls
            grpCreateLoan = new System.Windows.Forms.GroupBox();
            cboLoanItem = new System.Windows.Forms.ComboBox();
            cboBorrower = new System.Windows.Forms.ComboBox();
            dtpDueDate = new System.Windows.Forms.DateTimePicker();
            lblLoanItem = new System.Windows.Forms.Label();
            lblBorrower = new System.Windows.Forms.Label();
            lblDueDate = new System.Windows.Forms.Label();
            btnCreateLoan = new System.Windows.Forms.Button();
            dgvOpenLoans = new System.Windows.Forms.DataGridView();

            // Returns controls
            splitReturns = new System.Windows.Forms.SplitContainer();
            dgvReturnLoans = new System.Windows.Forms.DataGridView();
            grpReturnPayment = new System.Windows.Forms.GroupBox();
            dtpReturnDate = new System.Windows.Forms.DateTimePicker();
            lblReturnDate = new System.Windows.Forms.Label();
            lblFinePreview = new System.Windows.Forms.Label();
            btnReturn = new System.Windows.Forms.Button();
            nudPayAmount = new System.Windows.Forms.NumericUpDown();
            cboPayMethod = new System.Windows.Forms.ComboBox();
            btnRecordPayment = new System.Windows.Forms.Button();
            lblPayAmount = new System.Windows.Forms.Label();
            lblPayMethod = new System.Windows.Forms.Label();
            dgvPayments = new System.Windows.Forms.DataGridView();

            // Reservations controls
            grpCreateReservation = new System.Windows.Forms.GroupBox();
            cboResItem = new System.Windows.Forms.ComboBox();
            cboResUser = new System.Windows.Forms.ComboBox();
            dtpResFrom = new System.Windows.Forms.DateTimePicker();
            dtpResTo = new System.Windows.Forms.DateTimePicker();
            btnCreateReservation = new System.Windows.Forms.Button();
            lblResItem = new System.Windows.Forms.Label();
            lblResUser = new System.Windows.Forms.Label();
            lblResFrom = new System.Windows.Forms.Label();
            lblResTo = new System.Windows.Forms.Label();
            dgvReservations = new System.Windows.Forms.DataGridView();
            btnConfirmRes = new System.Windows.Forms.Button();
            btnCancelRes = new System.Windows.Forms.Button();

            SuspendLayout();

            // Form
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 700);
            Text = "校園器材借用管理系統";

            // tabMain
            tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            tabMain.Controls.Add(tabDashboard);
            tabMain.Controls.Add(tabItems);
            tabMain.Controls.Add(tabLoans);
            tabMain.Controls.Add(tabReturns);
            tabMain.Controls.Add(tabReservations);

            // tabDashboard
            tabDashboard.Text = "儀表板";
            tabDashboard.Padding = new System.Windows.Forms.Padding(10);
            tabDashboard.Controls.Add(dgvDashboardLoans);
            tabDashboard.Controls.Add(flpStats);

            // flpStats
            flpStats.Dock = System.Windows.Forms.DockStyle.Top;
            flpStats.Height = 110;
            flpStats.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            flpStats.WrapContents = false;
            flpStats.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);

            // stat panels common
            System.Drawing.Size statSize = new System.Drawing.Size(220, 90);
            void StyleStatPanel(System.Windows.Forms.Panel p, System.Windows.Forms.Label title, System.Windows.Forms.Label value, string titleText, System.Drawing.Color back)
            {
                p.Size = statSize;
                p.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
                p.BackColor = back;
                p.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                title.AutoSize = true;
                title.Text = titleText;
                title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                title.Location = new System.Drawing.Point(12, 10);
                value.AutoSize = true;
                value.Text = "0";
                value.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
                value.Location = new System.Drawing.Point(10, 35);
                p.Controls.Add(title);
                p.Controls.Add(value);
            }
            StyleStatPanel(panelDueToday, lblDueToday, lblDueTodayCount, "今日到期", System.Drawing.Color.AliceBlue);
            StyleStatPanel(panelOverdue, lblOverdue, lblOverdueCount, "逾期未還", System.Drawing.Color.MistyRose);
            StyleStatPanel(panelAvailable, lblAvailable, lblAvailableCount, "可用器材", System.Drawing.Color.Honeydew);

            flpStats.Controls.Add(panelDueToday);
            flpStats.Controls.Add(panelOverdue);
            flpStats.Controls.Add(panelAvailable);

            // dgvDashboardLoans
            dgvDashboardLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvDashboardLoans.AllowUserToAddRows = false;
            dgvDashboardLoans.AllowUserToDeleteRows = false;
            dgvDashboardLoans.ReadOnly = true;
            dgvDashboardLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvDashboardLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvDashboardLoans.MultiSelect = false;

            // tabItems
            tabItems.Text = "器材清單";
            tabItems.Padding = new System.Windows.Forms.Padding(10);
            tabItems.Controls.Add(dgvItems);
            tabItems.Controls.Add(pnlItemsTop);

            // pnlItemsTop
            pnlItemsTop.Dock = System.Windows.Forms.DockStyle.Top;
            pnlItemsTop.Height = 60;

            lblItemSearch.Text = "關鍵字：";
            lblItemSearch.AutoSize = true;
            lblItemSearch.Location = new System.Drawing.Point(10, 20);

            txtItemSearch.Location = new System.Drawing.Point(70, 16);
            txtItemSearch.Width = 180;
            txtItemSearch.TextChanged += txtItemSearch_TextChanged;

            lblCategoryFilter.Text = "分類：";
            lblCategoryFilter.AutoSize = true;
            lblCategoryFilter.Location = new System.Drawing.Point(260, 20);

            cboCategoryFilter.Location = new System.Drawing.Point(305, 16);
            cboCategoryFilter.Width = 140;
            cboCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboCategoryFilter.SelectedIndexChanged += cboCategoryFilter_SelectedIndexChanged;

            lblStatusFilter.Text = "狀態：";
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Location = new System.Drawing.Point(455, 20);

            cboStatusFilter.Location = new System.Drawing.Point(500, 16);
            cboStatusFilter.Width = 140;
            cboStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboStatusFilter.SelectedIndexChanged += cboStatusFilter_SelectedIndexChanged;

            btnAddItem.Text = "新增";
            btnAddItem.Location = new System.Drawing.Point(670, 14);
            btnAddItem.Width = 80;
            btnAddItem.Click += btnAddItem_Click;

            btnEditItem.Text = "編輯";
            btnEditItem.Location = new System.Drawing.Point(760, 14);
            btnEditItem.Width = 80;
            btnEditItem.Click += btnEditItem_Click;

            btnRetireItem.Text = "下架";
            btnRetireItem.Location = new System.Drawing.Point(850, 14);
            btnRetireItem.Width = 80;
            btnRetireItem.Click += btnRetireItem_Click;

            pnlItemsTop.Controls.Add(lblItemSearch);
            pnlItemsTop.Controls.Add(txtItemSearch);
            pnlItemsTop.Controls.Add(lblCategoryFilter);
            pnlItemsTop.Controls.Add(cboCategoryFilter);
            pnlItemsTop.Controls.Add(lblStatusFilter);
            pnlItemsTop.Controls.Add(cboStatusFilter);
            pnlItemsTop.Controls.Add(btnAddItem);
            pnlItemsTop.Controls.Add(btnEditItem);
            pnlItemsTop.Controls.Add(btnRetireItem);

            // dgvItems
            dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.ReadOnly = false;
            dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvItems.MultiSelect = false;
            dgvItems.CellEndEdit += dgvItems_CellEndEdit;

            // tabLoans
            tabLoans.Text = "建立借用";
            tabLoans.Padding = new System.Windows.Forms.Padding(10);
            tabLoans.Controls.Add(dgvOpenLoans);
            tabLoans.Controls.Add(grpCreateLoan);

            // grpCreateLoan
            grpCreateLoan.Text = "建立借用";
            grpCreateLoan.Dock = System.Windows.Forms.DockStyle.Top;
            grpCreateLoan.Height = 90;

            lblLoanItem.Text = "器材：";
            lblLoanItem.AutoSize = true;
            lblLoanItem.Location = new System.Drawing.Point(15, 35);

            cboLoanItem.Location = new System.Drawing.Point(60, 31);
            cboLoanItem.Width = 240;
            cboLoanItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            lblBorrower.Text = "借用人：";
            lblBorrower.AutoSize = true;
            lblBorrower.Location = new System.Drawing.Point(315, 35);

            cboBorrower.Location = new System.Drawing.Point(370, 31);
            cboBorrower.Width = 220;
            cboBorrower.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            lblDueDate.Text = "到期日：";
            lblDueDate.AutoSize = true;
            lblDueDate.Location = new System.Drawing.Point(605, 35);

            dtpDueDate.Location = new System.Drawing.Point(655, 31);
            dtpDueDate.Width = 160;

            btnCreateLoan.Text = "建立";
            btnCreateLoan.Location = new System.Drawing.Point(830, 29);
            btnCreateLoan.Width = 80;
            btnCreateLoan.Click += btnCreateLoan_Click;

            grpCreateLoan.Controls.Add(lblLoanItem);
            grpCreateLoan.Controls.Add(cboLoanItem);
            grpCreateLoan.Controls.Add(lblBorrower);
            grpCreateLoan.Controls.Add(cboBorrower);
            grpCreateLoan.Controls.Add(lblDueDate);
            grpCreateLoan.Controls.Add(dtpDueDate);
            grpCreateLoan.Controls.Add(btnCreateLoan);

            // dgvOpenLoans
            dgvOpenLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvOpenLoans.AllowUserToAddRows = false;
            dgvOpenLoans.AllowUserToDeleteRows = false;
            dgvOpenLoans.ReadOnly = true;
            dgvOpenLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvOpenLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvOpenLoans.MultiSelect = false;

            // tabReturns
            tabReturns.Text = "歸還與罰款";
            tabReturns.Padding = new System.Windows.Forms.Padding(10);
            tabReturns.Controls.Add(splitReturns);

            // splitReturns
            splitReturns.Dock = System.Windows.Forms.DockStyle.Fill;
            splitReturns.SplitterDistance = 650;

            // Left: dgvReturnLoans
            dgvReturnLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvReturnLoans.AllowUserToAddRows = false;
            dgvReturnLoans.AllowUserToDeleteRows = false;
            dgvReturnLoans.ReadOnly = true;
            dgvReturnLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvReturnLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvReturnLoans.MultiSelect = false;
            dgvReturnLoans.SelectionChanged += dgvReturnLoans_SelectionChanged;
            splitReturns.Panel1.Controls.Add(dgvReturnLoans);

            // Right: grpReturnPayment
            grpReturnPayment.Text = "歸還/付款";
            grpReturnPayment.Dock = System.Windows.Forms.DockStyle.Top;
            grpReturnPayment.Height = 180;

            lblReturnDate.Text = "歸還日：";
            lblReturnDate.AutoSize = true;
            lblReturnDate.Location = new System.Drawing.Point(15, 35);

            dtpReturnDate.Location = new System.Drawing.Point(70, 31);
            dtpReturnDate.Width = 180;
            dtpReturnDate.ValueChanged += dtpReturnDate_ValueChanged;

            lblFinePreview.Text = "預估罰款：$0.00";
            lblFinePreview.AutoSize = true;
            lblFinePreview.Location = new System.Drawing.Point(270, 35);
            lblFinePreview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            btnReturn.Text = "確認歸還";
            btnReturn.Location = new System.Drawing.Point(430, 29);
            btnReturn.Width = 100;
            btnReturn.Click += btnReturn_Click;

            lblPayAmount.Text = "付款金額：";
            lblPayAmount.AutoSize = true;
            lblPayAmount.Location = new System.Drawing.Point(15, 85);

            nudPayAmount.Location = new System.Drawing.Point(85, 81);
            nudPayAmount.DecimalPlaces = 2;
            nudPayAmount.Maximum = 1000000;

            lblPayMethod.Text = "方式：";
            lblPayMethod.AutoSize = true;
            lblPayMethod.Location = new System.Drawing.Point(240, 85);

            cboPayMethod.Location = new System.Drawing.Point(280, 81);
            cboPayMethod.Width = 120;
            cboPayMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            btnRecordPayment.Text = "新增付款";
            btnRecordPayment.Location = new System.Drawing.Point(420, 79);
            btnRecordPayment.Width = 100;
            btnRecordPayment.Click += btnRecordPayment_Click;

            grpReturnPayment.Controls.Add(lblReturnDate);
            grpReturnPayment.Controls.Add(dtpReturnDate);
            grpReturnPayment.Controls.Add(lblFinePreview);
            grpReturnPayment.Controls.Add(btnReturn);
            grpReturnPayment.Controls.Add(lblPayAmount);
            grpReturnPayment.Controls.Add(nudPayAmount);
            grpReturnPayment.Controls.Add(lblPayMethod);
            grpReturnPayment.Controls.Add(cboPayMethod);
            grpReturnPayment.Controls.Add(btnRecordPayment);

            dgvPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AllowUserToDeleteRows = false;
            dgvPayments.ReadOnly = true;
            dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.MultiSelect = false;

            splitReturns.Panel2.Controls.Add(dgvPayments);
            splitReturns.Panel2.Controls.Add(grpReturnPayment);

            // tabReservations
            tabReservations.Text = "預約管理";
            tabReservations.Padding = new System.Windows.Forms.Padding(10);
            tabReservations.Controls.Add(dgvReservations);
            tabReservations.Controls.Add(grpCreateReservation);

            grpCreateReservation.Text = "建立預約";
            grpCreateReservation.Dock = System.Windows.Forms.DockStyle.Top;
            grpCreateReservation.Height = 120;

            lblResItem.Text = "器材：";
            lblResItem.AutoSize = true;
            lblResItem.Location = new System.Drawing.Point(15, 35);

            cboResItem.Location = new System.Drawing.Point(60, 31);
            cboResItem.Width = 220;
            cboResItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            lblResUser.Text = "使用者：";
            lblResUser.AutoSize = true;
            lblResUser.Location = new System.Drawing.Point(295, 35);

            cboResUser.Location = new System.Drawing.Point(350, 31);
            cboResUser.Width = 180;
            cboResUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            lblResFrom.Text = "自：";
            lblResFrom.AutoSize = true;
            lblResFrom.Location = new System.Drawing.Point(545, 35);

            dtpResFrom.Location = new System.Drawing.Point(570, 31);
            dtpResFrom.Width = 160;

            lblResTo.Text = "至：";
            lblResTo.AutoSize = true;
            lblResTo.Location = new System.Drawing.Point(740, 35);

            dtpResTo.Location = new System.Drawing.Point(765, 31);
            dtpResTo.Width = 160;

            btnCreateReservation.Text = "建立";
            btnCreateReservation.Location = new System.Drawing.Point(935, 29);
            btnCreateReservation.Width = 80;
            btnCreateReservation.Click += btnCreateReservation_Click;

            btnConfirmRes = new System.Windows.Forms.Button();
            btnConfirmRes.Text = "確認預約";
            btnConfirmRes.Location = new System.Drawing.Point(60, 75);
            btnConfirmRes.Width = 100;
            btnConfirmRes.Click += btnConfirmRes_Click;

            btnCancelRes = new System.Windows.Forms.Button();
            btnCancelRes.Text = "取消預約";
            btnCancelRes.Location = new System.Drawing.Point(170, 75);
            btnCancelRes.Width = 100;
            btnCancelRes.Click += btnCancelRes_Click;

            grpCreateReservation.Controls.Add(lblResItem);
            grpCreateReservation.Controls.Add(cboResItem);
            grpCreateReservation.Controls.Add(lblResUser);
            grpCreateReservation.Controls.Add(cboResUser);
            grpCreateReservation.Controls.Add(lblResFrom);
            grpCreateReservation.Controls.Add(dtpResFrom);
            grpCreateReservation.Controls.Add(lblResTo);
            grpCreateReservation.Controls.Add(dtpResTo);
            grpCreateReservation.Controls.Add(btnCreateReservation);
            grpCreateReservation.Controls.Add(btnConfirmRes);
            grpCreateReservation.Controls.Add(btnCancelRes);

            dgvReservations.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.AllowUserToDeleteRows = false;
            dgvReservations.ReadOnly = true;
            dgvReservations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.MultiSelect = false;

            Controls.Add(tabMain);

            ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabDashboard;
        private System.Windows.Forms.TabPage tabItems;
        private System.Windows.Forms.TabPage tabLoans;
        private System.Windows.Forms.TabPage tabReturns;
        private System.Windows.Forms.TabPage tabReservations;

        private System.Windows.Forms.FlowLayoutPanel flpStats;
        private System.Windows.Forms.Panel panelDueToday;
        private System.Windows.Forms.Panel panelOverdue;
        private System.Windows.Forms.Panel panelAvailable;
        private System.Windows.Forms.Label lblDueToday;
        private System.Windows.Forms.Label lblOverdue;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.Label lblDueTodayCount;
        private System.Windows.Forms.Label lblOverdueCount;
        private System.Windows.Forms.Label lblAvailableCount;
        private System.Windows.Forms.DataGridView dgvDashboardLoans;

        private System.Windows.Forms.Panel pnlItemsTop;
        private System.Windows.Forms.TextBox txtItemSearch;
        private System.Windows.Forms.ComboBox cboCategoryFilter;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.Label lblItemSearch;
        private System.Windows.Forms.Label lblCategoryFilter;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnEditItem;
        private System.Windows.Forms.Button btnRetireItem;
        private System.Windows.Forms.DataGridView dgvItems;

        private System.Windows.Forms.GroupBox grpCreateLoan;
        private System.Windows.Forms.ComboBox cboLoanItem;
        private System.Windows.Forms.ComboBox cboBorrower;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.Label lblLoanItem;
        private System.Windows.Forms.Label lblBorrower;
        private System.Windows.Forms.Label lblDueDate;
        private System.Windows.Forms.Button btnCreateLoan;
        private System.Windows.Forms.DataGridView dgvOpenLoans;

        private System.Windows.Forms.SplitContainer splitReturns;
        private System.Windows.Forms.DataGridView dgvReturnLoans;
        private System.Windows.Forms.GroupBox grpReturnPayment;
        private System.Windows.Forms.DateTimePicker dtpReturnDate;
        private System.Windows.Forms.Label lblReturnDate;
        private System.Windows.Forms.Label lblFinePreview;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.NumericUpDown nudPayAmount;
        private System.Windows.Forms.ComboBox cboPayMethod;
        private System.Windows.Forms.Button btnRecordPayment;
        private System.Windows.Forms.Label lblPayAmount;
        private System.Windows.Forms.Label lblPayMethod;
        private System.Windows.Forms.DataGridView dgvPayments;

        private System.Windows.Forms.GroupBox grpCreateReservation;
        private System.Windows.Forms.ComboBox cboResItem;
        private System.Windows.Forms.ComboBox cboResUser;
        private System.Windows.Forms.DateTimePicker dtpResFrom;
        private System.Windows.Forms.DateTimePicker dtpResTo;
        private System.Windows.Forms.Button btnCreateReservation;
        private System.Windows.Forms.Label lblResItem;
        private System.Windows.Forms.Label lblResUser;
        private System.Windows.Forms.Label lblResFrom;
        private System.Windows.Forms.Label lblResTo;
        private System.Windows.Forms.DataGridView dgvReservations;
        private System.Windows.Forms.Button btnConfirmRes;
        private System.Windows.Forms.Button btnCancelRes;
    }
}
