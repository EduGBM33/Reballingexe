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
    public class DDiagnostico
    {
        DataTable dt;
        SqlDataAdapter da;
        SqlConnection SqlCon;

        private int _IdDiagnostico;

        public int IdDiagnostico
        {
            get { return _IdDiagnostico; }
            set { _IdDiagnostico = value; }
        }
        private int _IdEquipos;

        public int IdEquipos
        {
            get { return _IdEquipos; }
            set { _IdEquipos = value; }
        }
        private DateTime _Fecha;

        public DateTime Fecha
        {
            get { return _Fecha; }
            set { _Fecha = value; }
        }
        private string _Estatus;

        public string Estatus
        {
            get { return _Estatus; }
            set { _Estatus = value; }
        }
        private string _Observa;

        public string Observa
        {
            get { return _Observa; }
            set { _Observa = value; }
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

        public DDiagnostico() 
        { 
        
        }

        public DDiagnostico(int iddiagnostico, int idequipo, DateTime fecha, string estatus, string observa) 
        {

            this.Fecha = fecha;
            this.Estatus = estatus;
            this.Observa = observa;
            this.IdEquipos = idequipo;
        
        }

         

        public string Insertar(DDiagnostico Diagnostico)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();

            string cad = con.ConnectionString();
            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spInsertarDiagnostico", SqlCon);

            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Equipo", Diagnostico.IdEquipos);
            SqlCmd.Parameters.AddWithValue("@FechaDiagnostico", Diagnostico.Fecha);
            SqlCmd.Parameters.AddWithValue("@EstatusDiagnostico", Diagnostico.Estatus);
            SqlCmd.Parameters.AddWithValue("@Observaciones", Diagnostico.Observa);





            try
            {
                SqlCmd.ExecuteNonQuery();
                MessageBox.Show("DIAGNOSTICO REGISTRADO");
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

        public void MostrarDiagnostico(DataGridView dgv)
        {
            SqlConnection SqlCon = new SqlConnection();

            con.open();
            string cad = con.ConnectionString();

            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            try
            {
                da = new SqlDataAdapter("select * from Diagnostico", SqlCon);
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

        public string Eliminar(DDiagnostico diagnosticos1)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();
            string cad = con.ConnectionString();

            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spEliminarDiagnostico", SqlCon);
            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Diagnostico", diagnosticos1.IdDiagnostico);
            if (MessageBox.Show("El Diagnostico " + diagnosticos1.IdDiagnostico + " se eliminará", "Confirmación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    SqlCmd.ExecuteNonQuery();
                    MessageBox.Show("Se a ELIMINADO el registro");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Hay un Servicio referente al Diagnostico");

                }
                finally
                {
                    if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
                }
                return rpta;
            }

            return rpta;
        }

        public string Editar(DDiagnostico diagnosticos1)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();

            con.open();

            string cad = con.ConnectionString();
            SqlCon.ConnectionString = cad;
            SqlCon.Open();

            SqlCommand SqlCmd = new SqlCommand("spActualizarDiagnostico", SqlCon);

            SqlCmd.CommandType = CommandType.StoredProcedure;

            SqlCmd.Parameters.AddWithValue("@id_Diagnostico", diagnosticos1.IdDiagnostico);
            SqlCmd.Parameters.AddWithValue("@id_Equipo", diagnosticos1.IdEquipos);
            SqlCmd.Parameters.AddWithValue("@FechaDiagnostico", diagnosticos1.Fecha);
            SqlCmd.Parameters.AddWithValue("@EstatusDiagnostico", diagnosticos1.Estatus);
            SqlCmd.Parameters.AddWithValue("@Observaciones", diagnosticos1.Observa);



            try
            {
                SqlCmd.ExecuteNonQuery();
                MessageBox.Show("DIAGNOSTICO ACTUALIZADO");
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

        public DataTable BuscarNombreD(DDiagnostico diagnosticos1)
        {
            DataTable DtResultado = new DataTable("diagnosticos1");
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Codigo
                con.open();
                string cad = con.ConnectionString();

                SqlCon.ConnectionString = cad/*Conexion.Cn*/;
                SqlCon.Open();

                //Establecemos el comando para llamat
                SqlCommand SqlCmd = new SqlCommand("spBuscarClienteYDiagnosticoPorNombre", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlCmd.Parameters.AddWithValue("@nombreCliente", diagnosticos1.Textobuscar);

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

        public DataTable BuscarEquipoD(DDiagnostico diagnosticos1)
        {
            DataTable DtResultado = new DataTable("diagnosticos1");
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                //Codigo
                con.open();
                string cad = con.ConnectionString();

                SqlCon.ConnectionString = cad/*Conexion.Cn*/;
                SqlCon.Open();

                //Establecemos el comando para llamat
                SqlCommand SqlCmd = new SqlCommand("spBuscarDiagnosticoPorIDEquipo", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlCmd.Parameters.AddWithValue("@idEquipo", diagnosticos1.BuscarID);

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
