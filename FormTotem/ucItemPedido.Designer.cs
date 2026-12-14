namespace FormTotem
{
    partial class ucItemPedido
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
            lblNomeIteem = new Label();
            lblPrecoItem = new Label();
            btnDiminuir = new Button();
            btnAumentar = new Button();
            lblQuantidade = new Label();
            btnRemover = new Button();
            SuspendLayout();
            // 
            // lblNomeIteem
            // 
            lblNomeIteem.AutoSize = true;
            lblNomeIteem.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomeIteem.ForeColor = Color.FromArgb(24, 54, 83);
            lblNomeIteem.Location = new Point(15, 17);
            lblNomeIteem.Name = "lblNomeIteem";
            lblNomeIteem.Size = new Size(149, 23);
            lblNomeIteem.TabIndex = 0;
            lblNomeIteem.Text = "Nome do produto";
            // 
            // lblPrecoItem
            // 
            lblPrecoItem.AutoSize = true;
            lblPrecoItem.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrecoItem.ForeColor = Color.FromArgb(39, 150, 100);
            lblPrecoItem.Location = new Point(15, 49);
            lblPrecoItem.Name = "lblPrecoItem";
            lblPrecoItem.Size = new Size(65, 23);
            lblPrecoItem.TabIndex = 1;
            lblPrecoItem.Text = "R$ 0,00";
            // 
            // btnDiminuir
            // 
            btnDiminuir.BackColor = Color.FromArgb(242, 235, 239);
            btnDiminuir.Cursor = Cursors.Hand;
            btnDiminuir.FlatAppearance.BorderSize = 0;
            btnDiminuir.FlatStyle = FlatStyle.Flat;
            btnDiminuir.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDiminuir.ForeColor = Color.FromArgb(24, 54, 83);
            btnDiminuir.Location = new Point(170, 35);
            btnDiminuir.Name = "btnDiminuir";
            btnDiminuir.Size = new Size(30, 37);
            btnDiminuir.TabIndex = 2;
            btnDiminuir.Text = "-";
            btnDiminuir.UseVisualStyleBackColor = false;
            // 
            // btnAumentar
            // 
            btnAumentar.BackColor = Color.FromArgb(242, 235, 239);
            btnAumentar.Cursor = Cursors.Hand;
            btnAumentar.FlatAppearance.BorderSize = 0;
            btnAumentar.FlatStyle = FlatStyle.Flat;
            btnAumentar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAumentar.ForeColor = Color.FromArgb(24, 54, 83);
            btnAumentar.Location = new Point(231, 35);
            btnAumentar.Name = "btnAumentar";
            btnAumentar.Size = new Size(30, 37);
            btnAumentar.TabIndex = 3;
            btnAumentar.Text = "+";
            btnAumentar.UseVisualStyleBackColor = false;
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQuantidade.ForeColor = Color.FromArgb(24, 54, 83);
            lblQuantidade.Location = new Point(206, 44);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(19, 23);
            lblQuantidade.TabIndex = 4;
            lblQuantidade.Text = "1";
            // 
            // btnRemover
            // 
            btnRemover.BackColor = Color.FromArgb(232, 235, 239);
            btnRemover.Cursor = Cursors.Hand;
            btnRemover.FlatAppearance.BorderSize = 0;
            btnRemover.FlatStyle = FlatStyle.Flat;
            btnRemover.ForeColor = Color.FromArgb(190, 55, 55);
            btnRemover.Location = new Point(273, 35);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(34, 34);
            btnRemover.TabIndex = 5;
            btnRemover.Text = "X";
            btnRemover.UseVisualStyleBackColor = false;
            // 
            // ucItemPedido
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnRemover);
            Controls.Add(lblQuantidade);
            Controls.Add(btnAumentar);
            Controls.Add(btnDiminuir);
            Controls.Add(lblPrecoItem);
            Controls.Add(lblNomeIteem);
            Name = "ucItemPedido";
            Size = new Size(325, 88);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNomeIteem;
        private Label lblPrecoItem;
        private Button btnDiminuir;
        private Button btnAumentar;
        private Label lblQuantidade;
        private Button btnRemover;
    }
}
