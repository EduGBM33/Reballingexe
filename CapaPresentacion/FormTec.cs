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
    public partial class FormTec : Form
    {
        private InicioSesion inicioSesionForm;

        NEquipos dEquipo = new NEquipos();
        NClientes dCliente = new NClientes();
        NDiagnostico dDiagnostico = new NDiagnostico();
        NServicio dServicio = new NServicio();
        NVentas dVentas = new NVentas();

        Conexion con = new Conexion();
        public FormTec()
        {
            InitializeComponent();
        }

        private void btnAct_Click(object sender, EventArgs e)
        {

            nudIdEquipo.Enabled = true;
            bool Resultado;
            DEquipos equipos = new DEquipos();

            //Se envian LostFocus datos actualizados 

            int idequ, idcln;

            idequ = Convert.ToInt32(nudIdEquipo.Value);
            idcln = Convert.ToInt32(nudIdCliente.Value);

            Resultado = dEquipo.ValidarDatos(equipos);

            if (Resultado == false)
            {
                return;
            }
            MessageBox.Show("Todo bien se procederá a Actualizar los Datos");

            dEquipo.Editar(idequ, txtTipo.Text, txtMarca.Text, txtModelo.Text, idcln);

            equipos.MostrarEquipos(dgv1);

            nudIdEquipo.Value = 0;
            txtTipo.Text = "";
            txtModelo.Text = string.Empty;
            txtMarca.Text = string.Empty;
            nudIdCliente.Value = 0;

        }

        private void btnNuevoC_Click(object sender, EventArgs e)
        {

            nudIdEquipo.Value = 0;
            txtTipo.Text = "";
            txtModelo.Text = string.Empty;
            txtMarca.Text = string.Empty;
            nudIdCliente.Value = 0;

        }

        private void FormTec_Load(object sender, EventArgs e)
        {

            DEquipos equipos = new DEquipos();
            equipos.MostrarEquipos(dgv1);

            DDiagnostico diagnostico = new DDiagnostico();
            diagnostico.MostrarDiagnostico(dgv2);

            DServicio servicio = new DServicio();
            servicio.MostrarServicio(dgv4);


        }

        

        private void dgv1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int fila = dgv1.CurrentCell.RowIndex;
            string idequ, idcln;

            idequ = dgv1[0, fila].Value.ToString();
            nudIdEquipo.Value = Convert.ToInt32(idequ);
            txtTipo.Text = dgv1[1, fila].Value.ToString();
            txtMarca.Text = dgv1[2, fila].Value.ToString();
            txtModelo.Text = dgv1[3, fila].Value.ToString();
            idcln = dgv1[4, fila].Value.ToString();
            nudIdCliente.Value = Convert.ToInt64(idcln);
        }

        private void dgv2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

            int fila = dgv2.CurrentCell.RowIndex;
            string idequ, iddiag, fechad;

            idequ = dgv2[1, fila].Value.ToString();
            nudIdEquipoD.Value = Convert.ToInt32(idequ);
            iddiag = dgv2[0, fila].Value.ToString();
            nudIdDiag.Value = Convert.ToInt32(iddiag);
            //txtFecha.Text = dgv2[2, fila].Value.ToString();
            fechad = dgv2[2, fila].Value.ToString();
            dtpD.Value = Convert.ToDateTime(fechad);
            txtEstatus.Text = dgv2[3, fila].Value.ToString();
            txtObserv.Text = dgv2[4, fila].Value.ToString();
            

        }

        private void dgv4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            int fila = dgv4.CurrentCell.RowIndex;
            string idequ, idserv;

            idserv = dgv4[0, fila].Value.ToString();
            nudId_Serv.Value = Convert.ToInt32(idserv);
            idequ = dgv4[1, fila].Value.ToString();
            nudIdEquipoS.Value = Convert.ToInt32(idequ);
            txtDescripServ.Text = dgv4[2, fila].Value.ToString();
            txtCosto.Text = dgv4[3, fila].Value.ToString();

        }

        private void button8_Click(object sender, EventArgs e)
        {

            bool Resultado;
            int idequi;
            DateTime fechaselec;

            DDiagnostico diagnostico = new DDiagnostico();

            fechaselec = dtpD.Value.Date;
            //diagnostico.Fecha = Convert.ToDateTime (txtFecha.Text);
            diagnostico.Estatus = txtEstatus.Text;
            diagnostico.Observa = txtObserv.Text;
            diagnostico.Fecha = fechaselec;
            idequi = Convert.ToInt32(nudIdEquipoD.Value);

            diagnostico.IdEquipos = idequi;



            Resultado = dDiagnostico.ValidarDatos(diagnostico);

            if (Resultado == false)
            {
                return;
            }

            MessageBox.Show("Todo Bien se procedera a Almacenar los Datos");

            //dDiagnostico.Insertar(idequi, Convert.ToDateTime(txtFecha.Text), txtEstatus.Text, txtObserv.Text);
            dDiagnostico.Insertar(idequi, fechaselec, txtEstatus.Text, txtObserv.Text);

            diagnostico.MostrarDiagnostico(dgv2);

        }

        private void Cerrar_Click(object sender, EventArgs e)
        {
            this.Close();
            if (inicioSesionForm == null || inicioSesionForm.IsDisposed)
            {
                inicioSesionForm = new InicioSesion();
            }

            inicioSesionForm.Show();
        }

        private void btnNuevoD_Click(object sender, EventArgs e)
        {
            nudIdDiag.Value = 0;
            nudIdEquipoD.Value = 0;
            txtFecha.Text = "";
            txtEstatus.Text = string.Empty;
            txtObserv.Text = string.Empty;
        }

       

        private void ActualizarD_Click(object sender, EventArgs e)
        {
            nudIdDiag.Enabled = true;
            bool Resultado;
            DDiagnostico diagnosticos = new DDiagnostico();

            //Se envian LostFocus datos actualizados 

            int iddiag, idequi;
            DateTime fechaselec;
            fechaselec = dtpD.Value.Date;
            iddiag = Convert.ToInt32(nudIdDiag.Value);
            idequi = Convert.ToInt32(nudIdEquipoD.Value);
            diagnosticos.Fecha = fechaselec;
            //diagnosticos.Fecha = Convert.ToDateTime(txtFecha.Text);

            Resultado = dDiagnostico.ValidarDatos(diagnosticos);


            if (Resultado == false)
            {
                return;
            }


            dDiagnostico.Editar(iddiag, idequi, fechaselec, txtEstatus.Text, txtObserv.Text);

            diagnosticos.MostrarDiagnostico(dgv2);

            nudIdDiag.Value = 0;
            nudIdEquipoD.Value = 0;
            txtFecha.Text = "";
            txtEstatus.Text = string.Empty;
            txtObserv.Text = string.Empty;
        }

        private void btnNuevoS_Click(object sender, EventArgs e)
        {
            nudId_Serv.Value = 0;
            nudIdEquipoS.Value = 0;
            txtCosto.Text = "";
            txtDescripServ.Text = string.Empty;
        }

        private void btnGuardarS_Click(object sender, EventArgs e)
        {
            bool Resultado;
            int idequi;
            decimal cost;

            DServicio servicio = new DServicio();

            idequi = Convert.ToInt32(nudIdEquipoS.Value);
            servicio.Descripcion = txtDescripServ.Text;
            cost = Convert.ToDecimal(txtCosto.Text);


            servicio.Costo = cost;
            servicio.IdEquipos = idequi;

            Resultado = dServicio.ValidarDatos(servicio);

            if (Resultado == false)
            {
                return;
            }

            MessageBox.Show("Todo Bien se procedera a Almacenar los Datos");

            dServicio.Insertar(idequi, txtDescripServ.Text, cost);


            servicio.MostrarServicio(dgv4);
        }

        private void btnActualizarS_Click(object sender, EventArgs e)
        {
            nudId_Serv.Enabled = true;
            nudIdEquipoS.Enabled = true;
            bool Resultado;
            DServicio servicios = new DServicio();

            //Se envian LostFocus datos actualizados 

            int idserv, idequi;
            decimal cost;
            idserv = Convert.ToInt32(nudId_Serv.Value);
            idequi = Convert.ToInt32(nudIdEquipoS.Value);
            cost = Convert.ToDecimal(txtCosto.Text);

            Resultado = dServicio.ValidarDatos(servicios);


            if (Resultado == false)
            {
                return;
            }
           

            dServicio.Editar(idserv, idequi, txtDescripServ.Text, cost);


            servicios.MostrarServicio(dgv4);

            nudId_Serv.Value = 0;
            nudIdEquipoS.Value = 0;
            txtCosto.Text = "";
            txtDescripServ.Text = string.Empty;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtBuscarEID_TextChanged(object sender, EventArgs e)
        {
            DEquipos equipos = new DEquipos();
            if (txtBuscarEID.Text !="")
            {
                equipos.BuscarID = txtBuscarEID.Text;
                DataTable dt = new DataTable();
                dt = equipos.BuscarEquipo(equipos);
                dgv1.DataSource = dt;
            }

            else
            {
                equipos.MostrarEquipos(dgv1);
            }
        }

        private void txtBuscarDID_TextChanged(object sender, EventArgs e)
        {
            DDiagnostico diagnosticos = new DDiagnostico();
            if (txtBuscarDID.Text !="")
            {
                diagnosticos.BuscarID = txtBuscarDID.Text;
                DataTable dt = new DataTable();
                dt = diagnosticos.BuscarEquipoD(diagnosticos);
                dgv2.DataSource = dt;
            }

            else
            {
                diagnosticos.MostrarDiagnostico(dgv2);
            }
        }

        private void txtBuscarSID_TextChanged(object sender, EventArgs e)
        {
            DServicio servicios = new DServicio();
            if (txtBuscarSID.Text !="")
            {
                servicios.BuscarID = txtBuscarSID.Text;
                DataTable dt = new DataTable();
                dt = servicios.BuscarEquipoS(servicios);
                dgv4.DataSource = dt;
            }

            else
            {
                servicios.MostrarServicio(dgv4);
            }
        }
    }
}
