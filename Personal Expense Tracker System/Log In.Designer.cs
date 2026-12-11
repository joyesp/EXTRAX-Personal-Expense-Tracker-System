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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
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
            lblTitle.BackColor = Color.Lime;
            lblTitle.CausesValidation = false;
            lblTitle.Font = new Font("Perpetua", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ButtonFace;
            lblTitle.Location = new Point(28, 45);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(119, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Log In";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(38, 124);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(88, 23);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(38, 150);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(494, 27);
            txtUsername.TabIndex = 2;
            txtUsername.TextChanged += textBox1_TextChanged;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(38, 215);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(83, 23);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(38, 241);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(494, 27);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShow
            // 
            chkShow.AutoSize = true;
            chkShow.Font = new Font("Perpetua", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShow.Location = new Point(38, 290);
            chkShow.Name = "chkShow";
            chkShow.Size = new Size(133, 25);
            chkShow.TabIndex = 5;
            chkShow.Text = "Show password";
            chkShow.UseVisualStyleBackColor = true;
            chkShow.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.ControlDark;
            btnLogin.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(262, 347);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(126, 39);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = SystemColors.ControlDark;
            btnCancel.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(406, 347);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(126, 39);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // lblNoAccount
            // 
            lblNoAccount.AutoSize = true;
            lblNoAccount.Font = new Font("Perpetua", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNoAccount.Location = new Point(28, 402);
            lblNoAccount.Name = "lblNoAccount";
            lblNoAccount.Size = new Size(151, 20);
            lblNoAccount.TabIndex = 8;
            lblNoAccount.Text = "Don't have an account?";
            // 
            // lnkSignUp
            // 
            lnkSignUp.AutoSize = true;
            lnkSignUp.Font = new Font("Perpetua", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnkSignUp.Location = new Point(175, 402);
            lnkSignUp.Name = "lnkSignUp";
            lnkSignUp.Size = new Size(55, 20);
            lnkSignUp.TabIndex = 9;
            lnkSignUp.TabStop = true;
            lnkSignUp.Text = "Sign up";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(559, 458);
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
            Name = "Form1";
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
