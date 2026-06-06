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
    public class NClientes
    {
        public bool ValidarDatos(DClientes clientes)
        {

            bool Resultado = true;

            if (clientes.Nombre == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("El Nombre del cliente es obligatorio");
            }

            if (clientes.Direccion == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("La Direccion es obligatoria");
            }

            if (clientes.Telefono == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("El Telefono del cliente es obligatorio");
            }

            return Resultado;
        }

        public string Insertar(string iduse, string nombre, string direccion, string telefono)
        {
            DClientes Obj = new DClientes();
            Obj.IdUsuario = iduse;
            Obj.Nombre = nombre;
            Obj.Direccion = direccion;
            Obj.Telefono = telefono;
            
            return Obj.Insertar(Obj);
        }

        public string Eliminar(int idclientes)
        {

            DClientes Obj = new DClientes();
            Obj.IdCliente = idclientes;
            return Obj.Eliminar(Obj);

        }

        public string Editar(int idclientes, string iduse, string nombre, string direccion, string telefono)
        {
            DClientes Obj = new DClientes();
            Obj.IdCliente = idclientes;
            Obj.IdUsuario = iduse;
            Obj.Nombre = nombre;
            Obj.Direccion = direccion;
            Obj.Telefono = telefono;

            return Obj.Editar(Obj);

        }

        public static DataTable BuscarNombre(string textobuscar)
        {
            DClientes Obj = new DClientes();
            Obj.Textobuscar = textobuscar;
            return Obj.BuscarNombre(Obj);
        }
    }
}
