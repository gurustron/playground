using System.Runtime.CompilerServices;

namespace WhatsNewNET11.Features;

public class ClosedHierarchies
{
    public void Do()
    {
        string Describe(GateState state) => state switch
        {
            Closed => "closed",
            Open(var percent) => $"{percent}% open",
            // No warning: every direct descendant of 'GateState' is handled.
            // unreachable if arm GateState _ => "" added as a last one
        };

        Describe(new Closed());
    }

    // A closed class is implicitly abstract    
    public closed record GateState;
    public sealed record Closed : GateState;
    public record Open(float Percent) : GateState;

    // You still can do public record class MoreOpen(float Percent) : Open; in another assembly

    public closed record class Tree<T>;

    public record class Leaf<T>(T Value) : Tree<T>;                       // OK: 'T' appears in the base class
    public record class Branch<T>(Tree<T> Left, Tree<T> Right) : Tree<T>; // OK: 'T' appears in the base class
    // Error: 'U' isn't used in the base class
    // public record class Constant<U>(U Value) : Tree<int> { } 
    public static T TraverseLeft<T>(Tree<T> tree) => tree switch
    {
        Leaf<T> l => l.Value,
        Branch<T> b => TraverseLeft(b.Left)
    };

    // The switch expression does not handle some null inputs (it is not exhaustive). For example, the pattern 'null' is not covered.
    public static T TraverseRight<T>(Tree<T>? tree) => tree switch
    {
        Leaf<T>(var val) => val,
        Branch<T>(var left, _) => TraverseLeft(left)
    };

    closed class C<T>;
    class D1<U1> : C<U1>;
    class D2<U2> : C<U2> where U2 : struct;

    int M1<X>(C<X> c) where X : class
    {
        // The switch expression does not handle all possible values of its input type (it is not exhaustive). 
        // For example, the pattern 'WhatsNewNET11.Features.ClosedHierarchies.C<X>' is not covered.
        return c switch
        {
            D1<X> => 1,
        };
    }

    closed class C1
    {
        public C1() { }
        public C1(int param) { }
    }

    // [IsClosedType(DerivedTypes = new Type[] { })] // Descedants for the compiler 
    // private abstract class C1
    // {
    //     [CompilerFeatureRequired("ClosedClasses")] // Blocking subtyping from other languages/compilers
    //     public C1()
    //     {
    //     }

    //     [CompilerFeatureRequired("ClosedClasses")] // Blocking subtyping from other languages/compilers
    //     public C1(int param)
    //     {
    //     }
    // }
}



