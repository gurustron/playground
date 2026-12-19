using System;
using WhatsNewNET11.Features;

namespace WhatsNewNET11.Derived.Features;

public class ClosedHierarchiesDerived
{
    public void Do()
    {
        Describe(new ExtendOpen(1));
        string Describe(ClosedHierarchies.GateState gs) => gs switch
        {
            ClosedHierarchies.Closed => "closed",
            ClosedHierarchies.Open => "open",
            // The pattern is unreachable. It has already been handled 
            // by a previous arm of the switch expression or it is impossible to match.
            // ExtendOpen => "extended open"
        };

        DescribeExtended(new ExtendOpen(42));
        string DescribeExtended(ClosedHierarchies.GateState gs) => gs switch
        {
            ClosedHierarchies.Closed => "closed",
            ExtendOpen => "extended open",
            ClosedHierarchies.Open => "open",
        };
    }

    // 'ClosedHierarchiesDerived.FromClosedBase': cannot use a closed type 'ClosedHierarchies.GateState' 
    // from another assembly as a base type.
    // public record FromClosedBase : ClosedHierarchies.Closed;

    // 'ClosedHierarchiesDerived.FromClosedBase': cannot derive from sealed type 'ClosedHierarchies.Closed'
    // public record FromClosed : ClosedHierarchies.GateState;

    public record ExtendOpen(float f) : ClosedHierarchies.Open(f);
}
