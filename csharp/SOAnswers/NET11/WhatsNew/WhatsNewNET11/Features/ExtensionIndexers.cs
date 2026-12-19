using System;

namespace WhatsNewNET11.Features;

public class ExtensionIndexers
{
    public static void Do()
    {
        var seq = Enumerable.Sequence(0, int.MaxValue, 1)
            .Select(i =>
            {
                System.Console.WriteLine(i);
                return i;
            })
            .Where(_ => true);

        _ = seq[2];
        _ = seq[3];
    }
}

public static class FunWithIndexersExtensions
{
    extension(IEnumerable<int> sequence)
    {
        public int this[int index] => sequence.ElementAt(index);
    }

    extension<T>((T, T) vt)
    {
        public T this[int index] => index switch
        {
            0 => vt.Item1,
            1 => vt.Item2,
            _ => throw new IndexOutOfRangeException($"{index} of 0, 1")
        };
    }

    extension(int sequence)
    {
        public bool this[int index] => ((sequence >> index) & 0x1) != 0;
    }
}