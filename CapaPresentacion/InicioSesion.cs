using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using CapaNegocio;

using System.Net;

namespace CapaPresentacion
{
    public partial class InicioSesion : Form
    {
        public InicioSesion()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DUsuario du = new DUsuario();
            NUsuario nu = new NUsuario();

            if (txtUsuario.Text != String.Empty && txtContraseña.Text!=String.Empty)
            {
                DataTable dt = new DataTable();
                du.set_Usuario(txtUsuario.Text);
                du.set_Contraseña(txtContraseña.Text);
                dt = nu.Validar_Usuario(du);

                if (dt.Rows.Count!=0)
                {
                    String nivel;
                    nivel = Convert.ToString(dt.Rows[0]["Puesto"]);
                    if (nivel.Equals("Administrador"))
                    {
                        MessageBox.Show("Hola "+ txtUsuario.Text);
                        this.Hide();
                        FormAdmin fa = new FormAdmin();
                        fa.Show();
                        
                    }
                    else if (nivel.Equals("Tecnico"))
                    {
                        MessageBox.Show("Hola " + txtUsuario.Text);
                        this.Hide();
                        FormTec ft = new FormTec();
                        ft.Show();
                        
                    }
                    else
                    {
                        MessageBox.Show("Credenciales incorrectas. Inténtalo de nuevo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Credenciales incorrectas. Inténtalo de nuevo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Ingresa Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
