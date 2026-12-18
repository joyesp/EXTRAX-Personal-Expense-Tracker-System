namespace Personal_Expense_Tracker_System
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShow = new CheckBox();
            btnLogin = new Button();
            btnCancel = new Button();
            lblNoAccount = new Label();
            lnkSignUp = new LinkLabel();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.CausesValidation = false;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Gold;
            lblTitle.Location = new Point(103, 129);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(140, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Log In";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.BackColor = Color.Transparent;
            lblUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(113, 208);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(55, 23);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Email:";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(32, 40, 88);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.ForeColor = Color.White;
            txtUsername.Location = new Point(113, 234);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(494, 32);
            txtUsername.TabIndex = 2;
            txtUsername.TextChanged += textBox1_TextChanged;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Font = new Font("Segoe UI", 10.2F);
            lblPassword.Location = new Point(113, 286);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(84, 23);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(32, 40, 88);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.ForeColor = Color.White;
            txtPassword.Location = new Point(113, 312);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(494, 32);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShow
            // 
            chkShow.AutoSize = true;
            chkShow.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShow.Location = new Point(113, 374);
            chkShow.Name = "chkShow";
            chkShow.Size = new Size(134, 24);
            chkShow.TabIndex = 5;
            chkShow.Text = "Show password";
            chkShow.UseVisualStyleBackColor = true;
            chkShow.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(255, 214, 0);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.FromArgb(8, 11, 42);
            btnLogin.Location = new Point(337, 431);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(126, 39);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(32, 40, 88);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(481, 431);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(126, 39);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // lblNoAccount
            // 
            lblNoAccount.AutoSize = true;
            lblNoAccount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNoAccount.Location = new Point(103, 486);
            lblNoAccount.Name = "lblNoAccount";
            lblNoAccount.Size = new Size(163, 20);
            lblNoAccount.TabIndex = 8;
            lblNoAccount.Text = "Don't have an account?";
            // 
            // lnkSignUp
            // 
            lnkSignUp.ActiveLinkColor = Color.White;
            lnkSignUp.AutoSize = true;
            lnkSignUp.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnkSignUp.LinkColor = Color.FromArgb(255, 214, 0);
            lnkSignUp.Location = new Point(260, 486);
            lnkSignUp.Name = "lnkSignUp";
            lnkSignUp.Size = new Size(59, 20);
            lnkSignUp.TabIndex = 9;
            lnkSignUp.TabStop = true;
            lnkSignUp.Text = "Sign up";
            lnkSignUp.VisitedLinkColor = Color.FromArgb(255, 214, 0);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(8, 11, 42);
            ClientSize = new Size(732, 682);
            Controls.Add(lnkSignUp);
            Controls.Add(lblNoAccount);
            Controls.Add(btnCancel);
            Controls.Add(btnLogin);
            Controls.Add(chkShow);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblTitle);
            ForeColor = Color.White;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Log In";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShow;
        private Button btnLogin;
        private Button btnCancel;
        private Label lblNoAccount;
        private LinkLabel lnkSignUp;
    }
}
