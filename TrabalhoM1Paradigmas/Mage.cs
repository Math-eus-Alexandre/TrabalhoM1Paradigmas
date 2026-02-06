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
        public override void lvlUp()
        {
            this.setLvl(getLvl() + 1);
            this.setMana(this._mana + getLvl() * 5);
            this._magicAttack += getLvl();
            this.setLife(this.getLife() + (this.getLvl() * 8));
            Console.WriteLine(this.getName() + " Subiu para o level " + this.getLvl());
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
            Console.WriteLine(this.getName() + " atacou " + alvo.getName() + " com uma Fireball, causando " + dammage + " de dano.");
            Console.WriteLine(alvo.getName() + " está com " + alvo.getLife() + " pontos de vida.");
        }

        public override void basicAttack(Personagem alvo)
        {
            int dammage = this._magicAttack * 2;
            alvo.takeDammage(dammage);
            Console.WriteLine(this.getName() + " atacou " + alvo.getName() + " com um ataque básico mágico à distância, causando " + dammage + " de dano.");
            Console.WriteLine(alvo.getName() + " está com " + alvo.getLife() + " pontos de vida.");
        }
    }
}
