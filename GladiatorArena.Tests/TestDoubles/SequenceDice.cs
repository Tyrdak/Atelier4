using GladiatorArena;

namespace GladiatorArena.Tests.TestDoubles;

public class SequenceDice(params int[] values) : IDice
{
    private int index;
    public int Roll() => values[index++];
}
