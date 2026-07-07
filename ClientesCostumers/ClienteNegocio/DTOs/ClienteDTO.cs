using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClienteNegocio.DTOs
{
    public class ClienteDTO
    {
        public int id_cliente {  get; set; }
        public string nombre { get; set; }
        public string direccion { get; set; }
        public string apellido { get; set; }
        public string telefono { get; set; }
        public string email { get; set; }
        public Nullable<System.DateTime> fecha_registro { get; set; }
        public Nullable <bool> activo { get; set; }

    }
}
