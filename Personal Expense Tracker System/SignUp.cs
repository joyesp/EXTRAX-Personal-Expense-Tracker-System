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

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Please complete all fields.",
                    "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != textBox4.Text)
            {
                MessageBox.Show("Passwords do not match.",
                    "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
