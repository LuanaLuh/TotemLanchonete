namespace TotemLanchonete.Models
{
    public class ItemVenda
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; } = "";
        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal Subtotal => Quantidade * ValorUnitario;
    }
}