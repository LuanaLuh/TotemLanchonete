namespace FormTotem
{
    partial class FormTotem
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTotem));
            lblTitulo = new Label();
            pnlCabecalho = new Panel();
            pictureBox1 = new PictureBox();
            lblSubtitulo = new Label();
            pnlAreaProdutos = new Panel();
            flpCategorias = new FlowLayoutPanel();
            btnLanches = new Button();
            btnAcompanhamentos = new Button();
            btnBebidas = new Button();
            btnSobremesas = new Button();
            flpProdutos = new FlowLayoutPanel();
            lblProdutos = new Label();
            pnlPedido = new Panel();
            btnFinalizarPedido = new Button();
            lblValorTotal = new Label();
            lblTextoTotal = new Label();
            flpPedido = new FlowLayoutPanel();
            pnlLinhaPedido = new Panel();
            lblMeuPedido = new Label();
            lblItens = new Label();
            pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlAreaProdutos.SuspendLayout();
            flpCategorias.SuspendLayout();
            pnlPedido.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Bahnschrift SemiBold SemiConden", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(183, 32);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(202, 36);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "BURGUER POINT";
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlCabecalho.BackColor = Color.FromArgb(18, 36, 53);
            pnlCabecalho.Controls.Add(pictureBox1);
            pnlCabecalho.Controls.Add(lblSubtitulo);
            pnlCabecalho.Controls.Add(lblTitulo);
            pnlCabecalho.Location = new Point(0, 0);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(1336, 149);
            pnlCabecalho.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 120);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.Location = new Point(183, 80);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(219, 23);
            lblSubtitulo.TabIndex = 3;
            lblSubtitulo.Text = "Totem de autoatendimento";
            // 
            // pnlAreaProdutos
            // 
            pnlAreaProdutos.AutoScroll = true;
            pnlAreaProdutos.BackColor = Color.FromArgb(244, 246, 248);
            pnlAreaProdutos.Controls.Add(flpCategorias);
            pnlAreaProdutos.Controls.Add(flpProdutos);
            pnlAreaProdutos.Controls.Add(lblProdutos);
            pnlAreaProdutos.Location = new Point(12, 155);
            pnlAreaProdutos.Name = "pnlAreaProdutos";
            pnlAreaProdutos.Size = new Size(880, 650);
            pnlAreaProdutos.TabIndex = 2;
            // 
            // flpCategorias
            // 
            flpCategorias.BackColor = Color.FromArgb(244, 246, 248);
            flpCategorias.Controls.Add(btnLanches);
            flpCategorias.Controls.Add(btnAcompanhamentos);
            flpCategorias.Controls.Add(btnBebidas);
            flpCategorias.Controls.Add(btnSobremesas);
            flpCategorias.Location = new Point(3, 74);
            flpCategorias.Name = "flpCategorias";
            flpCategorias.Size = new Size(877, 62);
            flpCategorias.TabIndex = 0;
            flpCategorias.WrapContents = false;
            // 
            // btnLanches
            // 
            btnLanches.BackColor = Color.LightGray;
            btnLanches.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLanches.Location = new Point(3, 3);
            btnLanches.Name = "btnLanches";
            btnLanches.Size = new Size(94, 42);
            btnLanches.TabIndex = 0;
            btnLanches.Text = "Lanches";
            btnLanches.UseVisualStyleBackColor = false;
            // 
            // btnAcompanhamentos
            // 
            btnAcompanhamentos.BackColor = Color.LightGray;
            btnAcompanhamentos.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAcompanhamentos.ForeColor = SystemColors.ActiveCaptionText;
            btnAcompanhamentos.Location = new Point(103, 3);
            btnAcompanhamentos.Name = "btnAcompanhamentos";
            btnAcompanhamentos.Size = new Size(149, 42);
            btnAcompanhamentos.TabIndex = 1;
            btnAcompanhamentos.Text = "Acompanhamentos";
            btnAcompanhamentos.UseVisualStyleBackColor = false;
            // 
            // btnBebidas
            // 
            btnBebidas.BackColor = Color.LightGray;
            btnBebidas.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBebidas.Location = new Point(258, 3);
            btnBebidas.Name = "btnBebidas";
            btnBebidas.Size = new Size(94, 42);
            btnBebidas.TabIndex = 2;
            btnBebidas.Text = "Bebidas";
            btnBebidas.UseVisualStyleBackColor = false;
            // 
            // btnSobremesas
            // 
            btnSobremesas.BackColor = Color.LightGray;
            btnSobremesas.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSobremesas.Location = new Point(358, 3);
            btnSobremesas.Name = "btnSobremesas";
            btnSobremesas.Size = new Size(103, 42);
            btnSobremesas.TabIndex = 3;
            btnSobremesas.Text = "Sobremesas";
            btnSobremesas.UseVisualStyleBackColor = false;
            // 
            // flpProdutos
            // 
            flpProdutos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpProdutos.AutoScroll = true;
            flpProdutos.BackColor = Color.White;
            flpProdutos.Location = new Point(0, 129);
            flpProdutos.Name = "flpProdutos";
            flpProdutos.Size = new Size(880, 521);
            flpProdutos.TabIndex = 1;
            // 
            // lblProdutos
            // 
            lblProdutos.AutoSize = true;
            lblProdutos.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProdutos.ForeColor = Color.FromArgb(18, 36, 53);
            lblProdutos.Location = new Point(25, 20);
            lblProdutos.Name = "lblProdutos";
            lblProdutos.Size = new Size(230, 41);
            lblProdutos.TabIndex = 0;
            lblProdutos.Text = "Nosso Cardápio";
            // 
            // pnlPedido
            // 
            pnlPedido.Controls.Add(lblItens);
            pnlPedido.Controls.Add(btnFinalizarPedido);
            pnlPedido.Controls.Add(lblValorTotal);
            pnlPedido.Controls.Add(lblTextoTotal);
            pnlPedido.Controls.Add(flpPedido);
            pnlPedido.Controls.Add(pnlLinhaPedido);
            pnlPedido.Controls.Add(lblMeuPedido);
            pnlPedido.Location = new Point(911, 155);
            pnlPedido.Name = "pnlPedido";
            pnlPedido.Size = new Size(425, 650);
            pnlPedido.TabIndex = 3;
            // 
            // btnFinalizarPedido
            // 
            btnFinalizarPedido.BackColor = Color.FromArgb(24, 54, 83);
            btnFinalizarPedido.FlatStyle = FlatStyle.Flat;
            btnFinalizarPedido.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFinalizarPedido.ForeColor = Color.White;
            btnFinalizarPedido.Location = new Point(25, 584);
            btnFinalizarPedido.Name = "btnFinalizarPedido";
            btnFinalizarPedido.Size = new Size(385, 55);
            btnFinalizarPedido.TabIndex = 4;
            btnFinalizarPedido.Text = "FINALIZAR PEDIDO";
            btnFinalizarPedido.UseVisualStyleBackColor = false;
            // 
            // lblValorTotal
            // 
            lblValorTotal.AutoSize = true;
            lblValorTotal.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblValorTotal.ForeColor = Color.FromArgb(39, 150, 100);
            lblValorTotal.Location = new Point(270, 550);
            lblValorTotal.Name = "lblValorTotal";
            lblValorTotal.Size = new Size(87, 31);
            lblValorTotal.TabIndex = 3;
            lblValorTotal.Text = "R$ 0,00";
            // 
            // lblTextoTotal
            // 
            lblTextoTotal.AutoSize = true;
            lblTextoTotal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTextoTotal.ForeColor = Color.FromArgb(24, 54, 83);
            lblTextoTotal.Location = new Point(25, 550);
            lblTextoTotal.Name = "lblTextoTotal";
            lblTextoTotal.Size = new Size(155, 28);
            lblTextoTotal.TabIndex = 0;
            lblTextoTotal.Text = "Total do pedido:";
            // 
            // flpPedido
            // 
            flpPedido.AutoScroll = true;
            flpPedido.FlowDirection = FlowDirection.TopDown;
            flpPedido.Location = new Point(20, 90);
            flpPedido.Name = "flpPedido";
            flpPedido.Size = new Size(395, 430);
            flpPedido.TabIndex = 2;
            flpPedido.WrapContents = false;
            // 
            // pnlLinhaPedido
            // 
            pnlLinhaPedido.BackColor = Color.Gainsboro;
            pnlLinhaPedido.Location = new Point(0, 74);
            pnlLinhaPedido.Name = "pnlLinhaPedido";
            pnlLinhaPedido.Size = new Size(498, 10);
            pnlLinhaPedido.TabIndex = 1;
            // 
            // lblMeuPedido
            // 
            lblMeuPedido.AutoSize = true;
            lblMeuPedido.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMeuPedido.ForeColor = Color.FromArgb(24, 54, 83);
            lblMeuPedido.Location = new Point(12, 15);
            lblMeuPedido.Name = "lblMeuPedido";
            lblMeuPedido.Size = new Size(190, 46);
            lblMeuPedido.TabIndex = 0;
            lblMeuPedido.Text = "Seu pedido";
            // 
            // lblItens
            // 
            lblItens.AutoSize = true;
            lblItens.Location = new Point(373, 41);
            lblItens.Name = "lblItens";
            lblItens.Size = new Size(40, 20);
            lblItens.TabIndex = 5;
            lblItens.Text = "itens";
            // 
            // FormTotem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1336, 860);
            Controls.Add(pnlPedido);
            Controls.Add(pnlAreaProdutos);
            Controls.Add(pnlCabecalho);
            Name = "FormTotem";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Autoatendimento - Lanchonete";
            WindowState = FormWindowState.Maximized;
            Load += FormTotem_Load;
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlAreaProdutos.ResumeLayout(false);
            pnlAreaProdutos.PerformLayout();
            flpCategorias.ResumeLayout(false);
            pnlPedido.ResumeLayout(false);
            pnlPedido.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label lblTitulo;
        private Panel pnlCabecalho;
        private Label lblSubtitulo;
        private PictureBox pictureBox1;
        private Panel pnlAreaProdutos;
        private Label lblProdutos;
        private FlowLayoutPanel flpProdutos;
        private Panel pnlPedido;
        private Label lblMeuPedido;
        private Panel pnlLinhaPedido;
        private Label lblTextoTotal;
        private FlowLayoutPanel flpPedido;
        private Label lblValorTotal;
        private Button btnFinalizarPedido;
        private FlowLayoutPanel flpCategorias;
        private Button btnLanches;
        private Button btnAcompanhamentos;
        private Button btnBebidas;
        private Button btnSobremesas;
        private Label lblItens;
    }
}
