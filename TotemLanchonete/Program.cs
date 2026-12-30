using MySql.Data.MySqlClient;
using TotemLanchonete.Data;

namespace TotemLanchonete
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                using MySqlConnection conexao = Conexao.Abrir();

                foreach (string arquivo in Directory.GetFiles(@"C:\imagens"))
                {
                    string nome = Path.GetFileNameWithoutExtension(arquivo);

                    using MySqlCommand cmd = new MySqlCommand(
                        "UPDATE produto SET imagem = @imagem WHERE nome = @nome", conexao);
                    cmd.Parameters.AddWithValue("@imagem", File.ReadAllBytes(arquivo));
                    cmd.Parameters.AddWithValue("@nome", nome);

                    int linhas = cmd.ExecuteNonQuery();
                    Console.WriteLine(nome + (linhas > 0 ? ": gravada" : ": produto não encontrado"));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}