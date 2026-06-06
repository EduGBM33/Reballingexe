using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using CapaNegocio;

namespace CapaNegocio
{
    public class NVentas
    {

        public bool ValidarDatos(DVentas ventas)
        {

            bool Resultado = true;

            if (ventas.IdDiagnostico == int.MinValue)
            {
                Resultado = false;
                MessageBox.Show("El id del Diagnostico es obligatoria");
            }

            if (ventas.IdServicio == int.MinValue)
            {
                Resultado = false;
                MessageBox.Show("El id del Servicio es obligatoria");
            }

            if (ventas.Fecha == DateTime.MinValue)
            {
                Resultado = false;
                MessageBox.Show("La fecha es obligatoria");
            }

            return Resultado;
        }

        public string Insertar(int iddiagnostico, int idservicio, DateTime fecha)
        {
            DVentas Obj = new DVentas();
            Obj.IdDiagnostico = iddiagnostico;
            Obj.IdServicio = idservicio;
            Obj.Fecha = fecha;
            return Obj.Insertar(Obj);
        }

        public string Eliminar(int idventa)
        {

            DVentas Obj = new DVentas();
            Obj.IdVenta = idventa;
            return Obj.Eliminar(Obj);

        }

        public string Editar(int idventa, int iddiagnostico, int idservicio, DateTime fecha)
        {
            DVentas Obj = new DVentas();
            Obj.IdVenta = idventa;
            Obj.IdDiagnostico = iddiagnostico;
            Obj.IdServicio = idservicio;
            Obj.Fecha = fecha;
            return Obj.Editar(Obj);
        }

        public static DataTable BuscarNombre(string textobuscar)
        {
            DVentas Obj = new DVentas();
            Obj.Textobuscar = textobuscar;
            return Obj.BuscarNombreV(Obj);
        }

    }
}
