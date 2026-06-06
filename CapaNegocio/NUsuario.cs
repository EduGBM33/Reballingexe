using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaNegocio
{
    public class NUsuario
    {
        Conexion con = new Conexion();

        public DataTable Validar_Usuario(DUsuario dts)
        {
           
            try
            {
                SqlConnection SqlCon = new SqlConnection();

                con.open();

                string cad = con.ConnectionString();
                SqlCon.ConnectionString = cad;
                SqlCon.Open();

                SqlCommand SqlCmd = new SqlCommand("spValidar_Usuario", SqlCon);

                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlCmd.Parameters.AddWithValue("@usu", dts._Usuario);
                SqlCmd.Parameters.AddWithValue("@pass", dts._Contraseña);

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(SqlCmd);
                da.Fill(dt);
                return dt;

            }

            catch (SqlException ex)
            {

                throw(ex);

            }

        }
        
    }
}
