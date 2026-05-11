using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace WeaponUtilityII;

internal class CompSecondaryVerb : ThingComp
{
    private bool isSecondaryVerbSelected;

    public CompProperties_SecondaryVerb Props => (CompProperties_SecondaryVerb)props;

    public bool IsSecondaryVerbSelected => isSecondaryVerbSelected;

    private Texture2D secondaryGraphic;
    
    private Texture2D mainGraphic;

    private CompEquippable EquipmentSource
    {
        get
        {
            if (field != null)
            {
                return field;
            }

            field = parent.TryGetComp<CompEquippable>();
            if (field == null)
            {
                Log.ErrorOnce($"{parent.LabelCap} has CompSecondaryVerb but no CompEquippable", 50020);
            }

            return field;
        }
    }

    public Pawn CasterPawn => Verb.caster as Pawn;

    private Verb Verb
    {
        get
        {
            field ??= EquipmentSource.PrimaryVerb;

            return field;
        }
    }

    public override IEnumerable<Gizmo> CompGetGizmosExtra()
    {
        if (CasterPawn != null && !CasterPawn.Faction.Equals(Faction.OfPlayer))
        {
            yield break;
        }

        
        if (IsSecondaryVerbSelected) {
            if (secondaryGraphic == null) {
                secondaryGraphic = ContentFinder<Texture2D>.Get(Props.secondaryCommandIcon, false);
            }
            
            
            yield return new Command_Action
            {
                action = SwitchVerb,
                defaultLabel = Props.secondaryWeaponLabel ,
                defaultDesc = Props.description,
                icon = secondaryGraphic
            };
        }
        else {

            if (mainGraphic == null) {
                mainGraphic = ContentFinder<Texture2D>.Get(Props.mainCommandIcon, false);
            }
            
            yield return new Command_Action
            {
                action = SwitchVerb,
                defaultLabel = Props.mainWeaponLabel,
                defaultDesc = Props.description,
                icon = mainGraphic
            };
        }

        
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref isSecondaryVerbSelected, "PLA_useSecondaryVerb");
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            PostAmmoDataLoaded();
        }
    }

    private void SwitchVerb()
    {
        if (!IsSecondaryVerbSelected)
        {
            EquipmentSource.PrimaryVerb.verbProps = Props.verbProps;
            isSecondaryVerbSelected = true;
        }
        else
        {
            EquipmentSource.PrimaryVerb.verbProps = parent.def.Verbs[0];
            isSecondaryVerbSelected = false;
        }
    }

    private void PostAmmoDataLoaded()
    {
        if (isSecondaryVerbSelected)
        {
            EquipmentSource.PrimaryVerb.verbProps = Props.verbProps;
        }
    }
}