using System.Net.Mail;

namespace Personal_Expense_Tracker_System
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
            textBox3.UseSystemPasswordChar = true;
            textBox4.UseSystemPasswordChar = true;

            button1.Click += button1_Click;
            button2.Click += button2_Click;
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
        }

        private void label4_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string email = textBox2.Text.Trim();
            string password = textBox3.Text;
            string confirmPassword = textBox4.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please complete all fields.",
                    "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Username must be 4-20 characters and use only letters, numbers, or underscores.
            if (username.Length < 4 || username.Length > 20 ||
                !username.All(character => char.IsLetterOrDigit(character) || character == '_'))
            {
                MessageBox.Show(
                    "Username must be 4-20 characters and contain only letters, numbers, and underscores.",
                    "Invalid Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            // Check that the email has a valid address format.
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.",
                    "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            // Password must contain at least 8 characters, an uppercase letter,
            // a lowercase letter, and a number.
            if (password.Length < 8 ||
                !password.Any(char.IsUpper) ||
                !password.Any(char.IsLower) ||
                !password.Any(char.IsDigit))
            {
                MessageBox.Show(
                    "Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, and one number.",
                    "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.",
                    "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

            try
            {
                bool registered = TrackerDataStore.Register(username, email, password, out string message);
                MessageBox.Show(message,
                    registered ? "Success" : "Registration Error",
                    MessageBoxButtons.OK,
                    registered ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                if (registered)
                    this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save the account.\n" + ex.Message,
                    "Storage Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidEmail(string email)
        {
            if (email.Contains(' ') || email.Count(character => character == '@') != 1)
                return false;

            try
            {
                MailAddress address = new MailAddress(email);
                string domain = email.Substring(email.LastIndexOf('@') + 1);

                return address.Address == email &&
                    domain.Contains('.') &&
                    !domain.StartsWith('.') &&
                    !domain.EndsWith('.') &&
                    !domain.Contains("..");
            }
            catch
            {
                return false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox1.Focus();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }
    }
}
