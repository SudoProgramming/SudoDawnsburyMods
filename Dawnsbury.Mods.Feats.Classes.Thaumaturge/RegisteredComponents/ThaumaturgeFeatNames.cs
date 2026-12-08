using System;
using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Core.Mechanics.Zoning;
using Dawnsbury.Modding;

namespace Dawnsbury.Mods.Feats.Classes.Thaumaturge.RegisteredComponents
{
    /// <summary>
    /// A static class containing all Feat Names used for the Thaumaturge
    /// </summary>
    public static class ThaumaturgeFeatNames
    {
        /// <summary>
        /// The Thaumaturge Class Selection Feat
        /// </summary>
        public static readonly FeatName ThaumaturgeClass = ModManager.RegisterFeatName("ThaumaturgeClassFeat", "Thaumaturge");

        /// <summary>
        /// The Exploit Vulnerability base class Feature
        /// </summary>
        public static readonly FeatName ExploitVulnerability = ModManager.RegisterFeatName("Exploit Vulnerability", "Exploit Vulnerability");

        /// <summary>
        /// The Implement's Empowerment base class Feature
        /// </summary>
        public static readonly FeatName ImplementsEmpowerment = ModManager.RegisterFeatName("Implement's Empowerment", "Implement's Empowerment");

        /// <summary>
        /// The Intensify Vulnerability base class Feature
        /// </summary>
        public static readonly FeatName IntensifyVulnerability = ModManager.RegisterFeatName("Intensify Vulnerability", "IntensifyVulnerability");

        /// <summary>
        /// The Amulet Implement
        /// </summary>
        public static readonly FeatName AmuletImplement = ModManager.RegisterFeatName("Amulet Implement", "Amulet");

        /// <summary>
        /// The Bell Implement
        /// </summary>
        public static readonly FeatName BellImplement = ModManager.RegisterFeatName("Bell Implement", "Bell");

        /// <summary>
        /// The Chalice Implement
        /// </summary>
        public static readonly FeatName ChaliceImplement = ModManager.RegisterFeatName("Chalice Implement", "Chalice");

        /// <summary>
        /// The Lantern Implement
        /// </summary>
        public static readonly FeatName LanternImplement = ModManager.RegisterFeatName("Lantern Implement", "Lantern");

        /// <summary>
        /// The Mirror Implement
        /// </summary>
        public static readonly FeatName MirrorImplement = ModManager.RegisterFeatName("Mirror Implement", "Mirror");

        /// <summary>
        /// The Regalia Implement
        /// </summary>
        public static readonly FeatName RegaliaImplement = ModManager.RegisterFeatName("Regalia Implement", "Regalia");

        /// <summary>
        /// The Tome Implement
        /// </summary>
        public static readonly FeatName TomeImplement = ModManager.RegisterFeatName("Tome Implement", "Tome");

        /// <summary>
        /// The Wand Implement
        /// </summary>
        public static readonly FeatName WandImplement = ModManager.RegisterFeatName("Wand Implement", "Wand");

        /// <summary>
        /// The Weapon Implement
        /// </summary>
        public static readonly FeatName WeaponImplement = ModManager.RegisterFeatName("Weapon Implement", "Weapon");

        /// <summary>
        /// The Amulet Adept Implement
        /// </summary>
        public static readonly FeatName AmuletAdept = ModManager.RegisterFeatName("Amulet Adept", "Amulet Adept");

        /// <summary>
        /// The Bell Adept Implement
        /// </summary>
        public static readonly FeatName BellAdept = ModManager.RegisterFeatName("Bell Adept", "Bell Adept");

        /// <summary>
        /// The Chalice Adept Implement
        /// </summary>
        public static readonly FeatName ChaliceAdept = ModManager.RegisterFeatName("Chalice Adept", "Chalice Adept");

        /// <summary>
        /// The Lantern Adept Implement
        /// </summary>
        public static readonly FeatName LanternAdept = ModManager.RegisterFeatName("Lantern Adept", "Lantern Adept");

        /// <summary>
        /// The Mirror Adept Implement
        /// </summary>
        public static readonly FeatName MirrorAdept = ModManager.RegisterFeatName("Mirror Adept", "Mirror Adept");

        /// <summary>
        /// The Regalia Adept Implement
        /// </summary>
        public static readonly FeatName RegaliaAdept = ModManager.RegisterFeatName("Regalia Adept", "Regalia Adept");

        /// <summary>
        /// The Tome Adept Implement
        /// </summary>
        public static readonly FeatName TomeAdept = ModManager.RegisterFeatName("Tome Adept", "Tome Adept");

        /// <summary>
        /// The Wand Adept Implement
        /// </summary>
        public static readonly FeatName WandAdept = ModManager.RegisterFeatName("Wand Adept", "Wand Adept");

