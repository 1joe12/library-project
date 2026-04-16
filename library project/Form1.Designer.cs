namespace library_project
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            blWelcome = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            button1 = new Button();
            button2 = new Button();
            panelMain = new Panel();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // blWelcome
            // 
            blWelcome.AutoSize = true;
            blWelcome.ForeColor = Color.DarkSlateGray;
            blWelcome.Location = new Point(187, 54);
            blWelcome.Name = "blWelcome";
            blWelcome.Size = new Size(106, 20);
            blWelcome.TabIndex = 0;
            blWelcome.Text = "Welcome Back";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(245, 240, 235);
            txtUsername.Location = new Point(147, 110);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(202, 27);
            txtUsername.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(147, 160);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(202, 27);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(90, 62, 43);
            button1.ForeColor = Color.White;
            button1.Location = new Point(89, 284);
            button1.Name = "button1";
            button1.Size = new Size(112, 35);
            button1.TabIndex = 3;
            button1.Text = "login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            button1.Paint += button1_Paint;
            // 
            // button2
            // 
            button2.Location = new Point(337, 284);
            button2.Name = "button2";
            button2.Size = new Size(103, 35);
            button2.TabIndex = 4;
            button2.Text = "Register";
            button2.UseVisualStyleBackColor = true;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.Controls.Add(button1);
            panelMain.Controls.Add(blWelcome);
            panelMain.Controls.Add(txtUsername);
            panelMain.Controls.Add(txtPassword);
            panelMain.Controls.Add(button2);
            panelMain.Location = new Point(149, 110);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(506, 349);
            panelMain.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(900, 700);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label blWelcome;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button button1;
        private Button button2;
        private Panel panelMain;
    }
}
