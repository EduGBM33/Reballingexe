using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class DUsuario
    {
        public String _Usuario;
        public String _Contraseña;

        public String get_Usuario()
        {
            return _Usuario;
        }

        public String get_Contraseña()
        {
            return _Contraseña;
        }

        public void set_Usuario(String value)
        {
            this._Usuario = value;
        }

        public void set_Contraseña(String value)
        {
            this._Contraseña = value;
        }
    }
}
