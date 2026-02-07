using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoM1Paradigmas
{
    internal class Item
    {
        private String name { get; }
        private Double price { get; }
        private Double weight { get; }
        private Boolean isUsed = false;
        private Boolean IsInfinite { get; }
        public Item(String name, Double price, Double weight, Boolean IsInfinite = false  ) { 
        this.name = name;
        this.price = price;
        this.weight = weight;
        }


        // Método para usar o item, retorna true se o item foi usado com sucesso, false caso contrário
        public Boolean useItem() {
            if (!isUsed || IsInfinite) {
                Console.WriteLine("Usando o item: " + this.name);
                isUsed = true;
                return true;
            } else {
                Console.WriteLine("O item " + this.name + " já foi usado e não pode ser usado novamente.");
                return false;
            }
        }
    }
}
