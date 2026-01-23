using System.Collections.Generic;
using Verse;
using RimWorld;
using System.Linq;

namespace LegacyofTheRimCore
{
    public class ThoughtWorker_HatedXenotypePresent : ThoughtWorker_Precept
    {	
        public override string PostProcessDescription(Pawn p, string description)
        {
            var presentHatedPawns = GetPresentHatedXenotypePawns(p);
            if (!presentHatedPawns.Any())
            {
                return description;
            }
            string xenotypes = presentHatedPawns.Select(pawn => pawn.genes.Xenotype.LabelCap.ToString()).ToList().Distinct().ToCommaList(useAnd: true);
            return description.Formatted(xenotypes.Named("XENOTYPENAME"));
        }

        public override ThoughtState ShouldHaveThought(Pawn p)
        {
            if (!ModsConfig.BiotechActive || !ModsConfig.IdeologyActive)
            {
                return ThoughtState.Inactive;
            }
            return GetPresentHatedXenotypePawns(p).Any() ? ThoughtState.ActiveAtStage(0) : ThoughtState.Inactive;
        }

        private IEnumerable<Pawn> GetPresentHatedXenotypePawns(Pawn p)
        {
            if (p.Faction == null || p.Ideo == null)
            {
                yield break;
            }
            List<Pawn> list = p.MapHeld.mapPawns.SpawnedPawnsInFaction(p.Faction);
            foreach (Pawn pawn in list)
            {
                if (pawn != p && pawn.IsFreeColonist && !pawn.IsSlave && !pawn.IsPrisoner)
                {
                    if (pawn.genes != null && XenotypePreceptUtility.IsPawnHatedXenotype(pawn, p.Ideo.PreceptsListForReading))
                    {
                        yield return pawn;
                    }
                }
            }
        }
    }
}
