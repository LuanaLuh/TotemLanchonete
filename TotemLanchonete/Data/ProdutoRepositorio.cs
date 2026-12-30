using System.Collections.Generic;
using MySql.Data.MySqlClient;
using TotemLanchonete.Models;

namespace TotemLanchonete.Data
{
    public class ProdutoRepositorio
    {
        public List<Produto> ListarProdutos()
        {
            List<Produto> produtos = new List<Produto>();

            string sql = "SELECT id_produto, id_categoria, nome, descricao, preco, imagem " +
                         "FROM produto ORDER BY id_categoria, nome";

            using MySqlConnection conexao = Conexao.Abrir();
            using MySqlCommand cmd = new MySqlCommand(sql, conexao);
            using MySqlDataReader leitor = cmd.ExecuteReader();

            while (leitor.Read())
            {
                produtos.Add(new Produto
                {
                    Id = leitor.GetInt32(0),
                    CategoriaId = leitor.GetInt32(1),
                    Nome = leitor.GetString(2),
                    Descricao = leitor.IsDBNull(3) ? "" : leitor.GetString(3),
                    Preco = leitor.GetDecimal(4),
                    Imagem = leitor.IsDBNull(5) ? null : (byte[])leitor.GetValue(5)
                });
            }

            return produtos;
        }
    }
}