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
    public partial class FrmAlumno : Form
    {
        
        bool updating = false;
        Datos dt = new Datos();
        public FrmAlumno()
        {
            InitializeComponent();
        }

        public FrmAlumno(int id, string nombre, string pApellido, string sApellido)
        {
            InitializeComponent();
           
            txtNumControl.Text = Convert.ToString(id);
            txtNombre.Text = nombre;
            txtPApellido.Text = pApellido;
            txtSApellido.Text = sApellido;
            updating = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (updating == false) 
            {
                bool result = dt.ejecutarComando($"Insert into Alumnos (NumControl,Nombre,pApellido,sApellido)"
                                                +$"values ('{txtNumControl.Text}','{txtNombre.Text}','{txtPApellido.Text}','{txtSApellido.Text}')");
                if (result)
                {
                    MessageBox.Show("Alumno agregado correctamente");
                    this.Close();
                }
                else 
                {
                    MessageBox.Show("Error al agregar Alumno");
                }
            }
        }
    }
}
