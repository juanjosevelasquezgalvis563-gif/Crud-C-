namespace RepasoForm
{
    partial class Form3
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
            lbl3Usuariooo = new Label();
            lbl4Email = new Label();
            lbl5Password = new Label();
            txtUsuariooo = new TextBox();
            txtEmailll = new TextBox();
            txtPasssworddd = new TextBox();
            btnRegistrarr = new Button();
            SuspendLayout();
            // 
            // lbl3Usuariooo
            // 
            lbl3Usuariooo.AutoSize = true;
            lbl3Usuariooo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl3Usuariooo.Location = new Point(22, 48);
            lbl3Usuariooo.Name = "lbl3Usuariooo";
            lbl3Usuariooo.Size = new Size(79, 28);
            lbl3Usuariooo.TabIndex = 0;
            lbl3Usuariooo.Text = "Usuario";
            // 
            // lbl4Email
            // 
            lbl4Email.AutoSize = true;
            lbl4Email.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl4Email.Location = new Point(22, 106);
            lbl4Email.Name = "lbl4Email";
            lbl4Email.Size = new Size(59, 28);
            lbl4Email.TabIndex = 1;
            lbl4Email.Text = "Email";
            // 
            // lbl5Password
            // 
            lbl5Password.AutoSize = true;
            lbl5Password.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl5Password.Location = new Point(22, 159);
            lbl5Password.Name = "lbl5Password";
            lbl5Password.Size = new Size(110, 28);
            lbl5Password.TabIndex = 2;
            lbl5Password.Text = "Contraseña";
            // 
            // txtUsuariooo
            // 
            txtUsuariooo.Location = new Point(112, 52);
            txtUsuariooo.Name = "txtUsuariooo";
            txtUsuariooo.Size = new Size(144, 27);
            txtUsuariooo.TabIndex = 3;
            // 
            // txtEmailll
            // 
            txtEmailll.Location = new Point(112, 110);
            txtEmailll.Name = "txtEmailll";
            txtEmailll.Size = new Size(178, 27);
            txtEmailll.TabIndex = 4;
            // 
            // txtPasssworddd
            // 
            txtPasssworddd.Location = new Point(138, 163);
            txtPasssworddd.Name = "txtPasssworddd";
            txtPasssworddd.Size = new Size(152, 27);
            txtPasssworddd.TabIndex = 5;
            txtPasssworddd.UseSystemPasswordChar = true;
            // 
            // btnRegistrarr
            // 
            btnRegistrarr.BackColor = SystemColors.MenuHighlight;
            btnRegistrarr.Location = new Point(27, 225);
            btnRegistrarr.Name = "btnRegistrarr";
            btnRegistrarr.Size = new Size(104, 42);
            btnRegistrarr.TabIndex = 6;
            btnRegistrarr.Text = "Registrarse";
            btnRegistrarr.UseVisualStyleBackColor = false;
            btnRegistrarr.Click += btnRegistrarr_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRegistrarr);
            Controls.Add(txtPasssworddd);
            Controls.Add(txtEmailll);
            Controls.Add(txtUsuariooo);
            Controls.Add(lbl5Password);
            Controls.Add(lbl4Email);
            Controls.Add(lbl3Usuariooo);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl3Usuariooo;
        private Label lbl4Email;
        private Label lbl5Password;
        private TextBox txtUsuariooo;
        private TextBox txtEmailll;
        private TextBox txtPasssworddd;
        private Button btnRegistrarr;
    }
}