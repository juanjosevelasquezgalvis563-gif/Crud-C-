namespace RepasoForm


{
    public partial class Form1 : Form
    {
        public Form1()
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

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var ta = new DsCrudTableAdapters.UsuariosTableAdapter();
            var table = ta.GetData();

            bool existe = false;

            foreach (System.Data.DataRow fila in table)
            {
                if (fila["Nombre"].ToString() == txtUsuario.Text &&
                     fila["Password"].ToString() == Encriptar(txtPassword.Text))
                {
                    existe = true;
                    break;
                }
            }
                if (existe)
                {
                    Form2 f2 = new Form2();
                    f2.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
        

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            f3.ShowDialog();
        }
    }
}
