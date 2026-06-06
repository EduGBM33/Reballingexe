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
    public class DServicio
    {

        DataTable dt;
        SqlDataAdapter da;
        SqlConnection SqlCon;

        private int _IdServicio;

        public int IdServicio
        {
            get { return _IdServicio; }
            set { _IdServicio = value; }
        }
        private int _IdEquipos;

        public int IdEquipos
        {
            get { return _IdEquipos; }
            set { _IdEquipos = value; }
        }
        private decimal _Costo;

        public decimal Costo
        {
        get { return _Costo; }
        set { _Costo = value; }
        }

        
        private string _Descripcion;

        public string Descripcion
        {
            get { return _Descripcion; }
            set { _Descripcion = value; }
        }

        private string _textobuscar;

        public string Textobuscar
        {
            get { return _textobuscar; }
            set { _textobuscar = value; }
        }

        private string _BuscarID;

        public string BuscarID
        {
            get { return _BuscarID; }
            set { _BuscarID = value; }
        }

        Conexion con = new Conexion();

        public DServicio() 
        { 
        
        }

        public DServicio(int idservicio, int idequipo, decimal costo, string descripcion) 
        {

            this.Costo = costo;
            this.Descripcion = descripcion;
            this.IdEquipos = idequipo;
        
        }

         

        public string Insertar(DServicio Servicio)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();

            string cad = con.ConnectionString();
            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spInsertarServicio", SqlCon);

            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Equipo", Servicio.IdEquipos);
            SqlCmd.Parameters.AddWithValue("@Descripcion", Servicio.Descripcion);
            SqlCmd.Parameters.AddWithValue("@Costo", Servicio.Costo);


            try
            {
                SqlCmd.ExecuteNonQuery();
                MessageBox.Show("SERVICIO REGISTRADO");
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

        public void MostrarServicio(DataGridView dgv)
        {
            SqlConnection SqlCon = new SqlConnection();

            con.open();
            string cad = con.ConnectionString();

            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            try
            {
                da = new SqlDataAdapter("select * from Servicio", SqlCon);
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

        public string Eliminar(DServicio servicios1)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();
            string cad = con.ConnectionString();

            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spEliminarServicio", SqlCon);
            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Servicio", servicios1.IdServicio);
            if (MessageBox.Show("El Servicio " + servicios1.IdServicio + " se eliminará", "Confirmación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    SqlCmd.ExecuteNonQuery();
                    MessageBox.Show("Se a ELIMINADO el registro");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Hay una Venta referente a este Servicio");

                }
                finally
                {
                    if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
                }
                return rpta;
            }

            return rpta;
        }

        public string Editar(DServicio servicios1)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();

            string cad = con.ConnectionString();
            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spActualizarServicio", SqlCon);

            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Servicio", servicios1.IdServicio);
            SqlCmd.Parameters.AddWithValue("@id_Equipo", servicios1.IdEquipos);
            SqlCmd.Parameters.AddWithValue("@Descripcion", servicios1.Descripcion);
            SqlCmd.Parameters.AddWithValue("@Costo", servicios1.Costo);



            try
            {
                SqlCmd.ExecuteNonQuery();
                MessageBox.Show("SERVICIO ACTUALIZADO");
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

        public DataTable BuscarNombreS(DServicio servicios1)
        {
            DataTable DtResultado = new DataTable("servicios1");
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Codigo
                con.open();
                string cad = con.ConnectionString();

                SqlCon.ConnectionString = cad/*Conexion.Cn*/;
                SqlCon.Open();

                //Establecemos el comando para llamat
                SqlCommand SqlCmd = new SqlCommand("spBuscarServiciosPorCliente", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlCmd.Parameters.AddWithValue("@nombreCliente", servicios1.Textobuscar);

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

        public DataTable BuscarEquipoS(DServicio servicios1)
        {
            DataTable DtResultado = new DataTable("servicios1");
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Codigo
                con.open();
                string cad = con.ConnectionString();

                SqlCon.ConnectionString = cad/*Conexion.Cn*/;
                SqlCon.Open();

                //Establecemos el comando para llamat
                SqlCommand SqlCmd = new SqlCommand("spBuscarServiciosPorIDEquipo", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlCmd.Parameters.AddWithValue("@idEquipo", servicios1.BuscarID);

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
