using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinMySQL.Clases;

namespace WinMySQL.Views
{
    public partial class FrmProfesores : Form
    {
        Datos datos = new Datos();
        DataSet dataSet;
        public FrmProfesores()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrmProfesor profesor = new FrmProfesor();
            profesor.ShowDialog();
        }

        private void FrmProfesores_Activated(object sender, EventArgs e)
        {
            try
            {
                dataSet = datos.ejecutar("Select * from Profesores");
                if (dataSet != null)
                {
                    dgvProfesores.DataSource = dataSet.Tables[0];
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int idProfesor = Convert.ToInt32(dgvProfesores.CurrentRow.Cells[0].Value);

            if (MessageBox.Show("Deseas eliminar al profesor " + dgvProfesores.CurrentRow.Cells[1].Value.ToString(),
                                "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bool E = datos.ejecutarComando($"Delete from Profesores where idProfesores={idProfesor}");

                if (E)
                {
                    MessageBox.Show("Registro Eliminado");
                }
                else
                {
                    MessageBox.Show("Error");
                }
            }
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int id = Convert.ToInt32(dgvProfesores.CurrentRow.Cells[0].Value);
            string nombre = dgvProfesores.CurrentRow.Cells[1].Value.ToString();
            string pApellido = dgvProfesores.CurrentRow.Cells[2].Value.ToString();
            string sApellido = dgvProfesores.CurrentRow.Cells[3].Value.ToString();
            string materia = dgvProfesores.CurrentRow.Cells[4].Value.ToString();

            FrmProfesor profesor = new FrmProfesor(id, nombre, pApellido, sApellido, materia);
            profesor.ShowDialog();
        }

        private void FrmProfesores_Load(object sender, EventArgs e)
        {

        }
    }
}
