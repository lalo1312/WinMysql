using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinMySQL.Clases;


using OfficeOpenXml;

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

        private void btnImportar_Click(object sender, EventArgs e)
        {
            String path;
            DialogResult dr = ofdExcel.ShowDialog();
            if (dr == DialogResult.OK)
            {
                path = ofdExcel.FileName;
                ExcelPackage.License.SetNonCommercialPersonal("Luis Mota"); //Libreria funcion no Comercial
                using (var package = new ExcelPackage(new FileInfo(path)))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = worksheet.Dimension.Columns;
                    DataTable dt = new DataTable();
                    for (int col = 1; col <= colCount; col++)
                    {
                        dt.Columns.Add(worksheet.Cells[1, col].Value.ToString());
                    }
                    for (int row = 2; row <= rowCount; row++)
                    {
                        DataRow drNew = dt.NewRow();
                        for (int col = 1; col <= colCount; col++)
                        {
                            drNew[col - 1] = worksheet.Cells[row, col].Value.ToString();
                        }
                        dt.Rows.Add(drNew);
                        String comando = $"Insert Into Alumnos(NumControl,Nombre," +
                           $"pApellido,sApellido) Values('{drNew.ItemArray[0]}','" +
                           $"{drNew.ItemArray[1]}','{drNew.ItemArray[2]}','" +
                           $"{drNew.ItemArray[3]}')";
                        datos.ejecutarComando(comando);
                    }

                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Busqueda();
        }

        private void Busqueda()
        {
            DataSet ds = datos.ejecutar($"Select nocontrol,nombre,paterno,materno From Alumnos" +
                $" Where nombre like '{txtAlumno.Text}%'");
            if (ds != null)
            {
                dgvAlumnos.DataSource = ds.Tables[0];
            }
        }

        private void FrmAlumnos_Load(object sender, EventArgs e)
        {
            Busqueda();
        }
    }
}
