using RimWorld;
using Verse;

namespace SSVapes;

public class CompUseEffect_SSVape : CompUseEffect
{
    public override void DoEffect(Pawn usedBy)
    {
        base.DoEffect(usedBy);
        if (parent.def == SSVapeDefOf.SSVaperRegular ||
            parent.def == SSVapeDefOf.SSVaperFruity ||
            parent.def == SSVapeDefOf.SSVaperMenthol)
        {
            SSVapeUtility.DoSSVape(usedBy, parent);
        }
    }

    public override AcceptanceReport CanBeUsedBy(Pawn p)
    {
        if (parent.def != SSVapeDefOf.SSVaperRegular &&
            parent.def != SSVapeDefOf.SSVaperMenthol &&
            parent.def != SSVapeDefOf.SSVaperFruity && parent.def != SSVapeDefOf.SSVaperEmpty)
        {
            return true;
        }

        SSVapeUtility.ChkSSVape(p, parent, out var Reason, out var Passed);
        if (Passed)
        {
            return true;
        }

        return Reason;
    }
}