using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Promocion
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public decimal Descuento { get; set; } 
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public int? ProductoId { get; set; }
        public Producto? Producto { get; set; }
    }
}

