using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Core.Mechanics.Treasure;
using Dawnsbury.Modding;
using static Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb.BarbarianFeatsDb.AnimalInstinctFeat;

namespace Dawnsbury.Mods.Feats.Classes.Gunslinger.RegisteredComponents
{
    /// <summary>
    /// A static class containing all Feat Names used for the Gunslinger
    /// </summary>
    public static class GunslingerFeatNames
    {
        /// <summary>
        /// The Gunslinger Class Selection Feat
        /// </summary>
        public static readonly FeatName GunslingerClass = ModManager.RegisterFeatName("GunslingerClassFeat", "Gunslinger");

        /// <summary>
        /// The Singular Expertise base class feature
        /// </summary>
        public static readonly FeatName SingularExpertise = ModManager.RegisterFeatName("Singular Expertise", "Singular Expertise");

        /// <summary>
        /// The Coated Munitions class feat name
        /// </summary>
        public static readonly FeatName CoatedMunitions = ModManager.RegisterFeatName("Coated Munitions", "Coated Munitions");

        /// <summary>
        /// The Hit the Dirt class feat name
        /// </summary>
        public static readonly FeatName HitTheDirt = ModManager.RegisterFeatName("Hit the Dirt", "Hit the Dirt");

        /// <summary>
        /// The Cover Fire class feat name
        /// </summary>
        public static readonly FeatName CoverFire = ModManager.RegisterFeatName("Cover Fire", "Cover Fire");

        /// <summary>
        /// The Crossbow Crack Shot class feat name
        /// </summary>
        public static readonly FeatName CrossbowCrackShot = ModManager.RegisterFeatName("Crossbow Crack Shot", "Crossbow Crack Shot");

        /// <summary>
        /// The Sword and Pistol class feat name
        /// </summary>
        public static readonly FeatName SwordAndPistol = ModManager.RegisterFeatName("Sword and Pistol", "Sword and Pistol");

        /// <summary>
        /// The Defensive Armaments class feat name
        /// </summary>
        public static readonly FeatName DefensiveArmaments = ModManager.RegisterFeatName("Defensive Armaments", "Defensive Armaments");

        /// <summary>
        /// The Fake Out class feat name
        /// </summary>
        public static readonly FeatName FakeOut = ModManager.RegisterFeatName("Fake Out", "Fake Out");

        /// <summary>
        /// The Pistol Twirl class feat name
        /// </summary>
        public static readonly FeatName PistolTwirl = ModManager.RegisterFeatName("Pistol Twirl", "Pistol Twirl");

        /// <summary>
        /// The Risky Reload class feat name
        /// </summary>
        public static readonly FeatName RiskyReload = ModManager.RegisterFeatName("Risky Reload", "Risky Reload");

        /// <summary>
        /// The Warning Shot class feat name
        /// </summary>
        public static readonly FeatName WarningShot = ModManager.RegisterFeatName("Warning Shot", "Warning Shot");

        /// <summary>
        /// The Alchemical Shot class feat name
        /// </summary>
        public static readonly FeatName AlchemicalShot = ModManager.RegisterFeatName("Alchemical Shot", "Alchemical Shot");

        /// <summary>
        /// The Black Powder Boost class feat name
        /// </summary>
        public static readonly FeatName BlackPowderBoost = ModManager.RegisterFeatName("Black Powder Boost", "Black Powder Boost {icon:Action} or {icon:TwoActions}");

        /// <summary>
        /// The Paired Shots class feat name
        /// HACK: Currently the percision damage is added from both attacks. Dawnsbury doesn't break out precision damage to check which is higher
        /// </summary>
        public static readonly FeatName PairedShots = ModManager.RegisterFeatName("Paired Shots", "Paired Shots");

        /// <summary>
        /// The Running Reload class feat name
        /// </summary>
        public static readonly FeatName RunningReload = ModManager.RegisterFeatName("Running Reload", "Running Reload");

        /// <summary>
        /// The Drifter's Juke class feat name
        /// </summary>
        public static readonly FeatName DriftersJuke = ModManager.RegisterFeatName("Drifter's Juke", "Drifter's Juke");

        /// <summary>
        /// The Pistolero's Challenge class feat name
        /// </summary>
        public static readonly FeatName PistolerosChallenge = ModManager.RegisterFeatName("Pistolero's Challenge", "Pistolero's Challenge");

        /// <summary>
        /// The Sniper's Aim class feat name
        /// </summary>
        public static readonly FeatName SnipersAim = ModManager.RegisterFeatName("Sniper's Aim", "Sniper's Aim");

        /// <summary>
        /// The Phalanx Breaker class feat name
        /// </summary>
        public static readonly FeatName PhalanxBreaker = ModManager.RegisterFeatName("Phalanx Breaker", "Phalanx Breaker");

