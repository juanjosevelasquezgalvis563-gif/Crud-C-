namespace RepasoForm
{
    partial class Form2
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
            dataGridView1 = new DataGridView();
            lbl6Id = new Label();
            lbl7Total = new Label();
            cmbUsuario = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            txtId = new TextBox();
            txtTotal = new TextBox();
            btnAgregar = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnTotalGeneral = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 188);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(763, 230);
            dataGridView1.TabIndex = 0;
            // 
            // lbl6Id
            // 
            lbl6Id.AutoSize = true;
            lbl6Id.Location = new Point(12, 21);
            lbl6Id.Name = "lbl6Id";
            lbl6Id.Size = new Size(22, 20);
            lbl6Id.TabIndex = 1;
            lbl6Id.Text = "Id";
            // 
            // lbl7Total
            // 
            lbl7Total.AutoSize = true;
            lbl7Total.Location = new Point(12, 59);
            lbl7Total.Name = "lbl7Total";
            lbl7Total.Size = new Size(42, 20);
            lbl7Total.TabIndex = 2;
            lbl7Total.Text = "Total";
            // 
            // cmbUsuario
            // 
            cmbUsuario.FormattingEnabled = true;
            cmbUsuario.Location = new Point(12, 142);
            cmbUsuario.Name = "cmbUsuario";
            cmbUsuario.Size = new Size(151, 28);
            cmbUsuario.TabIndex = 3;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(15, 96);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 4;
            // 
            // txtId
            // 
            txtId.Location = new Point(43, 21);
            txtId.Name = "txtId";
            txtId.Size = new Size(125, 27);
            txtId.TabIndex = 5;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(60, 59);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(125, 27);
            txtTotal.TabIndex = 6;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = SystemColors.HotTrack;
            btnAgregar.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregar.Location = new Point(398, 12);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(118, 53);
            btnAgregar.TabIndex = 7;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(398, 71);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(118, 51);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = SystemColors.WindowFrame;
            btnActualizar.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnActualizar.Location = new Point(398, 132);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(118, 50);
            btnActualizar.TabIndex = 9;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
           
           
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTotalGeneral);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregar);
            Controls.Add(txtTotal);
            Controls.Add(txtId);
            Controls.Add(dateTimePicker1);
            Controls.Add(cmbUsuario);
            Controls.Add(lbl7Total);
            Controls.Add(lbl6Id);
            Controls.Add(dataGridView1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label lbl6Id;
        private Label lbl7Total;
        private ComboBox cmbUsuario;
        private DateTimePicker dateTimePicker1;
        private TextBox txtId;
        private TextBox txtTotal;
        private Button btnAgregar;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnTotalGeneral;
    }
}