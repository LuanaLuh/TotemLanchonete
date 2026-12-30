using TotemLanchonete.Data;
using TotemLanchonete.Models;

namespace FormTotem
{
    public partial class FormTotem : Form
    {
        private Venda venda = new Venda(); // pedido em memória

        public FormTotem()
        {
            InitializeComponent();

            flpPedido.FlowDirection = FlowDirection.TopDown;
            flpPedido.WrapContents = false;
            flpPedido.AutoScroll = true;
            flpProdutos.AutoScroll = true;

            Load += FormTotem_Load;
            btnLanches.Click += (s, e) => MostrarProdutos(1);
            btnAcompanhamentos.Click += (s, e) => MostrarProdutos(2);
            btnBebidas.Click += (s, e) => MostrarProdutos(3);
            btnSobremesas.Click += (s, e) => MostrarProdutos(4);
            btnFinalizarPedido.Click += btnFinalizarPedido_Click;
        }

        private void FormTotem_Load(object? sender, EventArgs e)
        {
            AtualizarPedido();
            MostrarProdutos(1);
        }

        private void MostrarProdutos(int categoria)
        {
            flpProdutos.Controls.Clear(); // limpa antes para não repetir

            // VALIDAÇÃO: falha de conexão
            try
            {
                ProdutoRepositorio repositorio = new ProdutoRepositorio();

                foreach (Produto produto in repositorio.ListarProdutos())
                {
                    if (produto.CategoriaId == categoria)
                    {
                        ucCardProduto card = new ucCardProduto();
                        card.CarregarDados(produto);
                        card.AdicionarClicado += Card_AdicionarClicado;
                        flpProdutos.Controls.Add(card);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar o cardápio: " + ex.Message);
            }
        }

        private void Card_AdicionarClicado(object? sender, EventArgs e)
        {
            ucCardProduto card = (ucCardProduto)sender!;

            // procura se o produto já está no pedido
            ItemVenda? encontrado = null;

            foreach (ItemVenda item in venda.Itens)
            {
                if (item.ProdutoId == card.Produto.Id)
                {
                    encontrado = item;
                }
            }

            if (encontrado == null)
            {
                ItemVenda novo = new ItemVenda();
                novo.ProdutoId = card.Produto.Id;
                novo.Nome = card.Produto.Nome;
                novo.ValorUnitario = card.Produto.Preco;
                novo.Quantidade = card.Quantidade;
                venda.Itens.Add(novo);
            }
            else if (encontrado.Quantidade + card.Quantidade <= 99) // VALIDAÇÃO
            {
                encontrado.Quantidade += card.Quantidade;
            }
            else
            {
                MessageBox.Show("O máximo é 99 unidades por produto.");
            }

            AtualizarPedido();
        }

        private void AtualizarPedido()
        {
            flpPedido.Controls.Clear();

            foreach (ItemVenda item in venda.Itens)
            {
                ucItemPedido controle = new ucItemPedido();
                controle.CarregarDados(item);
                controle.AumentarClicado += Item_AumentarClicado;
                controle.DiminuirClicado += Item_DiminuirClicado;
                controle.RemoverClicado += Item_RemoverClicado;
                flpPedido.Controls.Add(controle);
            }

            lblValorTotal.Text = venda.Total.ToString("C");
        }

        private void Item_AumentarClicado(object? sender, EventArgs e)
        {
            ucItemPedido controle = (ucItemPedido)sender!;

            if (controle.Item.Quantidade < 99) // VALIDAÇÃO
            {
                controle.Item.Quantidade++;
                AtualizarPedido();
            }
        }

        private void Item_DiminuirClicado(object? sender, EventArgs e)
        {
            ucItemPedido controle = (ucItemPedido)sender!;

            if (controle.Item.Quantidade > 1) // VALIDAÇÃO: nunca fica zero
            {
                controle.Item.Quantidade--;
                AtualizarPedido();
            }
        }

        private void Item_RemoverClicado(object? sender, EventArgs e)
        {
            ucItemPedido controle = (ucItemPedido)sender!;
            venda.Itens.Remove(controle.Item);
            AtualizarPedido();
        }

        private void btnFinalizarPedido_Click(object? sender, EventArgs e)
        {
            // VALIDAÇÃO: pedido vazio
            if (venda.Itens.Count == 0)
            {
                MessageBox.Show("Adicione um produto antes de finalizar.");
                return;
            }

            // VALIDAÇÃO: evita finalizar duas vezes
            btnFinalizarPedido.Enabled = false;

            try
            {
                venda.DataHora = DateTime.Now;
                VendaRepositorio repositorio = new VendaRepositorio();
                long numero = repositorio.Registrar(venda);

                MessageBox.Show("Pedido realizado! Número da venda: " + numero);

                // só limpa depois de salvar
                venda = new Venda();
                AtualizarPedido();
            }
            catch (Exception ex)
            {
                // VALIDAÇÃO: se der erro, o pedido continua na tela
                MessageBox.Show("Erro ao salvar. Seu pedido foi mantido. " + ex.Message);
            }

            btnFinalizarPedido.Enabled = true;
        }
    }
}