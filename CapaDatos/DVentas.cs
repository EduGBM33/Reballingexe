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
    public class DVentas
    {

        DataTable dt;
        SqlDataAdapter da;
        SqlConnection SqlCon;

        private int _IdVenta;

        public int IdVenta
        {
            get { return _IdVenta; }
            set { _IdVenta = value; }
        }

        private DateTime _Fecha;

        public DateTime Fecha
        {
            get { return _Fecha; }
            set { _Fecha = value; }
        }
        
        private int _IdDiagnostico;

        public int IdDiagnostico
        {
            get { return _IdDiagnostico; }
            set { _IdDiagnostico = value; }
        }
        private int _IdServicio;

        public int IdServicio
        {
            get { return _IdServicio; }
            set { _IdServicio = value; }
        }

        private string _textobuscar;

        public string Textobuscar
        {
            get { return _textobuscar; }
            set { _textobuscar = value; }
        }
        

        Conexion con = new Conexion();

        public DVentas() 
        { 
        
        }

        public DVentas(int idventas, int iddiagnostico, int idservicio, DateTime fecha) 
        {

            this.IdDiagnostico = iddiagnostico;
            this.IdServicio = idservicio;
            this.Fecha = fecha;
        
        }

         

        public string Insertar(DVentas Ventas)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();

            string cad = con.ConnectionString();
            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spInsertarVenta", SqlCon);

            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Servicio", Ventas.IdServicio);
            SqlCmd.Parameters.AddWithValue("@id_Diagnostico", Ventas.IdDiagnostico);
            SqlCmd.Parameters.AddWithValue("@FechaVenta", Ventas.Fecha);
           





            try
            {
                SqlCmd.ExecuteNonQuery();
                MessageBox.Show("VENTA REGISTRADA");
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

        public void MostrarVenta(DataGridView dgv)
        {
            SqlConnection SqlCon = new SqlConnection();

            con.open();
            string cad = con.ConnectionString();

            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            try
            {
                da = new SqlDataAdapter("select * from Ventas", SqlCon);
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

        public string Eliminar(DVentas ventas1)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();
            string cad = con.ConnectionString();

            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spEliminarVenta", SqlCon);
            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Venta", ventas1.IdVenta);
            if (MessageBox.Show("La Venta " + ventas1.IdVenta + " se eliminará", "Confirmación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    SqlCmd.ExecuteNonQuery();
                    MessageBox.Show("Se a ELIMINADO el registro");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.ToString());
                    throw;
                }
            }

            return rpta;
        }

        public string Editar(DVentas ventas1)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();

            string cad = con.ConnectionString();
            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spActualizarVenta", SqlCon);

            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Venta", ventas1.IdVenta);
            SqlCmd.Parameters.AddWithValue("@id_Servicio", ventas1.IdServicio);
            SqlCmd.Parameters.AddWithValue("@id_Diagnostico", ventas1.IdDiagnostico);
            SqlCmd.Parameters.AddWithValue("@FechaVenta", ventas1.Fecha);



            try
            {
                SqlCmd.ExecuteNonQuery();
                MessageBox.Show("VENTA ACTUALIZADA");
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

        public DataTable BuscarNombreV(DVentas ventas1)
        {
            DataTable DtResultado = new DataTable("ventas1");
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Codigo
                con.open();
                string cad = con.ConnectionString();

                SqlCon.ConnectionString = cad/*Conexion.Cn*/;
                SqlCon.Open();

                //Establecemos el comando para llamat
                SqlCommand SqlCmd = new SqlCommand("spBuscarVentasPorCliente", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlCmd.Parameters.AddWithValue("@nombreCliente", ventas1.Textobuscar);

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