        /// <summary>
        /// The Weapon Adept Implement
        /// </summary>
        public static readonly FeatName WeaponAdept = ModManager.RegisterFeatName("Weapon Adept", "Weapon Adept");

        public static readonly FeatName AmmunitionThaumaturgy = ModManager.RegisterFeatName("Ammunition Thaumaturgy", "Ammunition Thaumaturgy");

        /// <summary>
        /// The Root to Life class Feat
        /// </summary>
        public static readonly FeatName RootToLife = ModManager.RegisterFeatName("Root to Life", "Root to Life {icon:Action} or {icon:TwoActions}");

        /// <summary>
        /// The Divine Disharmony class Feat
        /// </summary>
        public static readonly FeatName DivineDisharmony = ModManager.RegisterFeatName("Divine Disharmony", "Divine Disharmony");

        /// <summary>
        /// The Scroll Thaumaturgy class Feat
        /// </summary>
        public static readonly FeatName ScrollThaumaturgy = ModManager.RegisterFeatName("Scroll Thaumaturgy", "Scroll Thaumaturgy");

        /// <summary>
        /// The Esoteric Warden class Feat
        /// </summary>
        public static readonly FeatName EsotericWarden = ModManager.RegisterFeatName("Esoteric Warden", "Esoteric Warden");

        /// <summary>
        /// The Turn Away Misfortune class Feat
        /// </summary>
        public static readonly FeatName TurnAwayMisfortune = ModManager.RegisterFeatName("Turn Away Misfortune", "Turn Away Misfortune");

        /// <summary>
        /// The Breached Defenses class Feat
        /// </summary>
        public static readonly FeatName BreachedDefenses = ModManager.RegisterFeatName("Breached Defenses", "Breached Defenses");

        /// <summary>
        /// The Instructive Strike class Feat
        /// </summary>
        public static readonly FeatName InstructiveStrike = ModManager.RegisterFeatName("Instructive Strike", "Instructive Strike");

        /// <summary>
        /// The Lingering Pain Strike class Feat
        /// </summary>
        public static readonly FeatName LingeringPainStrike = ModManager.RegisterFeatName("Lingering Pain Strike", "Lingering Pain Strike");

        /// <summary>
        /// The One More Activation class Feat
        /// </summary>
        public static readonly FeatName OneMoreActivation = ModManager.RegisterFeatName("One More Activation", "One More Activation");

        /// <summary>
        /// The Scroll Esoterica class Feat
        /// </summary>
        public static readonly FeatName ScrollEsoterica = ModManager.RegisterFeatName("Scroll Esoterica", "Scroll Esoterica");

        /// <summary>
        /// The Sympathetic Vulnerabilities class Feat
        /// </summary>
        public static readonly FeatName SympatheticVulnerabilities = ModManager.RegisterFeatName("Sympathetic Vulnerabilities", "Sympathetic Vulnerabilities");

        /// <summary>
        /// The Profane Insight class Feat
        /// </summary>
        public static readonly FeatName ProfaneInsight = ModManager.RegisterFeatName("Profane Insight", "Profane Insight");

        /// <summary>
        /// The Cursed Effigy class Feat
        /// </summary>
        public static readonly FeatName CursedEffigy = ModManager.RegisterFeatName("Cursed Effigy", "Cursed Effigy");

        /// <summary>
        /// The Know it All class Feat
        /// </summary>
        public static readonly FeatName KnowitAll = ModManager.RegisterFeatName("Know it All", "Know it All");

        /// <summary>
        /// The Magical Exploits class Feat
        /// </summary>
        public static readonly FeatName MagicalExploits = ModManager.RegisterFeatName("Magical Exploits", "Magical Exploits");

        /// <summary>
        /// The Share Weakness class Feat
        /// </summary>
        public static readonly FeatName ShareWeakness = ModManager.RegisterFeatName("Share Weakness", "Share Weakness");

        /// <summary>
        /// The Twin Weakness class FeatS
        /// </summary>
        public static readonly FeatName TwinWeakness = ModManager.RegisterFeatName("Twin Weakness", "Twin Weakness");

        /// <summary>
        /// The Shared Warding class Feat
        /// </summary>
        public static readonly FeatName SharedWarding = ModManager.RegisterFeatName("Shared Warding", "Shared Warding");

        /// <summary>
        /// The Intensify Investiture class Feat
        /// </summary>
        public static readonly FeatName IntensifyInvestiture = ModManager.RegisterFeatName("Intensify Investiture", "Intensify Investiture");

        /// <summary>
        /// The Esoteric Reflexes class Feat
        /// </summary>
        public static readonly FeatName EsotericReflexes = ModManager.RegisterFeatName("Esoteric Reflexes", "Esoteric Reflexes");

