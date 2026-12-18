
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Personal_Expense_Tracker_System
{
    partial class PersonalExpenseTracker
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
            pnlTitleBar = new Panel();
            panel2 = new Panel();
            btnClose = new Button();
            btnMinimize = new Button();
            lblAppTitle = new Label();

            panel3 = new Panel();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();

            cmbCategory = new ComboBox();
            dtpDate = new DateTimePicker();
            lblDate = new Label();
            lblCategory = new Label();

            txtAmount = new TextBox();
            lblAmount = new Label();

            txtName = new TextBox();
            lblName = new Label();
            lblSection = new Label();

            backgroundWorker1 =
                new System.ComponentModel.BackgroundWorker();

            backgroundWorker2 =
                new System.ComponentModel.BackgroundWorker();

            lblExpenseRecords = new Label();
            dgvExpenses = new DataGridView();
            lblExpenseCount = new Label();
            lblTotalAmount = new Label();
            pnlSummary = new Panel();

            pnlTitleBar.SuspendLayout();
            panel3.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)dgvExpenses)
                .BeginInit();

            SuspendLayout();

            // TITLE BAR
            pnlTitleBar.BackColor = Color.DarkBlue;
            pnlTitleBar.Controls.Add(panel2);
            pnlTitleBar.Controls.Add(btnClose);
            pnlTitleBar.Controls.Add(btnMinimize);
            pnlTitleBar.Controls.Add(lblAppTitle);
            pnlTitleBar.Location = new Point(0, 0);
            pnlTitleBar.Name = "pnlTitleBar";
            pnlTitleBar.Size = new Size(1071, 36);

            // PANEL 2
            panel2.Location = new Point(12, 33);
            panel2.Name = "panel2";
            panel2.Size = new Size(320, 560);
            panel2.Paint += panel2_Paint;

            // CLOSE BUTTON
            btnClose.BackColor = Color.DarkBlue;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.ForeColor = SystemColors.Control;
            btnClose.Location = new Point(1025, 3);
            btnClose.Size = new Size(32, 29);
            btnClose.Name = "btnClose";
            btnClose.Text = "X";

            // MINIMIZE BUTTON
            btnMinimize.BackColor = Color.DarkBlue;
            btnMinimize.FlatStyle = FlatStyle.Popup;
            btnMinimize.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMinimize.ForeColor = SystemColors.Control;
            btnMinimize.Location = new Point(960, 3);
            btnMinimize.Size = new Size(32, 29);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Text = "-";

            // APP TITLE
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAppTitle.ForeColor = SystemColors.Control;
            lblAppTitle.Location = new Point(12, 9);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Text = "Personal Expense Tracker";

            // EXPENSE DETAILS PANEL
            panel3.BackColor = Color.DarkBlue;
            panel3.BorderStyle = BorderStyle.Fixed3D;

            panel3.Controls.Add(btnClear);
            panel3.Controls.Add(btnDelete);
            panel3.Controls.Add(btnUpdate);
            panel3.Controls.Add(btnAdd);
            panel3.Controls.Add(cmbCategory);
            panel3.Controls.Add(dtpDate);
            panel3.Controls.Add(lblDate);
            panel3.Controls.Add(lblCategory);
            panel3.Controls.Add(txtAmount);
            panel3.Controls.Add(lblAmount);
            panel3.Controls.Add(txtName);
            panel3.Controls.Add(lblName);
            panel3.Controls.Add(lblSection);

            panel3.Location = new Point(722, 56);
            panel3.Name = "panel3";
            panel3.Size = new Size(320, 560);

            // CLEAR BUTTON
            btnClear.BackColor = Color.DarkViolet;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(195, 481);
            btnClear.Size = new Size(79, 42);
            btnClear.Name = "btnClear";
            btnClear.Text = "Clear";

            // DELETE BUTTON
            btnDelete.BackColor = Color.Red;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(109, 481);
            btnDelete.Size = new Size(79, 42);
            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Delete";

            // UPDATE BUTTON
            btnUpdate.BackColor = SystemColors.Control;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpdate.Location = new Point(24, 481);
            btnUpdate.Size = new Size(79, 42);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Update";

            // ADD BUTTON
            btnAdd.BackColor = Color.Gold;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.Black;
            btnAdd.Location = new Point(24, 427);
            btnAdd.Size = new Size(250, 48);
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "+ Add Expense";

            // CATEGORY
            cmbCategory.BackColor = Color.MidnightBlue;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.Font = new Font("Segoe UI", 9F);
            cmbCategory.ForeColor = Color.WhiteSmoke;
            cmbCategory.Location = new Point(24, 285);
            cmbCategory.Size = new Size(250, 28);
            cmbCategory.Name = "cmbCategory";

            // DATE
            dtpDate.CalendarFont = new Font("Segoe UI", 9F);
            dtpDate.Font = new Font("Segoe UI", 9F);
            dtpDate.Location = new Point(24, 372);
            dtpDate.Size = new Size(250, 27);
            dtpDate.Name = "dtpDate";
            dtpDate.VisualStylesMode = VisualStylesMode.Classic;

            // DATE LABEL
            lblDate.AutoSize = true;
            lblDate.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDate.ForeColor = Color.White;
            lblDate.Location = new Point(24, 352);
            lblDate.Name = "lblDate";
            lblDate.Text = "Date";
            lblDate.Click += label6_Click;

            // CATEGORY LABEL
            lblCategory.AutoSize = true;
            lblCategory.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategory.ForeColor = Color.White;
            lblCategory.Location = new Point(24, 265);
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Category";

            // AMOUNT
            txtAmount.BackColor = Color.MidnightBlue;
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAmount.Font = new Font("Segoe UI", 9F);
            txtAmount.ForeColor = Color.WhiteSmoke;
            txtAmount.Location = new Point(24, 203);
            txtAmount.Size = new Size(250, 27);
            txtAmount.Name = "txtAmount";

            // AMOUNT LABEL
            lblAmount.AutoSize = true;
            lblAmount.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAmount.ForeColor = Color.White;
            lblAmount.Location = new Point(24, 183);
            lblAmount.Name = "lblAmount";
            lblAmount.Text = "Amount (₱)";

            // EXPENSE NAME
            txtName.BackColor = Color.MidnightBlue;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9F);
            txtName.ForeColor = Color.WhiteSmoke;
            txtName.Location = new Point(24, 120);
            txtName.Size = new Size(250, 27);
            txtName.Name = "txtName";

            // NAME LABEL
            lblName.AutoSize = true;
            lblName.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(24, 100);
            lblName.Name = "lblName";
            lblName.Text = "Expense Name";

            // SECTION LABEL
            lblSection.AutoSize = true;
            lblSection.Font =
                new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSection.ForeColor = Color.Gold;
            lblSection.Location = new Point(54, 27);
            lblSection.Name = "lblSection";
            lblSection.Text = "EXPENSE DETAILS";
            lblSection.Click += lblSection_Click;

            // SAVED EXPENSES LABEL
            lblExpenseRecords.AutoSize = true;
            lblExpenseRecords.Font =
                new Font("Segoe UI", 12F, FontStyle.Bold);
            lblExpenseRecords.ForeColor = Color.DarkBlue;
            lblExpenseRecords.Location = new Point(25, 55);
            lblExpenseRecords.Name = "lblExpenseRecords";
            lblExpenseRecords.Text = "SAVED EXPENSES";

            // DATA GRID VIEW
            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.AllowUserToDeleteRows = false;
            dgvExpenses.AllowUserToResizeColumns = false;
            dgvExpenses.AllowUserToResizeRows = false;
            dgvExpenses.AllowUserToOrderColumns = false;

            dgvExpenses.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvExpenses.BackgroundColor = Color.White;
            dgvExpenses.BorderStyle = BorderStyle.None;

            dgvExpenses.ColumnHeadersHeight = 40;
            dgvExpenses.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvExpenses.EnableHeadersVisualStyles = false;
            dgvExpenses.EditMode =
                DataGridViewEditMode.EditProgrammatically;

            dgvExpenses.Location = new Point(25, 165);
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.ReadOnly = true;
            dgvExpenses.RowHeadersVisible = false;
            dgvExpenses.RowTemplate.Height = 35;

            dgvExpenses.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvExpenses.MultiSelect = false;
            dgvExpenses.Size = new Size(650, 350);

            // HEADER STYLE
            dgvExpenses.ColumnHeadersDefaultCellStyle.BackColor =
                Color.DarkBlue;

            dgvExpenses.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvExpenses.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvExpenses.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // CELL STYLE
            dgvExpenses.DefaultCellStyle.BackColor = Color.White;
            dgvExpenses.DefaultCellStyle.ForeColor = Color.DarkBlue;

            dgvExpenses.DefaultCellStyle.SelectionBackColor =
                Color.LightSteelBlue;

            dgvExpenses.DefaultCellStyle.SelectionForeColor =
                Color.DarkBlue;

            dgvExpenses.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);

            dgvExpenses.DefaultCellStyle.Padding =
                new Padding(5, 0, 5, 0);

            dgvExpenses.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(238, 243, 255);

            // COLUMNS
            dgvExpenses.Columns.Add("Name", "Name");
            dgvExpenses.Columns.Add("Amount", "Amount");
            dgvExpenses.Columns.Add("Category", "Category");
            dgvExpenses.Columns.Add("Date", "Date");

            dgvExpenses.Columns["Name"].FillWeight = 30;
            dgvExpenses.Columns["Amount"].FillWeight = 23;
            dgvExpenses.Columns["Category"].FillWeight = 23;
            dgvExpenses.Columns["Date"].FillWeight = 24;

            dgvExpenses.Columns["Name"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvExpenses.Columns["Amount"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvExpenses.Columns["Category"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvExpenses.Columns["Date"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn column in dgvExpenses.Columns)
            {
                column.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            // SUMMARY PANEL
            pnlSummary.BackColor = Color.White;
            pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            pnlSummary.Location = new Point(25, 530);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(650, 65);

            // TOTAL EXPENSES
            lblExpenseCount.AutoSize = true;
            lblExpenseCount.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            lblExpenseCount.ForeColor = Color.DarkBlue;
            lblExpenseCount.Location = new Point(12, 7);
            lblExpenseCount.Name = "lblExpenseCount";
            lblExpenseCount.Text = "Total Expenses: 0";

            // TOTAL AMOUNT
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.DarkBlue;
            lblTotalAmount.Location = new Point(12, 34);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Text = "Total Amount: ₱0.00";

            pnlSummary.Controls.Add(lblExpenseCount);
            pnlSummary.Controls.Add(lblTotalAmount);

            // FORM SETTINGS
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9F);

            ClientSize = new Size(1067, 640);

            Controls.Add(pnlSummary);
            Controls.Add(dgvExpenses);
            Controls.Add(lblExpenseRecords);
            Controls.Add(panel3);
            Controls.Add(pnlTitleBar);

            FormBorderStyle = FormBorderStyle.None;
            Name = "PersonalExpenseTracker";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PersonalExpenseTracker";

            Load += PersonalExpenseTracker_Load;

            pnlTitleBar.ResumeLayout(false);
            pnlTitleBar.PerformLayout();

            panel3.ResumeLayout(false);
            panel3.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)dgvExpenses)
                .EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTitleBar;
        private Button btnMinimize;
        private Button btnClose;
        private Label lblAppTitle;
        private Panel panel2;
        private Panel panel3;
        private Label lblSection;
        private Label lblName;
        private TextBox txtName;
        private Label lblAmount;
        private TextBox txtAmount;
        private Label label5;
        private Label label6;
        private DateTimePicker dtpDate;
        private Label lblDate;
        private Label lblCategory;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private ComboBox cmbCategory;
        private Button btnAdd;
        private Button btnUpdate;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private Button btnDelete;
        private Button btnClear;
        private Label lblExpenseRecords;
        private DataGridView dgvExpenses;
        private Label lblExpenseCount;
        private Label lblTotalAmount;
        private Panel pnlSummary;
    }
}
