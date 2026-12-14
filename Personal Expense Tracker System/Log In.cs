namespace Personal_Expense_Tracker_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;

            btnLogin.Click += btnLogin_Click;
            btnCancel.Click += btnCancel_Click;
            lnkSignUp.LinkClicked += lnkSignUp_LinkClicked;
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your username and password.",
                    "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!TrackerDataStore.ValidateLogin(username, password))
                {
                    MessageBox.Show("Incorrect username or password.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                PersonalExpenseTracker trackerForm = new PersonalExpenseTracker(username);
                trackerForm.FormClosed += (s, args) => this.Show();
                this.Hide();
                trackerForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to read the saved account data.\n" + ex.Message,
                    "Storage Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            chkShow.Checked = false;
            txtUsername.Focus();
        }

        private void lnkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignUp signUpForm = new SignUp();
            signUpForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            signUpForm.Show();
        }
    }
}
