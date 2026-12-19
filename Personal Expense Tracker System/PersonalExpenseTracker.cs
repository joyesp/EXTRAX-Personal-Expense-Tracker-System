using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Personal_Expense_Tracker_System
{
    public partial class PersonalExpenseTracker : Form
    {
        private readonly string currentUsername;
        private Form1 loginForm;

        private List<ExpenseRecord> allExpenses =
            new List<ExpenseRecord>();

        private List<ExpenseRecord> displayedExpenses =
            new List<ExpenseRecord>();

        public PersonalExpenseTracker() : this("Guest", null)
        {
        }

        public PersonalExpenseTracker(string username)
            : this(username, null)
        {
        }

        public PersonalExpenseTracker(
            string username, Form1 loginForm)
        {
            InitializeComponent();

            this.loginForm = loginForm;
            currentUsername = username;

            // DATA GRID VIEW SETTINGS
            dgvExpenses.ReadOnly = true;
            dgvExpenses.EditMode =
                DataGridViewEditMode.EditProgrammatically;

            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.AllowUserToDeleteRows = false;
            dgvExpenses.AllowUserToResizeColumns = false;
            dgvExpenses.AllowUserToResizeRows = false;
            dgvExpenses.AllowUserToOrderColumns = false;

            dgvExpenses.MultiSelect = false;
            dgvExpenses.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvExpenses.RowHeadersVisible = false;
            dgvExpenses.ColumnHeadersVisible = true;

            foreach (DataGridViewColumn column in dgvExpenses.Columns)
            {
                column.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            // FILTER EVENT HANDLERS
            txtSearch.TextChanged += txtSearch_TextChanged;

            cmbCategoryFilter.SelectedIndexChanged +=
                categoryFilter_ValueChanged;

            cmbDateFilter.SelectedIndexChanged +=
                dateFilter_ValueChanged;

            cmbSort.SelectedIndexChanged +=
                sortFilter_ValueChanged;

            dgvExpenses.SelectionChanged +=
                dgvExpenses_SelectionChanged;

            // EXPENSE ENTRY CATEGORIES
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

            cmbCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbCategory.SelectedIndex = -1;
            cmbCategory.Text = "";

            // BUTTON EVENTS
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnDeleteAll.Click += btnDeleteAll_Click;
            btnLogout.Click += btnLogout_Click;

            btnClose.Click += (s, e) =>
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to exit the application?",
                    "Confirm Exit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Application.Exit();
                }
            };

            btnMinimize.Click += (s, e) =>
                this.WindowState = FormWindowState.Minimized;

            lblAppTitle.Text =
                "Personal Expense Tracker - " + currentUsername;
        }

        // LOGOUT
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (loginForm != null && !loginForm.IsDisposed)
                {
                    ClearLoginInputs(loginForm);

                    loginForm.Show();
                    loginForm.WindowState = FormWindowState.Normal;
                    loginForm.Activate();

                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Login form reference is missing. Please check Form1.cs.",
                        "Logout Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }

        // CLEAR LOGIN FIELDS
        private void ClearLoginInputs(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Clear();
                }

                if (control is CheckBox checkBox)
                {
                    checkBox.Checked = false;
                }

                if (control.HasChildren)
                {
                    ClearLoginInputs(control);
                }
            }
        }

        private void PersonalExpenseTracker_Load(
            object sender, EventArgs e)
        {
            LoadExpenses();
        }

        private void panel2_Paint(
            object sender, PaintEventArgs e)
        {
        }

        private void label6_Click(
            object sender, EventArgs e)
        {
        }

        private void lblSection_Click(
            object sender, EventArgs e)
        {
        }

        // READ EXPENSE DETAILS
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
                    "Please select or enter an expense category.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbCategory.Focus();
                return false;
            }

            int selectedId = -1;

            if (dgvExpenses.SelectedRows.Count > 0)
            {
                int index = dgvExpenses.SelectedRows[0].Index;

                if (index >= 0 &&
                    index < displayedExpenses.Count)
                {
                    selectedId = displayedExpenses[index].Id;
                }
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

        // ADD EXPENSE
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

        // UPDATE EXPENSE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0)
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

        // DELETE EXPENSE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an expense to delete.",
                    "No Expense Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int index = dgvExpenses.SelectedRows[0].Index;

            if (index < 0 || index >= displayedExpenses.Count)
                return;

            ExpenseRecord selectedExpense =
                displayedExpenses[index];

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

        // DELETE ALL EXPENSES
        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            List<ExpenseRecord> userExpenses =
                TrackerDataStore.GetExpenses(currentUsername);

            if (userExpenses.Count == 0)
            {
                MessageBox.Show(
                    "There are no expenses to delete.",
                    "No Expenses",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete ALL of your expenses?\n\n" +
                "This action cannot be undone.",
                "Confirm Delete All",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                TrackerDataStore.DeleteAllExpenses(currentUsername);
                LoadExpenses();
                ClearFields();

                MessageBox.Show(
                    "All expenses have been deleted.",
                    "Delete All Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowStorageError(ex);
            }
        }

        // CLEAR FIELDS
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

            dgvExpenses.ClearSelection();

            txtName.Focus();
        }

        // LOAD EXPENSES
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

        // SEARCH
        private void txtSearch_TextChanged(
            object sender, EventArgs e)
        {
            DisplayExpenses();
        }

        // CATEGORY FILTER
        private void categoryFilter_ValueChanged(
            object sender, EventArgs e)
        {
            DisplayExpenses();
        }

        // SORT FILTER
        private void sortFilter_ValueChanged(
            object sender, EventArgs e)
        {
            DisplayExpenses();
        }

        // DATE FILTER
        private void dateFilter_ValueChanged(
            object sender, EventArgs e)
        {
            DisplayExpenses();
        }

        // DISPLAY FILTERED AND SORTED EXPENSES
        private void DisplayExpenses()
        {
            if (cmbDateFilter == null ||
                cmbCategoryFilter == null ||
                cmbSort == null ||
                txtSearch == null)
                return;

            string searchText = txtSearch.Text.Trim();

            DateTime today = DateTime.Today;

            DateTime? startDate = null;
            DateTime? endDate = null;

            string selectedDateFilter =
                cmbDateFilter.SelectedItem == null
                ? "All Dates"
                : cmbDateFilter.SelectedItem.ToString();

            string selectedCategory =
                cmbCategoryFilter.SelectedItem == null
                ? "All Categories"
                : cmbCategoryFilter.SelectedItem.ToString();

            // DATE FILTER CONDITIONS
            switch (selectedDateFilter)
            {
                case "Today":
                    startDate = today;
                    endDate = today;
                    break;

                case "This Week":
                    int daysSinceMonday =
                        ((int)today.DayOfWeek + 6) % 7;

                    startDate =
                        today.AddDays(-daysSinceMonday);

                    endDate =
                        startDate.Value.AddDays(6);
                    break;

                case "This Month":
                    startDate =
                        new DateTime(today.Year, today.Month, 1);

                    endDate =
                        startDate.Value.AddMonths(1).AddDays(-1);
                    break;

                case "This Year":
                    startDate =
                        new DateTime(today.Year, 1, 1);

                    endDate =
                        new DateTime(today.Year, 12, 31);
                    break;

            }

            dgvExpenses.Rows.Clear();
            dgvExpenses.ClearSelection();

            // SEARCH AND FILTER
            displayedExpenses = allExpenses
                .Where(expense =>
                    (
                        string.IsNullOrWhiteSpace(searchText) ||

                        expense.Name.Contains(
                            searchText,
                            StringComparison.OrdinalIgnoreCase) ||

                        expense.Category.Contains(
                            searchText,
                            StringComparison.OrdinalIgnoreCase)
                    )

                    &&

                    (
                        selectedCategory == "All Categories" ||

                        string.Equals(
                            expense.Category,
                            selectedCategory,
                            StringComparison.OrdinalIgnoreCase)
                    )

                    &&

                    (
                        !startDate.HasValue ||

                        expense.Date.Date >= startDate.Value.Date
                    )

                    &&

                    (
                        !endDate.HasValue ||

                        expense.Date.Date <= endDate.Value.Date
                    )
                )
                .ToList();

            // SORTING
            string selectedSort =
                cmbSort.SelectedItem == null
                ? "Sort: Default"
                : cmbSort.SelectedItem.ToString();

            switch (selectedSort)
            {
                case "Highest Amount":
                    displayedExpenses =
                        displayedExpenses
                        .OrderByDescending(e => e.Amount)
                        .ToList();
                    break;

                case "Lowest Amount":
                    displayedExpenses =
                        displayedExpenses
                        .OrderBy(e => e.Amount)
                        .ToList();
                    break;

                case "Category A-Z":
                    displayedExpenses =
                        displayedExpenses
                        .OrderBy(
                            e => e.Category,
                            StringComparer.OrdinalIgnoreCase)
                        .ThenBy(
                            e => e.Name,
                            StringComparer.OrdinalIgnoreCase)
                        .ToList();
                    break;

                case "Category Z-A":
                    displayedExpenses =
                        displayedExpenses
                        .OrderByDescending(
                            e => e.Category,
                            StringComparer.OrdinalIgnoreCase)
                        .ThenBy(
                            e => e.Name,
                            StringComparer.OrdinalIgnoreCase)
                        .ToList();
                    break;

                case "Newest First":
                    displayedExpenses =
                        displayedExpenses
                        .OrderByDescending(e => e.Date)
                        .ToList();
                    break;

                case "Oldest First":
                    displayedExpenses =
                        displayedExpenses
                        .OrderBy(e => e.Date)
                        .ToList();
                    break;
            }

            // SHOW RESULTS IN DATAGRIDVIEW
            foreach (ExpenseRecord expense in displayedExpenses)
            {
                dgvExpenses.Rows.Add(
                    expense.Name,
                    "₱" + expense.Amount.ToString("N2"),
                    expense.Category,
                    expense.Date.ToString("MMM dd, yyyy")
                );
            }
        }

        // SELECT TABLE ROW
        private void dgvExpenses_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0)
                return;

            int index = dgvExpenses.SelectedRows[0].Index;

            if (index < 0 || index >= displayedExpenses.Count)
                return;

            ExpenseRecord selectedExpense =
                displayedExpenses[index];

            txtName.Text = selectedExpense.Name;

            txtAmount.Text =
                selectedExpense.Amount.ToString(
                    CultureInfo.CurrentCulture);

            cmbCategory.Text = selectedExpense.Category;

            dtpDate.Value = selectedExpense.Date;
        }

        // ERROR MESSAGE
        private void ShowStorageError(Exception ex)
        {
            MessageBox.Show(
                "There was a problem saving or loading your data.\n" +
                ex.Message,
                "Storage Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbDateFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
