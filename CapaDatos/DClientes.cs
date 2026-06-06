using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CapaNegocio
{
    public class DClientes
    {
        DataTable dt;
        SqlDataAdapter da;
        SqlConnection SqlCon;

        private int _IdCliente;

        public int IdCliente
        {
            get { return _IdCliente; }
            set { _IdCliente = value; }
        }

        private string _Nombre;

        public string Nombre
        {
            get { return _Nombre; }
            set { _Nombre = value; }
        }
        private string _Direccion;

        public string Direccion
        {
            get { return _Direccion; }
            set { _Direccion = value; }
        }
        private string _Telefono;

        public string Telefono
        {
            get { return _Telefono; }
            set { _Telefono = value; }
        }

        private string _IdUsuario;

        public string IdUsuario
        {
            get { return _IdUsuario; }
            set { _IdUsuario = value; }
        }

        private string _textobuscar;

        public string Textobuscar
        {
            get { return _textobuscar; }
            set { _textobuscar = value; }
        }

        Conexion con = new Conexion();

        public DClientes() 
        { 
        
        }

        public DClientes(string iduse, string nombre, string direccion, string telefono) 
        {

            
            this.IdUsuario = iduse;
            this.Nombre = nombre;
            this.Direccion = direccion;
            this.Telefono = telefono;
            
        
        }

        public string Insertar(DClientes Clientes)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();

            string cad = con.ConnectionString();
            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spInsertarCliente", SqlCon);

            SqlCmd.CommandType = CommandType.StoredProcedure;

            
            SqlCmd.Parameters.AddWithValue("@NombreCliente", Clientes.Nombre);
            SqlCmd.Parameters.AddWithValue("@DireccionCliente", Clientes.Direccion);
            SqlCmd.Parameters.AddWithValue("@TelefonoCliente", Clientes.Telefono);
            SqlCmd.Parameters.AddWithValue("@id_Usuario", Clientes.IdUsuario);

            





            try
            {
                SqlCmd.ExecuteNonQuery();
                MessageBox.Show("CLINETE REGISTRADO");
            }

            catch (SqlException ex)
            {

                MessageBox.Show(ex.ToString());

            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return rpta;

        }

        public void MostrarClientes(DataGridView dgv)
        {
            SqlConnection SqlCon = new SqlConnection();

            con.open();
            string cad = con.ConnectionString();

            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            try
            {
                da = new SqlDataAdapter("select * from Clientes", SqlCon);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo llenar al DataGridView" + ex.ToString());

            }

            SqlCon.Close();

        }

        public string Eliminar(DClientes clientes1)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();
            string cad = con.ConnectionString();

            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spEliminarCliente", SqlCon);
            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Cliente", clientes1.IdCliente);
            if (MessageBox.Show("El Cliente " + clientes1.IdCliente + " se eliminará", "Confirmación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    SqlCmd.ExecuteNonQuery();
                    MessageBox.Show("Se a ELIMINADO el registro");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Este Cliente tiene Equipos registrados");

                }
                finally
                {
                    if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
                }
                return rpta;
            }

            return rpta;
        }

        public string Editar(DClientes clientes1)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();

            string cad = con.ConnectionString();
            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spActualizarCliente", SqlCon);

            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Cliente", clientes1.IdCliente);
            SqlCmd.Parameters.AddWithValue("@NombreCliente", clientes1.Nombre);
            SqlCmd.Parameters.AddWithValue("@DireccionCliente", clientes1.Direccion);
            SqlCmd.Parameters.AddWithValue("@TelefonoCliente", clientes1.Telefono);
            SqlCmd.Parameters.AddWithValue("@id_Usuario", clientes1.IdUsuario);



            try
            {
                SqlCmd.ExecuteNonQuery();
                MessageBox.Show("CLIENTE ACTUALIZADO");
            }

            catch (SqlException ex)
            {

                MessageBox.Show(ex.ToString());
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return rpta;

        }

        public DataTable BuscarNombre(DClientes clientes1)
        {
            DataTable DtResultado = new DataTable("clientes1");
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Codigo
                con.open();
                string cad = con.ConnectionString();

                SqlCon.ConnectionString = cad/*Conexion.Cn*/;
                SqlCon.Open();

                //Establecemos el comando para llamat
                SqlCommand SqlCmd = new SqlCommand("spBuscarClientePorNombre", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlCmd.Parameters.AddWithValue("@textobuscar", clientes1.Textobuscar);

                SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                SqlDat.Fill(DtResultado);
            }
            catch (Exception ex)
            {
                DtResultado = null;
                MessageBox.Show(ex.ToString());
                throw;
            }
            return DtResultado;
        }
    }
}
