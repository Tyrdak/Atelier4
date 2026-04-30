# Atelier 4 — Arène TDD

Implémentation en C# d'une logique de combat de gladiateur en **TDD** strict (Red / Green / Refactor), avec **inversion de contrôle** sur le dé pour rendre les tests déterministes.

## Stack

- .NET 10
- MSTest 4

## Structure

- `GladiatorArena/` — bibliothèque (`Gladiator`, `IDice`, `Dice`)
- `GladiatorArena.Tests/` — tests unitaires + `TestDoubles/` (`FixedDice`, `SequenceDice`)

## Lancer les tests

```bash
dotnet test
```

## Backlog couvert (TDD)

| # | Comportement |
|---|---|
| 1 | Erreur : dé truqué hors 1..6 (`ArgumentOutOfRangeException`) |
| 2 | Erreur : un gladiateur ne peut s'attaquer lui-même (`InvalidOperationException`) |
| 3 | Attaque standard : `Health -= max(0, dé + force - armure)` |
| 4 | 2 attaques consécutives : les dégâts s'accumulent (test de couverture) |
| 5 | Armure plus forte : aucun dégât négatif (clamp à 0) |
| 6 | Coup critique (dé == 6) : `(dé + force) * 2 - armure` |
| 7 | Mort : `Health` clampé à 0 lors d'un coup létal |
