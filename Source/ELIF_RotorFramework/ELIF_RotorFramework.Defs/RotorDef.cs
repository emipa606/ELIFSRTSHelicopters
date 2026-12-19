using System;
using RimWorld;
using Verse;

namespace ELIF_RotorFramework.Defs;

[Serializable]
public class RotorDef : Def
{
    public bool antiClockwise;

    public float bladeSize;

    public float drawLayerOffset;

    public DrawerType drawerType = DrawerType.RealtimeOnly;

    public ThingDef dust;

    public Graphic graphic = BaseContent.BadGraphic;

    public GraphicData graphicData;

    public float horizontalOffset;

    public bool isTail;
    public bool isVertical;

    public float verticalOffset;

    public override void PostLoad()
    {
        if (graphicData == null)
        {
            return;
        }

        LongEventHandler.ExecuteWhenFinished(delegate
        {
            graphicData.shaderType ??= ShaderTypeDefOf.Cutout;

            graphic = graphicData.Graphic;
        });
    }
}