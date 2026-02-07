using System;
using System.Collections.Generic;
using System.Text;

namespace TrabalhoM1Paradigmas
{
    internal class Potion: Item
    {

        private int healAmount;
        public Potion(String name, Double price, Double weight, int healAmount) : base(name, price, weight, true)
        {
            this.healAmount = healAmount;
        }
        // Usa a poção e retorna a quantidade de vida a recuperar
        public int usePotion()
        {
            Boolean success = base.useItem();
            if (success)
            {
                return this.healAmount;
            } else
            {
                return 0;
            }
        }
    }
}
