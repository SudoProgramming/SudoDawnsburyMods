using System;
using System.Collections.Generic;
using System.Text;
using Dawnsbury.Core;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Core.Mechanics.Treasure;
using Dawnsbury.Modding;
using static Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb.BarbarianFeatsDb.AnimalInstinctFeat;

namespace Dawnsbury.Mods.Items.Firearms.RegisteredComponents
{
    public static class FirearmItemNames
    {
        // Simple Ranged Firearm Weapons
        //  - Air Repeater
        public static readonly ItemName AirRepeater = ModManager.RegisterNewItemIntoTheShop("Air Repeater", itemName =>
            new Item(itemName, FirearmModdedIllustrations.AirRepeater, "Air Repeater", 0, 3, Trait.Agile, Trait.Repeating, Trait.Firearm, Trait.Simple)
                .WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Piercing) { Sfx = FirearmSFXNames.SmallFirearm1 }
                    .WithRangeIncrement(6))
                .WithMainTrait(FirearmTraits.WeaponAirRepeater));

        //  - Coat Pistol
        public static readonly ItemName CoatPistol = ModManager.RegisterNewItemIntoTheShop("Coat Pistol", itemName =>
                new Item(itemName, FirearmModdedIllustrations.CoatPistol, "Coat Pistol", 0, 3, Trait.FatalD8, FirearmTraits.Concussive, Trait.Firearm, Trait.Simple, Trait.Reload1)
                    .WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.SmallFirearm2 }
                        .WithRangeIncrement(6))
                    .WithMainTrait(FirearmTraits.WeaponCoatPistol));

        //  - Fire Lance
        public static readonly ItemName FireLance = ModManager.RegisterNewItemIntoTheShop("Fire Lance", itemName =>
               new Item(itemName, FirearmModdedIllustrations.FireLance, "Fire Lance", 0, 3, Trait.FatalD10, Trait.Firearm, Trait.Simple, Trait.Reload2, Trait.TwoHanded)
                   .WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Piercing) { Sfx = FirearmSFXNames.LargeFirearm1 }
                       .WithRangeIncrement(2))
                   .WithMainTrait(FirearmTraits.WeaponFireLance));

        //  - Flintlock Musket
        public static readonly ItemName FlintlockMusket = ModManager.RegisterNewItemIntoTheShop("Flintlock Musket", itemName =>
               new Item(itemName, FirearmModdedIllustrations.FlintlockMusket, "Flintlock Musket", 0, 4, Trait.FatalD10, FirearmTraits.Concussive, Trait.Firearm, Trait.Simple, Trait.Reload1, Trait.TwoHanded)
                   .WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.LargeFirearm2 }
                       .WithRangeIncrement(14))
                   .WithMainTrait(FirearmTraits.WeaponFlintlockMusket));

        //  - Flintlock Pistol
        public static readonly ItemName FlintlockPistol = ModManager.RegisterNewItemIntoTheShop("Flintlock Pistol", itemName =>
               new Item(itemName, FirearmModdedIllustrations.FlintlockPistol, "Flintlock Pistol", 0, 3, Trait.FatalD8, FirearmTraits.Concussive, Trait.Firearm, Trait.Simple, Trait.Reload1)
                   .WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.SmallFirearm2 }
                       .WithRangeIncrement(8))
                   .WithMainTrait(FirearmTraits.WeaponFlintlockPistol));

        //  - Hand Cannon
        public static readonly ItemName HandCannon = ModManager.RegisterNewItemIntoTheShop("Hand Cannon", itemName =>
               new Item(itemName, FirearmModdedIllustrations.HandCannon, "Hand Cannon", 0, 3, Trait.FatalD8, FirearmTraits.Modular, Trait.Firearm, Trait.Simple, Trait.Reload1)
                   .WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.SmallFirearm2 }
                       .WithRangeIncrement(6))
                   .WithMainTrait(FirearmTraits.WeaponHandCannon));

        //  - Long Air Repeater
        public static readonly ItemName LongAirRepeater = ModManager.RegisterNewItemIntoTheShop("Long Air Repeater", itemName =>
               new Item(itemName, FirearmModdedIllustrations.LongAirRepeater, "Long Air Repeater", 0, 5, Trait.Repeating, Trait.Firearm, Trait.Simple)
                   .WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Piercing) { Sfx = FirearmSFXNames.SmallFirearm1 }
                       .WithRangeIncrement(12))
                   .WithMainTrait(FirearmTraits.WeaponLongAirRepeater));

        // Martial Ranged Firearm Weapons
        //  - Arquebus
        public static readonly ItemName Arquebus = ModManager.RegisterNewItemIntoTheShop("Arquebus", itemName =>
                new Item(itemName, FirearmModdedIllustrations.Arquebus, "Arquebus", 0, 5, Trait.FatalD12, FirearmTraits.Kickback, FirearmTraits.Concussive, Trait.Firearm, Trait.Martial, Trait.Reload1, Trait.TwoHanded)
                    .WithWeaponProperties(new WeaponProperties("1d8", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.LargeFirearm1 }
                        .WithRangeIncrement(30))
                    .WithMainTrait(FirearmTraits.WeaponArquebus));

        //  - Blunderbuss
        public static readonly ItemName Blunderbuss = ModManager.RegisterNewItemIntoTheShop("Blunderbuss", itemName =>
                new Item(itemName, FirearmModdedIllustrations.Blunderbuss, "Blunderbuss", 0, 4, FirearmTraits.Concussive, FirearmTraits.Scatter10, Trait.Firearm, Trait.Martial, Trait.Reload1, Trait.TwoHanded)
                    .WithWeaponProperties(new WeaponProperties("1d8", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.LargeFirearm2 }
                        .WithRangeIncrement(8))
                    .WithMainTrait(FirearmTraits.WeaponBlunderbuss));

        //  - Clan Pistol
        public static readonly ItemName ClanPistol = ModManager.RegisterNewItemIntoTheShop("Clan Pistol", itemName =>
                new Item(itemName, FirearmModdedIllustrations.ClanPistol, "Clan Pistol", 0, 0, Trait.Dwarf, Trait.FatalD10, FirearmTraits.Concussive, Trait.Firearm, Trait.Martial, Trait.Reload1)
                    .WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.SmallFirearm2 }
                        .WithRangeIncrement(16))
                    .WithMainTrait(FirearmTraits.WeaponClanPistol));

        //  - Double-barreled Musket
        public static readonly ItemName DoublebarreledMusket = ModManager.RegisterNewItemIntoTheShop("Double-barreled Musket", itemName =>
                new Item(itemName, FirearmModdedIllustrations.DoublebarreledMusket, "Double-barreled Musket", 0, 5, Trait.FatalD10, FirearmTraits.Concussive, FirearmTraits.DoubleBarrel, Trait.Firearm, Trait.Martial, Trait.Reload1, Trait.TwoHanded)
                    .WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.LargeFirearm1 }
                        .WithRangeIncrement(12))
                    .WithMainTrait(FirearmTraits.WeaponDoublebarreledMusket));

        //  - Double-barreled Pistol
        public static readonly ItemName DoublebarreledPistol = ModManager.RegisterNewItemIntoTheShop("Double-barreled Pistol", itemName =>
                new Item(itemName, FirearmModdedIllustrations.DoublebarreledPistol, "Double-barreled Pistol", 0, 4, Trait.FatalD8, FirearmTraits.Concussive, FirearmTraits.DoubleBarrel, Trait.Firearm, Trait.Martial, Trait.Reload1)
                    .WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.SmallFirearm1 }
                        .WithRangeIncrement(6))
                    .WithMainTrait(FirearmTraits.WeaponDoublebarreledPistol));

        //  - Dragon Mouth Pistol
        public static readonly ItemName DragonMouthPistol = ModManager.RegisterNewItemIntoTheShop("Dragon Mouth Pistol", itemName =>
                new Item(itemName, FirearmModdedIllustrations.DragonMouthPistol, "Dragon Mouth Pistol", 0, 5, Trait.FatalD8, FirearmTraits.Concussive, FirearmTraits.Scatter5, Trait.Firearm, Trait.Martial, Trait.Reload1)
                    .WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.SmallFirearm2 }
                        .WithRangeIncrement(4))
                    .WithMainTrait(FirearmTraits.WeaponDragonMouthPistol));

        //  - Dueling Pistol
        public static readonly ItemName DuelingPistol = ModManager.RegisterNewItemIntoTheShop("Dueling Pistol", itemName =>
                new Item(itemName, FirearmModdedIllustrations.DuelingPistol, "Dueling Pistol", 0, 6, Trait.FatalD10, FirearmTraits.Concussive, Trait.Firearm, Trait.Martial, Trait.Reload1)
                    .WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.SmallFirearm1 }
                        .WithRangeIncrement(12))
                    .WithMainTrait(FirearmTraits.WeaponDuelingPistol));

        //  - Harmona Gun
        public static readonly ItemName HarmonaGun = ModManager.RegisterNewItemIntoTheShop("Harmona Gun", itemName =>
                new Item(itemName, FirearmModdedIllustrations.HarmonaGun, "Harmona Gun", 0, 5, FirearmTraits.Kickback, Trait.Firearm, Trait.Martial, Trait.Reload1, Trait.TwoHanded)
                    .WithWeaponProperties(new WeaponProperties("1d10", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.LargeFirearm2 }
                        .WithRangeIncrement(30))
                    .WithMainTrait(FirearmTraits.WeaponHarmonaGun));

        //  - Jezail
        public static readonly ItemName Jezail = ModManager.RegisterNewItemIntoTheShop("Jezail", itemName =>
                new Item(itemName, FirearmModdedIllustrations.Jezail, "Jezail", 0, 5, FirearmTraits.Concussive, FirearmTraits.FatalAimD12, Trait.ItemWithVariableGrip, Trait.Firearm, Trait.Martial, Trait.Reload1)
                    .WithWeaponProperties(new WeaponProperties("1d8", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.LargeFirearm1 }
                        .WithRangeIncrement(18))
                    .WithMainTrait(FirearmTraits.WeaponJezail));

        //  - Mithral Tree
        public static readonly ItemName MithralTree = ModManager.RegisterNewItemIntoTheShop("Mithral Tree", itemName =>
                new Item(itemName, FirearmModdedIllustrations.MithralTree, "Mithral Tree", 0, 5, Trait.Elf, Trait.FatalD10, FirearmTraits.Concussive, FirearmTraits.Parry, Trait.Firearm, Trait.Martial, Trait.Reload1, Trait.TwoHanded)
                    .WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.LargeFirearm2 }
                        .WithRangeIncrement(30))
                    .WithMainTrait(FirearmTraits.WeaponMithralTree));

        //  - Pepperbox
        public static readonly ItemName Pepperbox = ModManager.RegisterNewItemIntoTheShop("Pepperbox", itemName =>
                new Item(itemName, FirearmModdedIllustrations.Pepperbox, "Pepperbox", 0, 6, Trait.FatalD8, FirearmTraits.Concussive, Trait.Firearm, Trait.Martial, Trait.Reload1)
                    .WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.LargeFirearm1 }
                        .WithRangeIncrement(12))
                    .WithMainTrait(FirearmTraits.WeaponPepperbox));

        //  - Slide Pistol
        public static readonly ItemName SlidePistol = ModManager.RegisterNewItemIntoTheShop("Slide Pistol", itemName =>
                new Item(itemName, FirearmModdedIllustrations.SlidePistol, "Slide Pistol", 0, 8, Trait.FatalD10, FirearmTraits.Concussive, Trait.Firearm, Trait.Martial, Trait.Reload1)
                    .WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.SmallFirearm1 }
                        .WithRangeIncrement(6))
                    .WithMainTrait(FirearmTraits.WeaponSlidePistol));

        // Repeating Heavy Crossbow
        public static readonly ItemName HeavyCrossbow = ModManager.RegisterNewItemIntoTheShop("Repeating Heavy Crossbow", itemName =>
                new Item(itemName, IllustrationName.HeavyCrossbow, "Repeating Heavy Crossbow", 0, 5, Trait.Uncommon, Trait.Reload1, FirearmTraits.DummyRepeating5, Trait.Crossbow, Trait.Martial, Trait.TwoHanded)
                    .WithWeaponProperties(new WeaponProperties("1d10", DamageKind.Piercing)
                        .WithRangeIncrement(36))
                    .WithMainTrait(FirearmTraits.WeaponRepeatingHeavyCrossbow));

        // Advanced Ranged Firearm Weapons
        //  - Dwarven Scattergun
        public static readonly ItemName DwarvenScattergun = ModManager.RegisterNewItemIntoTheShop("Dwarven Scattergun", itemName =>
                new Item(itemName, FirearmModdedIllustrations.DwarvenScattergun, "Dwarven Scattergun", 0, 5, Trait.Dwarf, FirearmTraits.Concussive, FirearmTraits.Kickback, FirearmTraits.Scatter10, Trait.Firearm, Trait.Advanced, Trait.Reload1, Trait.TwoHanded)
                    .WithWeaponProperties(new WeaponProperties("1d8", DamageKind.Bludgeoning) { Sfx = FirearmSFXNames.LargeFirearm1 }
                        .WithRangeIncrement(10))
                    .WithMainTrait(FirearmTraits.WeaponDwarvenScattergun));

        //  - Flingflenser
        public static readonly ItemName Flingflenser = ModManager.RegisterNewItemIntoTheShop("Flingflenser", itemName =>
                new Item(itemName, FirearmModdedIllustrations.Flingflenser, "Flingflenser", 0, 3, Trait.Goblin, Trait.Backstabber, Trait.FatalD10, FirearmTraits.Scatter5, Trait.Firearm, Trait.Advanced, Trait.Reload1, Trait.TwoHanded)
                    .WithWeaponProperties(new WeaponProperties("1d8", DamageKind.Slashing) { Sfx = FirearmSFXNames.LargeFirearm2 }
                        .WithRangeIncrement(6))
                    .WithMainTrait(FirearmTraits.WeaponFlingflenser));

        // Advanced Ranged Crossbow Weapons
        // Repeating Crossbow
        public static readonly ItemName RepeatingCrossbow = ModManager.RegisterNewItemIntoTheShop("Repeating Crossbow", itemName =>
                new Item(itemName, IllustrationName.HeavyCrossbow, "Repeating Crossbow", 0, 6, Trait.Uncommon, Trait.Repeating, Trait.Crossbow, Trait.Martial, Trait.TwoHanded)
                    .WithWeaponProperties(new WeaponProperties("1d8", DamageKind.Piercing)
                        .WithRangeIncrement(24))
                    .WithMainTrait(FirearmTraits.WeaponRepeatingCrossbow));

        // Attachable Weapons
        public static readonly ItemName Bayonet = ModManager.RegisterNewItemIntoTheShop("Bayonet", itemName =>
            {
                Item bayonet = new Item(itemName, FirearmModdedIllustrations.Bayonet, "Bayonet", 0, 1, Trait.Agile, Trait.Finesse, Trait.Martial, Trait.Knife, FirearmTraits.AttachedWeapon, FirearmTraits.Bayonet);
        bayonet.WithRuneProperties(new RuneProperties("Bayonet", FirearmRuneKind.Bayonet, "An attachable blade for firearms and crossbows.", "Attach this to a firearm or crossbow {Red}(By dragging it onto the item){/Red}.\n\nAdds an agile and finesse Knife that deals 1d4 slashing. This blade will use all runes from its attached weapon.", item =>
                {
            item.Traits.Add(FirearmTraits.AttachedWeapon);
            item.Traits.Add(FirearmTraits.Bayonet);
            item.Tag = new AttachedWeapon(bayonet, item, new WeaponProperties("1d4", DamageKind.Slashing));
        })
                        .WithCanBeAppliedTo((Item rune, Item weapon) =>
                        {
            if (!weapon.HasTrait(Trait.Firearm) && !weapon.HasTrait(Trait.Crossbow))
            {
                return "Must be attached to a Firearm or Crossbow";
            }
            else if (weapon.HasTrait(FirearmTraits.AttachedWeapon))
            {
                return "A weapon attachment is already attached.";
            }

            return null;
        }));
                return bayonet;
            });

        public static readonly ItemName FirearmStock = ModManager.RegisterNewItemIntoTheShop("Reinforced Stock", itemName =>
            {
                Item reinforcedStock = new Item(itemName, FirearmModdedIllustrations.ReinforcedStock, "Reinforced Stock", 0, 1, Trait.Finesse, Trait.Martial, Trait.Club, FirearmTraits.AttachedWeapon, FirearmTraits.ReinforcedStock);
                return reinforcedStock
                    .WithRuneProperties(new RuneProperties("Stock", FirearmRuneKind.ReinforcedStock, "A reinforced stock is a weighted crossbow, firearm haft, or grip customized for striking in melee.", "Attach this to a firearm or crossbow {Red}(By dragging it onto the item){/Red}.\n\nAdds a finesse Club that deals 1d4 bludgening or 1d8 if the item this is attached to is Two-Handed. This club will use all runes from its attached weapon.", item =>
                    {
        item.Traits.Add(FirearmTraits.AttachedWeapon);
        item.Traits.Add(FirearmTraits.ReinforcedStock);
        item.Tag = new AttachedWeapon(reinforcedStock, item,
            (Item weaponAttachedTo) =>
            {
                return weaponAttachedTo.HasTrait(Trait.TwoHanded);
            }, new WeaponProperties("1d4", DamageKind.Bludgeoning), new WeaponProperties("1d8", DamageKind.Bludgeoning));
    })
                        .WithCanBeAppliedTo((Item rune, Item weapon) =>
                        {
        if (!weapon.HasTrait(Trait.Firearm) && !weapon.HasTrait(Trait.Crossbow))
        {
            return "Must be attached to a Firearm or Crossbow";
        }
        else if (weapon.HasTrait(FirearmTraits.AttachedWeapon))
        {
            return "A weapon attachment is already attached.";
        }

        return null;
    }));
            });

        // Other Items
        //  - Firearm Stabalizer
        public static readonly ItemName FirearmStabalizer = ModManager.RegisterNewItemIntoTheShop("Firearm Stabalizer", itemName =>
{
    Item firearmStabalizer = new Item(itemName, FirearmModdedIllustrations.FirearmStabalizer, "Firearm Stabalizer", 0, 1, FirearmTraits.FirearmStabalizer);
    return firearmStabalizer
        .WithRuneProperties(new RuneProperties("Stabalized", FirearmRuneKind.FirearmStabalizer, "The ferocious kickback of firearms is part of the functionality that makes them so appealing as weapons, but it can also present a barrier in wielding them effectively.", "Attach this to a firearm or crossbow {Red}(By dragging it onto the item){/Red}.\n\nReduce the circumstance penality from the Kickback trait to -1.", item =>
        {
            item.Traits.Add(FirearmTraits.FirearmStabalizer);
        })
        .WithCanBeAppliedTo((Item rune, Item weapon) =>
        {
            if (!weapon.HasTrait(Trait.Firearm) && !weapon.HasTrait(Trait.Crossbow))
            {
                return "Must be attached to a Firearm or Crossbow";
            }

            return null;
        }));
});

        // Other Items
        //  - Tripod
        public static readonly ItemName Tripod = ModManager.RegisterNewItemIntoTheShop("Tripod", itemName =>
{
    Item tripod = new Item(itemName, FirearmModdedIllustrations.Tripod, "Tripod", 0, 2, FirearmTraits.Tripod);
    return tripod
        .WithRuneProperties(new RuneProperties("Tripod", FirearmRuneKind.Tripod, "The ferocious kickback of firearms is part of the functionality that makes them so appealing as weapons, but it can also present a barrier in wielding them effectively.", "Attach this to a firearm or crossbow {Red}(By dragging it onto the item){/Red}.\n\nRequires an action to setup then removes the -2 circumstance penality from the Kickback trait. This will require another action to resetup if a movement action is taken.", item =>
        {
            item.Traits.Add(FirearmTraits.Tripod);
        })
        .WithCanBeAppliedTo((Item rune, Item weapon) =>
        {
            if (!weapon.HasTrait(Trait.Firearm) && !weapon.HasTrait(Trait.Crossbow))
            {
                return "Must be attached to a Firearm or Crossbow";
            }

            return null;
        }));
});

        // Other Items
        //  - Silencer
        public static readonly ItemName Silencer = ModManager.RegisterNewItemIntoTheShop("Silencer", itemName =>
{
    Item silencer = new Item(itemName, FirearmModdedIllustrations.Silencer, "Silencers", 0, 2, FirearmTraits.Silencer);
    return silencer
        .WithRuneProperties(CreateSilencerRuneProperties()
        .WithCanBeAppliedTo((Item rune, Item weapon) =>
        {
            if (!weapon.HasTrait(Trait.Firearm))
            {
                return "Must be attached to a Firearm";
            }
            else if (weapon.HasTrait(FirearmTraits.Scatter5) || weapon.HasTrait(FirearmTraits.Scatter10))
            {
                return "Can't be attacked to a weapon with Scatter";
            }

            return null;
        }));
});

        /// <summary>
        /// Creates the run properties for a silencer
        /// </summary>
        /// <param name="isSpent">True if spent and false otherwise</param>
        /// <returns>The rune properties</returns>
        private static RuneProperties CreateSilencerRuneProperties(bool isSpent = false)
        {
            return new RuneProperties(isSpent ? string.Empty : "Silenced", FirearmRuneKind.Silencer, "One of the more prolifically used devices developed in the infamous Alkenstar Gunworks, these small firearm components are capable of muffling most of the weapons' explosive sound when fired.", "{Red}{b}NOTE: THIS IS ONLY USED BY THE SNIPER'S GHOST SHOT FEATURE{/b}{/Red}\n\nAttach this to a non-scatter firearm {Red}(By dragging it onto the item){/Red}.\n\nA box of silencers that you attach to the weapon for the Ghost Shot action. After a firearm is fired with a silencer, it will break and can be replaced for free outside of combat.", item =>
            {
                item.Traits.Add(FirearmTraits.Silencer);
            });
        }
    }
}
