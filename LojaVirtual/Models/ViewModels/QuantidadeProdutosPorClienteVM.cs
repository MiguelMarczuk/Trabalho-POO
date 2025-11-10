namespace LojaVirtual.Models.ViewModels
{
    public class QuantidadeProdutosPorClienteVM
    {
        public int? ClienteId { get; set; }
        public string? ClienteNome { get; set; }
        public int QuantidadeProdutos { get; set; }
    }
}
