
using System.Globalization;

namespace Personal_Expense_Tracker_System
{
    public partial class PersonalExpenseTracker : Form
    {
        private readonly string currentUsername;

        private List<ExpenseRecord> allExpenses =
            new List<ExpenseRecord>();

        private List<ExpenseRecord> displayedExpenses =
            new List<ExpenseRecord>();

        private TextBox txtSearch;
        private ComboBox cmbDateFilter;
        private Label lblFromDate;
        private Label lblToDate;
        private DateTimePicker dtpFilterFrom;
        private DateTimePicker dtpFilterTo;

        public PersonalExpenseTracker() : this("Guest") { }

        public PersonalExpenseTracker(string username)
        {
            InitializeComponent();

            currentUsername = username;

            // Add the search box above the saved expenses list.
            txtSearch = new TextBox();
            txtSearch.Location = new Point(375, 85);
            txtSearch.Size = new Size(650, 30);
            txtSearch.Font = new Font("Yu Gothic", 10F);
            txtSearch.BackColor = Color.White;
            txtSearch.ForeColor = Color.DarkBlue;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.PlaceholderText = "Search by expense name or category...";
            Controls.Add(txtSearch);

            // Add a date filter ComboBox below the search box.
            cmbDateFilter = new ComboBox();
            cmbDateFilter.Location = new Point(375, 124);
            cmbDateFilter.Size = new Size(180, 28);
            cmbDateFilter.Font = new Font("Yu Gothic", 9F);
            cmbDateFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDateFilter.Items.AddRange(new object[]
            {
                "All Dates",
                "Today",
                "This Week",
                "This Month",
                "This Year",
                "Custom Date Range"
            });
            cmbDateFilter.SelectedIndex = 0;
            Controls.Add(cmbDateFilter);

            lblFromDate = new Label();
            lblFromDate.Text = "From:";
            lblFromDate.Location = new Point(570, 128);
            lblFromDate.AutoSize = true;
            lblFromDate.Font = new Font("Yu Gothic", 9F);
            lblFromDate.Visible = false;
            Controls.Add(lblFromDate);

            dtpFilterFrom = new DateTimePicker();
            dtpFilterFrom.Location = new Point(620, 124);
            dtpFilterFrom.Size = new Size(130, 25);
            dtpFilterFrom.Format = DateTimePickerFormat.Short;
            dtpFilterFrom.Value = DateTime.Today;
            dtpFilterFrom.Visible = false;
            Controls.Add(dtpFilterFrom);

            lblToDate = new Label();
            lblToDate.Text = "To:";
            lblToDate.Location = new Point(760, 128);
            lblToDate.AutoSize = true;
            lblToDate.Font = new Font("Yu Gothic", 9F);
            lblToDate.Visible = false;
            Controls.Add(lblToDate);

            dtpFilterTo = new DateTimePicker();
            dtpFilterTo.Location = new Point(790, 124);
            dtpFilterTo.Size = new Size(130, 25);
            dtpFilterTo.Format = DateTimePickerFormat.Short;
            dtpFilterTo.Value = DateTime.Today;
            dtpFilterTo.Visible = false;
            Controls.Add(dtpFilterTo);

            // Move the expense list down to make room for the search and date filters.
            lstExpenses.Location = new Point(375, 160);
            lstExpenses.Size = new Size(650, 343);

            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbDateFilter.SelectedIndexChanged += dateFilter_ValueChanged;
            dtpFilterFrom.ValueChanged += dateFilter_ValueChanged;
            dtpFilterTo.ValueChanged += dateFilter_ValueChanged;

            // Load the available expense categories into the existing combo box.
            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new object[]
            {
                "Food",
                "Transportation",
                "Bills",
                "Shopping",
                "Health",
                "Education",
                "Entertainment",
                "Personal Care",
                "Household",
                "Other"
            });
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDown;
            cmbCategory.SelectedIndex = -1;
            cmbCategory.Text = "";


            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;

            btnClose.Click += (s, e) => this.Close();

            btnMinimize.Click += (s, e) =>
                this.WindowState = FormWindowState.Minimized;

          
            lstExpenses.SelectedIndexChanged +=
                lstExpenses_SelectedIndexChanged;

            lblAppTitle.Text =
                "Personal Expense Tracker - " + currentUsername;
        }

