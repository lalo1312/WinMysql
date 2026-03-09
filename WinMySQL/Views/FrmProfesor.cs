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
    public partial class FrmProfesor : Form
    {
        bool updating = false;
        Datos dt = new Datos();
        public FrmProfesor()
        {
            InitializeComponent();
        }

        public FrmProfesor(int id, string nombre, string pApellido, string sApellido, string materia)
        {
            InitializeComponent();

            txtIdProfesor.Text = Convert.ToString(id);
            txtNombre.Text = nombre;
            txtpApellido.Text = pApellido;
            txtsApellido.Text = sApellido;
            txtMateria.Text = materia;
            updating = true;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (updating == false)
            {
                bool result = dt.ejecutarComando(
                        $"Insert into Profesores (idProfesores,Nombre,pApellido,sApellido,Materia) " +
                        $"values ({txtIdProfesor.Text},'{txtNombre.Text}','{txtpApellido.Text}','{txtsApellido.Text}','{txtMateria.Text}')");

                if (result)
                {
                    MessageBox.Show("Profesor agregado correctamente");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al agregar profesor");
                }
            }
            else
            {
                bool result = dt.ejecutarComando(
                    $"Update Profesores set Nombre='{txtNombre.Text}', " +
                    $"pApellido='{txtpApellido.Text}', " +
                    $"sApellido='{txtsApellido.Text}', " +
                    $"Materia='{txtMateria.Text}' " +
                    $"where idProfesores={txtIdProfesor.Text}");

                if (result)
                {
                    MessageBox.Show("Profesor actualizado correctamente");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al actualizar profesor");
                }
            }
        }
    }
} 
