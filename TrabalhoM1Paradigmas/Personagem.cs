using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoM1Paradigmas
{
    internal class Personagem
    {
        private string _name;
        private int _lvl;
        private int _life;
        private int _attack;
        public Personagem(string name, int lvl = 1) {
            this._name = name;
            this._lvl = lvl;
            this._life = 100;
            this._attack = 1;
        }
        public string getName()
        {
            return this._name;
        }
        public int getLvl() {
            return this._lvl;
        }
        protected void setLvl(int level)
        {
            this._lvl = level;
        }
        public virtual void lvlUp()
        {
            this.setLvl(this._lvl + 1);
            this.setLife(this._life + (this._lvl * 10));
            this.setAttack(this._attack +  (this._lvl));
            Console.WriteLine(this.getName() + " Subiu para o level " + this.getLvl());
        }

        public void setAttack(int attack)
        {
            this._attack = attack;
        }

        public int getLife() {
            return this._life;
        }
        protected void setLife(int life) {
            this._life = life;
        }

        public void usePotion(Potion potion)
        {
            int healAmount = potion.usePotion();

            this.setLife(this.getLife() + healAmount);

            Console.WriteLine(this.getName() + " usou uma poção e recuperou " + healAmount + " de vida e está com " + getLife() + " de HP");
        }

        public void takeDammage(int dammage) {
            this.setLife(getLife() - dammage);
        }

        public virtual void basicAttack(Personagem alvo)
        {
            int dammage = this._attack * 2;
            alvo.takeDammage(dammage);
            Console.WriteLine(this.getName() + " atacou " + alvo.getName() + " com um ataque básico, causando " + dammage + " de dano.");
            Console.WriteLine(alvo.getName() + " está com " + alvo.getLife() + " pontos de vida.");
        }
    }
}