        /// <summary>
        /// The Advanced Shooter class feat name
        /// </summary>
        public static readonly FeatName AdvancedShooter = ModManager.RegisterFeatName("Advanced Shooter", "Advanced Shooter");

        /// <summary>
        /// The Advanced Shooter Firearm class feat name
        /// </summary>
        public static readonly FeatName AdvancedShooterFirearm = ModManager.RegisterFeatName("Advanced Shooter Firearm", "Advanced Shooter Firearm");

        /// <summary>
        /// The Advanced Shooter Crossbow class feat name
        /// </summary>
        public static readonly FeatName AdvancedShooterCrossbow = ModManager.RegisterFeatName("Advanced Shooter Crossbow", "Advanced Shooter Crossbow");

        /// <summary>
        /// The Cauterize class feat name
        /// </summary>
        public static readonly FeatName Cauterize = ModManager.RegisterFeatName("Cauterize", "Cauterize");

        /// <summary>
        /// The Scatter Blast class feat name
        /// </summary>
        public static readonly FeatName ScatterBlast = ModManager.RegisterFeatName("Scatter Blast", "Scatter Blast");

        /// <summary>
        /// The Stab And Blast class feat name
        /// </summary>
        public static readonly FeatName StabAndBlast = ModManager.RegisterFeatName("Stab And Blast", "Stab And Blast");

        /// <summary>
        /// The Smoke Curtain class feat name
        /// </summary>
        public static readonly FeatName SmokeCurtain = ModManager.RegisterFeatName("Smoke Curtain", "Smoke Curtain");

        /// <summary>
        /// The Leap and Fire class feat name
        /// </summary>
        public static readonly FeatName LeapAndFire = ModManager.RegisterFeatName("Leap And Fire", "Leap And Fire");

        /// <summary>
        /// The Grit and Tenacity class feat name
        /// </summary>
        public static readonly FeatName GritAndTenacity = ModManager.RegisterFeatName("Grit And Tenacity", "Grit And Tenacity");

        /// <summary>
        /// The Bullet Split class feat name
        /// </summary>
        public static readonly FeatName BulletSplit = ModManager.RegisterFeatName("Bullet Split", "Bullet Split");

        /// <summary>
        /// The Deflecting Shot class feat name
        /// </summary>
        public static readonly FeatName DeflectingShot = ModManager.RegisterFeatName("Deflecting Shot", "Deflecting Shot");

        /// <summary>
        /// The Flesh Wound class feat name
        /// </summary>
        public static readonly FeatName FleshWound = ModManager.RegisterFeatName("Flesh Wound", "Flesh Wound");

        /// <summary>
        /// The Blast Tackle class feat name
        /// </summary>
        public static readonly FeatName BlastTackle = ModManager.RegisterFeatName("Blast Tackle", "Blast Tackle");

        /// <summary>
        /// The Headshot class feat name
        /// </summary>
        public static readonly FeatName Headshot = ModManager.RegisterFeatName("Headshot", "Headshot");

        /// <summary>
        /// The Disruptive Blur class feat nameTwo-Weapon Fusillade
        /// </summary>
        public static readonly FeatName DisruptiveBlur = ModManager.RegisterFeatName("Disruptive Blur", "Disruptive Blur");

        /// <summary>
        /// The Come At Me! class feat name
        /// </summary>
        public static readonly FeatName ComeAtMe = ModManager.RegisterFeatName("Come At Me!", "Come At Me!");

        /// <summary>
        /// The Shattering Shot class feat name
        /// </summary>
        public static readonly FeatName ShatteringShot = ModManager.RegisterFeatName("Shattering Shot", "Shattering Shot");

        /// <summary>
        /// The Unshakable Grit class feat name
        /// </summary>
        public static readonly FeatName UnshakableGrit = ModManager.RegisterFeatName("Unshakable Grit", "Unshakable Grit");

        /// <summary>
        /// The Deadeye class feat name
        /// </summary>
        public static readonly FeatName Deadeye = ModManager.RegisterFeatName("Deadeye", "Deadeye");

        /// <summary>
        /// The Called Shot class feat name
        /// </summary>
        public static readonly FeatName CalledShot = ModManager.RegisterFeatName("Called Shot", "Called Shot");

        /// <summary>
        /// The Twin Shot Knockdown class feat name
        /// </summary>
        public static readonly FeatName TwinShotKnockdown = ModManager.RegisterFeatName("Twin Shot Knockdown", "Twin Shot Knockdown");

        /// <summary>
        /// The Rebounding Assault class feat name
        /// </summary>
        public static readonly FeatName ReboundingAssault = ModManager.RegisterFeatName("Rebounding Assault", "Rebounding Assault");

        /// <summary>
        /// The Two-Weapon Fusillade class feat name
        /// </summary>
        public static readonly FeatName TwoWeaponFusillade = ModManager.RegisterFeatName("Two-Weapon Fusillade", "Two-Weapon Fusillade");

