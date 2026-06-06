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
    public class NServicio
    {

        public bool ValidarDatos(DServicio servicio)
        {

            bool Resultado = true;

            if (servicio.IdEquipos == int.MinValue)
            {
                Resultado = false;
                MessageBox.Show("El id del Equipo es obligatoria");
            }

            if (servicio.Descripcion == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("La Descripcion es obligatoria");
            }

            if (servicio.Costo == decimal.MinValue)
            {
                Resultado = false;
                MessageBox.Show("El Costo es obligatorio");
            }

            return Resultado;
        }

        public string Insertar(int idequipo, string descripcion, decimal costo)
        {
            DServicio Obj = new DServicio();
            Obj.IdEquipos = idequipo;
            Obj.Descripcion = descripcion;
            Obj.Costo = costo;
            return Obj.Insertar(Obj);
        }

        public string Eliminar(int idservicio)
        {

            DServicio Obj = new DServicio();
            Obj.IdServicio = idservicio;
            return Obj.Eliminar(Obj);

        }

        public string Editar(int idservicio, int idequipo, string descripcion, decimal costo)
        {
            DServicio Obj = new DServicio();
            Obj.IdServicio = idservicio;
            Obj.IdEquipos = idequipo;
            Obj.Descripcion = descripcion;
            Obj.Costo = costo;
            return Obj.Editar(Obj);
        }

        public static DataTable BuscarNombre(string textobuscar)
        {
            DServicio Obj = new DServicio();
            Obj.Textobuscar = textobuscar;
            return Obj.BuscarNombreS(Obj);
        }

        public static DataTable BuscarEquipoS(string buscaridequipos)
        {
            DServicio Obj = new DServicio();
            Obj.BuscarID = buscaridequipos;
            return Obj.BuscarEquipoS(Obj);
        }

    }
}
