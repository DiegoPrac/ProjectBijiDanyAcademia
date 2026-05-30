namespace ProjectMyDanyGans
{
    partial class UCLogin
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelLoginCanvas = new Panel();
            linkRegister = new LinkLabel();
            btnLogin = new Button();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            panelLoginCanvas.SuspendLayout();
            SuspendLayout();
            // 
            // panelLoginCanvas
            // 
            panelLoginCanvas.BackgroundImage = Properties.Resources.Danysukis;
            panelLoginCanvas.BackgroundImageLayout = ImageLayout.Zoom;
            panelLoginCanvas.Controls.Add(linkRegister);
            panelLoginCanvas.Controls.Add(btnLogin);
            panelLoginCanvas.Controls.Add(txtPassword);
            panelLoginCanvas.Controls.Add(txtUsername);
            panelLoginCanvas.Location = new Point(0, 0);
            panelLoginCanvas.Name = "panelLoginCanvas";
            panelLoginCanvas.Size = new Size(1366, 768);
            panelLoginCanvas.TabIndex = 0;
            panelLoginCanvas.Paint += panelLoginCanvas_Paint;
            // 
            // linkRegister
            // 
            linkRegister.AutoSize = true;
            linkRegister.BackColor = Color.Transparent;
            linkRegister.LinkColor = Color.Blue;
            linkRegister.Location = new Point(718, 518);
            linkRegister.Name = "linkRegister";
            linkRegister.Size = new Size(234, 25);
            linkRegister.TabIndex = 3;
            linkRegister.TabStop = true;
            linkRegister.Text = "Belum punya akun? Register";
            linkRegister.LinkClicked += linkRegister_LinkClicked;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.ForestGreen;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(709, 466);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(249, 31);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(709, 415);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Masukkan password";
            txtPassword.Size = new Size(249, 31);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Location = new Point(709, 341);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Masukkan username";
            txtUsername.Size = new Size(249, 31);
            txtUsername.TabIndex = 0;
            // 
            // UCLogin
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            BackColor = Color.White;
            Controls.Add(panelLoginCanvas);
            Name = "UCLogin";
            Size = new Size(1366, 768);
            panelLoginCanvas.ResumeLayout(false);
            panelLoginCanvas.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLoginCanvas;
        private TextBox txtUsername;
        private Button btnLogin;
        private TextBox txtPassword;
        private LinkLabel linkRegister;
    }
}
