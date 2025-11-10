using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LojaVirtual.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }  // adiciona o email do diagrama

        public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
    }
}
