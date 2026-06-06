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
    public class NEquipos
    {

        public bool ValidarDatos(DEquipos equipos)
        {

            bool Resultado = true;

            if (equipos.Tipo == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("El Tipo de equipo es obligatorio");
            }

            if (equipos.Marca == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("La Marca es obligatoria");
            }

            if (equipos.Modelo == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("El Modelo del equipo es obligatorio");
            }

            return Resultado;
        }

        public string Insertar(string tipo, string marca, string modelo, int idcliente) 
        {
            DEquipos Obj = new DEquipos();
            Obj.Tipo = tipo;
            Obj.Marca = marca;
            Obj.Modelo = modelo;
            Obj.IdCliente = idcliente;
            return Obj.Insertar(Obj);
        }

        public string Eliminar(int idequipos)
        {

            DEquipos Obj = new DEquipos();
            Obj.Idequipos = idequipos;
            return Obj.Eliminar(Obj);

        }

        public string Editar(int idequipos, string tipo, string marca, string modelo, int idcliente)
        {
            //double tv;
            //tv = idcategoria * idpresentacion;

            DEquipos Obj = new DEquipos();
            Obj.Idequipos = idequipos;
            Obj.Tipo = tipo;
            Obj.Marca = marca;
            Obj.Modelo = modelo;
            Obj.IdCliente = idcliente; 
            //Obj.totalventa = tv;
            return Obj.Editar(Obj);

        }

        public static DataTable BuscarNombre(string nombrecliente)
        {
            DEquipos Obj = new DEquipos();
            Obj.NombreCliente = nombrecliente;
            return Obj.BuscarNombre(Obj);
        }

        public static DataTable BuscarEquipo(string buscaridEquipo)
        {
            DEquipos Obj = new DEquipos();
            Obj.BuscarID = buscaridEquipo;
            return Obj.BuscarEquipo(Obj);
        }

    }
}
