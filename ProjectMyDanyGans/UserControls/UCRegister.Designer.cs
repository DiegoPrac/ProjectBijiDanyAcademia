namespace ProjectMyDanyGans.UserControls
{
    partial class UCRegister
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
            panelRegisterCanvas = new Panel();
            linkLogin = new LinkLabel();
            txtAlamat = new TextBox();
            btnRegister = new Button();
            dtpTanggalLahir = new DateTimePicker();
            txtNoHP = new TextBox();
            txtRegPassword = new TextBox();
            txtRegUsername = new TextBox();
            panelRegisterCanvas.SuspendLayout();
            SuspendLayout();
            // 
            // panelRegisterCanvas
            // 
            panelRegisterCanvas.BackgroundImage = Properties.Resources.danysugik;
            panelRegisterCanvas.BackgroundImageLayout = ImageLayout.Zoom;
            panelRegisterCanvas.Controls.Add(linkLogin);
            panelRegisterCanvas.Controls.Add(txtAlamat);
            panelRegisterCanvas.Controls.Add(btnRegister);
            panelRegisterCanvas.Controls.Add(dtpTanggalLahir);
            panelRegisterCanvas.Controls.Add(txtNoHP);
            panelRegisterCanvas.Controls.Add(txtRegPassword);
            panelRegisterCanvas.Controls.Add(txtRegUsername);
            panelRegisterCanvas.Location = new Point(0, 0);
            panelRegisterCanvas.Name = "panelRegisterCanvas";
            panelRegisterCanvas.Size = new Size(1366, 768);
            panelRegisterCanvas.TabIndex = 0;
            // 
            // linkLogin
            // 
            linkLogin.AutoSize = true;
            linkLogin.Location = new Point(726, 598);
            linkLogin.Name = "linkLogin";
            linkLogin.Size = new Size(216, 25);
            linkLogin.TabIndex = 7;
            linkLogin.TabStop = true;
            linkLogin.Text = "Sudah punya akun? Login";
            linkLogin.LinkClicked += linkLogin_LinkClicked;
            // 
            // txtAlamat
            // 
            txtAlamat.BorderStyle = BorderStyle.FixedSingle;
            txtAlamat.Location = new Point(705, 379);
            txtAlamat.Multiline = true;
            txtAlamat.Name = "txtAlamat";
            txtAlamat.PlaceholderText = "Masukkan alamat";
            txtAlamat.Size = new Size(249, 31);
            txtAlamat.TabIndex = 6;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.ForestGreen;
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(705, 544);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(249, 40);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            // 
            // dtpTanggalLahir
            // 
            dtpTanggalLahir.Format = DateTimePickerFormat.Short;
            dtpTanggalLahir.Location = new Point(705, 498);
            dtpTanggalLahir.Name = "dtpTanggalLahir";
            dtpTanggalLahir.Size = new Size(249, 31);
            dtpTanggalLahir.TabIndex = 4;
            // 
            // txtNoHP
            // 
            txtNoHP.BorderStyle = BorderStyle.FixedSingle;
            txtNoHP.Location = new Point(705, 441);
            txtNoHP.Name = "txtNoHP";
            txtNoHP.PlaceholderText = "Masukkan nomor telepon";
            txtNoHP.Size = new Size(249, 31);
            txtNoHP.TabIndex = 3;
            // 
            // txtRegPassword
            // 
            txtRegPassword.BorderStyle = BorderStyle.FixedSingle;
            txtRegPassword.Location = new Point(705, 323);
            txtRegPassword.Name = "txtRegPassword";
            txtRegPassword.PlaceholderText = "Masukkan password";
            txtRegPassword.Size = new Size(249, 31);
            txtRegPassword.TabIndex = 1;
            txtRegPassword.UseSystemPasswordChar = true;
            // 
            // txtRegUsername
            // 
            txtRegUsername.BorderStyle = BorderStyle.FixedSingle;
            txtRegUsername.Location = new Point(705, 268);
            txtRegUsername.Name = "txtRegUsername";
            txtRegUsername.PlaceholderText = "Masukkan username";
            txtRegUsername.Size = new Size(249, 31);
            txtRegUsername.TabIndex = 0;
            // 
            // UCRegister
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            Controls.Add(panelRegisterCanvas);
            Name = "UCRegister";
            Size = new Size(1366, 768);
            panelRegisterCanvas.ResumeLayout(false);
            panelRegisterCanvas.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelRegisterCanvas;
        private TextBox txtRegUsername;
        private TextBox txtRegPassword;
        private TextBox txtNoHP;
        private DateTimePicker dtpTanggalLahir;
        private Button btnRegister;
        private LinkLabel linkLogin;
        private TextBox txtAlamat;
    }
}
