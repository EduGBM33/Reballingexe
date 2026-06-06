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
    public class DEquipos
    {
        DataTable dt;
        SqlDataAdapter da;
        SqlConnection SqlCon;

        private int _Idequipos;
        public int Idequipos
        {
            get { return _Idequipos; }
            set { _Idequipos = value; }

        }


        private int _IdCliente;

        public int IdCliente
        {
            get { return _IdCliente; }
            set { _IdCliente = value; }
        }

        private string _Tipo;

        public string Tipo
        {
        get { return _Tipo; }
        set { _Tipo = value; }
        }

        private string _Marca;

        public string Marca
        {
            get { return _Marca; }
            set { _Marca = value; }
        }
        private string _Modelo;

        public string Modelo
        {
            get { return _Modelo; }
            set { _Modelo = value; }
        }

        private string _NombreCliente;

        public string NombreCliente
        {
            get { return _NombreCliente; }
            set { _NombreCliente = value; }
        }

        private string _BuscarID;

        public string BuscarID
        {
            get { return _BuscarID; }
            set { _BuscarID = value; }
        }

        Conexion con = new Conexion();

        public DEquipos() 
        { 
        
        }

        public DEquipos(string tipo, string marca, string modelo, int idcliente) 
        {

            this.Tipo = tipo;
            this.Marca = marca;
            this.Modelo = modelo;
            this.IdCliente = idcliente;


        }

        public string Insertar(DEquipos Equipos)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();

            string cad = con.ConnectionString();
            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spInsertarEquipo", SqlCon);

            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@TipoEquipo", Equipos.Tipo);
            SqlCmd.Parameters.AddWithValue("@Marca", Equipos.Marca);
            SqlCmd.Parameters.AddWithValue("@Modelo", Equipos.Modelo);
            SqlCmd.Parameters.AddWithValue("@id_Cliente", Equipos.IdCliente);





            try
            {
                SqlCmd.ExecuteNonQuery();
                MessageBox.Show("Equipo REGISTRADO");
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

        public void MostrarEquipos(DataGridView dgv)
        {
            SqlConnection SqlCon = new SqlConnection();

            con.open();
            string cad = con.ConnectionString();

            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            try
            {
                da = new SqlDataAdapter("Select * from Equipo", SqlCon);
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

        public string Eliminar(DEquipos equipos1)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();
            string cad = con.ConnectionString();

            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spEliminarEquipo", SqlCon);
            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Equipo", equipos1.Idequipos);
            if (MessageBox.Show("El equipo " + equipos1.Idequipos + " se eliminará", "Confirmación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    SqlCmd.ExecuteNonQuery();
                    MessageBox.Show("Se a ELIMINADO el registro");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Hay un Diagnostico para este Equipo");
                   
                }
                finally
                {
                    if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
                }
                return rpta;
            }

            return rpta;
        }

        public string Editar(DEquipos equipos1)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();

            string cad = con.ConnectionString();
            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spActualizarEquipo", SqlCon);

            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Equipo", equipos1.Idequipos);
            SqlCmd.Parameters.AddWithValue("@TipoEquipo", equipos1.Tipo);
            SqlCmd.Parameters.AddWithValue("@Marca", equipos1.Marca);
            SqlCmd.Parameters.AddWithValue("@Modelo", equipos1.Modelo);
            SqlCmd.Parameters.AddWithValue("@id_Cliente", equipos1.IdCliente);



            try
            {
                SqlCmd.ExecuteNonQuery();
                MessageBox.Show("EQUIPO ACTUALIZADO");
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

        public DataTable BuscarNombre(DEquipos equipos1)
        {
            DataTable DtResultado = new DataTable("equipos1");
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Codigo
                con.open();
                string cad = con.ConnectionString();

                SqlCon.ConnectionString = cad/*Conexion.Cn*/;
                SqlCon.Open();

                //Establecemos el comando para llamat
                SqlCommand SqlCmd = new SqlCommand("spBuscarClienteYEquiposPorNombre", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlCmd.Parameters.AddWithValue("@nombreCliente", equipos1.NombreCliente);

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

        public DataTable BuscarEquipo(DEquipos equipos1)
        {
            DataTable DtResultado = new DataTable("equipos1");
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Codigo
                con.open();
                string cad = con.ConnectionString();

                SqlCon.ConnectionString = cad/*Conexion.Cn*/;
                SqlCon.Open();

                //Establecemos el comando para llamat
                SqlCommand SqlCmd = new SqlCommand("spBuscarEquipoPorID", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlCmd.Parameters.AddWithValue("@idEquipo", equipos1.BuscarID);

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
