using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LojaVirtual.Models
{
    public class Pedido
    {
        [Key]
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        // Cada pedido tem vários itens (produtos)
        public ICollection<ItemPedido> ItensPedido { get; set; } = new List<ItemPedido>();

        public string Status { get; set; } = "Aberto"; // opcional
    }
}
