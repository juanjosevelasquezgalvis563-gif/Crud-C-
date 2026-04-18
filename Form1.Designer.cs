namespace RepasoForm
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
            lbl1Usuario = new Label();
            lbl2Password = new Label();
            txtUsuario = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnRegistrar = new Button();
            SuspendLayout();
            // 
            // lbl1Usuario
            // 
            lbl1Usuario.AutoSize = true;
            lbl1Usuario.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl1Usuario.Location = new Point(38, 53);
            lbl1Usuario.Name = "lbl1Usuario";
            lbl1Usuario.Size = new Size(67, 20);
            lbl1Usuario.TabIndex = 0;
            lbl1Usuario.Text = "Usuario";
            // 
            // lbl2Password
            // 
            lbl2Password.AutoSize = true;
            lbl2Password.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl2Password.Location = new Point(38, 110);
            lbl2Password.Name = "lbl2Password";
            lbl2Password.Size = new Size(95, 20);
            lbl2Password.TabIndex = 1;
            lbl2Password.Text = "Contraseña";
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(120, 53);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(153, 27);
            txtUsuario.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(139, 107);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(148, 27);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.DeepSkyBlue;
            btnLogin.Location = new Point(38, 164);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(124, 36);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Iniciar Sesion";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.Lime;
            btnRegistrar.Location = new Point(38, 226);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(124, 36);
            btnRegistrar.TabIndex = 5;
            btnRegistrar.Text = "Registrase";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(800, 382);
            Controls.Add(btnRegistrar);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUsuario);
            Controls.Add(lbl2Password);
            Controls.Add(lbl1Usuario);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl1Usuario;
        private Label lbl2Password;
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegistrar;
    }
}
