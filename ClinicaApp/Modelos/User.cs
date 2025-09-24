using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaApp.Modelos
{
    public class User
    {
        public int Id_Usuario { get; set; }
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Rol { get; set; }
        public string Username { get; set; }
        public string Password_Hash { get; set; }
        public DateTime Created_At { get; set; }
    }
}
