using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WinFormsAppFinal0906_2
{
    public partial class Form1 : Form
    {
        // Connection string
        private readonly string _connectionString = @"Data Source=KLINHAPY\SQLEXPRESS;Initial Catalog=FinalPJ0906;Integrated Security=True;Encrypt=False;Trust Server Certificate=True";
        private readonly Repository _repo;

        // In-memory data (binding sources資料來源)
        private readonly BindingList<User> _users = new();
        private readonly BindingList<Category> _categories = new();
        private readonly BindingList<Item> _items = new();
        private readonly BindingList<Loan> _loans = new();
        private readonly BindingList<Reservation> _reservations = new();
        private readonly BindingList<Payment> _payments = new();

        // BindingSources
        private readonly BindingSource _bsDashboardLoans = new();
        private readonly BindingSource _bsItems = new();
        private readonly BindingSource _bsOpenLoans = new();
        private readonly BindingSource _bsReturnLoans = new();
        private readonly BindingSource _bsPayments = new();
        private readonly BindingSource _bsReservations = new();
        private readonly BindingSource _bsCategories = new();
        private readonly BindingSource _bsUsers = new();

        public Form1()
        {
            InitializeComponent();
            _repo = new Repository(_connectionString);

            LoadDataFromDb();
            InitializeBindingsAndGrids();
            InitializeFiltersAndCombos();
            RefreshAll();
        }

        #region Models
        public class User
        {
            public int UserId { get; set; }
            public string StudentNo { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Role { get; set; } // Student/Staff/Admin
            public bool IsActive { get; set; } = true;
            public DateTime CreatedAt { get; set; } = DateTime.Now;
            public override string ToString() => $"{Name} ({Role})";
        }

        public class Category
        {
            public int CategoryId { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public override string ToString() => Name;
        }

        public class Item
        {
            public int ItemId { get; set; }
            public int CategoryId { get; set; }
            public string Name { get; set; }
            public string ItemCode { get; set; }
            public string SerialNo { get; set; }
            public string Location { get; set; }
            public string Status { get; set; } = "Available"; // Available/Loaned/Maintenance/Retired
            public decimal DailyFee { get; set; }
            public decimal Deposit { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.Now;
        }

        public class Loan
        {
            public int LoanId { get; set; }
            public int ItemId { get; set; }
            public int BorrowerId { get; set; }
            public int? StaffId { get; set; }
            public DateTime LoanDate { get; set; } = DateTime.Now;
            public DateTime DueDate { get; set; }
            public DateTime? ReturnDate { get; set; }
            public string Status { get; set; } = "Open"; // Open/Returned/Overdue/Cancelled
            public decimal FineAmount { get; set; }
            public string Notes { get; set; }

            // View helpers
            public string ItemName { get; set; }
            public string BorrowerName { get; set; }
        }

        public class Reservation
        {
            public int ReservationId { get; set; }
            public int ItemId { get; set; }
            public int UserId { get; set; }
            public DateTime ReservedFrom { get; set; }
            public DateTime ReservedTo { get; set; }
            public string Status { get; set; } = "Pending"; // Pending/Confirmed/Cancelled/Expired
            public DateTime CreatedAt { get; set; } = DateTime.Now;

            // View helpers
            public string ItemName { get; set; }
            public string UserName { get; set; }
        }

        public class Payment
        {
            public int PaymentId { get; set; }
            public int LoanId { get; set; }
            public decimal Amount { get; set; }
            public string Method { get; set; } // Cash/Credit/Transfer
            public DateTime PaidAt { get; set; } = DateTime.Now;
            public string Notes { get; set; }
        }
        #endregion

        #region DB Load
        private void LoadDataFromDb()
        {
            _users.Clear();
            foreach (var u in _repo.GetUsers()) _users.Add(u);

            _categories.Clear();
            foreach (var c in _repo.GetCategories()) _categories.Add(c);

            _items.Clear();
            foreach (var i in _repo.GetItems()) _items.Add(i);

            _loans.Clear();
            foreach (var l in _repo.GetLoansWithNames()) _loans.Add(l);

            _reservations.Clear();
            foreach (var r in _repo.GetReservationsWithNames()) _reservations.Add(r);

            _payments.Clear();
            foreach (var p in _repo.GetAllPayments()) _payments.Add(p);
        }
        #endregion

        #region Initialize Bindings/Grids
        private void InitializeBindingsAndGrids()
        {
            // Dashboard grid
            _bsDashboardLoans.DataSource = new BindingList<Loan>();
            dgvDashboardLoans.DataSource = _bsDashboardLoans;
            SetupDashboardColumns();

            // Items grid
            _bsItems.DataSource = new BindingList<Item>(_items);
            dgvItems.DataSource = _bsItems;
            SetupItemsColumns();

            // Open loans grid
            _bsOpenLoans.DataSource = new BindingList<Loan>(_loans.Where(l => l.Status == "Open" || l.Status == "Overdue").ToList());
            dgvOpenLoans.DataSource = _bsOpenLoans;
            SetupOpenLoansColumns(dgvOpenLoans);

            // Return loans grid
            _bsReturnLoans.DataSource = new BindingList<Loan>(_loans.Where(l => l.Status == "Open" || l.Status == "Overdue").ToList());
            dgvReturnLoans.DataSource = _bsReturnLoans;
            SetupOpenLoansColumns(dgvReturnLoans);

            // Payments grid
            _bsPayments.DataSource = new BindingList<Payment>();
            dgvPayments.DataSource = _bsPayments;
            SetupPaymentsColumns();

            // Reservations grid
            _bsReservations.DataSource = new BindingList<Reservation>(_reservations);
            dgvReservations.DataSource = _bsReservations;
            SetupReservationsColumns();

            // Category/User binding for combos
            _bsCategories.DataSource = _categories;
            _bsUsers.DataSource = _users;
        }

        private void InitializeFiltersAndCombos()
        {
            // Items filters
            var statusOptions = new[] { "全部", "Available", "Loaned", "Maintenance", "Retired" };
            cboStatusFilter.DataSource = statusOptions;

            var categoryOptions = new List<object> { new { CategoryId = 0, Name = "全部" } };
            categoryOptions.AddRange(_categories.Select(c => new { c.CategoryId, c.Name }));
            cboCategoryFilter.DisplayMember = "Name";
            cboCategoryFilter.ValueMember = "CategoryId";
            cboCategoryFilter.DataSource = categoryOptions;

            // Loan create combos
            RefreshAvailableItemsCombo();
            cboBorrower.DisplayMember = "Name";
            cboBorrower.ValueMember = "UserId";
            cboBorrower.DataSource = _users.Where(u => u.IsActive).ToList();

            // Return/payment methods
            cboPayMethod.Items.Clear();
            cboPayMethod.Items.AddRange(new object[] { "Cash", "Credit", "Transfer" });
            if (cboPayMethod.Items.Count > 0) cboPayMethod.SelectedIndex = 0;

            // Reservation combos
            cboResItem.DisplayMember = "Name";
            cboResItem.ValueMember = "ItemId";
            cboResItem.DataSource = _items.Where(i => i.Status != "Retired").ToList();

            cboResUser.DisplayMember = "Name";
            cboResUser.ValueMember = "UserId";
            cboResUser.DataSource = _users.Where(u => u.IsActive).ToList();

            // Defaults
            dtpDueDate.Value = DateTime.Today.AddDays(3);
            dtpReturnDate.Value = DateTime.Today;
            dtpResFrom.Value = DateTime.Today.AddDays(1).Date.AddHours(9);
            dtpResTo.Value = DateTime.Today.AddDays(1).Date.AddHours(17);
        }

        private void SetupDashboardColumns()
        {
            dgvDashboardLoans.AutoGenerateColumns = false;
            dgvDashboardLoans.Columns.Clear();
            dgvDashboardLoans.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoanId", HeaderText = "借用編號", Width = 80 });
            dgvDashboardLoans.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ItemName", HeaderText = "器材" });
            dgvDashboardLoans.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BorrowerName", HeaderText = "借用人" });
            dgvDashboardLoans.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoanDate", HeaderText = "借用日" });
            dgvDashboardLoans.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DueDate", HeaderText = "到期日" });
            dgvDashboardLoans.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "狀態", Width = 80 });
            dgvDashboardLoans.Columns.Cast<DataGridViewColumn>().ToList().ForEach(c => c.DefaultCellStyle.Format = c.DataPropertyName.Contains("Date") ? "yyyy/MM/dd HH:mm" : c.DefaultCellStyle.Format);
        }

        private void SetupItemsColumns()
        {
            dgvItems.AutoGenerateColumns = false;
            dgvItems.Columns.Clear();
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ItemCode", HeaderText = "編號", Width = 120 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "名稱" });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SerialNo", HeaderText = "序號" });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Location", HeaderText = "位置" });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DailyFee", HeaderText = "日費", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" } });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Deposit", HeaderText = "押金", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" } });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "狀態", Width = 100 });
        }

        private void SetupOpenLoansColumns(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoanId", HeaderText = "借用編號", Width = 80 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ItemName", HeaderText = "器材" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BorrowerName", HeaderText = "借用人" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoanDate", HeaderText = "借用日" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DueDate", HeaderText = "到期日" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "狀態", Width = 80 });
            grid.Columns.Cast<DataGridViewColumn>().ToList().ForEach(c => c.DefaultCellStyle.Format = c.DataPropertyName.Contains("Date") ? "yyyy/MM/dd" : c.DefaultCellStyle.Format);
        }

        private void SetupPaymentsColumns()
        {
            dgvPayments.AutoGenerateColumns = false;
            dgvPayments.Columns.Clear();
            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PaymentId", HeaderText = "付款編號", Width = 80 });
            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoanId", HeaderText = "借用編號", Width = 80 });
            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Amount", HeaderText = "金額", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" } });
            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Method", HeaderText = "方式", Width = 80 });
            dgvPayments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PaidAt", HeaderText = "付款時間" });
            dgvPayments.Columns.Cast<DataGridViewColumn>().ToList().ForEach(c => c.DefaultCellStyle.Format = c.DataPropertyName.Contains("At") ? "yyyy/MM/dd HH:mm" : c.DefaultCellStyle.Format);
        }

        private void SetupReservationsColumns()
        {
            dgvReservations.AutoGenerateColumns = false;
            dgvReservations.Columns.Clear();
            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReservationId", HeaderText = "預約編號", Width = 80 });
            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ItemName", HeaderText = "器材" });
            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserName", HeaderText = "使用者" });
            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReservedFrom", HeaderText = "自" });
            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReservedTo", HeaderText = "至" });
            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "狀態", Width = 100 });
            dgvReservations.Columns.Cast<DataGridViewColumn>().ToList().ForEach(c =>
            {
                if (c.DataPropertyName is "ReservedFrom" or "ReservedTo")
                    c.DefaultCellStyle.Format = "yyyy/MM/dd HH:mm";
            });
        }
        #endregion

        #region Helpers
        private void RefreshAll()   
        {
            SyncAndUpdateLoanOverdueStatus();
            RefreshDashboard();
            ApplyItemFilters();
            RefreshOpenLoans();
            RefreshReturnLoans();
            RefreshAvailableItemsCombo();
            RefreshReservationViewHelpers();
            _bsReservations.ResetBindings(false);
        }

        private void SyncAndUpdateLoanOverdueStatus()
        {
            // 同步 DB 的 Overdue 狀態（簡化逐筆更新）
            foreach (var l in _loans)
            {
                var should = l.DueDate.Date < DateTime.Today && (l.Status == "Open" || l.Status == "Overdue")
                    ? "Overdue"
                    : l.Status == "Returned" ? "Returned" : "Open";

                if (l.Status != "Returned" && l.Status != "Cancelled" && l.Status != should)
                {
                    l.Status = should;
                    _repo.UpdateLoanStatus(l.LoanId, should);
                }
            }
        }

        private void RefreshDashboard()
        {
            int dueToday = _loans.Count(l => (l.Status == "Open" || l.Status == "Overdue") && l.DueDate.Date == DateTime.Today);
            int overdue = _loans.Count(l => l.Status == "Overdue");
            int availableItems = _items.Count(i => i.Status == "Available");

            lblDueTodayCount.Text = dueToday.ToString();
            lblOverdueCount.Text = overdue.ToString();
            lblAvailableCount.Text = availableItems.ToString();

            var list = _loans
                .Where(l => (l.Status == "Open" || l.Status == "Overdue") && (l.DueDate.Date <= DateTime.Today))
                .OrderBy(l => l.DueDate)
                .ToList();
            _bsDashboardLoans.DataSource = new BindingList<Loan>(list);
        }

        private void ApplyItemFilters()
        {
            string keyword = txtItemSearch.Text?.Trim() ?? string.Empty;
            int categoryId = cboCategoryFilter.SelectedItem is null ? 0 : (int)cboCategoryFilter.SelectedValue;
            string status = cboStatusFilter.SelectedItem?.ToString() ?? "全部";

            var query = _items.AsEnumerable();

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(i =>
                    (i.Name?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (i.ItemCode?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (i.SerialNo?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false));

            if (categoryId != 0)
                query = query.Where(i => i.CategoryId == categoryId);

            if (status != "全部")
                query = query.Where(i => i.Status == status);

            _bsItems.DataSource = new BindingList<Item>(query.ToList());
            if (dgvItems.Columns.Count == 0) SetupItemsColumns();
        }

        private void RefreshOpenLoans()
        {
            var list = _loans.Where(l => l.Status == "Open" || l.Status == "Overdue")
                             .OrderBy(l => l.DueDate).ToList();
            _bsOpenLoans.DataSource = new BindingList<Loan>(list);
        }

        private void RefreshReturnLoans()
        {
            var list = _loans.Where(l => l.Status == "Open" || l.Status == "Overdue")
                             .OrderBy(l => l.DueDate).ToList();
            _bsReturnLoans.DataSource = new BindingList<Loan>(list);
            _bsPayments.DataSource = new BindingList<Payment>();
            lblFinePreview.Text = "預估罰款：$0.00";
        }

        private void RefreshAvailableItemsCombo()
        {
            var available = _items.Where(i => i.Status == "Available").ToList();
            cboLoanItem.DisplayMember = "Name";
            cboLoanItem.ValueMember = "ItemId";
            cboLoanItem.DataSource = available;
        }

        private void RefreshReservationViewHelpers()
        {
            foreach (var r in _reservations)
            {
                r.ItemName = _items.FirstOrDefault(i => i.ItemId == r.ItemId)?.Name;
                r.UserName = _users.FirstOrDefault(u => u.UserId == r.UserId)?.Name;
                if (r.Status == "Pending" || r.Status == "Confirmed")
                {
                    if (r.ReservedTo <= DateTime.Now) r.Status = "Expired";
                }
            }
        }

        private int NextLocalCodeNumber() => _items.Any() ? _items.Max(i =>
        {
            if (i.ItemCode != null && i.ItemCode.StartsWith("ITM-") && int.TryParse(i.ItemCode[4..], out var n))
                return n;
            return 0;
        }) + 1 : 1;

        private decimal CalculateFine(Loan loan, DateTime returnDate)
        {
            var item = _items.First(i => i.ItemId == loan.ItemId);
            int overdueDays = Math.Max(0, (returnDate.Date - loan.DueDate.Date).Days);
            return overdueDays * item.DailyFee;
        }

        private bool HasReservationConflict(int itemId, DateTime from, DateTime to)
        {
            bool overlapRes = _reservations.Any(r =>
                r.ItemId == itemId &&
                (r.Status == "Pending" || r.Status == "Confirmed") &&
                IntervalsOverlap(r.ReservedFrom, r.ReservedTo, from, to));

            bool overlapLoan = _loans.Any(l =>
                (l.Status == "Open" || l.Status == "Overdue") &&
                l.ItemId == itemId &&
                IntervalsOverlap(l.LoanDate, l.DueDate, from, to));

            return overlapRes || overlapLoan;
        }

        private bool IntervalsOverlap(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd)
        {
            return aStart < bEnd && bStart < aEnd;
        }
        #endregion

        #region Event Handlers - Items
        private void txtItemSearch_TextChanged(object sender, EventArgs e) => ApplyItemFilters();
        private void cboCategoryFilter_SelectedIndexChanged(object sender, EventArgs e) => ApplyItemFilters();
        private void cboStatusFilter_SelectedIndexChanged(object sender, EventArgs e) => ApplyItemFilters();

        private void dgvItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvItems.CurrentRow?.DataBoundItem is not Item item) return;
            _repo.UpdateItem(item);
            // 更新本地資料已完成，無需重載
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            int nextCodeNum = NextLocalCodeNumber();
            string nextCode = $"ITM-{nextCodeNum:0000}";
            var firstCategory = _categories.First().CategoryId;

            var newItem = new Item
            {
                CategoryId = firstCategory,
                Name = "新器材",
                ItemCode = nextCode,
                SerialNo = null,
                Location = null,
                Status = "Available",
                DailyFee = 0,
                Deposit = 0
            };

            int newId = _repo.InsertItem(newItem);
            LoadDataFromDb();
            RefreshAll();

            // Select new row
            var list = (IList<Item>)_bsItems.List;
            int idx = list.ToList().FindIndex(i => i.ItemId == newId);
            if (idx >= 0)
            {
                dgvItems.ClearSelection();
                dgvItems.Rows[idx].Selected = true;
                dgvItems.CurrentCell = dgvItems.Rows[idx].Cells[1];
                dgvItems.BeginEdit(true);
            }
        }

        private void btnEditItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow?.DataBoundItem is not Item item) return;
            dgvItems.BeginEdit(true);
        }

        private void btnRetireItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow?.DataBoundItem is not Item item) return;
            if (item.Status == "Loaned")
            {
                MessageBox.Show("器材使用中，無法下架。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            item.Status = "Retired";
            _repo.UpdateItemStatus(item.ItemId, "Retired");
            LoadDataFromDb();
            RefreshAll();
        }
        #endregion

        #region Event Handlers - Loans
        private void btnCreateLoan_Click(object sender, EventArgs e)
        {
            if (cboLoanItem.SelectedItem is not Item item)
            {
                MessageBox.Show("請選擇器材。");
                return;
            }
            if (cboBorrower.SelectedItem is not User user)
            {
                MessageBox.Show("請選擇借用人。");
                return;
            }
            if (dtpDueDate.Value <= DateTime.Now)
            {
                MessageBox.Show("到期日需晚於現在。");
                return;
            }
            if (HasReservationConflict(item.ItemId, DateTime.Now, dtpDueDate.Value))
            {
                MessageBox.Show("該器材在此期間已有預約或借用，無法建立借用。");
                return;
            }

            int newLoanId = _repo.InsertLoan(item.ItemId, user.UserId, null, dtpDueDate.Value);
            _repo.UpdateItemStatus(item.ItemId, "Loaned");

            LoadDataFromDb();
            RefreshAll();
        }
        #endregion

        #region Event Handlers - Returns/Payments
        private void dgvReturnLoans_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReturnLoans.CurrentRow?.DataBoundItem is not Loan loan)
            {
                _bsPayments.DataSource = new BindingList<Payment>();
                lblFinePreview.Text = "預估罰款：$0.00";
                return;
            }
            var list = _payments.Where(p => p.LoanId == loan.LoanId).OrderByDescending(p => p.PaidAt).ToList();
            _bsPayments.DataSource = new BindingList<Payment>(list);
            UpdateFinePreview();
        }

        private void dtpReturnDate_ValueChanged(object sender, EventArgs e) => UpdateFinePreview();

        private void UpdateFinePreview()
        {
            if (dgvReturnLoans.CurrentRow?.DataBoundItem is not Loan loan) return;
            var fine = CalculateFine(loan, dtpReturnDate.Value);
            lblFinePreview.Text = $"預估罰款：${fine:0.##}";
            nudPayAmount.Value = 0; // reset
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvReturnLoans.CurrentRow?.DataBoundItem is not Loan loan) return;

            var item = _items.First(i => i.ItemId == loan.ItemId);
            var returnDate = dtpReturnDate.Value;

            if (returnDate < loan.LoanDate)
            {
                MessageBox.Show("歸還日不得早於借用日。");
                return;
            }

            var fine = CalculateFine(loan, returnDate);
            _repo.UpdateLoanReturn(loan.LoanId, returnDate, fine);
            _repo.UpdateItemStatus(item.ItemId, "Available");

            LoadDataFromDb();
            RefreshAll();
            MessageBox.Show(fine > 0 ? $"歸還完成，請收取罰款 ${fine:0.##}。" : "歸還完成。");
        }

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            if (dgvReturnLoans.CurrentRow?.DataBoundItem is not Loan loan) return;
            if (nudPayAmount.Value <= 0)
            {
                MessageBox.Show("請輸入付款金額。");
                return;
            }
            var method = cboPayMethod.SelectedItem?.ToString() ?? "Cash";

            int newPid = _repo.InsertPayment(loan.LoanId, nudPayAmount.Value, method);

            // 重新載入付款清單
            _payments.Clear();
            foreach (var p in _repo.GetAllPayments()) _payments.Add(p);
            dgvReturnLoans_SelectionChanged(null, EventArgs.Empty);
        }
        #endregion

        #region Event Handlers - Reservations
        private void btnCreateReservation_Click(object sender, EventArgs e)
        {
            if (cboResItem.SelectedItem is not Item item)
            {
                MessageBox.Show("請選擇器材。");
                return;
            }
            if (cboResUser.SelectedItem is not User user)
            {
                MessageBox.Show("請選擇使用者。");
                return;
            }
            var from = dtpResFrom.Value;
            var to = dtpResTo.Value;
            if (to <= from)
            {
                MessageBox.Show("預約結束時間須晚於開始時間。");
                return;
            }
            if (HasReservationConflict(item.ItemId, from, to))
            {
                MessageBox.Show("該期間發生撞期，請調整時間或選擇其他器材。");
                return;
            }

            int newResId = _repo.InsertReservation(item.ItemId, user.UserId, from, to, "Pending");
            LoadDataFromDb();
            RefreshAll();
        }

        private void btnConfirmRes_Click(object sender, EventArgs e)
        {
            if (dgvReservations.CurrentRow?.DataBoundItem is not Reservation r) return;
            if (r.Status != "Pending")
            {
                MessageBox.Show("僅能確認待審(Pending)的預約。");
                return;
            }
            if (HasReservationConflict(r.ItemId, r.ReservedFrom, r.ReservedTo))
            {
                MessageBox.Show("目前期間已撞期，無法確認。");
                return;
            }
            _repo.UpdateReservationStatus(r.ReservationId, "Confirmed");
            LoadDataFromDb();
            RefreshAll();
        }

        private void btnCancelRes_Click(object sender, EventArgs e)
        {
            if (dgvReservations.CurrentRow?.DataBoundItem is not Reservation r) return;
            if (r.Status == "Cancelled")
            {
                MessageBox.Show("此預約已取消。");
                return;
            }
            _repo.UpdateReservationStatus(r.ReservationId, "Cancelled");
            LoadDataFromDb();
            RefreshAll();
        }
        #endregion

        #region Repository (ADO.NET)
        private sealed class Repository
        {
            private readonly string _cs;
            public Repository(string cs) => _cs = cs;

            private SqlConnection Conn()
            {
                var c = new SqlConnection(_cs);
                c.Open();
                return c;
            }

            public List<User> GetUsers()
            {
                var list = new List<User>();
                using var conn = Conn();
                using var cmd = new SqlCommand(@"
SELECT UserId, StudentNo, Name, Email, Phone, Role, IsActive, CreatedAt
FROM dbo.Users WITH (NOLOCK)
ORDER BY UserId", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new User
                    {
                        UserId = r.GetInt32(0),
                        StudentNo = r.IsDBNull(1) ? null : r.GetString(1),
                        Name = r.GetString(2),
                        Email = r.GetString(3),
                        Phone = r.IsDBNull(4) ? null : r.GetString(4),
                        Role = r.GetString(5),
                        IsActive = r.GetBoolean(6),
                        CreatedAt = r.GetDateTime(7)
                    });
                }
                return list;
            }

            public List<Category> GetCategories()
            {
                var list = new List<Category>();
                using var conn = Conn();
                using var cmd = new SqlCommand(@"
SELECT CategoryId, Name, Description
FROM dbo.Categories WITH (NOLOCK)
ORDER BY Name", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new Category
                    {
                        CategoryId = r.GetInt32(0),
                        Name = r.GetString(1),
                        Description = r.IsDBNull(2) ? null : r.GetString(2)
                    });
                }
                return list;
            }

            public List<Item> GetItems()
            {
                var list = new List<Item>();
                using var conn = Conn();
                using var cmd = new SqlCommand(@"
SELECT ItemId, CategoryId, Name, ItemCode, SerialNo, Location, Status, DailyFee, Deposit, CreatedAt
FROM dbo.Items WITH (NOLOCK)
ORDER BY ItemId", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new Item
                    {
                        ItemId = r.GetInt32(0),
                        CategoryId = r.GetInt32(1),
                        Name = r.GetString(2),
                        ItemCode = r.GetString(3),
                        SerialNo = r.IsDBNull(4) ? null : r.GetString(4),
                        Location = r.IsDBNull(5) ? null : r.GetString(5),
                        Status = r.GetString(6),
                        DailyFee = r.GetDecimal(7),
                        Deposit = r.GetDecimal(8),
                        CreatedAt = r.GetDateTime(9)
                    });
                }
                return list;
            }

            public int InsertItem(Item item)
            {
                using var conn = Conn();
                using var cmd = new SqlCommand(@"
INSERT INTO dbo.Items (CategoryId, Name, ItemCode, SerialNo, Location, Status, DailyFee, Deposit, CreatedAt)
VALUES (@CategoryId, @Name, @ItemCode, @SerialNo, @Location, @Status, @DailyFee, @Deposit, SYSDATETIME());
SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);
                cmd.Parameters.AddWithValue("@CategoryId", item.CategoryId);
                cmd.Parameters.AddWithValue("@Name", item.Name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ItemCode", item.ItemCode);
                cmd.Parameters.AddWithValue("@SerialNo", (object?)item.SerialNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", (object?)item.Location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", item.Status);
                cmd.Parameters.AddWithValue("@DailyFee", item.DailyFee);
                cmd.Parameters.AddWithValue("@Deposit", item.Deposit);
                return (int)cmd.ExecuteScalar();
            }

            public void UpdateItem(Item item)
            {
                using var conn = Conn();
                using var cmd = new SqlCommand(@"
UPDATE dbo.Items
SET Name=@Name, SerialNo=@SerialNo, Location=@Location, DailyFee=@DailyFee, Deposit=@Deposit, Status=@Status
WHERE ItemId=@ItemId", conn);
                cmd.Parameters.AddWithValue("@Name", item.Name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SerialNo", (object?)item.SerialNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", (object?)item.Location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DailyFee", item.DailyFee);
                cmd.Parameters.AddWithValue("@Deposit", item.Deposit);
                cmd.Parameters.AddWithValue("@Status", item.Status);
                cmd.Parameters.AddWithValue("@ItemId", item.ItemId);
                cmd.ExecuteNonQuery();
            }

            public void UpdateItemStatus(int itemId, string status)
            {
                using var conn = Conn();
                using var cmd = new SqlCommand(@"UPDATE dbo.Items SET Status=@Status WHERE ItemId=@ItemId", conn);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@ItemId", itemId);
                cmd.ExecuteNonQuery();
            }

            public List<Loan> GetLoansWithNames()
            {
                var list = new List<Loan>();
                using var conn = Conn();
                using var cmd = new SqlCommand(@"
SELECT l.LoanId, l.ItemId, l.BorrowerId, l.StaffId, l.LoanDate, l.DueDate, l.ReturnDate, l.Status, l.FineAmount, l.Notes,
       i.Name AS ItemName, u.Name AS BorrowerName
FROM dbo.Loans l WITH (NOLOCK)
JOIN dbo.Items i ON i.ItemId = l.ItemId
JOIN dbo.Users u ON u.UserId = l.BorrowerId
ORDER BY l.LoanId", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new Loan
                    {
                        LoanId = r.GetInt32(0),
                        ItemId = r.GetInt32(1),
                        BorrowerId = r.GetInt32(2),
                        StaffId = r.IsDBNull(3) ? null : r.GetInt32(3),
                        LoanDate = r.GetDateTime(4),
                        DueDate = r.GetDateTime(5),
                        ReturnDate = r.IsDBNull(6) ? null : r.GetDateTime(6),
                        Status = r.GetString(7),
                        FineAmount = r.GetDecimal(8),
                        Notes = r.IsDBNull(9) ? null : r.GetString(9),
                        ItemName = r.GetString(10),
                        BorrowerName = r.GetString(11)
                    });
                }
                return list;
            }

            public int InsertLoan(int itemId, int borrowerId, int? staffId, DateTime dueDate)
            {
                using var conn = Conn();
                using var cmd = new SqlCommand(@"
INSERT INTO dbo.Loans (ItemId, BorrowerId, StaffId, LoanDate, DueDate, ReturnDate, Status, FineAmount, Notes)
VALUES (@ItemId, @BorrowerId, @StaffId, SYSDATETIME(), @DueDate, NULL, N'Open', 0, NULL);
SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);
                cmd.Parameters.AddWithValue("@ItemId", itemId);
                cmd.Parameters.AddWithValue("@BorrowerId", borrowerId);
                cmd.Parameters.AddWithValue("@StaffId", (object?)staffId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DueDate", dueDate);
                return (int)cmd.ExecuteScalar();
            }

            public void UpdateLoanReturn(int loanId, DateTime returnDate, decimal fineAmount)
            {
                using var conn = Conn();
                using var cmd = new SqlCommand(@"
UPDATE dbo.Loans
SET ReturnDate=@ReturnDate, Status=N'Returned', FineAmount=@Fine
WHERE LoanId=@LoanId", conn);
                cmd.Parameters.AddWithValue("@ReturnDate", returnDate);
                cmd.Parameters.AddWithValue("@Fine", fineAmount);
                cmd.Parameters.AddWithValue("@LoanId", loanId);
                cmd.ExecuteNonQuery();
            }

            public void UpdateLoanStatus(int loanId, string status)
            {
                using var conn = Conn();
                using var cmd = new SqlCommand(@"UPDATE dbo.Loans SET Status=@Status WHERE LoanId=@LoanId", conn);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@LoanId", loanId);
                cmd.ExecuteNonQuery();
            }

            public int InsertPayment(int loanId, decimal amount, string method)
            {
                using var conn = Conn();
                using var cmd = new SqlCommand(@"
INSERT INTO dbo.Payments (LoanId, Amount, Method, PaidAt, Notes)
VALUES (@LoanId, @Amount, @Method, SYSDATETIME(), NULL);
SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);
                cmd.Parameters.AddWithValue("@LoanId", loanId);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@Method", method);
                return (int)cmd.ExecuteScalar();
            }

            public List<Payment> GetAllPayments()
            {
                var list = new List<Payment>();
                using var conn = Conn();
                using var cmd = new SqlCommand(@"
SELECT PaymentId, LoanId, Amount, Method, PaidAt, Notes
FROM dbo.Payments WITH (NOLOCK)
ORDER BY PaymentId DESC", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new Payment
                    {
                        PaymentId = r.GetInt32(0),
                        LoanId = r.GetInt32(1),
                        Amount = r.GetDecimal(2),
                        Method = r.GetString(3),
                        PaidAt = r.GetDateTime(4),
                        Notes = r.IsDBNull(5) ? null : r.GetString(5)
                    });
                }
                return list;
            }

            public List<Reservation> GetReservationsWithNames()
            {
                var list = new List<Reservation>();
                using var conn = Conn();
                using var cmd = new SqlCommand(@"
SELECT r.ReservationId, r.ItemId, r.UserId, r.ReservedFrom, r.ReservedTo, r.Status, r.CreatedAt,
       i.Name AS ItemName, u.Name AS UserName
FROM dbo.Reservations r WITH (NOLOCK)
JOIN dbo.Items i ON i.ItemId = r.ItemId
JOIN dbo.Users u ON u.UserId = r.UserId
ORDER BY r.ReservationId", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new Reservation
                    {
                        ReservationId = r.GetInt32(0),
                        ItemId = r.GetInt32(1),
                        UserId = r.GetInt32(2),
                        ReservedFrom = r.GetDateTime(3),
                        ReservedTo = r.GetDateTime(4),
                        Status = r.GetString(5),
                        CreatedAt = r.GetDateTime(6),
                        ItemName = r.GetString(7),
                        UserName = r.GetString(8)
                    });
                }
                return list;
            }

            public int InsertReservation(int itemId, int userId, DateTime from, DateTime to, string status)
            {
                using var conn = Conn();
                using var cmd = new SqlCommand(@"
INSERT INTO dbo.Reservations (ItemId, UserId, ReservedFrom, ReservedTo, Status, CreatedAt)
VALUES (@ItemId, @UserId, @From, @To, @Status, SYSDATETIME());
SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);
                cmd.Parameters.AddWithValue("@ItemId", itemId);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@From", from);
                cmd.Parameters.AddWithValue("@To", to);
                cmd.Parameters.AddWithValue("@Status", status);
                return (int)cmd.ExecuteScalar();
            }

            public void UpdateReservationStatus(int reservationId, string status)
            {
                using var conn = Conn();
                using var cmd = new SqlCommand(@"UPDATE dbo.Reservations SET Status=@Status WHERE ReservationId=@Id", conn);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Id", reservationId);
                cmd.ExecuteNonQuery();
            }
        }
        #endregion
    }
}
