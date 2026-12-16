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
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            button1 = new Button();
            lblExpenseRecords = new Label();
            lstExpenses = new ListBox();
            lblExpenseCount = new Label();
            lblTotalAmount = new Label();
            pnlTitleBar.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTitleBar
            // 
            pnlTitleBar.BackColor = Color.DarkBlue;
            pnlTitleBar.Controls.Add(panel2);
            pnlTitleBar.Controls.Add(btnClose);
            pnlTitleBar.Controls.Add(btnMinimize);
            pnlTitleBar.Controls.Add(lblAppTitle);
            pnlTitleBar.Location = new Point(0, 0);
            pnlTitleBar.Name = "pnlTitleBar";
            pnlTitleBar.Size = new Size(1071, 36);
            pnlTitleBar.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Location = new Point(12, 33);
            panel2.Name = "panel2";
            panel2.Size = new Size(320, 560);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.DarkBlue;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Font = new Font("Perpetua", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = SystemColors.Control;
            btnClose.Location = new Point(998, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(32, 29);
            btnClose.TabIndex = 2;
            btnClose.Text = "x";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // btnMinimize
            // 
            btnMinimize.BackColor = Color.DarkBlue;
            btnMinimize.FlatStyle = FlatStyle.Popup;
            btnMinimize.Font = new Font("Perpetua", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMinimize.ForeColor = SystemColors.Control;
            btnMinimize.Location = new Point(960, 3);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(32, 29);
            btnMinimize.TabIndex = 1;
            btnMinimize.Text = "-";
            btnMinimize.UseVisualStyleBackColor = false;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Perpetua", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppTitle.ForeColor = SystemColors.Control;
            lblAppTitle.Location = new Point(12, 9);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(203, 21);
            lblAppTitle.TabIndex = 1;
            lblAppTitle.Text = "Personal Expense Tracker";
            // 
            // panel3
            // 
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
            panel3.Location = new Point(25, 56);
            panel3.Name = "panel3";
            panel3.Size = new Size(320, 560);
            panel3.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Gold;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Tempus Sans ITC", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.ActiveCaptionText;
            btnAdd.Location = new Point(24, 427);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(250, 48);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "+ Add Expense";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.MidnightBlue;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(24, 285);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(250, 28);
            cmbCategory.TabIndex = 2;
            // 
            // dtpDate
            // 
            dtpDate.CalendarFont = new Font("Tempus Sans ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDate.Location = new Point(24, 372);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(250, 27);
            dtpDate.TabIndex = 2;
            dtpDate.VisualStylesMode = VisualStylesMode.Classic;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Tempus Sans ITC", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.ForeColor = SystemColors.Control;
            lblDate.Location = new Point(24, 352);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(38, 17);
            lblDate.TabIndex = 8;
            lblDate.Text = "Date";
            lblDate.Click += label6_Click;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Tempus Sans ITC", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategory.ForeColor = SystemColors.Control;
            lblCategory.Location = new Point(24, 265);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(67, 17);
            lblCategory.TabIndex = 6;
            lblCategory.Text = "Category";
            // 
            // txtAmount
            // 
            txtAmount.BackColor = Color.MidnightBlue;
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAmount.ForeColor = Color.WhiteSmoke;
            txtAmount.Location = new Point(24, 203);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(250, 27);
            txtAmount.TabIndex = 5;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Tempus Sans ITC", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAmount.ForeColor = SystemColors.Control;
            lblAmount.Location = new Point(24, 183);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(90, 17);
            lblAmount.TabIndex = 4;
            lblAmount.Text = "Amount (₱)";
            // 
            // txtName
            // 
            txtName.BackColor = Color.MidnightBlue;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.ForeColor = Color.WhiteSmoke;
            txtName.Location = new Point(24, 120);
            txtName.Name = "txtName";
            txtName.Size = new Size(250, 27);
            txtName.TabIndex = 2;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Tempus Sans ITC", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = SystemColors.Control;
            lblName.Location = new Point(24, 100);
            lblName.Name = "lblName";
            lblName.Size = new Size(100, 17);
            lblName.TabIndex = 3;
            lblName.Text = "Expense Name";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Tempus Sans ITC", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSection.ForeColor = Color.Gold;
            lblSection.Location = new Point(13, 18);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(141, 19);
            lblSection.TabIndex = 2;
            lblSection.Text = "EXPENSE DETAILS";
            // 
            // button1
            // 
            button1.Location = new Point(0, 0);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.Control;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Tempus Sans ITC", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(24, 481);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(79, 42);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Tempus Sans ITC", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.Control;
            btnDelete.Location = new Point(109, 481);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(79, 42);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.DarkBlue;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Tempus Sans ITC", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = SystemColors.Control;
            btnClear.Location = new Point(195, 481);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(79, 42);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // lblExpenseRecords
            lblExpenseRecords.AutoSize = true;
            lblExpenseRecords.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Bold);
            lblExpenseRecords.ForeColor = Color.DarkBlue;
            lblExpenseRecords.Location = new Point(375, 55);
            lblExpenseRecords.Name = "lblExpenseRecords";
            lblExpenseRecords.Size = new Size(190, 25);
            lblExpenseRecords.TabIndex = 11;
            lblExpenseRecords.Text = "SAVED EXPENSES";
            // lstExpenses
            lstExpenses.BackColor = Color.MidnightBlue;
            lstExpenses.ForeColor = Color.WhiteSmoke;
            lstExpenses.Font = new Font("Tempus Sans ITC", 9F);
            lstExpenses.FormattingEnabled = true;
            lstExpenses.HorizontalScrollbar = true;
            lstExpenses.ItemHeight = 20;
            lstExpenses.Location = new Point(375, 85);
            lstExpenses.Name = "lstExpenses";
            lstExpenses.Size = new Size(650, 444);
            lstExpenses.TabIndex = 12;
            // lblExpenseCount
            lblExpenseCount.AutoSize = true;
            lblExpenseCount.Font = new Font("Tempus Sans ITC", 9F, FontStyle.Bold);
            lblExpenseCount.ForeColor = Color.DarkBlue;
            lblExpenseCount.Location = new Point(375, 545);
            lblExpenseCount.Name = "lblExpenseCount";
            lblExpenseCount.Size = new Size(150, 20);
            lblExpenseCount.TabIndex = 13;
            lblExpenseCount.Text = "Total Expenses: 0";
            // lblTotalAmount
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Tempus Sans ITC", 9F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.DarkBlue;
            lblTotalAmount.Location = new Point(375, 575);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(160, 20);
            lblTotalAmount.TabIndex = 14;
            lblTotalAmount.Text = "Total Amount: ₱0.00";
            // 
            // PersonalExpenseTracker
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1067, 640);
            Controls.Add(lblTotalAmount);
            Controls.Add(lblExpenseCount);
            Controls.Add(lstExpenses);
            Controls.Add(lblExpenseRecords);
            Controls.Add(button1);
            Controls.Add(panel3);
            Controls.Add(pnlTitleBar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "PersonalExpenseTracker";
            Text = "PersonalExpenseTracker";
            Load += PersonalExpenseTracker_Load;
            pnlTitleBar.ResumeLayout(false);
            pnlTitleBar.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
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
        private Button button1;
        private Button btnDelete;
        private Button btnClear;
        private Label lblExpenseRecords;
        private ListBox lstExpenses;
        private Label lblExpenseCount;
        private Label lblTotalAmount;
    }
}
