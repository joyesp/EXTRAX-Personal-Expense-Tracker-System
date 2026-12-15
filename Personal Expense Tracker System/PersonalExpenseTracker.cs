using System.Globalization;

namespace Personal_Expense_Tracker_System
{
    public partial class PersonalExpenseTracker : Form
    {
        private readonly string currentUsername;

        public PersonalExpenseTracker() : this("Guest") { }

        public PersonalExpenseTracker(string username)
        {
            InitializeComponent();
            currentUsername = username;

            btnAdd.Click += btnAdd_Click;
            btnClose.Click += (s, e) => this.Close();
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            lblAppTitle.Text = "Personal Expense Tracker - " + currentUsername;
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void PersonalExpenseTracker_Load(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }

        private bool TryReadExpense(out ExpenseRecord expense)
        {
            expense = new ExpenseRecord();

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the expense name.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtAmount.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount greater than zero.", "Invalid Amount",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbCategory.Text))
            {
                MessageBox.Show("Please enter or select an expense category.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return false;
            }

            expense = new ExpenseRecord
            {
                Id = -1,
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
            if (!TryReadExpense(out ExpenseRecord expense)) return;

            try
            {
                TrackerDataStore.AddExpense(expense);
                    ClearFields();
                MessageBox.Show("Expense added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowStorageError(ex);
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtAmount.Clear();
            cmbCategory.SelectedIndex = -1;
            cmbCategory.Text = "";
            dtpDate.Value = DateTime.Today;
            txtName.Focus();
        }

        private void ShowStorageError(Exception ex)
        {
            MessageBox.Show("There was a problem saving or loading your data.\n" + ex.Message,
                "Storage Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
