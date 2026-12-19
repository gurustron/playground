using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace WhatsNewNET11.Features;

public static class CollectionExpressions
{
    public static void Do(int[] array)
    {
        List<int> local = [with(capacity: 5), .. array];
        local = [with(capacity: 5), .. array];

        // killer feature
        HashSet<string> set = [with(StringComparer.OrdinalIgnoreCase), "Hello", "HELLO", "hello"];

        // Pass capacity to IList<T> (uses List<T> constructor)
        IList<int> numbers = [with(capacity: 100), 1, 2, 3]; // ICollection works too

        MyCollection<string> myCollection = ["1"];

        myCollection = [with(StringComparer.OrdinalIgnoreCase), "1"];
    }

    [CollectionBuilder(typeof(MyCollectionBuilder), "Create")]
    public class MyCollection<T> : IEnumerable<T>
    {
        private readonly T[] items;

        public MyCollection(ReadOnlySpan<T> items, IEqualityComparer<T>? _ = null)
        {
            this.items = [.. items];
        }

        public int Count => items.Length;

        public IEnumerator<T> GetEnumerator() => items.AsEnumerable().GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public static class MyCollectionBuilder
    {
        internal static MyCollection<T> Create<T>(ReadOnlySpan<T> items) => new MyCollection<T>(items);
        internal static MyCollection<T> Create<T>(IEqualityComparer<T> comparer, ReadOnlySpan<T> items) =>
            new MyCollection<T>(items, comparer);

    }

    static void Print(List<string> values) { }
    static void Print(HashSet<string> values) { }

    static void Example()
    {
        // Print([with(StringComparer.OrdinalIgnoreCase), "one", "ONE"]);
        //  The call is ambiguous between the following methods or properties: 
        // '...Print(System.Collections.Generic.List<string>)' 
        // and '...Print(System.Collections.Generic.HashSet<string>)'

        static void Use<T>(List<T> values) { }

        // Use([with(10)]);
        // The type arguments for method 'CollectionExpressions.Use<T>(List<T>)' cannot be inferred from the usage. 
        // Try specifying the type arguments explicitly.

        Use<int>([with(10)]);
    }
}

