namespace Personal_Expense_Tracker_System
{
    partial class SignUp
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            textBox3 = new TextBox();
            label5 = new Label();
            textBox4 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            linkLabel1 = new LinkLabel();
            label6 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Perpetua", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(105, 98);
            label1.Name = "label1";
            label1.Size = new Size(262, 42);
            label1.TabIndex = 2;
            label1.Text = "Create Account";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(115, 168);
            label2.Name = "label2";
            label2.Size = new Size(88, 23);
            label2.TabIndex = 3;
            label2.Text = "Username:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(115, 194);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(475, 27);
            textBox1.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(115, 245);
            label3.Name = "label3";
            label3.Size = new Size(57, 23);
            label3.TabIndex = 5;
            label3.Text = "Email:";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(115, 271);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(475, 27);
            textBox2.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(115, 321);
            label4.Name = "label4";
            label4.Size = new Size(83, 23);
            label4.TabIndex = 7;
            label4.Text = "Password:";
            label4.Click += label4_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(115, 347);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(475, 27);
            textBox3.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(115, 399);
            label5.Name = "label5";
            label5.Size = new Size(149, 23);
            label5.TabIndex = 9;
            label5.Text = "Confirm Password:";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(115, 425);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(475, 27);
            textBox4.TabIndex = 10;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.AppWorkspace;
            button1.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(332, 498);
            button1.Name = "button1";
            button1.Size = new Size(126, 39);
            button1.TabIndex = 11;
            button1.Text = "Register";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.AppWorkspace;
            button2.Font = new Font("Perpetua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(464, 498);
            button2.Name = "button2";
            button2.Size = new Size(126, 39);
            button2.TabIndex = 12;
            button2.Text = "Clear";
            button2.UseVisualStyleBackColor = false;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Perpetua", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLabel1.Location = new Point(263, 551);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(49, 20);
            linkLabel1.TabIndex = 13;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Log in";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Perpetua", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(105, 551);
            label6.Name = "label6";
            label6.Size = new Size(164, 20);
            label6.TabIndex = 14;
            label6.Text = "Already have an account?";
            // 
            // SignUp
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(732, 682);
            Controls.Add(label6);
            Controls.Add(linkLabel1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox4);
            Controls.Add(label5);
            Controls.Add(textBox3);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "SignUp";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SignUp";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private Label label3;
        private TextBox textBox2;
        private Label label4;
        private TextBox textBox3;
        private Label label5;
        private TextBox textBox4;
        private Button button1;
        private Button button2;
        private LinkLabel linkLabel1;
        private Label label6;
    }
}