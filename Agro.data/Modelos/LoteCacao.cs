using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Agro.data.Modelos
{
    public class LoteCacao
    {
        [Key]
        public int Id { get; set; }

        public string Numero { get; set; }
        public DateTime Fecha { get; set; }
        public string Producto { get; set; }
        public string SubProducto { get; set; }

        public decimal KilosVerde { get; set; }
        public decimal KilosSeco { get; set; }
        public decimal KilosProd { get; set; }

        // FK y navegación a Productor
        public int? ProductorId { get; set; }
        public Productor Productor { get; set; }

        // Propiedad de navegación requerida por el contexto
        public ICollection<Entrega> Entregas { get; set; } = new List<Entrega>();
    }
}


