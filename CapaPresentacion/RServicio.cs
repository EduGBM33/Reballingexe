using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class RServicio : Form
    {
        public RServicio()
        {
            InitializeComponent();
        }

        private void RServicio_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'DataSet1.Servicio' Puede moverla o quitarla según sea necesario.
            this.ServicioTableAdapter.Fill(this.DataSet1.Servicio);

            this.reportViewer1.RefreshReport();
        }
    }
}
