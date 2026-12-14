using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace FormTotem
{
    public partial class ucCardProduto : UserControl
    {
        public ucCardProduto()
        {
            InitializeComponent();
        }

        private string nomeProduto;
        private string precoProduto;
        private Image ImagemProduto;

        public ucCardProduto(string nome, string preco, Image imagem)
        {
            InitializeComponent();
            this.nomeProduto = nome;
            this.precoProduto = preco;
            this.ImagemProduto = imagem;


            lblNomeProduto.Text = this.nomeProduto;
            lblPreco.Text = this.precoProduto;
            picProduto.Image = this.ImagemProduto;
        }

       
    }
}
