using MySql.Data.MySqlClient;

namespace TotemLanchonete.Data
{
    public static class Conexao
    {
        private static readonly string stringDeConexao =
            "Server=localhost;Port=3306;Database=bd_totem;Uid=root;Pwd=12345678;";

        public static MySqlConnection Abrir()
        {
            MySqlConnection conexao = new MySqlConnection(stringDeConexao);
            conexao.Open();
            return conexao;
        }

        public static void TestarConexao()
        {
            using MySqlConnection conexao = Abrir();
        }
    }
}