        /// <summary>
        /// The Trespass Teleportation class Feat
        /// </summary>
        public static readonly FeatName TrespassTeleportation = ModManager.RegisterFeatName("Trespass Teleportation", "Trespass Teleportation");

        /// <summary>
        /// The Ubiquitous Weakness class Feat
        /// </summary>
        public static readonly FeatName UbiquitousWeakness = ModManager.RegisterFeatName("Ubiquitous Weakness", "Ubiquitous Weakness");

        /// <summary>
        /// The Resolute class Feat
        /// </summary>
        public static readonly FeatName Resolute = ModManager.RegisterFeatName("Resolute Thaumaturge", "Resolute");

        /// <summary>
        /// The Esoterica Seller class Feat
        /// </summary>
        public static readonly FeatName EsotericaSeller = ModManager.RegisterFeatName("Esoterica Seller", "Esoterica Seller");

        /// <summary>
        /// The Electricity selection for the Wand Implement
        /// </summary>
        public static readonly FeatName ElectricityWand = ModManager.RegisterFeatName("Electricity Wand", "Electricity Wand");

        /// <summary>
        /// The Fire selection for the Wand Implement
        /// </summary>
        public static readonly FeatName FireWand = ModManager.RegisterFeatName("Fire Wand", "Fire Wand");

        /// <summary>
        /// The Cold selection for the Wand Implement
        /// </summary>
        public static readonly FeatName ColdWand = ModManager.RegisterFeatName("Cold Wand", "Cold Wand");

        /// <summary>
        /// The Amulet Implement Dedication
        /// </summary>
        public static readonly FeatName AmuletImplementDedication = ModManager.RegisterFeatName("Amulet Implement Dedication", "Amulet");

        /// <summary>
        /// The Bell Implement Dedication
        /// </summary>
        public static readonly FeatName BellImplementDedication = ModManager.RegisterFeatName("Bell Implement Dedication", "Bell");

        /// <summary>
        /// The Chalice Implement Dedication
        /// </summary>
        public static readonly FeatName ChaliceImplementDedication = ModManager.RegisterFeatName("Chalice Implement Dedication", "Chalice");

        /// <summary>
        /// The Lantern Implement Dedication
        /// </summary>
        public static readonly FeatName LanternImplementDedication = ModManager.RegisterFeatName("Lantern Implement Dedication", "Lantern");

        /// <summary>
        /// The Mirror Implement Dedication
        /// </summary>
        public static readonly FeatName MirrorImplementDedication = ModManager.RegisterFeatName("Mirror Implement Dedication", "Mirror");

        /// <summary>
        /// The Regalia Implement Dedication
        /// </summary>
        public static readonly FeatName RegaliaImplementDedication = ModManager.RegisterFeatName("Regalia Implement Dedication", "Regalia");

        /// <summary>
        /// The Tome Implement Dedication
        /// </summary>
        public static readonly FeatName TomeImplementDedication = ModManager.RegisterFeatName("Tome Implement Dedication", "Tome");

        /// <summary>
        /// The Wand Implement Dedication
        /// </summary>
        public static readonly FeatName WandImplementDedication = ModManager.RegisterFeatName("Wand Implement Dedication", "Wand");

        /// <summary>
        /// The Weapon Implement Dedication
        /// </summary>
        public static readonly FeatName WeaponImplementDedication = ModManager.RegisterFeatName("Weapon Implement Dedication", "Weapon");

        /// <summary>
        /// The Implement Initiate Archetype feat
        /// </summary>
        public static readonly FeatName ImplementInitiate = ModManager.RegisterFeatName("Implement Initiate", "Implement Initiate");

        /// <summary>
        /// Tome Primary Skill feat
        /// </summary>
        public static readonly FeatName TomePrimarySkill = ModManager.RegisterFeatName("Tome Primary Skill", "Tome Primary Skill");

        /// <summary>
        /// Technical Feat to Ensure implement ensurance
        /// </summary>
        public static readonly FeatName ImplementEnsurance = ModManager.RegisterFeatName("Implement Ensurance", "Implement Ensurance");

        /// <summary>
        /// Technical Feat to Ensure implement ensurance
        /// </summary>
        public static readonly FeatName ImplementAddingInProgress = ModManager.RegisterFeatName("ImplementAddingInProgress", "Implement Adding In Progress");

        /// <summary>
        /// Tome Secondary Skill feat
        /// </summary>
        public static readonly FeatName TomeSecondarySkill = ModManager.RegisterFeatName("Tome Secondary Skill", "Tome Secondary Skill");

        public static readonly FeatName[] ImplementFeatNames = [AmuletImplement, BellImplement, ChaliceImplement, LanternImplement, MirrorImplement, RegaliaImplement, TomeImplement, WandImplement, WeaponImplement];
    }
}