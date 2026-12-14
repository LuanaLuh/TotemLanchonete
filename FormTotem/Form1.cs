namespace FormTotem
{
    public partial class FormTotem : Form
    {
        public FormTotem()
        {
            InitializeComponent();
        }

        private void FormTotem_Load(object sender, EventArgs e)
        {
            ucCardProduto card = new ucCardProduto(
                "Hambúrguer", "R$ 18,00", null
                );

            ucCardProduto card1 = new ucCardProduto(
                "Coca-Cola", "R$ 5,00", null
                );

            ucCardProduto card2 = new ucCardProduto(
                "Batata Frita", "R$ 10,00", null
                );

            flpProdutos.Controls.Add(card);
            flpProdutos.Controls.Add(card1);
            flpProdutos.Controls.Add(card2);
        }

        
    }
}
    

