namespace FormTotem
{
    partial class ucCardProduto
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            picProduto = new PictureBox();
            lblNomeProduto = new Label();
            btnAdicionar = new Button();
            lblPreco = new Label();
            lblDescricao = new Label();
            nudQuantidade = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)picProduto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            SuspendLayout();
            // 
            // picProduto
            // 
            picProduto.BackColor = Color.White;
            picProduto.Location = new Point(18, 18);
            picProduto.Name = "picProduto";
            picProduto.Size = new Size(210, 130);
            picProduto.SizeMode = PictureBoxSizeMode.Zoom;
            picProduto.TabIndex = 0;
            picProduto.TabStop = false;
            // 
            // lblNomeProduto
            // 
            lblNomeProduto.AutoSize = true;
            lblNomeProduto.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomeProduto.ForeColor = Color.FromArgb(24, 54, 83);
            lblNomeProduto.Location = new Point(-1, 151);
            lblNomeProduto.Name = "lblNomeProduto";
            lblNomeProduto.Size = new Size(172, 28);
            lblNomeProduto.TabIndex = 1;
            lblNomeProduto.Text = "Nome do Produto";
            lblNomeProduto.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAdicionar
            // 
            btnAdicionar.BackColor = Color.SteelBlue;
            btnAdicionar.FlatStyle = FlatStyle.Flat;
            btnAdicionar.ForeColor = Color.White;
            btnAdicionar.Location = new Point(37, 245);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(166, 41);
            btnAdicionar.TabIndex = 3;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = false;
            // 
            // lblPreco
            // 
            lblPreco.Font = new Font("Segoe UI", 12F);
            lblPreco.ForeColor = Color.DarkGreen;
            lblPreco.Location = new Point(-49, 206);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(177, 27);
            lblPreco.TabIndex = 4;
            lblPreco.Text = "R$ 0,00";
            lblPreco.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDescricao
            // 
            lblDescricao.AutoSize = true;
            lblDescricao.ForeColor = Color.FromArgb(110, 110, 110);
            lblDescricao.Location = new Point(3, 179);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(154, 20);
            lblDescricao.TabIndex = 6;
            lblDescricao.Text = "Descrição do produto";
            lblDescricao.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudQuantidade
            // 
            nudQuantidade.Location = new Point(192, 210);
            nudQuantidade.Name = "nudQuantidade";
            nudQuantidade.Size = new Size(36, 27);
            nudQuantidade.TabIndex = 7;
            // 
            // ucCardProduto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(nudQuantidade);
            Controls.Add(lblDescricao);
            Controls.Add(lblPreco);
            Controls.Add(btnAdicionar);
            Controls.Add(lblNomeProduto);
            Controls.Add(picProduto);
            Name = "ucCardProduto";
            Size = new Size(244, 291);
            ((System.ComponentModel.ISupportInitialize)picProduto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picProduto;
        private Label lblNomeProduto;
        private Button btnAdicionar;
        private Label lblPreco;
        private Label lblDescricao;
        private NumericUpDown nudQuantidade;
    }
}
