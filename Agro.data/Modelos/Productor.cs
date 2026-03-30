using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Agro.data.Modelos
{
    public class Productor
    {
        [Key]
        public int Id { get; set; }

        public string Codigo { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }

        // Propiedad de navegación requerida por el contexto
        public ICollection<LoteCacao> Lotes { get; set; } = new List<LoteCacao>();
    }
}