        private void PersonalExpenseTracker_Load(object sender, EventArgs e)
        {
            LoadExpenses();
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void label6_Click(object sender, EventArgs e) { }

        
        private bool TryReadExpense(out ExpenseRecord expense)
        {
            expense = new ExpenseRecord();

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "Please enter the expense name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtName.Focus();
                return false;
            }

            if (!decimal.TryParse(
                txtAmount.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount) || amount <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid amount greater than zero.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAmount.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbCategory.Text))
            {
                MessageBox.Show(
                    "Please enter or select an expense category.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbCategory.Focus();
                return false;
            }

            int selectedId = -1;

            if (lstExpenses.SelectedIndex >= 0 &&
                lstExpenses.SelectedIndex < displayedExpenses.Count)
            {
                selectedId =
                    displayedExpenses[lstExpenses.SelectedIndex].Id;
            }

            expense = new ExpenseRecord
            {
                Id = selectedId,
                Username = currentUsername,
                Name = txtName.Text.Trim(),
                Amount = amount,
                Category = cmbCategory.Text.Trim(),
                Date = dtpDate.Value.Date
            };

            return true;
        }

       
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryReadExpense(out ExpenseRecord expense))
                return;

            try
            {
                TrackerDataStore.AddExpense(expense);

                LoadExpenses();
                ClearFields();

                MessageBox.Show(
                    "Expense added successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowStorageError(ex);
            }
        }

       
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lstExpenses.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Please select an expense to update.",
                    "No Expense Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!TryReadExpense(out ExpenseRecord expense))
                return;

            try
            {
                TrackerDataStore.UpdateExpense(expense);

                LoadExpenses();
                ClearFields();

                MessageBox.Show(
                    "Expense updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowStorageError(ex);
            }
        }

      
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstExpenses.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Please select an expense to delete.",
                    "No Expense Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            ExpenseRecord selectedExpense =
                displayedExpenses[lstExpenses.SelectedIndex];

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this expense?\n\n" +
                selectedExpense.Name + " - ₱" +
                selectedExpense.Amount.ToString("N2"),
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                TrackerDataStore.DeleteExpense(
                    selectedExpense.Id,
                    currentUsername);

                LoadExpenses();
                ClearFields();

                MessageBox.Show(
                    "Expense deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowStorageError(ex);
            }
        }

       
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

       
        private void ClearFields()
        {
            txtName.Clear();
            txtAmount.Clear();

            cmbCategory.SelectedIndex = -1;
            cmbCategory.Text = "";

            dtpDate.Value = DateTime.Today;

            lstExpenses.ClearSelected();

            txtName.Focus();
        }

      
        private void LoadExpenses()
        {
            try
            {
                allExpenses =
                    TrackerDataStore.GetExpenses(currentUsername);

                decimal totalAmount = 0;

                foreach (ExpenseRecord expense in allExpenses)
                {
                    totalAmount += expense.Amount;
                }

                lblExpenseCount.Text =
                    "Total Expenses: " + allExpenses.Count;

                lblTotalAmount.Text =
                    "Total Amount: ₱" + totalAmount.ToString("N2");

                DisplayExpenses();
            }
            catch (Exception ex)
            {
                ShowStorageError(ex);
            }
        }

       
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DisplayExpenses();
        }

        private void dateFilter_ValueChanged(object sender, EventArgs e)
        {
            bool customRange = cmbDateFilter.SelectedItem != null &&
                cmbDateFilter.SelectedItem.ToString() == "Custom Date Range";

            lblFromDate.Visible = customRange;
            dtpFilterFrom.Visible = customRange;
            lblToDate.Visible = customRange;
            dtpFilterTo.Visible = customRange;

            DisplayExpenses();
        }

        private void DisplayExpenses()
        {
            string searchText = txtSearch.Text.Trim();
            DateTime today = DateTime.Today;
            DateTime? startDate = null;
            DateTime? endDate = null;
            string selectedFilter = cmbDateFilter.SelectedItem == null
                ? "All Dates"
                : cmbDateFilter.SelectedItem.ToString();

            switch (selectedFilter)
            {
                case "Today":
                    startDate = today;
                    endDate = today;
                    break;

                case "This Week":
                    int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
                    startDate = today.AddDays(-daysSinceMonday);
                    endDate = startDate.Value.AddDays(6);
                    break;

                case "This Month":
                    startDate = new DateTime(today.Year, today.Month, 1);
                    endDate = startDate.Value.AddMonths(1).AddDays(-1);
                    break;

                case "This Year":
                    startDate = new DateTime(today.Year, 1, 1);
                    endDate = new DateTime(today.Year, 12, 31);
                    break;

                case "Custom Date Range":
                    startDate = dtpFilterFrom.Value.Date;
                    endDate = dtpFilterTo.Value.Date;
                    break;
            }

            lstExpenses.Items.Clear();

            if (startDate.HasValue && endDate.HasValue &&
                startDate.Value.Date > endDate.Value.Date)
            {
                displayedExpenses = new List<ExpenseRecord>();
                lstExpenses.Items.Add("Start date cannot be later than end date.");
                return;
            }

            displayedExpenses = allExpenses
                .Where(expense =>
                    (expense.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                     expense.Category.Contains(searchText, StringComparison.OrdinalIgnoreCase)) &&
                    (!startDate.HasValue || expense.Date.Date >= startDate.Value.Date) &&
                    (!endDate.HasValue || expense.Date.Date <= endDate.Value.Date))
                .ToList();

            foreach (ExpenseRecord expense in displayedExpenses)
            {
                string expenseText =
                    expense.Name +
                    " | ₱" + expense.Amount.ToString("N2") +
                    " | " + expense.Category +
                    " | " + expense.Date.ToString("MMM dd, yyyy");

                lstExpenses.Items.Add(expenseText);
            }

            if (displayedExpenses.Count == 0)
            {
                lstExpenses.Items.Add("No matching expenses found.");
            }
        }

        private void lstExpenses_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            int selectedIndex = lstExpenses.SelectedIndex;

            if (selectedIndex < 0 ||
                selectedIndex >= displayedExpenses.Count)
                return;

            ExpenseRecord selectedExpense =
                displayedExpenses[selectedIndex];

            txtName.Text = selectedExpense.Name;

            txtAmount.Text = selectedExpense.Amount.ToString(
                CultureInfo.CurrentCulture);

            cmbCategory.Text = selectedExpense.Category;

            dtpDate.Value = selectedExpense.Date;
        }


        private void ShowStorageError(Exception ex)
        {
            MessageBox.Show(
                "There was a problem saving or loading your data.\n" +
                ex.Message,
                "Storage Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void lblSection_Click(object sender, EventArgs e)
        {

        }
    }
}
