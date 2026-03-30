using System;
using System.ComponentModel.DataAnnotations;

namespace Agro.data.Modelos
{
    public class Liquidacion
    {
        [Key]
        public int Id { get; set; }

        public decimal Kilos { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }

        public int EntregaId { get; set; }
        public Entrega Entrega { get; set; }
    }
}


