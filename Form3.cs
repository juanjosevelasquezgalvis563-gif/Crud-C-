using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RepasoForm
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        string Encriptar(string texto)
        {
            return Convert.ToBase64String(
                System.Security.Cryptography.SHA1.Create()
                .ComputeHash(System.Text.Encoding.UTF8.GetBytes(texto))
            );
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            var ta = new DsCrudTableAdapters.UsuariosTableAdapter();
        }

        private void btnRegistrarr_Click(object sender, EventArgs e)
        {
            if(txtUsuariooo.Text == "" || txtEmailll.Text == "" || txtPasssworddd.Text == "")
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }
            var ta = new DsCrudTableAdapters.UsuariosTableAdapter();

            ta.Insert1(

                txtUsuariooo.Text,
                txtEmailll.Text,
                Encriptar(txtPasssworddd.Text)

                );
            MessageBox.Show("Usuario registrado exitosamente.");
            this.Close();
        }
    }
}
