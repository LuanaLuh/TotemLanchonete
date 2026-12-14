
using MySql.Data.MySqlClient;
using System;   
using System.Collections.Generic;
using TotemLanchonete.Data;
using TotemLanchonete.Repository;
namespace TotemLanchonete
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Conexao.TestarConexao(); 
                Console.WriteLine("Ligação ao MySQL(bd_totem) OK!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao ligar ao MySQL: " +ex.Message);
            }

            Console.ReadKey();
        }
    }
}