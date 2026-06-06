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
    public partial class FormAdmin : Form
    {
        private InicioSesion inicioSesionForm;
        NEquipos dEquipo = new NEquipos();
        NClientes dCliente = new NClientes();
        NDiagnostico dDiagnostico = new NDiagnostico();
        NServicio dServicio = new NServicio();
        NVentas dVentas = new NVentas();

        Conexion con = new Conexion();

        public FormAdmin()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {

            nudIdEquipo.Value = 0;
            txtTipo.Text = "";
            txtModelo.Text = string.Empty;
            txtMarca.Text = string.Empty;
            nudIdCliente.Value = 0;
            
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            bool Resultado;
            int idcln;

            DEquipos equipos = new DEquipos();


            equipos.Tipo = txtTipo.Text;
            equipos.Marca = txtMarca.Text;
            equipos.Modelo = txtModelo.Text;
            idcln = Convert.ToInt32(nudIdCliente.Value);
            
            equipos.IdCliente = idcln;



            Resultado = dEquipo.ValidarDatos(equipos);

            if (Resultado == false)
            {
                return;
            }

            MessageBox.Show("Todo Bien se procedera a Almacenar los Datos");

            dEquipo.Insertar(txtTipo.Text, txtMarca.Text, txtModelo.Text,idcln);

            equipos.MostrarEquipos(dgv1);

        }

        private void btnCadena_Click(object sender, EventArgs e)
        {
            MessageBox.Show("La cadena de conexión es: " + con.ConnectionString());
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            con.open();
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            con.Close(); 
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DEquipos equipos = new DEquipos();
            equipos.MostrarEquipos(dgv1);

            DClientes clientes = new DClientes();
            clientes.MostrarClientes(dgv2);

            DDiagnostico diagnostico = new DDiagnostico();
            diagnostico.MostrarDiagnostico(dgv3);

            DServicio servicio = new DServicio();
            servicio.MostrarServicio(dgv4);

            DVentas ventas = new DVentas();
            ventas.MostrarVenta(dgv5);

            
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int idequ;

            DEquipos equipos = new DEquipos();
            idequ = Convert.ToInt32(nudIdEquipo.Value);

            dEquipo.Eliminar(idequ);

            equipos.MostrarEquipos(dgv1);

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
            

            dEquipo.Editar(idequ, txtTipo.Text, txtMarca.Text, txtModelo.Text, idcln);

            equipos.MostrarEquipos(dgv1);

            nudIdEquipo.Value = 0;
            txtTipo.Text = "";
            txtModelo.Text = string.Empty;
            txtMarca.Text = string.Empty;
            nudIdCliente.Value = 0;
        }

        private void txtBuscarCLE_TextChanged(object sender, EventArgs e)
        {
            DEquipos equipos = new DEquipos();
            if (txtBuscarCLE.Text != "")
            {
                equipos.NombreCliente = txtBuscarCLE.Text;
                DataTable dt = new DataTable();
                dt = equipos.BuscarNombre(equipos);
                dgv1.DataSource = dt;
            }

            else
            {
                equipos.MostrarEquipos(dgv1);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            bool Resultado;
            DClientes clientes = new DClientes();

            clientes.IdUsuario = txtIdUsuario.Text;
            clientes.Nombre = txtNombreC.Text;
            clientes.Direccion = txtDireccion.Text;
            clientes.Telefono = txtTelefono.Text;

            Resultado = dCliente.ValidarDatos(clientes);

            if (Resultado == false)
            {
                return;
            }

            MessageBox.Show("Todo Bien se procedera a Almacenar los Datos");

            dCliente.Insertar(txtIdUsuario.Text, txtNombreC.Text, txtDireccion.Text, txtTelefono.Text);
            
            clientes.MostrarClientes(dgv2);
            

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

        private void btnNuevoC_Click(object sender, EventArgs e)
        {
            nudIdCln.Value = 0;
            txtNombreC.Text = "";
            txtDireccion.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            txtIdUsuario.Text = string.Empty;
        }

        private void Diagnostico_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardarD_Click(object sender, EventArgs e)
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


            diagnostico.MostrarDiagnostico(dgv3);

        }

        private void txtFecha_TextChanged(object sender, EventArgs e)
        {
            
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

        private void btnGuardarV_Click(object sender, EventArgs e)
        {
            bool Resultado;
            int idserv;
            int iddiag;
            DateTime fechavent;

            DVentas ventas = new DVentas();


            fechavent = dtpV.Value.Date;
            ventas.Fecha = fechavent;
            //ventas.Fecha = Convert.ToDateTime (txtFechaV.Text);
            iddiag = Convert.ToInt32(nudDiagnosV.Value);
            idserv = Convert.ToInt32(nudIdSerV.Value);

            ventas.IdServicio = idserv;
            ventas.IdDiagnostico = iddiag;



            Resultado = dVentas.ValidarDatos(ventas);

            if (Resultado == false)
            {
                return;
            }

            MessageBox.Show("Todo Bien se procedera a Almacenar los Datos");

            dVentas.Insertar(iddiag, idserv, fechavent);

            ventas.MostrarVenta(dgv5);

        }

        private void tabVenta_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminarC_Click(object sender, EventArgs e)
        {
            int idcln;

            DClientes clientes = new DClientes();
            idcln = Convert.ToInt32(nudIdCln.Value);

            dCliente.Eliminar(idcln);

            clientes.MostrarClientes(dgv2);
        }

        private void button7_Click(object sender, EventArgs e)
        {

            int iddig;

            DDiagnostico diagnosticos = new DDiagnostico();
            iddig = Convert.ToInt32(nudIdDiag.Value);

            dDiagnostico.Eliminar(iddig);

            diagnosticos.MostrarDiagnostico(dgv3);
           
        }

        private void btnEliminarS_Click(object sender, EventArgs e)
        {

            int idserv;

            DServicio servicios = new DServicio();
            idserv = Convert.ToInt32(nudId_Serv.Value);

            dServicio.Eliminar(idserv);

            servicios.MostrarServicio(dgv4);

        }

        private void btnEliminarV_Click(object sender, EventArgs e)
        {

            int idvent;

            DVentas ventas = new DVentas();
            idvent = Convert.ToInt32(nudIdVenta.Value);

            dVentas.Eliminar(idvent);

            ventas.MostrarVenta(dgv5);

        }

        private void btnActualizarC_Click(object sender, EventArgs e)
        {
            nudIdCln.Enabled = true;
            bool Resultado;
            DClientes clientes = new DClientes();

            //Se envian LostFocus datos actualizados 

            int idcln;
            idcln = Convert.ToInt32(nudIdCln.Value);

            Resultado = dCliente.ValidarDatos(clientes);

            if (Resultado == false)
            {
                return;
            }
            

            dCliente.Editar(idcln, txtIdUsuario.Text, txtNombreC.Text, txtDireccion.Text, txtTelefono.Text);

            clientes.MostrarClientes(dgv2);

            nudIdCln.Value = 0;
            txtNombreC.Text = "";
            txtDireccion.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            txtIdUsuario.Text = string.Empty;
            
        }

        private void btnActualizarD_Click(object sender, EventArgs e)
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


            diagnosticos.MostrarDiagnostico(dgv3);

            nudIdDiag.Value = 0;
            nudIdEquipoD.Value = 0;
            txtFecha.Text = "";
            txtEstatus.Text = string.Empty;
            txtObserv.Text = string.Empty;
           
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

        private void btnActualizarV_Click(object sender, EventArgs e)
        {

            nudIdVenta.Enabled = true;
            nudIdSerV.Enabled = true;
            nudDiagnosV.Enabled = true;
            bool Resultado;
            DVentas ventas = new DVentas();
            //Se envian LostFocus datos actualizados 

            int idserv, iddiag, idvent;

            DateTime fechavent;

            fechavent = dtpV.Value.Date;
            ventas.Fecha = fechavent;
            idvent = Convert.ToInt32(nudIdVenta.Value);
            idserv = Convert.ToInt32(nudIdSerV.Value);
            iddiag = Convert.ToInt32(nudDiagnosV.Value);
            //ventas.Fecha = Convert.ToDateTime(txtFechaV.Text);

            Resultado = dVentas.ValidarDatos(ventas);


            if (Resultado == false)
            {
                return;
            }
            
            dVentas.Editar(idvent, iddiag, idserv, fechavent);

            ventas.MostrarVenta(dgv5);



            nudIdSerV.Value = 0;
            nudDiagnosV.Value = 0;
            nudIdVenta.Value = 0;
            txtFechaV.Text = "";
            

        }

        private void btnNuevoD_Click(object sender, EventArgs e)
        {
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

        private void btnNuevoV_Click(object sender, EventArgs e)
        {
            nudIdSerV.Value = 0;
            nudDiagnosV.Value = 0;
            nudIdVenta.Value = 0;
            txtFechaV.Text = "";
            
        }

        private void dgv3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int fila = dgv3.CurrentCell.RowIndex;
            string idequ, iddiag, fechad;

            idequ = dgv3[1, fila].Value.ToString();
            nudIdEquipoD.Value = Convert.ToInt32(idequ);
            iddiag = dgv3[0, fila].Value.ToString();
            nudIdDiag.Value = Convert.ToInt32(iddiag);
            //txtFecha.Text = dgv3[2, fila].Value.ToString();
            fechad = dgv3[2, fila].Value.ToString();
            dtpD.Value = Convert.ToDateTime(fechad);
            txtEstatus.Text = dgv3[3, fila].Value.ToString();
            txtObserv.Text = dgv3[4, fila].Value.ToString();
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

        private void dgv2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int fila = dgv2.CurrentCell.RowIndex;
            string idcln;

            idcln = dgv2[0, fila].Value.ToString();
            nudIdCln.Value = Convert.ToInt64(idcln);
            txtNombreC.Text = dgv2[1, fila].Value.ToString();
            txtDireccion.Text = dgv2[2, fila].Value.ToString();
            txtTelefono.Text = dgv2[3, fila].Value.ToString();
            txtIdUsuario.Text = dgv2[4, fila].Value.ToString();
            
        }

        private void dgv5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            int fila = dgv5.CurrentCell.RowIndex;
            string idvent, idserv, iddiag, fechav;

            idvent = dgv5[0, fila].Value.ToString();
            nudIdVenta.Value = Convert.ToInt64(idvent);
            //txtFechaV.Text = dgv5[3, fila].Value.ToString();
            idserv = dgv5[1, fila].Value.ToString();
            nudIdSerV.Value = Convert.ToInt64(idserv);
            iddiag = dgv5[2, fila].Value.ToString();
            nudDiagnosV.Value = Convert.ToInt32(iddiag);
            fechav = dgv3[2, fila].Value.ToString();
            dtpV.Value = Convert.ToDateTime(fechav);

        }

        private void txtNombreB_TextChanged(object sender, EventArgs e)
        {
            DClientes clientes = new DClientes();
            if (txtNombreB.Text != "")
            {
                clientes.Textobuscar = txtNombreB.Text;
                
                DataTable dt = new DataTable();
                dt = clientes.BuscarNombre(clientes);
                dgv2.DataSource = dt;
            }

            else
            {
                clientes.MostrarClientes(dgv2);
                
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            DDiagnostico diagnostico = new DDiagnostico();
            if (textBox1.Text !="")
            {
                diagnostico.Textobuscar = textBox1.Text;

                DataTable dt = new DataTable();
                dt = diagnostico.BuscarNombreD(diagnostico);
                dgv3.DataSource = dt;
            }

            else
            {
                diagnostico.MostrarDiagnostico(dgv3);
            }

        }

        private void txtBuscarS_TextChanged(object sender, EventArgs e)
        {
            DServicio servicio = new DServicio();
            if (txtBuscarS.Text !="")
            {
                servicio.Textobuscar = txtBuscarS.Text;
                DataTable dt = new DataTable();
                dt = servicio.BuscarNombreS(servicio);
                dgv4.DataSource = dt;
            }

            else
            {
                servicio.MostrarServicio(dgv4);
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            DVentas ventas = new DVentas();
            if (textBox3.Text !="")
            {
                ventas.Textobuscar = textBox3.Text;
                DataTable dt = new DataTable();
                dt = ventas.BuscarNombreV(ventas);
                dgv5.DataSource = dt;
            }

            else
            {
                ventas.MostrarVenta(dgv5);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {

            this.Close();
            if (inicioSesionForm == null || inicioSesionForm.IsDisposed)
            {
                inicioSesionForm = new InicioSesion();
            }

            inicioSesionForm.Show();

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            RServicio SerR = new RServicio();
            SerR.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RCliente ClnR = new RCliente();
            ClnR.ShowDialog();
        }
    }
}
