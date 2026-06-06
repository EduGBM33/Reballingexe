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
    public class NDiagnostico
    {

        public bool ValidarDatos(DDiagnostico diagnostico)
        {

            bool Resultado = true;

            if (diagnostico.IdEquipos == int.MinValue)
            {
                Resultado = false;
                MessageBox.Show("La fecha es obligatoria");
            }

            if (diagnostico.Fecha == DateTime.MinValue)
            {
                Resultado = false;
                MessageBox.Show("La fecha es obligatoria");
            }

            if (diagnostico.Estatus == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("El estatus es obligatorio");
            }

            if (diagnostico.Observa == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("La observación es obligatoria");
            }

            return Resultado;
        }

        public string Insertar(int idequipo, DateTime fecha, string estatus, string observacion)
        {
            DDiagnostico Obj = new DDiagnostico();
            Obj.IdEquipos = idequipo;
            Obj.Fecha = fecha;
            Obj.Estatus = estatus;
            Obj.Observa = observacion;
            return Obj.Insertar(Obj);
        }

        public string Eliminar(int iddiagnosticos)
        {

            DDiagnostico Obj = new DDiagnostico();
            Obj.IdDiagnostico = iddiagnosticos;
            return Obj.Eliminar(Obj);

        }

        public string Editar(int iddiagnostico, int idequipo, DateTime fecha, string estatus, string observacion)
        {
            DDiagnostico Obj = new DDiagnostico();
            Obj.IdDiagnostico = iddiagnostico;
            Obj.IdEquipos = idequipo;
            Obj.Fecha = fecha;
            Obj.Estatus = estatus;
            Obj.Observa = observacion;
            return Obj.Editar(Obj);
        }

        public static DataTable BuscarNombre(string textobuscar)
        {
            DDiagnostico Obj = new DDiagnostico();
            Obj.Textobuscar = textobuscar;
            return Obj.BuscarNombreD(Obj);
        }

        public static DataTable BuscarEquipoD(string buscaridequipod)
        {
            DDiagnostico Obj = new DDiagnostico();
            Obj.BuscarID = buscaridequipod;
            return Obj.BuscarEquipoD(Obj);
        }

    }
}
