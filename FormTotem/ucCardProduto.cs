using TotemLanchonete.Models;

namespace FormTotem
{
    public partial class ucCardProduto : UserControl
    {
        // guarda o produto que este cartão está mostrando
        public Produto Produto { get; private set; } = new Produto();

        // quantidade escolhida pelo cliente
        public int Quantidade => (int)nudQuantidade.Value;

        // evento que avisa o formulário
        public event EventHandler? AdicionarClicado;

        public ucCardProduto()
        {
            InitializeComponent();

            // VALIDAÇÃO: só aceita quantidade de 1 a 99
            nudQuantidade.Minimum = 1;
            nudQuantidade.Maximum = 99;

            btnAdicionar.Click += btnAdicionar_Click;
        }

        public void CarregarDados(Produto produto)
        {
            Produto = produto;
            lblNomeProduto.Text = produto.Nome;
            lblDescricao.Text = produto.Descricao;
            lblPreco.Text = produto.Preco.ToString("C");

            if (produto.Imagem != null)
            {
                picProduto.SizeMode = PictureBoxSizeMode.Zoom;
                picProduto.Image = Image.FromStream(new MemoryStream(produto.Imagem));
            }
        }

        private void btnAdicionar_Click(object? sender, EventArgs e)
        {
            AdicionarClicado?.Invoke(this, EventArgs.Empty);
            nudQuantidade.Value = 1;
        }

        
    }
}