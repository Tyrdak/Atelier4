using GladiatorArena;
using GladiatorArena.Tests.TestDoubles;

namespace GladiatorArena.Tests;

[TestClass]
public class GladiatorAttackTests
{
    [TestMethod]
    [DataRow(0)]
    [DataRow(7)]
    [DataRow(-1)]
    public void Attack_LanceQuandDeHorsPlage(int valeurTruquee)
    {
        var attaquant = new Gladiator("Spartacus", health: 100, strength: 10, armor: 2);
        var defenseur = new Gladiator("Crixus", health: 100, strength: 8, armor: 4);
        var de = new FixedDice(valeurTruquee);

        Action act = () => attaquant.Attack(defenseur, de);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act);
    }

    [TestMethod]
    public void Attack_LanceQuandGladiateurSAttaqueLuiMeme()
    {
        var spartacus = new Gladiator("Spartacus", health: 100, strength: 10, armor: 2);
        var de = new FixedDice(3);

        Action act = () => spartacus.Attack(spartacus, de);

        Assert.ThrowsExactly<InvalidOperationException>(act);
    }

    [TestMethod]
    public void Attack_AttaqueStandard_DefenseurPerdDePlusForceMoinsArmure()
    {
        var attaquant = new Gladiator("Spartacus", health: 100, strength: 10, armor: 2);
        var defenseur = new Gladiator("Crixus", health: 100, strength: 8, armor: 4);
        var de = new FixedDice(3);

        attaquant.Attack(defenseur, de);

        // 3 (dé) + 10 (force) - 4 (armure) = 9
        Assert.AreEqual(91, defenseur.Health);
    }

    [TestMethod]
    public void Attack_DeuxAttaquesConsecutives_LesDegatsSAccumulent()
    {
        var attaquant = new Gladiator("Spartacus", health: 100, strength: 10, armor: 2);
        var defenseur = new Gladiator("Crixus", health: 100, strength: 8, armor: 4);
        var de = new SequenceDice(3, 5);

        attaquant.Attack(defenseur, de);
        attaquant.Attack(defenseur, de);

        // 1re: 3 + 10 - 4 =  9 -> 91
        // 2e:  5 + 10 - 4 = 11 -> 80
        Assert.AreEqual(80, defenseur.Health);
    }

    [TestMethod]
    public void Attack_ArmureSuperieureALaForce_NeFaitAucunDegat()
    {
        var attaquant = new Gladiator("Spartacus", health: 100, strength: 2, armor: 1);
        var tank = new Gladiator("Murmillo", health: 100, strength: 5, armor: 50);
        var de = new FixedDice(3);

        attaquant.Attack(tank, de);

        // 3 + 2 - 50 = -45 -> clamp à 0
        Assert.AreEqual(100, tank.Health);
    }

    [TestMethod]
    public void Attack_CoupCritique_DoubleDeEtForceAvantArmure()
    {
        var attaquant = new Gladiator("Spartacus", health: 100, strength: 10, armor: 2);
        var defenseur = new Gladiator("Crixus", health: 100, strength: 8, armor: 4);
        var de = new FixedDice(6);

        attaquant.Attack(defenseur, de);

        // (6 + 10) * 2 - 4 = 28
        Assert.AreEqual(72, defenseur.Health);
    }

    [TestMethod]
    public void Attack_DegatsSuperieursAuxPV_HealthClampAZero()
    {
        var attaquant = new Gladiator("Spartacus", health: 100, strength: 50, armor: 2);
        var defenseur = new Gladiator("Crixus", health: 5, strength: 8, armor: 0);
        var de = new FixedDice(6);

        attaquant.Attack(defenseur, de);

        Assert.AreEqual(0, defenseur.Health);
    }
}
