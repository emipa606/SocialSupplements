using RimWorld;
using Verse;

namespace SSScent;

public class ThoughtWorker_SSScenter : ThoughtWorker
{
    private readonly HediffDef SSHedCheckNeutral = HediffDefSSScents.HedSSScentNeutral;

    protected override ThoughtState CurrentSocialStateInternal(Pawn p, Pawn otherPawn)
    {
        if (!otherPawn.RaceProps.Humanlike || !RelationsUtility.PawnsKnowEachOther(p, otherPawn))
        {
            return false;
        }

        if (!p.health.capacities.CapableOf(PawnCapacityDefOf.Breathing))
        {
            return false;
        }

        Hediff SShedneutral;
        if (otherPawn.health == null)
        {
            SShedneutral = null;
        }
        else
        {
            var hedSet = otherPawn.health.hediffSet;
            SShedneutral = hedSet?.GetFirstHediffOfDef(SSHedCheckNeutral);
        }

        if (SShedneutral is not { Visible: true })
        {
            return false;
        }

        return ThoughtState.ActiveAtStage(0);
    }

    [DefOf]
    private static class HediffDefSSScents
    {
        public static HediffDef HedSSScentNeutral;
    }
}