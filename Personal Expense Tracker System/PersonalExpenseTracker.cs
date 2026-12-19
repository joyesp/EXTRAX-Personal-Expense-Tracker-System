using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;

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
            btnExportPdf.Click += btnExportPdf_Click;
            btnExportExcel.Click += btnExportExcel_Click;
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


        // EXPORT EXPENSE REPORT TO EXCEL
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            List<ExpenseRecord> reportExpenses = displayedExpenses.ToList();

            if (reportExpenses.Count == 0)
            {
                MessageBox.Show("There are no expense records to export.",
                    "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                saveDialog.Title = "Export Expense Report";
                saveDialog.FileName = "Expense_Report_" +
                    DateTime.Now.ToString("yyyyMMdd") + ".xlsx";

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    using (XLWorkbook workbook = new XLWorkbook())
                    {
                        var sheet = workbook.Worksheets.Add("Expense Report");
                        sheet.Cell(1, 1).Value = "EXTRAX - PERSONAL EXPENSE TRACKER";
                        sheet.Range(1, 1, 1, 5).Merge();
                        sheet.Cell(2, 1).Value = "Expense Report for: " + currentUsername;
                        sheet.Range(2, 1, 2, 5).Merge();
                        sheet.Cell(3, 1).Value = "Generated: " + DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt");
                        sheet.Range(3, 1, 3, 5).Merge();

                        string[] headers = { "No.", "Expense Name", "Amount (PHP)", "Category", "Date" };
                        for (int column = 0; column < headers.Length; column++)
                        {
                            sheet.Cell(5, column + 1).Value = headers[column];
                            sheet.Cell(5, column + 1).Style.Font.Bold = true;
                            sheet.Cell(5, column + 1).Style.Fill.BackgroundColor =
                                XLColor.LightBlue;
                        }

                        int row = 6;
                        foreach (ExpenseRecord expense in reportExpenses)
                        {
                            sheet.Cell(row, 1).Value = row - 5;
                            sheet.Cell(row, 2).Value = expense.Name;
                            sheet.Cell(row, 3).Value = expense.Amount;
                            sheet.Cell(row, 3).Style.NumberFormat.Format = "\"₱\"#,##0.00";
                            sheet.Cell(row, 4).Value = expense.Category;
                            sheet.Cell(row, 5).Value = expense.Date;
                            sheet.Cell(row, 5).Style.DateFormat.Format = "mmm dd, yyyy";
                            row++;
                        }

                        sheet.Cell(row + 1, 2).Value = "TOTAL";
                        sheet.Cell(row + 1, 2).Style.Font.Bold = true;
                        sheet.Cell(row + 1, 3).FormulaA1 =
                            "=SUM(C6:C" + (row - 1) + ")";
                        sheet.Cell(row + 1, 3).Style.Font.Bold = true;
                        sheet.Cell(row + 1, 3).Style.NumberFormat.Format = "\"₱\"#,##0.00";
                        sheet.Columns().AdjustToContents();
                        sheet.SheetView.FreezeRows(5);
                        workbook.SaveAs(saveDialog.FileName);
                    }

                    MessageBox.Show("Excel report exported successfully.",
                        "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to export the Excel report.\n" + ex.Message,
                        "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // EXPORT EXPENSE REPORT TO PDF
        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            List<ExpenseRecord> reportExpenses = displayedExpenses.ToList();

            if (reportExpenses.Count == 0)
            {
                MessageBox.Show("There are no expense records to export.",
                    "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "PDF File (*.pdf)|*.pdf";
                saveDialog.Title = "Export Expense Report";
                saveDialog.FileName = "Expense_Report_" +
                    DateTime.Now.ToString("yyyyMMdd") + ".pdf";

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    PdfDocument document = new PdfDocument();
                    document.Info.Title = "EXTRAX Expense Report";
                    XFont titleFont = new XFont("Arial", 16, XFontStyle.Bold);
                    XFont headerFont = new XFont("Arial", 9, XFontStyle.Bold);
                    XFont bodyFont = new XFont("Arial", 9, XFontStyle.Regular);

                    PdfPage page = document.AddPage();
                    page.Size = PdfSharpCore.PageSize.A4;
                    XGraphics graphics = XGraphics.FromPdfPage(page);
                    double left = 35;
                    double y = 40;

                    Action startPage = () =>
                    {
                        graphics.DrawString("EXTRAX - PERSONAL EXPENSE TRACKER",
                            titleFont, XBrushes.DarkBlue,
                            new XRect(left, y, page.Width - 70, 25), XStringFormats.TopLeft);
                        y += 30;
                        graphics.DrawString("Expense Report for: " + currentUsername,
                            bodyFont, XBrushes.Black, left, y);
                        y += 15;
                        graphics.DrawString("Generated: " + DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt"),
                            bodyFont, XBrushes.Black, left, y);
                        y += 25;
                        graphics.DrawString("Expense Name", headerFont, XBrushes.DarkBlue, left, y);
                        graphics.DrawString("Amount", headerFont, XBrushes.DarkBlue, left + 220, y);
                        graphics.DrawString("Category", headerFont, XBrushes.DarkBlue, left + 315, y);
                        graphics.DrawString("Date", headerFont, XBrushes.DarkBlue, left + 430, y);
                        y += 8;
                        graphics.DrawLine(XPens.DarkBlue, left, y, page.Width - 35, y);
                        y += 15;
                    };

                    startPage();

                    foreach (ExpenseRecord expense in reportExpenses)
                    {
                        if (y > page.Height - 65)
                        {
                            page = document.AddPage();
                            page.Size = PdfSharpCore.PageSize.A4;
                            graphics = XGraphics.FromPdfPage(page);
                            y = 40;
                            startPage();
                        }

                        graphics.DrawString(expense.Name, bodyFont, XBrushes.Black, left, y);
                        graphics.DrawString("₱" + expense.Amount.ToString("N2"),
                            bodyFont, XBrushes.Black, left + 220, y);
                        graphics.DrawString(expense.Category, bodyFont, XBrushes.Black, left + 315, y);
                        graphics.DrawString(expense.Date.ToString("MMM dd, yyyy"),
                            bodyFont, XBrushes.Black, left + 430, y);
                        y += 18;
                    }

                    y += 10;
                    graphics.DrawLine(XPens.DarkBlue, left, y, page.Width - 35, y);
                    y += 20;
                    decimal total = reportExpenses.Sum(item => item.Amount);
                    graphics.DrawString("TOTAL EXPENSES: " + reportExpenses.Count,
                        headerFont, XBrushes.DarkBlue, left, y);
                    graphics.DrawString("TOTAL AMOUNT: ₱" + total.ToString("N2"),
                        headerFont, XBrushes.DarkBlue, left + 220, y);

                    document.Save(saveDialog.FileName);
                    document.Close();

                    MessageBox.Show("PDF report exported successfully.",
                        "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to export the PDF report.\n" + ex.Message,
                        "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
