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
            pnlTitleBar.Margin = new Padding(4);
            pnlTitleBar.Name = "pnlTitleBar";
            pnlTitleBar.Size = new Size(1339, 45);
            pnlTitleBar.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Location = new Point(15, 41);
            panel2.Margin = new Padding(4);
            panel2.Name = "panel2";
            panel2.Size = new Size(400, 700);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.DarkBlue;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Font = new Font("Perpetua", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = SystemColors.Control;
            btnClose.Location = new Point(1281, 4);
            btnClose.Margin = new Padding(4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(40, 36);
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
            btnMinimize.Location = new Point(1200, 4);
            btnMinimize.Margin = new Padding(4);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(40, 36);
            btnMinimize.TabIndex = 1;
            btnMinimize.Text = "-";
            btnMinimize.UseVisualStyleBackColor = false;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Perpetua", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppTitle.ForeColor = SystemColors.Control;
            lblAppTitle.Location = new Point(15, 11);
            lblAppTitle.Margin = new Padding(4, 0, 4, 0);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(249, 25);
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
            panel3.Location = new Point(31, 70);
            panel3.Margin = new Padding(4);
            panel3.Name = "panel3";
            panel3.Size = new Size(399, 699);
            panel3.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.DarkViolet;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = SystemColors.Control;
            btnClear.Location = new Point(244, 601);
            btnClear.Margin = new Padding(4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(99, 52);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.Control;
            btnDelete.Location = new Point(136, 601);
            btnDelete.Margin = new Padding(4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(99, 52);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.Control;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(30, 601);
            btnUpdate.Margin = new Padding(4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(99, 52);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Gold;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Yu Gothic", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.ActiveCaptionText;
            btnAdd.Location = new Point(30, 534);
            btnAdd.Margin = new Padding(4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(312, 60);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "+ Add Expense";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.MidnightBlue;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.ForeColor = Color.WhiteSmoke;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(30, 356);
            cmbCategory.Margin = new Padding(4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(312, 33);
            cmbCategory.TabIndex = 2;
            // 
            // dtpDate
            // 
            dtpDate.CalendarFont = new Font("Tempus Sans ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDate.Location = new Point(30, 465);
            dtpDate.Margin = new Padding(4);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(312, 31);
            dtpDate.TabIndex = 2;
            dtpDate.VisualStylesMode = VisualStylesMode.Classic;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Yu Gothic", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.ForeColor = SystemColors.Control;
            lblDate.Location = new Point(30, 440);
            lblDate.Margin = new Padding(4, 0, 4, 0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(46, 21);
            lblDate.TabIndex = 8;
            lblDate.Text = "Date";
            lblDate.Click += label6_Click;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Yu Gothic", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategory.ForeColor = SystemColors.Control;
            lblCategory.Location = new Point(30, 331);
            lblCategory.Margin = new Padding(4, 0, 4, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(78, 21);
            lblCategory.TabIndex = 6;
            lblCategory.Text = "Category";
            // 
            // txtAmount
            // 
            txtAmount.BackColor = Color.MidnightBlue;
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAmount.ForeColor = Color.WhiteSmoke;
            txtAmount.Location = new Point(30, 254);
            txtAmount.Margin = new Padding(4);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(312, 31);
            txtAmount.TabIndex = 5;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Yu Gothic", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAmount.ForeColor = SystemColors.Control;
            lblAmount.Location = new Point(30, 229);
            lblAmount.Margin = new Padding(4, 0, 4, 0);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(101, 21);
            lblAmount.TabIndex = 4;
            lblAmount.Text = "Amount (₱)";
            // 
            // txtName
            // 
            txtName.BackColor = Color.MidnightBlue;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.ForeColor = Color.WhiteSmoke;
            txtName.Location = new Point(30, 150);
            txtName.Margin = new Padding(4);
            txtName.Name = "txtName";
            txtName.Size = new Size(312, 31);
            txtName.TabIndex = 2;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Yu Gothic", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = SystemColors.Control;
            lblName.Location = new Point(30, 125);
            lblName.Margin = new Padding(4, 0, 4, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(127, 21);
            lblName.TabIndex = 3;
            lblName.Text = "Expense Name";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSection.ForeColor = Color.Gold;
            lblSection.Location = new Point(68, 34);
            lblSection.Margin = new Padding(4, 0, 4, 0);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(242, 31);
            lblSection.TabIndex = 2;
            lblSection.Text = "EXPENSE DETAILS";
            lblSection.Click += lblSection_Click;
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
            lblExpenseRecords.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExpenseRecords.ForeColor = Color.DarkBlue;
            lblExpenseRecords.Location = new Point(469, 69);
            lblExpenseRecords.Margin = new Padding(4, 0, 4, 0);
            lblExpenseRecords.Name = "lblExpenseRecords";
            lblExpenseRecords.Size = new Size(235, 31);
            lblExpenseRecords.TabIndex = 11;
            lblExpenseRecords.Text = "SAVED EXPENSES";
            // 
            // lstExpenses
            // 
            lstExpenses.AccessibleName = "dgvExpenses";
            lstExpenses.BackColor = Color.Black;
            lstExpenses.Font = new Font("Yu Gothic Medium", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstExpenses.ForeColor = Color.WhiteSmoke;
            lstExpenses.Font = new Font("Tempus Sans ITC", 9F);
            lstExpenses.FormattingEnabled = true;
            lstExpenses.HorizontalScrollbar = true;
            lstExpenses.Location = new Point(469, 106);
            lstExpenses.Margin = new Padding(4);
            lstExpenses.Name = "lstExpenses";
            lstExpenses.Size = new Size(812, 526);
            lstExpenses.TabIndex = 12;
            // 
            // lblExpenseCount
            // 
            lblExpenseCount.AutoSize = true;
            lblExpenseCount.Font = new Font("Yu Gothic", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExpenseCount.ForeColor = Color.DarkBlue;
            lblExpenseCount.Location = new Point(469, 681);
            lblExpenseCount.Margin = new Padding(4, 0, 4, 0);
            lblExpenseCount.Name = "lblExpenseCount";
            lblExpenseCount.Size = new Size(200, 29);
            lblExpenseCount.TabIndex = 13;
            lblExpenseCount.Text = "Total Expenses: 0";
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Yu Gothic", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalAmount.ForeColor = Color.DarkBlue;
            lblTotalAmount.Location = new Point(469, 719);
            lblTotalAmount.Margin = new Padding(4, 0, 4, 0);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(230, 29);
            lblTotalAmount.TabIndex = 14;
            lblTotalAmount.Text = "Total Amount: ₱0.00";
            // 
            // PersonalExpenseTracker
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1334, 800);
            Controls.Add(lblTotalAmount);
            Controls.Add(lblExpenseCount);
            Controls.Add(lstExpenses);
            Controls.Add(lblExpenseRecords);
            Controls.Add(button1);
            Controls.Add(panel3);
            Controls.Add(pnlTitleBar);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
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
