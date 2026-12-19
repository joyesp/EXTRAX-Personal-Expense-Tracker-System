
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Personal_Expense_Tracker_System
{
    public partial class Form1 : Form
    {
        private Label lblCapsLock;

        public Form1()
        {
            InitializeComponent();

            txtPassword.UseSystemPasswordChar = true;

            // CAPS LOCK WARNING
            lblCapsLock = new Label();
            lblCapsLock.AutoSize = true;
            lblCapsLock.Text = "Caps Lock is ON";
            lblCapsLock.ForeColor = Color.DarkOrange;
            lblCapsLock.Font = new Font("Perpetua", 10F, FontStyle.Bold);
            lblCapsLock.Location = new Point(113, 402);
            lblCapsLock.Visible = false;
            Controls.Add(lblCapsLock);

            txtPassword.KeyDown += txtPassword_KeyDown;
            txtPassword.KeyUp += txtPassword_KeyUp;
            txtPassword.Enter += txtPassword_Enter;

            btnLogin.Click += btnLogin_Click;
            btnCancel.Click += btnCancel_Click;
            lnkSignUp.LinkClicked += lnkSignUp_LinkClicked;
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShow.Checked;
        }

        // LOGIN
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your email and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                if (!TrackerDataStore.ValidateLogin(
                    email, password, out string username))
                {
                    MessageBox.Show(
                        "Incorrect username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    txtPassword.Clear();
                    chkShow.Checked = false;
                    txtPassword.UseSystemPasswordChar = true;

                    UpdateCapsLockWarning();
                    txtPassword.Focus();

                    return;
                }

                // PASS THE EXISTING LOGIN FORM TO DASHBOARD
                PersonalExpenseTracker trackerForm =
                    new PersonalExpenseTracker(username, this);

                trackerForm.FormClosed += (s, args) =>
                {
                    if (!this.IsDisposed)
                    {
                        this.Show();
                        this.Activate();
                    }
                };

                this.Hide();
                trackerForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to read the saved account data.\n" + ex.Message,
                    "Storage Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CLEAR LOGIN FIELDS
        public void ClearLoginFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();

            chkShow.Checked = false;
            txtPassword.UseSystemPasswordChar = true;

            UpdateCapsLockWarning();

            txtUsername.Focus();
        }

        // CANCEL
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearLoginFields();
        }

        // CAPS LOCK EVENTS
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            UpdateCapsLockWarning();
        }

        private void txtPassword_KeyUp(object sender, KeyEventArgs e)
        {
            UpdateCapsLockWarning();
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            UpdateCapsLockWarning();
        }

        private void UpdateCapsLockWarning()
        {
            if (lblCapsLock != null)
            {
                lblCapsLock.Visible =
                    Control.IsKeyLocked(Keys.CapsLock);
            }
        }

        // SIGN UP
        private void lnkSignUp_LinkClicked(
            object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignUp signUpForm = new SignUp();

            signUpForm.FormClosed += (s, args) =>
            {
                if (!this.IsDisposed)
                {
                    this.Show();
                    this.Activate();
                }
            };

            this.Hide();
            signUpForm.Show();
        }
    }
}
