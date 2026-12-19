using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace ELIF_RotorFramework.Components;

[StaticConstructorOnStartup]
public class RotorComponent : ThingComp
{
    private float spinPosition;

    private float spinRate;

    private float spinRotation;
    private int ticksSinceLastUpdate = 200;

    private CompTransporter cachedCompTransporter => parent.GetComp<CompTransporter>();

    private CompRefuelable cachedCompRefuelable => parent.GetComp<CompRefuelable>();

    private CompProps_Rotor Props => (CompProps_Rotor)props;

    public override void PostDraw()
    {
        base.PostDraw();
        foreach (var rotor in Props.rotors)
        {
            if (rotor.isVertical)
            {
                var pos = parent.TrueCenter();
                pos += parent.Rotation.FacingCell.ToVector3() * rotor.verticalOffset;
                pos += parent.Rotation.RighthandCell.ToVector3() * rotor.horizontalOffset;
                pos.y += rotor.drawLayerOffset;
                var num = rotor.bladeSize * Mathf.Sin(spinPosition);
                if (num < 0f)
                {
                    num *= -1f;
                }

                var flag = spinPosition % MathF.PI * 2f < MathF.PI;
                var vector = new Vector2(num, 1f);
                var s = new Vector3(vector.x, 1f, vector.y);
                var matrix = default(Matrix4x4);
                if (rotor.isTail)
                {
                    matrix.SetTRS(pos, parent.Rotation.AsQuat * Rot4.East.AsQuat, s);
                }
                else
                {
                    matrix.SetTRS(pos, parent.Rotation.AsQuat, s);
                }

                Graphics.DrawMesh(flag ? MeshPool.plane10 : MeshPool.plane10Flip, matrix,
                    rotor.graphic.MatAt(Rot4.North), 0);
                Graphics.DrawMesh(flag ? MeshPool.plane10Flip : MeshPool.plane10, matrix,
                    rotor.graphic.MatAt(Rot4.North), 0);
            }
            else
            {
                var pos2 = parent.TrueCenter();
                pos2 += parent.Rotation.FacingCell.ToVector3() * rotor.verticalOffset;
                pos2 += parent.Rotation.RighthandCell.ToVector3() * rotor.horizontalOffset;
                pos2.y += rotor.drawLayerOffset;
                var s2 = new Vector3(rotor.bladeSize, 1f, rotor.bladeSize);
                var matrix2 = default(Matrix4x4);
                matrix2.SetTRS(pos2, Quaternion.Euler(1f, rotor.antiClockwise ? 0f - spinRotation : spinRotation, 1f),
                    s2);
                Graphics.DrawMesh(MeshPool.plane10, matrix2, rotor.graphic.MatAt(Rot4.North), 0);
            }
        }
    }

    public override void PostSpawnSetup(bool respawningAfterLoad)
    {
        if (!respawningAfterLoad && cachedCompRefuelable is { HasFuel: true })
        {
            spinRate = Props.rotationMaxSpeed;
        }
    }

    public override void CompTick()
    {
        base.CompTick();
        if (Current.Game.tickManager.CurTimeSpeed == TimeSpeed.Paused)
        {
            return;
        }

        ticksSinceLastUpdate++;
        if (ticksSinceLastUpdate >= Props.indentTick)
        {
            ticksSinceLastUpdate = 0;
            var compTransporter = cachedCompTransporter;
            var compRefuelable = cachedCompRefuelable;
            var rotorActive = compTransporter is
            {
                LoadingInProgressOrReadyToLaunch: true
            } && (compTransporter.innerContainer.Count > 0 || compTransporter.AnythingLeftToLoad);
            if (compTransporter != null && compRefuelable != null && rotorActive && compRefuelable.HasFuel)
            {
                if (spinRate < Props.rotationMaxSpeed)
                {
                    if (spinRate <= 0f)
                    {
                        spinRate = Props.rotationAcceleration;
                    }
                    else if (spinRate > Props.rotationMaxSpeed)
                    {
                        spinRate = Props.rotationMaxSpeed;
                    }
                    else
                    {
                        spinRate += Props.rotationAcceleration;
                    }
                }
            }
            else if (spinRate <= 0f)
            {
                spinRate = 0f;
            }
            else
            {
                spinRate -= Props.rotationDeceleration;
            }

            if (spinRate > 0f && parent.Map != null)
            {
                foreach (var rotor in Props.rotors)
                {
                    if (rotor.dust == null)
                    {
                        continue;
                    }

                    var exactPosition = parent.TrueCenter();
                    exactPosition += parent.Rotation.FacingCell.ToVector3() * rotor.verticalOffset;
                    exactPosition += parent.Rotation.RighthandCell.ToVector3() * rotor.horizontalOffset;
                    var moteThrown = (MoteThrown)ThingMaker.MakeThing(rotor.dust);
                    moteThrown.rotationRate = Rand.Range(-90f, 90f);
                    moteThrown.exactPosition = exactPosition;
                    GenSpawn.Spawn(moteThrown, parent.Position, parent.Map);
                }
            }
        }

        if (!(spinRate > 0f))
        {
            return;
        }

        spinPosition += spinRate / (int)Current.Game.tickManager.CurTimeSpeed;
        spinRotation += spinRate * 10f / (int)Current.Game.tickManager.CurTimeSpeed;
        if (spinRotation > 360f)
        {
            spinRotation -= 360f;
        }
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref ticksSinceLastUpdate, "updateCounter");
        Scribe_Values.Look(ref spinRate, "SpinRate");
        Scribe_Values.Look(ref spinPosition, "SpinPosition");
    }
}