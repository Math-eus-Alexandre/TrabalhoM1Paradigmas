using TrabalhoM1Paradigmas;

Mage mago1 = new("Matheus");

Personagem personagem1 = new("Carlos");


mago1.basicAttack(personagem1);
mago1.fireballAttack(personagem1);
mago1.lvlUp();
mago1.basicAttack(personagem1);

personagem1.basicAttack(mago1);
personagem1.lvlUp();
personagem1.basicAttack(mago1);
Potion basicPotion = new Potion("Poção de Vida", 10, 0.5, 20);

personagem1.usePotion(basicPotion);
personagem1.usePotion(basicPotion);

