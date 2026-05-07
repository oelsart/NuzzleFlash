using RimWorld;
using Verse;

namespace NuzzleFlash;

[DefOf]
public static class NuzzleDefOf
{
    public static FleckDef NuzzleFlash;
    
    static NuzzleDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(NuzzleDefOf));
    }
}
