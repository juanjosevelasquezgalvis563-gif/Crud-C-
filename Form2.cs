using System;
using System.Windows.Forms;

namespace RepasoForm
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            Cargar();
            CargarUsuarios();
        }

        public void Cargar()
        {
            var ta = new DsCrudTableAdapters.ComprasTableAdapter();
            dataGridView1.DataSource = ta.GetData();
        }


        public void CargarUsuarios()
        {
            var ta = new DsCrudTableAdapters.UsuariosTableAdapter();

            cmbUsuario.DataSource = ta.GetData();
            cmbUsuario.DisplayMember = "NombreUsuario";
            cmbUsuario.ValueMember = "Id";
        }


        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text == "")
            {
                MessageBox.Show("Ingrese el total");
                return;
            }

            var ta = new DsCrudTableAdapters.ComprasTableAdapter();

            ta.Insert2(
                dateTimePicker1.Value.ToString("yyyy-MM-dd"),
                decimal.Parse(txtTotal.Text),
                (int)cmbUsuario.SelectedValue
            );

            Cargar();
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Seleccione un registro");
                return;
            }

            var ta = new DsCrudTableAdapters.ComprasTableAdapter();
            ta.Delete2(int.Parse(txtId.Text));

            Cargar();
        }


        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text == "")
            {
                MessageBox.Show("Ingrese el total");
                return;
            }

            var ta = new DsCrudTableAdapters.ComprasTableAdapter();

            ta.Update2(
                dateTimePicker1.Value.ToString("yyyy-MM-dd"),
                decimal.Parse(txtTotal.Text),
                (int)cmbUsuario.SelectedValue,
                int.Parse(txtId.Text)
            );

            Cargar();
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtId.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.CurrentRow.Cells[1].Value);
            txtTotal.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            cmbUsuario.SelectedValue = dataGridView1.CurrentRow.Cells[3].Value;
        }

    }
    }
