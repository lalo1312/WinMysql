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
    public partial class FrmAlumnos : Form
    {
        Datos datos = new Datos();
        DataSet dataSet;
        public FrmAlumnos()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrmAlumno Alumno = new FrmAlumno();
            Alumno.ShowDialog();
        }

        private void FrmAlumnos_Activated(object sender, EventArgs e)
        {
            try
            {
                dataSet = datos.ejecutar("Select * from Alumnos");
                if (dataSet != null)
                {
                    dgvAlumnos.DataSource = dataSet.Tables[0];
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int numControl = Convert.ToInt32(dgvAlumnos.CurrentRow.Cells[0].Value);

            if (MessageBox.Show("Deseas eliminar al alumno " + dgvAlumnos.CurrentRow.Cells[1].Value.ToString(),
                                "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bool E = datos.ejecutarComando($"Delete from Alumnos where NumControl=" + $"{numControl}");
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

        private void dgvAlumnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvAlumnos_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int num = Convert.ToInt32(dgvAlumnos.CurrentRow.Cells[0].Value);
            string nombre = dgvAlumnos.CurrentRow.Cells[1].Value.ToString();
            string pApellido = dgvAlumnos.CurrentRow.Cells[2].Value.ToString();
            string sApellido = dgvAlumnos.CurrentRow.Cells[3].Value.ToString();

            FrmAlumno alumno = new FrmAlumno(num, nombre, pApellido, sApellido);
            alumno.ShowDialog();
        }
    }
}
