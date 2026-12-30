using TotemLanchonete.Models;

namespace FormTotem
{
    public partial class ucItemPedido : UserControl
    {
        public ItemVenda Item { get; private set; } = new ItemVenda();

        public event EventHandler? AumentarClicado;
        public event EventHandler? DiminuirClicado;
        public event EventHandler? RemoverClicado;

        public ucItemPedido()
        {
            InitializeComponent();

            btnAumentar.Click += (s, e) => AumentarClicado?.Invoke(this, EventArgs.Empty);
            btnDiminuir.Click += (s, e) => DiminuirClicado?.Invoke(this, EventArgs.Empty);
            btnRemover.Click += (s, e) => RemoverClicado?.Invoke(this, EventArgs.Empty);
        }

        public void CarregarDados(ItemVenda item)
        {
            Item = item;
            lblNomeItem.Text = item.Nome;
            lblPrecoItem.Text = item.ValorUnitario.ToString("C") + " | " + item.Subtotal.ToString("C");
            lblQuantidade.Text = item.Quantidade.ToString();
        }
    }
}