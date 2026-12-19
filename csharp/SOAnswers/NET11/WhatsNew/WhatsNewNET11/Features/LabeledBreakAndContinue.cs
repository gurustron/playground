namespace WhatsNewNET11.Features;

public class LabeledBreakAndContinue
{
    public static void Do()
    {
        int[][] x =
        [
            [1,1,0,1],
            [1,1,42,1],
            [1,1,1,1]
        ];

        outer: foreach (var arr in x)
        {
            inner: foreach (var i in arr)
            {
                Console.Write(i);
                Console.Write(' ');
                if (i == 0)
                {
                    // Console.WriteLine();
                    continue outer;
                }

                if (i == 42)
                {
                    // Console.WriteLine();
                    break outer;
                }
            }

            Console.WriteLine();
        }
    }
}