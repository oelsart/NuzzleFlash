using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace NuzzleFlash;

public sealed class HotSwapAttribute : Attribute;

[HotSwap]
public class NuzzleFlash : Mod
{
    public NuzzleFlash(ModContentPack content) : base(content)
    {
        var original = AccessTools.Method(typeof(InteractionWorker_Nuzzle), nameof(InteractionWorker_Nuzzle.Interacted));
        var postfix = AccessTools.Method(typeof(NuzzleFlash), nameof(NuzzleFleck));
        new Harmony("OELS.NuzzleFlash").Patch(original, postfix: postfix);
    }

    private static void NuzzleFleck(Pawn initiator)
    {
        const float Scale = 25f;
        const float RotationRate = 40f;
        const float RotationRate2 = -20f;
        var data = FleckMaker.GetDataAttachedOverlay(initiator, NuzzleDefOf.NuzzleFlash, Vector3.zero, Scale);
        data.link = new FleckAttachLink(initiator);
        initiator.MapHeld.flecks.CreateFleck(data with { rotationRate = RotationRate });
        initiator.MapHeld.flecks.CreateFleck(data with { rotationRate = RotationRate2 });
    }
}
