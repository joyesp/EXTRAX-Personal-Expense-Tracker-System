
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            pnlTitleBar = new Panel();
            panel2 = new Panel();
            btnLogout = new Button();
            btnClose = new Button();
            btnMinimize = new Button();
            lblAppTitle = new Label();
            panel3 = new Panel();
            btnDeleteAll = new Button();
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
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            lblExpenseRecords = new Label();
            dgvExpenses = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            lblExpenseCount = new Label();
            lblTotalAmount = new Label();
            pnlSummary = new Panel();
            btnExportExcel = new Button();
            btnExportPdf = new Button();
            txtSearch = new TextBox();
            cmbCategoryFilter = new ComboBox();
            cmbDateFilter = new ComboBox();
            cmbSort = new ComboBox();
            pnlTitleBar.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            pnlSummary.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTitleBar
            // 
            pnlTitleBar.BackColor = Color.DarkBlue;
            pnlTitleBar.Controls.Add(panel2);
            pnlTitleBar.Controls.Add(btnLogout);
            pnlTitleBar.Controls.Add(btnClose);
            pnlTitleBar.Controls.Add(btnMinimize);
            pnlTitleBar.Controls.Add(lblAppTitle);
            pnlTitleBar.Location = new Point(0, 0);
            pnlTitleBar.Name = "pnlTitleBar";
            pnlTitleBar.Size = new Size(1200, 36);
            pnlTitleBar.TabIndex = 4;
            // 
            // panel2
            // 
            panel2.Location = new Point(12, 33);
            panel2.Name = "panel2";
            panel2.Size = new Size(320, 560);
            panel2.TabIndex = 0;
            panel2.Paint += panel2_Paint;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(220, 53, 69);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1015, 3);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(85, 29);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.DarkBlue;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.ForeColor = SystemColors.Control;
            btnClose.Location = new Point(1155, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(32, 29);
            btnClose.TabIndex = 1;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // btnMinimize
            // 
            btnMinimize.BackColor = Color.DarkBlue;
            btnMinimize.FlatStyle = FlatStyle.Popup;
            btnMinimize.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMinimize.ForeColor = SystemColors.Control;
            btnMinimize.Location = new Point(1117, 3);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(32, 29);
            btnMinimize.TabIndex = 2;
            btnMinimize.Text = "-";
            btnMinimize.UseVisualStyleBackColor = false;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAppTitle.ForeColor = SystemColors.Control;
            lblAppTitle.Location = new Point(12, 6);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(209, 23);
            lblAppTitle.TabIndex = 3;
            lblAppTitle.Text = "Personal Expense Tracker";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Navy;
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(btnDeleteAll);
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
            panel3.Location = new Point(850, 56);
            panel3.Name = "panel3";
            panel3.Size = new Size(320, 572);
            panel3.TabIndex = 3;
            // 
            // btnDeleteAll
            // 
            btnDeleteAll.BackColor = Color.FromArgb(180, 25, 45);
            btnDeleteAll.FlatStyle = FlatStyle.Flat;
            btnDeleteAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteAll.ForeColor = Color.White;
            btnDeleteAll.Location = new Point(30, 514);
            btnDeleteAll.Name = "btnDeleteAll";
            btnDeleteAll.Size = new Size(250, 30);
            btnDeleteAll.TabIndex = 4;
            btnDeleteAll.Text = "Delete All Expenses";
            btnDeleteAll.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(32, 40, 88);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(201, 465);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(79, 42);
            btnClear.TabIndex = 0;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(115, 465);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(79, 42);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.Control;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpdate.Location = new Point(30, 465);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(79, 42);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Gold;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.Black;
            btnAdd.Location = new Point(30, 411);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(250, 48);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "+ Add Expense";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.MidnightBlue;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.Font = new Font("Segoe UI", 9F);
            cmbCategory.ForeColor = Color.WhiteSmoke;
            cmbCategory.Location = new Point(30, 278);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(250, 28);
            cmbCategory.TabIndex = 4;
            // 
            // dtpDate
            // 
            dtpDate.CalendarFont = new Font("Segoe UI", 9F);
            dtpDate.Font = new Font("Segoe UI", 9F);
            dtpDate.Location = new Point(30, 365);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(250, 27);
            dtpDate.TabIndex = 5;
            dtpDate.VisualStylesMode = VisualStylesMode.Classic;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDate.ForeColor = Color.White;
            lblDate.Location = new Point(30, 345);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(42, 20);
            lblDate.TabIndex = 6;
            lblDate.Text = "Date";
            lblDate.Click += label6_Click;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategory.ForeColor = Color.White;
            lblCategory.Location = new Point(30, 255);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(73, 20);
            lblCategory.TabIndex = 7;
            lblCategory.Text = "Category";
            // 
            // txtAmount
            // 
            txtAmount.BackColor = Color.MidnightBlue;
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAmount.Font = new Font("Segoe UI", 9F);
            txtAmount.ForeColor = Color.WhiteSmoke;
            txtAmount.Location = new Point(30, 196);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(250, 27);
            txtAmount.TabIndex = 8;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAmount.ForeColor = Color.White;
            lblAmount.Location = new Point(30, 173);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(93, 20);
            lblAmount.TabIndex = 9;
            lblAmount.Text = "Amount (₱)";
            // 
            // txtName
            // 
            txtName.BackColor = Color.MidnightBlue;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9F);
            txtName.ForeColor = Color.WhiteSmoke;
            txtName.Location = new Point(30, 113);
            txtName.Name = "txtName";
            txtName.Size = new Size(250, 27);
            txtName.TabIndex = 10;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(30, 90);
            lblName.Name = "lblName";
            lblName.Size = new Size(112, 20);
            lblName.TabIndex = 11;
            lblName.Text = "Expense Name";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSection.ForeColor = Color.Gold;
            lblSection.Location = new Point(67, 27);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(181, 28);
            lblSection.TabIndex = 12;
            lblSection.Text = "EXPENSE DETAILS";
            lblSection.Click += lblSection_Click;
            // 
            // lblExpenseRecords
            // 
            lblExpenseRecords.AutoSize = true;
            lblExpenseRecords.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblExpenseRecords.ForeColor = Color.DarkBlue;
            lblExpenseRecords.Location = new Point(25, 55);
            lblExpenseRecords.Name = "lblExpenseRecords";
            lblExpenseRecords.Size = new Size(177, 28);
            lblExpenseRecords.TabIndex = 2;
            lblExpenseRecords.Text = "SAVED EXPENSES";
            // 
            // dgvExpenses
            // 
            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.AllowUserToDeleteRows = false;
            dgvExpenses.AllowUserToResizeColumns = false;
            dgvExpenses.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(238, 243, 255);
            dgvExpenses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpenses.BackgroundColor = Color.White;
            dgvExpenses.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = Color.DarkBlue;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvExpenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvExpenses.ColumnHeadersHeight = 40;
            dgvExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvExpenses.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.DarkBlue;
            dataGridViewCellStyle6.Padding = new Padding(5, 0, 5, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle6.SelectionForeColor = Color.DarkBlue;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvExpenses.DefaultCellStyle = dataGridViewCellStyle6;
            dgvExpenses.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvExpenses.EnableHeadersVisualStyles = false;
            dgvExpenses.Location = new Point(25, 160);
            dgvExpenses.MultiSelect = false;
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.ReadOnly = true;
            dgvExpenses.RowHeadersVisible = false;
            dgvExpenses.RowHeadersWidth = 51;
            dgvExpenses.RowTemplate.Height = 35;
            dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpenses.Size = new Size(790, 400);
            dgvExpenses.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Name";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Amount";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Category";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Date";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // lblExpenseCount
            // 
            lblExpenseCount.AutoSize = true;
            lblExpenseCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblExpenseCount.ForeColor = Color.DarkBlue;
            lblExpenseCount.Location = new Point(12, 7);
            lblExpenseCount.Name = "lblExpenseCount";
            lblExpenseCount.Size = new Size(129, 20);
            lblExpenseCount.TabIndex = 0;
            lblExpenseCount.Text = "Total Expenses: 0";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.DarkBlue;
            lblTotalAmount.Location = new Point(12, 34);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(155, 20);
            lblTotalAmount.TabIndex = 1;
            lblTotalAmount.Text = "Total Amount: ₱0.00";
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.White;
            pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            pnlSummary.Controls.Add(btnExportExcel);
            pnlSummary.Controls.Add(btnExportPdf);
            pnlSummary.Controls.Add(lblExpenseCount);
            pnlSummary.Controls.Add(lblTotalAmount);
            pnlSummary.Location = new Point(25, 600);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(790, 65);
            pnlSummary.TabIndex = 0;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackColor = Color.Goldenrod;
            btnExportExcel.FlatStyle = FlatStyle.Flat;
            btnExportExcel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportExcel.ForeColor = Color.Black;
            btnExportExcel.Location = new Point(605, 15);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(170, 35);
            btnExportExcel.TabIndex = 3;
            btnExportExcel.Text = "Export Excel";
            btnExportExcel.UseVisualStyleBackColor = false;
            // 
            // btnExportPdf
            // 
            btnExportPdf.BackColor = Color.DarkBlue;
            btnExportPdf.FlatStyle = FlatStyle.Flat;
            btnExportPdf.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportPdf.ForeColor = Color.White;
            btnExportPdf.Location = new Point(440, 15);
            btnExportPdf.Name = "btnExportPdf";
            btnExportPdf.Size = new Size(155, 35);
            btnExportPdf.TabIndex = 2;
            btnExportPdf.Text = "Export PDF";
            btnExportPdf.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.ForeColor = Color.DarkBlue;
            txtSearch.Location = new Point(25, 89);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by expense name or category...";
            txtSearch.Size = new Size(790, 29);
            txtSearch.TabIndex = 5;
            // 
            // cmbCategoryFilter
            // 
            cmbCategoryFilter.Font = new Font("Segoe UI", 9F);
            cmbCategoryFilter.ForeColor = SystemColors.ControlDark;
            cmbCategoryFilter.Items.AddRange(new object[] { "All Categories", "Food", "Transportation", "Bills", "Shopping", "Health", "Education", "Entertainment", "Personal Care", "Household", "Other" });
            cmbCategoryFilter.Location = new Point(25, 124);
            cmbCategoryFilter.Name = "cmbCategoryFilter";
            cmbCategoryFilter.Size = new Size(196, 28);
            cmbCategoryFilter.TabIndex = 6;
            cmbCategoryFilter.Text = "All Categories";
            // 
            // cmbDateFilter
            // 
            cmbDateFilter.Font = new Font("Segoe UI", 9F);
            cmbDateFilter.ForeColor = SystemColors.ActiveBorder;
            cmbDateFilter.Items.AddRange(new object[] { "All Dates", "Today", "This Week", "This Month", "This Year" });
            cmbDateFilter.Location = new Point(227, 124);
            cmbDateFilter.Name = "cmbDateFilter";
            cmbDateFilter.Size = new Size(193, 28);
            cmbDateFilter.TabIndex = 7;
            cmbDateFilter.Text = "All Dates";
            cmbDateFilter.SelectedIndexChanged += cmbDateFilter_SelectedIndexChanged;
            // 
            // cmbSort
            // 
            cmbSort.Font = new Font("Segoe UI", 9F);
            cmbSort.ForeColor = SystemColors.ActiveBorder;
            cmbSort.Items.AddRange(new object[] { "Sort: Default", "Highest Amount", "Lowest Amount", "Category A-Z", "Category Z-A", "Newest First", "Oldest First" });
            cmbSort.Location = new Point(426, 124);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(191, 28);
            cmbSort.TabIndex = 8;
            cmbSort.Text = "Sort: Default";
            cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;
            // 
            // PersonalExpenseTracker
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 720);
            Controls.Add(pnlSummary);
            Controls.Add(cmbSort);
            Controls.Add(cmbDateFilter);
            Controls.Add(cmbCategoryFilter);
            Controls.Add(txtSearch);
            Controls.Add(dgvExpenses);
            Controls.Add(lblExpenseRecords);
            Controls.Add(panel3);
            Controls.Add(pnlTitleBar);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "PersonalExpenseTracker";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PersonalExpenseTracker";
            Load += PersonalExpenseTracker_Load;
            pnlTitleBar.ResumeLayout(false);
            pnlTitleBar.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTitleBar;
        private Button btnMinimize;
        private Button btnClose;
        private Button btnLogout;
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
        private Button btnDeleteAll;

        private Label lblExpenseRecords;
        private DataGridView dgvExpenses;

        private Label lblExpenseCount;
        private Label lblTotalAmount;
        private Panel pnlSummary;
        private Button btnExportPdf;
        private Button btnExportExcel;
        private TextBox txtSearch;
        private ComboBox cmbCategoryFilter;
        private ComboBox cmbDateFilter;
        private ComboBox cmbSort;

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}