        /// <summary>
        /// The Dance of Thunder class feat name
        /// </summary>
        public static readonly FeatName DanceOfThunder = ModManager.RegisterFeatName("Dance of Thunder", "Dance of Thunder");

        /// <summary>
        /// The Showstopper class feat name
        /// </summary>
        public static readonly FeatName Showstopper = ModManager.RegisterFeatName("Showstopper", "Showstopper");

        /// <summary>
        /// The Way of the Drifter Subclass Feat Name
        /// </summary>
        public static readonly FeatName WayOfTheDrifter = ModManager.RegisterFeatName("Way of the Drifter", "Way of the Drifter");

        /// <summary>
        /// The Way of the Pistolero Subclass Feat Name
        /// </summary>
        public static readonly FeatName WayOfThePistolero = ModManager.RegisterFeatName("Way of the Pistolero", "Way of the Pistolero");

        /// <summary>
        /// The Way of the Sniper Subclass Feat Name
        /// </summary>
        public static readonly FeatName WayOfTheSniper = ModManager.RegisterFeatName("Way of the Sniper", "Way of the Sniper");

        ///// <summary>
        ///// The Way of the Triggerbrand Subclass Feat Name
        ///// TODO: Add Combination Weapons and this Subclass
        ///// </summary>
        //public static readonly FeatName WayOfTheTriggerbrand = ModManager.RegisterFeatName("Way of the Triggerbrand", "Way of the Triggerbrand");

        /// <summary>
        /// The Way of the Vanguard Subclass Feat Name
        /// </summary>
        public static readonly FeatName WayOfTheVanguard = ModManager.RegisterFeatName("Way of the Vanguard", "Way of the Vanguard");

        /// <summary>
        /// The Way of the Drifter Dedication Feat Name
        /// </summary>
        public static readonly FeatName WayOfTheDrifterDedication = ModManager.RegisterFeatName("Way of the Drifter Dedication", "Way of the Drifter Dedication");

        /// <summary>
        /// The Way of the Pistolero Dedication Feat Name
        /// </summary>
        public static readonly FeatName WayOfThePistoleroDedication = ModManager.RegisterFeatName("Way of the Pistolero Dedication", "Way of the Pistolero Dedication");

        /// <summary>
        /// Pistolero Dedication Deception
        /// </summary>
        public static readonly FeatName PistoleroDedicationDeception = ModManager.RegisterFeatName("Pistolero Dedication Deception", "Pistolero Dedication Deception");

        /// <summary>
        /// Pistolero Dedication Intimidation
        /// </summary>
        public static readonly FeatName PistoleroDedicationIntimidation = ModManager.RegisterFeatName("Pistolero Dedication Intimidation", "Pistolero Dedication Intimidation");

        /// <summary>
        /// The Way of the Sniper Dedication Feat Name
        /// </summary>
        public static readonly FeatName WayOfTheSniperDedication = ModManager.RegisterFeatName("Way of the Sniper Dedication", "Way of the Sniper Dedication");

        ///// <summary>
        ///// The Way of the Triggerbrand Dedication Feat Name
        ///// TODO: Add Combination Weapons and this Subclass
        ///// </summary>
        //public static readonly FeatName WayOfTheTriggerbrandDedication = ModManager.RegisterFeatName("Way of the Triggerbrand Dedication", "Way of the Triggerbrand Dedication");

        /// <summary>
        /// The Way of the Vanguard Dedication Feat Name
        /// </summary>
        public static readonly FeatName WayOfTheVanguardDedication = ModManager.RegisterFeatName("Way of the Vanguard Dedication", "Way of the Vanguard Dedication");

        /// <summary>
        /// The archetype's Slinger's Readiness Feat Name
        /// </summary>
        public static readonly FeatName SlingersReadiness = ModManager.RegisterFeatName("Slinger's Readiness", "Slinger's Readiness");

        /// <summary>
        /// The archetype's Practiced Reloads Feat Name
        /// </summary>
        public static readonly FeatName PracticedReloads = ModManager.RegisterFeatName("Practiced Reloads", "Practiced Reloads");

        /// <summary>
        /// The archetype's Eagle Eye Feat Name
        /// </summary>
        public static readonly FeatName EagleEye = ModManager.RegisterFeatName("Eagle Eye", "Eagle Eye");

        /// <summary>
        /// A technical feat for rolling Stealth for Initiative as a Sniper Gunslinger
        /// </summary>
        public static readonly FeatName GunslingerSniperStealthInitiative = ModManager.RegisterFeatName("Gunslinger Sniper Stealth Init", "Stealth for Initiative");

        /// <summary>
        /// A technical feat for rolling Stealth for Initiative as a Sniper Gunslinger
        /// </summary>
        public static readonly FeatName GunslingerSniperPerceptionInitiative = ModManager.RegisterFeatName("Gunslinger Sniper Perception Init", "Perception for Initiative");
    }
}
