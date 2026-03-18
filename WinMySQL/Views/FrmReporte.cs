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

    public partial class FrmReporte : Form
    {
        Datos datos = new Datos();
        public FrmReporte()
        {
            InitializeComponent();
        }

        private void FrmReporte_Load(object sender, EventArgs e)
        {
            datos.ejecutar("SELECT*FROM  ");
            bindingSourceMySQL.DataSource =   
        }
    }
}
