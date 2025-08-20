using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TurismoCR.Modelos
{
    public class Usuario
    {
        public int id { get; set; }
        public required string nombre_completo { get; set; }
        public string domicilio { get; set; }
        public int edad { get; set; }
        public string nombre_usuario { get; set; }
        public string contrasena { get; set; }
    }

    public class Tour
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public string ubicacion { get; set; }
    }

    public class PuntoClave
    {
        public int id { get; set; }
        public string descripcion { get; set; }
        public string puntos_clave { get; set; }
    }

    public class Reserva
    {
        public int id { get; set; }
        public DateTime fecha { get; set; }
        public string hora { get; set; }
        public int numero_personas { get; set; }
        public int usuario_id { get; set; }
        public int tour_id { get; set; }
    }
}

public class Atraccion
{
    public int id { get; set; }
    public string nombre { get; set; }
    public string descripcion { get; set; }
    public string ubicacion { get; set; }
}

public class UsuarioAtraccion
{
    public int id { get; set; }
    public int usuario_id { get; set; }
    public int atraccion_id { get; set; }
    public DateTime dia { get; set; }
    public string hora { get; set; } = string.Empty;
}

