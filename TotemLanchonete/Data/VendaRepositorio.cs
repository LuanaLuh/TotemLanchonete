using System;
using MySql.Data.MySqlClient;
using TotemLanchonete.Models;

namespace TotemLanchonete.Data
{
    public class VendaRepositorio
    {
        public long Registrar(Venda venda)
        {
            if (venda.Itens.Count == 0)
                throw new InvalidOperationException("O pedido está vazio.");

            using MySqlConnection conexao = Conexao.Abrir();
            using MySqlTransaction transacao = conexao.BeginTransaction();

            try
            {
                string sqlPedido =
                    "INSERT INTO pedido (data_pedido, valor_total) VALUES (@data, @total)";

                using MySqlCommand cmdPedido = new MySqlCommand(sqlPedido, conexao, transacao);
                cmdPedido.Parameters.AddWithValue("@data", venda.DataHora);
                cmdPedido.Parameters.AddWithValue("@total", venda.Total);
                cmdPedido.ExecuteNonQuery();

                long idPedido = cmdPedido.LastInsertedId;

                string sqlItem =
                    "INSERT INTO item_pedido (id_pedido, id_produto, quantidade, preco_unitario, subtotal) " +
                    "VALUES (@pedido, @produto, @qtd, @valor, @subtotal)";

                foreach (ItemVenda item in venda.Itens)
                {
                    using MySqlCommand cmdItem = new MySqlCommand(sqlItem, conexao, transacao);
                    cmdItem.Parameters.AddWithValue("@pedido", idPedido);
                    cmdItem.Parameters.AddWithValue("@produto", item.ProdutoId);
                    cmdItem.Parameters.AddWithValue("@qtd", item.Quantidade);
                    cmdItem.Parameters.AddWithValue("@valor", item.ValorUnitario);
                    cmdItem.Parameters.AddWithValue("@subtotal", item.Subtotal);
                    cmdItem.ExecuteNonQuery();
                }

                transacao.Commit();
                return idPedido;
            }
            catch
            {
                transacao.Rollback();
                throw;
            }
        }
    }
}