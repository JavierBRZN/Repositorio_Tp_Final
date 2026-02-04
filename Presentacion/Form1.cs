using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class frmArticulos : Form
    {
        public frmArticulos()
        {
            InitializeComponent();
        }

        
        private void DgvArticulos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        
        {
            ConexionBaseDeDatos conexion = new ConexionBaseDeDatos();
            DgvArticulos.DataSource = conexion.Listar();

        }
    }
}
