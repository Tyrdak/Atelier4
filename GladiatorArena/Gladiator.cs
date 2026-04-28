namespace GladiatorArena;

public class Gladiator(string name, int health, int strength, int armor)
{
    public string Name { get; } = name;
    public int Health { get; private set; } = health;
    public int Strength { get; private set; } = strength;
    public int Armor { get; private set; } = armor;

    public void Attack(Gladiator opponent, IDice dice)
    {
        var score = dice.Roll();
        if (score < 1 || score > 6)
            throw new ArgumentOutOfRangeException(nameof(score), score, "Dice roll must be in 1..6.");
        throw new NotImplementedException("To be done");
    }
}
