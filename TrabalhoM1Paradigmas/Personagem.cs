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
            this._life = _lvl * 10;
            this._attack = _lvl * 2;
        }
        public string getName()
        {
            return this._name;
        }
        public int getLvl() {
            return this._lvl;
        }
        public void lvlUp()
        {
            this._lvl = this._lvl + 1;
        }

        protected int getLife() {
            return this._life;
        }
        protected void setLife(int life) {
            this._life = life;
        }

        public void takeDammage(int dammage) {
            this.setLife(getLife() - dammage);
        }

        public void basicAttack(Personagem alvo)
        {
            int dammage = this._attack * 2;
            alvo.takeDammage(dammage);
            Console.WriteLine(this.getName() + " atacou " + alvo.getName() + " com um ataque básico, causando " + dammage + "de dano.");
        }
    }
}
