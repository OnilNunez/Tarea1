using System.ComponentModel.DataAnnotations;

namespace Agro.data.Modelos
{
    public class Entrega
    {
        [Key]
        public int Id { get; set; }

        public bool EsEntrada { get; set; }
        public string? PlacaControl { get; set; }
        public string PlacaVehiculo { get; set; }
        public string Conductor { get; set; }
        public int Cajas { get; set; }
        public int Sacos { get; set; }
        public ICollection<Liquidacion> Liquidaciones { get; set; } = new List<Liquidacion>();

        // FK y navegación a LoteCacao
        public int? LoteCacaoId { get; set; }
        public LoteCacao LoteCacao { get; set; }
    }
}


