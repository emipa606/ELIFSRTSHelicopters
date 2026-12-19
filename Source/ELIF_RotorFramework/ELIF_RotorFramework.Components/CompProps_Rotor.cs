using System.Collections.Generic;
using ELIF_RotorFramework.Defs;
using Verse;

namespace ELIF_RotorFramework.Components;

public class CompProps_Rotor : CompProperties
{
    public int indentTick;

    public float rotationAcceleration;

    public float rotationDeceleration;
    public float rotationMaxSpeed;

    public List<RotorDef> rotors = [];

    public CompProps_Rotor()
    {
        compClass = typeof(RotorComponent);
    }
}