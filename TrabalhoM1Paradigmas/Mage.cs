using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoM1Paradigmas
{
    internal class Mage : Personagem
    {
        private int _mana;
        private int _magicAttack;
        public Mage(string name, int lvl = 1) 
            : base(name, lvl) 
        {
            this._mana = lvl * 10;
            this._magicAttack = 1;
        }

        protected void setMana(int mana)
        {
            this._mana = mana;
        }

        protected void decreaseMana(int manaCost)
        {
            this._mana = this._mana - manaCost;
        }

        public void fireballAttack(Personagem alvo)
        {
            int dammage = this._magicAttack * getLvl() * 10;
            int manaCost = 30;
            decreaseMana(manaCost);
            alvo.takeDammage(dammage);
            Console.WriteLine(this.getName() + " atacou " + alvo.getName() + " com uma Fireball, causando " + dammage + "de dano.");
        }
    }
}
