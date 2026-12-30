using System;
using System.Collections.Generic;

namespace TotemLanchonete.Models
{
    public class Venda
    {
        public DateTime DataHora { get; set; }
        public List<ItemVenda> Itens { get; set; } = new();

        public decimal Total
        {
            get
            {
                decimal soma = 0;
                foreach (ItemVenda item in Itens)
                {
                    soma += item.Subtotal;
                }
                return soma;
            }
        }
    }
}