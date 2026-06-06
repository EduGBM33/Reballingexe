using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Windows.Forms;
using System.Data.SqlTypes;

namespace CapaNegocio
{
    public class Conexion
    {
        SqlConnection cn;

        public void open()
        {
            try
            {
                // Establecer la cadena de conexión principal

                string primaryConnectionString = "Data Source=DESKTOP-0NB8LAT;Initial Catalog=dbReballingServer;Integrated Security=True";


                // Intentar abrir la conexión principal
                cn = new SqlConnection(primaryConnectionString);
                cn.Open();
            }
            catch (Exception )
            {
                //MessageBox.Show("Error en la conexión principal: {ex.Message}");

                // Intentar conectar con la base de datos reflejada
                try
                {
                    string mirroredConnectionString = "Data Source=LUIS; Failover Partner=LUIS2; Initial Catalog=dbReballigServer; User ID=LaBase-Serv;Password=1234567; Persist Security Info=True";
                    cn = new SqlConnection(mirroredConnectionString);
                    cn.Open();

                    //MessageBox.Show("Conectado a la base de datos reflejada.");
                }
                catch (Exception)
                {
                    MessageBox.Show("No se pudo establecer la conexión con ninguna base de datos.");
                }
            }
        }

        public void Close()
        {
            if (cn != null && cn.State == System.Data.ConnectionState.Open)
            {
                cn.Close();
                MessageBox.Show("CONEXIÓN CERRADA");
            }
        }

        public string ConnectionString()
        {
            return cn != null ? cn.ConnectionString : string.Empty;
        }
    }
}