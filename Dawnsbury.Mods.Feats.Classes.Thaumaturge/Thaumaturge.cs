using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using Dawnsbury.Audio;
using Dawnsbury.Auxiliary;
using Dawnsbury.Campaign.Encounters;
using Dawnsbury.Campaign.Path;
using Dawnsbury.Core;
using Dawnsbury.Core.CharacterBuilder;
using Dawnsbury.Core.CharacterBuilder.AbilityScores;
using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Core.CharacterBuilder.Feats.Features;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.Common;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb.Archetypes;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb.Archetypes.Agnostic;
using Dawnsbury.Core.CharacterBuilder.Selections.Options;
using Dawnsbury.Core.CombatActions;
using Dawnsbury.Core.Coroutines;
using Dawnsbury.Core.Coroutines.Options;
using Dawnsbury.Core.Coroutines.Options.Reactive;
using Dawnsbury.Core.Coroutines.Requests;
using Dawnsbury.Core.Creatures;
using Dawnsbury.Core.Creatures.Parts;
using Dawnsbury.Core.Intelligence;
using Dawnsbury.Core.Mechanics;
using Dawnsbury.Core.Mechanics.Core;
using Dawnsbury.Core.Mechanics.Damage;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Core.Mechanics.ReactiveAttacks;
using Dawnsbury.Core.Mechanics.Rules;
using Dawnsbury.Core.Mechanics.Targeting;
using Dawnsbury.Core.Mechanics.Targeting.Targets;
using Dawnsbury.Core.Mechanics.Treasure;
using Dawnsbury.Core.Possibilities;
using Dawnsbury.Core.Roller;
using Dawnsbury.Core.StatBlocks.Monsters.L15;
using Dawnsbury.Core.Tiles;
using Dawnsbury.Display;
using Dawnsbury.Display.Illustrations;
using Dawnsbury.Modding;
using Dawnsbury.Mods.Feats.Classes.Thaumaturge.Constants;
using Dawnsbury.Mods.Feats.Classes.Thaumaturge.Enums;
using Dawnsbury.Mods.Feats.Classes.Thaumaturge.Extensions;
using Dawnsbury.Mods.Feats.Classes.Thaumaturge.RegisteredComponents;
using Dawnsbury.Mods.Feats.Classes.Thaumaturge.Utilities;
using Microsoft.Xna.Framework;
using static System.Collections.Specialized.BitVector32;
using static Dawnsbury.Core.Mechanics.ReactiveAttacks.AttackOfOpportunityMechanics;

namespace Dawnsbury.Mods.Feats.Classes.Thaumaturge
{
    /// <summary>
    /// The Thaumaturge class
    /// </summary>
    public static class Thaumaturge
    {
        /// <summary>
        /// Creates the Thaumaturge Feats
        /// </summary>
        /// <returns>The Enumerable of Thaumaturge Feats</returns>
        public static IEnumerable<Feat> CreateThaumaturgeFeats()
        {
            // Creates and adds the logic for the Exploit Vulnerability class feature
            Feat exploitVulnerabilityFeat = new Feat(ThaumaturgeFeatNames.ExploitVulnerability, "You know that every creature, no matter how obscure, has a weakness. By identifying and empowering the right object, you can strike down even the most resilient of monsters.", "You gain the Exploit Vulnerability action.", [], null);
            AddExploitVulnerabilityLogic(exploitVulnerabilityFeat);
            yield return exploitVulnerabilityFeat;

            // Creates and adds the logic for the Implement's Empowerment class feature
            Feat implementsEmpowermentFeat = new Feat(ThaumaturgeFeatNames.ImplementsEmpowerment, "The power of your implement can also be turned to the more common task of combat, its power adding to and amplifying the effects of runes and other magical empowerments.", "When you Strike, you can trace mystic patterns with an implement you're holding to empower the Strike, causing it to deal 2 additional damage per weapon damage die. Channeling the power requires full use of your hands. You don't gain the benefit of implement's empowerment if you are holding anything in either hand other than a single one-handed weapon, other implements, or esoterica, and you must be holding at least one implement to gain the benefit.", [], null);
            AddImplementsEmpowermentLogic(implementsEmpowermentFeat);
            yield return implementsEmpowermentFeat;

            Feat intensifyVulnerabilityFeat = new Feat(ThaumaturgeFeatNames.IntensifyVulnerability, "You've learned to use your implement to further assault a creature whose vulnerabilities you're exploiting.", "You gain the Intensify Vulnerability action.", [], null);
            AddIntensifyVulnerabilityLogic(intensifyVulnerabilityFeat);
            yield return intensifyVulnerabilityFeat;

            // Creates and adds the sub feats for the Wand Implement
            yield return new Feat(ThaumaturgeFeatNames.ColdWand, "Cold Wand", "Your wand is attuned to Cold.", [], null);
            yield return new Feat(ThaumaturgeFeatNames.ElectricityWand, "Electricity Wand", "Your wand is attuned to Electricity.", [], null);
            yield return new Feat(ThaumaturgeFeatNames.FireWand, "Fire Wand", "Your wand is attuned to Fire.", [], null);

            string level9TextLeadIn = "\n\n{b}At higher levels:{/b}\n{b}Intensify Vulnerability{/b} {icon:Action}\n";

            // Creates and adds the logic for the Amulet Implement sub-class feature
            Feat amuletImplementFeat = new Feat(ThaumaturgeFeatNames.AmuletImplement, ImplementDetails.AmuletInitiateBenefitFlavorText, "You gain the " + ImplementDetails.AmuletInitiateBenefitName + " reaction.\n\n{b}" + ImplementDetails.AmuletInitiateBenefitName + "{/b} {icon:Reaction}\n" + ImplementDetails.AmuletInitiateBenefitRulesText + level9TextLeadIn + ImplementDetails.AmuletIntensifyVulnerabilityRulesText, [ThaumaturgeTraits.Implement], null);
            AddLevelTag(amuletImplementFeat);
            AddAmuletImplementLogic(amuletImplementFeat);
            yield return amuletImplementFeat;

            // Creates and adds the logic for the Bell Implement sub-class feature
            Feat bellImplementFeat = new Feat(ThaumaturgeFeatNames.BellImplement, ImplementDetails.BellInitiateBenefitFlavorText, "You gain the " + ImplementDetails.BellInitiateBenefitName + " reaction.\n\n{b}" + ImplementDetails.BellInitiateBenefitName + "{/b} {icon:Reaction}\n" + ImplementDetails.BellInitiateBenefitRulesText + level9TextLeadIn + ImplementDetails.BellIntensifyVulnerabilityRulesText, [ThaumaturgeTraits.Implement], null);
            AddLevelTag(bellImplementFeat);
            AddBellImplementLogic(bellImplementFeat);
            yield return bellImplementFeat;

            // Creates and adds the logic for the Chalice Implement sub-class feature
            Feat chaliceImplementFeat = new Feat(ThaumaturgeFeatNames.ChaliceImplement, ImplementDetails.ChaliceInitiateBenefitFlavorText, "You gain the " + ImplementDetails.ChaliceInitiateBenefitName + " action.\n\n{b}" + ImplementDetails.ChaliceInitiateBenefitName + "{/b} {icon:Action}\n" + ImplementDetails.ChaliceInitiateBenefitRulesText + level9TextLeadIn + ImplementDetails.ChaliceIntensifyVulnerabilityRulesText, [ThaumaturgeTraits.Implement], null);
            AddLevelTag(chaliceImplementFeat);
            AddChaliceImplementLogic(chaliceImplementFeat);
            yield return chaliceImplementFeat;

            // Creates and adds the logic for the Lantern Implement sub-class feature
            Feat lanternImplementFeat = new Feat(ThaumaturgeFeatNames.LanternImplement, ImplementDetails.LanternInitiateBenefitFlavorText, "You gain the following benefit.\n\n" + ImplementDetails.LanternInitiateBenefitRulesText + level9TextLeadIn + ImplementDetails.LanternIntensifyVulnerabilityRulesText, [ThaumaturgeTraits.Implement], null);
            AddLevelTag(lanternImplementFeat);
            AddLanternImplementLogic(lanternImplementFeat);
            yield return lanternImplementFeat;

            // Creates and adds the logic for the Mirror Implement sub-class feature
            Feat mirrorImplementFeat = new Feat(ThaumaturgeFeatNames.MirrorImplement, ImplementDetails.MirrorInitiateBenefitFlavorText, "You gain the " + ImplementDetails.MirrorInitiateBenefitName + " action.\n\n{b}" + ImplementDetails.MirrorInitiateBenefitName + "{/b} {icon:Action}\n" + ImplementDetails.MirrorInitiateBenefitRulesText + level9TextLeadIn + ImplementDetails.MirrorIntensifyVulnerabilityRulesText, [ThaumaturgeTraits.Implement], null);
            AddLevelTag(mirrorImplementFeat);
            AddMirrorImplementLogic(mirrorImplementFeat);
            yield return mirrorImplementFeat;

            // Creates and adds the logic for the Regalia Implement sub-class feature
            Feat regaliaImplementFeat = new Feat(ThaumaturgeFeatNames.RegaliaImplement, ImplementDetails.RegaliaInitiateBenefitFlavorText, "You gain the following benefit.\n\n" + ImplementDetails.RegaliaInitiateBenefitRulesText + level9TextLeadIn + ImplementDetails.RegaliaIntensifyVulnerabilityRulesText, [ThaumaturgeTraits.Implement], null);
            AddLevelTag(regaliaImplementFeat);
            AddRegaliaImplementLogic(regaliaImplementFeat);
            yield return regaliaImplementFeat;

            // Creates and adds the logic for the Tome Implement sub-class feature
            Feat tomeImplementFeat = new Feat(ThaumaturgeFeatNames.TomeImplement, ImplementDetails.TomeInitiateBenefitFlavorText, "You gain the following benefit.\n\n" + ImplementDetails.TomeInitiateBenefitRulesText + level9TextLeadIn + ImplementDetails.TomeIntensifyVulnerabilityRulesText, [ThaumaturgeTraits.Implement], null);
            AddLevelTag(tomeImplementFeat);
            AddTomeImplementLogic(tomeImplementFeat);
            yield return tomeImplementFeat;

            // Creates and adds the logic for the Wand Implement sub-class feature
            Feat wandImplementFeat = new Feat(ThaumaturgeFeatNames.WandImplement, ImplementDetails.WandInitiateBenefitFlavorText, "You gain the " + ImplementDetails.WandInitiateBenefitName + " activity.\n\n{b}" + ImplementDetails.WandInitiateBenefitName + "{/b} {icon:TwoActions}\n" + ImplementDetails.WandInitiateBenefitRulesText + level9TextLeadIn + ImplementDetails.WandIntensifyVulnerabilityRulesText, [ThaumaturgeTraits.Implement], null);
            AddLevelTag(wandImplementFeat);
            AddWandImplementLogic(wandImplementFeat);
            yield return wandImplementFeat;

            // Creates and adds the logic for the Weapon Implement sub-class feature
            Feat weaponImplementFeat = new Feat(ThaumaturgeFeatNames.WeaponImplement, ImplementDetails.WeaponInitiateBenefitFlavorText, "{b}IMPORANT{/b} You must drag the 'Weapon Implement' onto the weapon you wish to make your implement.\n\nYou gain the " + ImplementDetails.WeaponInitiateBenefitName + " reaction.\n\n{b}NOTE: Only the first weapon with the weapon implement attached will become an implement at the start of each encounter.{/b}\n\n{b}" + ImplementDetails.WeaponInitiateBenefitName + "{/b} {icon:Reaction}\n" + ImplementDetails.WeaponInitiateBenefitRulesText + level9TextLeadIn + ImplementDetails.WeaponIntensifyVulnerabilityRulesText, [ThaumaturgeTraits.Implement], null);
            AddLevelTag(weaponImplementFeat);
            AddWeaponImplementLogic(weaponImplementFeat);
            yield return weaponImplementFeat;

            Feat amuletAdeptFeat = new Feat(ThaumaturgeFeatNames.AmuletAdept, "Your amulet offers continued protection.", "When you use Amulet's Abeyance reaction, you or your ally gains resistance 5 against the primary damage type of the trigger attack until the start of your next turn.", [ThaumaturgeTraits.AdeptImplement], null);
            amuletAdeptFeat.WithPrerequisite((CalculatedCharacterSheetValues sheet) => sheet.HasFeat(ThaumaturgeFeatNames.AmuletImplement), "Requires the Amulet Implement");
            AddAmuletAdeptLogic(amuletAdeptFeat);
            yield return amuletAdeptFeat;

            Feat bellAdeptFeat = new Feat(ThaumaturgeFeatNames.BellAdept, "Your bell resonates powerfully, causing the effect to last longer.", "The conditions from Ring Bell last 3 rounds instead of 1 round.", [ThaumaturgeTraits.AdeptImplement], null);
            bellAdeptFeat.WithPrerequisite((CalculatedCharacterSheetValues sheet) => sheet.HasFeat(ThaumaturgeFeatNames.BellImplement), "Requires the Bell Implement");
            AddBellAdeptLogic(bellAdeptFeat);
            yield return bellAdeptFeat;

            Feat chaliceAdeptFeat = new Feat(ThaumaturgeFeatNames.ChaliceAdept, "The life essence shed from blood empowers your chalice.", "If you or an ally within 30 feet takes piercing or slashing damage from a foe's critical hit or takes persistent bleed damage, Drinking from the Chalice before the end of your next turn grants that injured creature greater restoration to make up for its lost vitality. On a sip, the temporary Hit Points granted to the creature increase to 2 + your Charisma modifier + your level. When drained, the chalice heals the creature 5 Hit Points for each level you have.", [ThaumaturgeTraits.AdeptImplement], null);
            chaliceAdeptFeat.WithPrerequisite((CalculatedCharacterSheetValues sheet) => sheet.HasFeat(ThaumaturgeFeatNames.ChaliceImplement), "Requires the Chalice Implement");
            AddChaliceAdeptLogic(chaliceAdeptFeat);
            yield return chaliceAdeptFeat;

            Feat lanternAdeptFeat = new Feat(ThaumaturgeFeatNames.LanternAdept, "In addition to the initiate benefits, when you hold your lantern, its light reveals the invisible.", "The bright light increases to 30 feet. While you're holding your lantern, invisible creatures within the bright light become visible as rippling distortions, though they're still concealed.", [ThaumaturgeTraits.AdeptImplement], null);
            lanternAdeptFeat.WithPrerequisite((CalculatedCharacterSheetValues sheet) => sheet.HasFeat(ThaumaturgeFeatNames.LanternImplement), "Requires the Lantern Implement");
            AddLanternAdeptLogic(lanternAdeptFeat);
            yield return lanternAdeptFeat;

            Feat mirrorAdeptFeat = new Feat(ThaumaturgeFeatNames.MirrorAdept, "Your mirror self shatters into punishing shards when damaged.", "While Mirror's Reflection is in effect, when an enemy adjacent to one of your spaces damages you, you may choose that version of you to explode into mirror shards. This ends Mirror's Reflection (establishing the remaining version of you as the real one) and deals slashing damage to all creatures in a 5-foot emanation around where your mirror self was. The damage is equal to 2 + half your level or the damage of the triggering attack, whichever is lower. You're immune to this damage.", [ThaumaturgeTraits.AdeptImplement], null);
            mirrorAdeptFeat.WithPrerequisite((CalculatedCharacterSheetValues sheet) => sheet.HasFeat(ThaumaturgeFeatNames.MirrorImplement), "Requires the Mirror Implement");
            AddMirrorAdeptLogic(mirrorAdeptFeat);
            yield return mirrorAdeptFeat;

            Feat regaliaAdeptFeat = new Feat(ThaumaturgeFeatNames.RegaliaAdept, "Your regalia's power increases, and so do the abilities it grants.", "The circumstance bonus you gain to Deception, Diplomacy, and Intimidation increases to +2 to each skill you have master proficiency in. The +1 status bonus now applies to all saving throws against mental effects, rather than only against fear, and you and allies in your aura gain a +2 status bonus to damage rolls.", [ThaumaturgeTraits.AdeptImplement], null);
            regaliaAdeptFeat.WithPrerequisite((CalculatedCharacterSheetValues sheet) => sheet.HasFeat(ThaumaturgeFeatNames.RegaliaImplement), "Requires the Regalia Implement");
            AddRegaliaAdeptLogic(regaliaAdeptFeat);
            yield return regaliaAdeptFeat;

            Feat tomeAdeptFeat = new Feat(ThaumaturgeFeatNames.TomeAdept, "In addition to the initiate benefits, your tome inscribes insights into creatures that you can use to strike them down.", "While holding your tome, at the start of your turn each round, you may attempt a check to Exploit Vulnerability a creature of your choice. If this check succeeds, you gain a +1 circumstance bonus to your next attack roll against that creature before the start of your next turn.\n\nWhen you gain temporary skill proficiencies during your daily preparations, one is at expert proficiency and the other at master proficiency.", [ThaumaturgeTraits.AdeptImplement], null);
            tomeAdeptFeat.WithPrerequisite((CalculatedCharacterSheetValues sheet) => sheet.HasFeat(ThaumaturgeFeatNames.TomeImplement), "Requires the Tome Implement");
            AddTomeAdeptLogic(tomeAdeptFeat);
            yield return tomeAdeptFeat;

            Feat wandAdeptFeat = new Feat(ThaumaturgeFeatNames.WandAdept, "You gain versatility and additional benefits when you fire your wand.", "The range of Fling Magic increases to 120 feet. Choose a second damage type from the list; whenever you Fling Magic, you can select between either of the two damage types you have chosen. Fling Magic has an additional effect if the target fails its save and takes damage, depending on the type.\n\n{b}Cold{/b} The target becomes chilled, taking a –10-foot status penalty to its Speeds for 1 round.\n{b}Electricity{/b} The target is shocked, becoming flat-footed until the end of your next turn.\n{b}Fire{/b}The target catches flame, taking 1d10 persistent fire damage (or 2d10 on a critical failure). If you have the wand paragon benefit, this increases to 2d10 persistent fire damage (or 4d10 on a critical failure).", [ThaumaturgeTraits.AdeptImplement], null);
            wandAdeptFeat.WithPrerequisite((CalculatedCharacterSheetValues sheet) => sheet.HasFeat(ThaumaturgeFeatNames.WandImplement), "Requires the Wand Implement");
            AddWandAdeptLogic(wandAdeptFeat);
            yield return wandAdeptFeat;

            Feat weaponAdeptFeat = new Feat(ThaumaturgeFeatNames.WeaponAdept, "When your implement lashes out at your foe, even a close miss brings the weapon close enough to do harm.", "When you use Implement's Interruption and fail (but don't critically fail) the Strike, you deal 1 damage of the weapon's normal type, possibly applying any bonus damage due to the target's weakness.", [ThaumaturgeTraits.AdeptImplement], null);
            weaponAdeptFeat.WithPrerequisite((CalculatedCharacterSheetValues sheet) => sheet.HasFeat(ThaumaturgeFeatNames.WeaponImplement), "Requires the Weapon Implement");
            AddWeaponAdeptLogic(weaponAdeptFeat);
            yield return weaponAdeptFeat;

            foreach (Feat feat in AddTomeSkillFeats())
            {
                yield return feat;
            }

            Feat tomePrimarySkill = new Feat(ThaumaturgeFeatNames.TomePrimarySkill, string.Empty, string.Empty, [], null);
            Feat tomeSecondarySkill = new Feat(ThaumaturgeFeatNames.TomeSecondarySkill, string.Empty, string.Empty, [], null);

            AddTomeSkillLogic(tomePrimarySkill, true);
            AddTomeSkillLogic(tomeSecondarySkill, false);

            yield return tomePrimarySkill;
            yield return tomeSecondarySkill;

            //// Creates the class selection feat for the Thaumaturge
            yield return new ClassSelectionFeat(ThaumaturgeFeatNames.ThaumaturgeClass, "The world is full of the unexplainable: ancient magic, dead gods, and even stranger things. In response, you've scavenged the best parts of every magical tradition and built up a collection of esoterica—a broken holy relic here, a sprig of mistletoe there—that you can use to best any creature by exploiting their weaknesses and vulnerabilities. The mystic implement you carry is both badge and weapon, its symbolic weight helping you bargain with and subdue the supernatural. Every path to power has its restrictions and costs, but you turn them all to your advantage. You're a thaumaturge, and you work wonders.",
                ThaumaturgeTraits.Thaumaturge, new EnforcedAbilityBoost(Ability.Charisma), 8,
                [Trait.Reflex, Trait.Simple, Trait.Martial, Trait.LightArmor, Trait.MediumArmor, Trait.Unarmed, Trait.UnarmoredDefense, Trait.Arcana, Trait.Nature, Trait.Occultism, Trait.Religion],
                [Trait.Perception, Trait.Fortitude, Trait.Will],
                3,
                "{b}1. Esoteric Lore{/b} You become trained in a special lore skill that can used to Exploit Vulnerability. This automatically upgrades to Expert at level 3 and Master at level 7. This is a charisma-based skill. {i}(You add your Charisma modifier to checks using this skill.){/i}\n\n" +
                "{b}2. Exploit Vulnerability {icon:Action}{/b}\n{b}Frequency{/b} once per round; {b}Requirements{/b} You are holding your implement\n\nSelect a creature you can see and attempt an Esoteric Lore check against a standard DC for its level. You gain the following effects until you Exploit Vulnerabilities again.\n\n{b}Success{/b} Your unarmed and weapon Strikes activate the highest weakness againt the target, even though the damage type your weapon deals doesn't change. This damage affects the target of your Exploit Vulnerability, as well as any other creatures of the exact same type, but not other creatures with the same weakness. The {b}Failure{/b} result is used if the target has no weakness or if it is better.\n{b}Failure{/b} This causes the target creature, and only the target creature, to gain a weakness against your unarmed and weapon Strikes equal to 2 + half your level.\n{b}Critical Failure{/b} You become flat-footed until the beginning of your next turn.\n\n" +
                "{b}3. First Implement{/b} Choose an implement.\n\n" +
                "{b}4. Implement's Empowerment{/b} When you Strike, you can trace mystic patterns with an implement you're holding to empower the Strike, causing it to deal 2 additional damage per weapon damage die. Channeling the power requires full use of your hands. You don't gain the benefit of implement's empowerment if you are holding anything in either hand other than a single one-handed weapon or other implements and you must be holding at least one implement to gain the benefit.\n\n" +
                "{b}5. Thaumaturge Feat{/b}",
                null)
                .WithEffectiveClassFeatures(features => features
                    .AddFeature(3, "Expert in Esoteric Lore")
                    .AddFeature(5, "Second Implement", "You choose a second implement and gain the initiate benefit. Swapping an implement with another implement is a free action. All implements with reactions will prompt you to swap to it if it would trigger.")
                    .AddFeature(5, "Thaumaturge Weapon Expertise", "Expert in unarmed, simple and martial weapons")
                    .AddFeature(5, "Gunslinger weapon master", "Your proficiency rank increases to master with simple and martial firearms and crossbows. Your proficiency rank for advanced firearms and crossbows, simple weapons, martial weapons, and unarmed attacks increases to expert. You gain access to the critical specialization effects for firearms and crossbows.")
                    .AddFeature(7, "Implement Adept", "Choose one of your implements and gain the adept benefit for that implement.")
                    .AddFeature(7, "Master in Will")
                    .AddFeature(7, WellKnownClassFeature.WeaponSpecialization)
                    .AddFeature(7, WellKnownClassFeature.ExpertInClassDC)
                    .AddFeature(9, WellKnownClassFeature.ExpertInClassDC)
                    .AddFeature(9, WellKnownClassFeature.MasterInPerception)
                    .AddFeature(9, "Thaumaturgic expertise vulnerability", "You also gain an additional skill increase, which you can apply only to Arcana, Nature, Occultism, or Religion.")
                    .AddFeature(9, "Intensify vulnerability", "You gain the intensify vulnerability benefit of all of your implements, as well as the following action:\n{b}Intensify Vulnerability{/b} {icon:Action}\n{b}Fequency{/b} once per round\n{b}Requirements{/b} You're benefiting from Exploit Vulnerability, you can see the subject, and you haven't used Exploit Vulnerability this round.\n\nYou gain the intensified vulnerability benefit from one of the implements you're holding, which lasts until the beginning of your next turn.")
                    .AddFeature(11, WellKnownClassFeature.ExpertInUnarmoredDefenseAndLightArmorAndMediumArmor)
                    .AddFeature(11, "Second adept", "You gain the adept benefit of your second implement.")
                    .AddFeature(13, "Greater resolve", "Your proficiency rank for Will saves increases to legendary. When you roll a critical failure on a Will save, you get a failure instead. When you roll a failure on a Will save against a damaging effect, you take half damage.")
                    .AddFeature(13, "Weapon mastery", "Your proficiency ranks for unarmed attacks, simple weapons, and martial weapons increase to master.")
                    .AddFeature(15, WellKnownClassFeature.GreaterWeaponSpecialization)
                    .AddFeature(15, "Juggernaut", "Your proficiency rank for Fortitude saves increases to master. When you roll a success on a Fortitude save, you get a critical success instead.")
                    .AddFeature(15, "Third implement", "It must be a different type of implement than your first and second implements. You gain the initiate benefit and intensify vulnerability benefit of your new implement.") // TODO
                )
                .WithOnSheet(delegate (CalculatedCharacterSheetValues sheet)
                {
                    sheet.AddFeat(exploitVulnerabilityFeat, null);
                    sheet.AddFeat(implementsEmpowermentFeat, null);
                    sheet.AddSelectionOption(new SingleFeatSelectionOption("ThaumaturgeFeat1", "Thaumaturge feat", 1, (Feat ft) => ft.HasTrait(ThaumaturgeTraits.Thaumaturge)));
                    sheet.AddSelectionOption(new SingleFeatSelectionOption("FirstImplement", "First Implement", 1, (Feat ft) => ft.HasTrait(ThaumaturgeTraits.Implement)));
                    sheet.SetProficiency(ThaumaturgeTraits.Thaumaturge, Proficiency.Trained);
                    sheet.AddAtLevel(3, delegate (CalculatedCharacterSheetValues values)
                    {
                        values.SetProficiency(Trait.Reflex, Proficiency.Expert);
                    });
                    sheet.AddAtLevel(5, delegate (CalculatedCharacterSheetValues values)
                    {
                        sheet.AddSelectionOption(new SingleFeatSelectionOption("SecondImplement", "Second Implement", 5, (Feat ft) => ft.HasTrait(ThaumaturgeTraits.Implement)));
                        values.SetProficiency(Trait.Unarmed, Proficiency.Expert);
                        values.SetProficiency(Trait.Simple, Proficiency.Expert);
                        values.SetProficiency(Trait.Martial, Proficiency.Expert);
                    });
                    sheet.AddAtLevel(7, delegate (CalculatedCharacterSheetValues values)
                    {
                        sheet.AddSelectionOption(new SingleFeatSelectionOption("ImplementAdept", "Implement Adept", 7, (Feat ft) => ft.HasTrait(ThaumaturgeTraits.AdeptImplement)));
                        values.SetProficiency(Trait.Will, Proficiency.Master);
                    });
                    sheet.AddAtLevel(9, delegate (CalculatedCharacterSheetValues values)
                    {
                        sheet.SetProficiency(ThaumaturgeTraits.Thaumaturge, Proficiency.Expert);
                        sheet.SetProficiency(Trait.Perception, Proficiency.Master);
                        sheet.AddSelectionOption(CreateLimitedSkillFeatOption(values, "ThaumaturgicExpertiseSkill", "Thaumaturgic Expertise Skill", 9, [Skill.Arcana, Skill.Nature, Skill.Occultism, Skill.Religion]).WithIsOptional());
                        sheet.AddFeat(intensifyVulnerabilityFeat, null);
                    });
                    sheet.AddAtLevel(11, (CalculatedCharacterSheetValues values) =>
                    {
                        sheet.AddSelectionOption(new SingleFeatSelectionOption("SecondAdept", "Second Adept", 11, (Feat ft) => ft.HasTrait(ThaumaturgeTraits.AdeptImplement)));
                    });
                    sheet.AddAtLevel(13, (CalculatedCharacterSheetValues values) =>
                    {
                        sheet.Tags[CommonCharacterFeatures.GREATER_RESOLVE] = true;

                        values.SetProficiency(Trait.Will, Proficiency.Legendary);

                        values.SetProficiency(Trait.Unarmed, Proficiency.Master);
                        values.SetProficiency(Trait.Simple, Proficiency.Master);
                        values.SetProficiency(Trait.Martial, Proficiency.Master);
                    });
                    sheet.AddAtLevel(15, (CalculatedCharacterSheetValues values) =>
                    {
                        sheet.AddSelectionOption(new SingleFeatSelectionOption("ThirdImplement", "Third Implement", 15, (Feat ft) => ft.HasTrait(ThaumaturgeTraits.Implement)));
                        values.SetProficiency(Trait.Fortitude, Proficiency.Master);
                    });
                })
                .WithOnCreature(creature =>
                {
                    if (creature.Level >= 5)
                    {
                        AddSecondImplementLogic(creature);
                    }
                    if (creature.Level >= 7)
                    {
                        creature.AddQEffect(QEffect.WeaponSpecialization());
                        creature.AddQEffect(new QEffect("Resolve", "When you roll a success on a Will save, you get a critical success instead.")
                        {
                            AdjustSavingThrowCheckResult = (_, defense, _, checkResult) => defense == Defense.Will && checkResult == CheckResult.Success ? CheckResult.CriticalSuccess : checkResult
                        });
                    }
                    if (creature.Level >= 15)
                    {
                        creature.AddQEffect(new QEffect("Juggernaut", "When you roll a success on a Fortitude save, you get a critical success instead.")
                        {
                            AdjustSavingThrowCheckResult = (QEffect savingThrowAdjust, Defense defense, CombatAction action, CheckResult result) =>
                            {
                                if (defense == Defense.Fortitude && result == CheckResult.Success)
                                {
                                    return CheckResult.CriticalSuccess;
                                }

                                return result;
                            }
                        });
                    }
                });

            // Creates and adds the logic for the Ammunition Thaumaturgy feat
            TrueFeat ammunitionThaumaturgyFeat = new TrueFeat(ThaumaturgeFeatNames.AmmunitionThaumaturgy, 1, "You're so used to handling your implement, weapon, and esoterica in the heat of combat that adding a few bullets or arrows to the mix is no extra burden.", "You can use Bows using the hand holding your implement.", [ThaumaturgeTraits.Thaumaturge]);
            AddAmmunitionThaumaturgyLogic(ammunitionThaumaturgyFeat);
            yield return ammunitionThaumaturgyFeat;

            // Creates and adds the logic for the Divine Disharmony feat
            TrueFeat divineDisharmonyFeat = new TrueFeat(ThaumaturgeFeatNames.DivineDisharmony, 1, "From your collection of religious trinkets, you pull out opposing divine objects—such as the religious symbols of two deities that are hated enemies—and combine them in a display that causes discordant clashes of divine energy that are especially distracting to the faithful.", "Roll the best check between Deception or Intimidation against the Will DC of a creature you can see within 60 feet, with the following results. If the creature has access to divine spells, you gain a +2 circumstance bonus to your skill check.\n\n{b}Critical Success{/b} The creature is flat-footed to your attacks until the end of your next turn.\n\n{b}Success{/b} The creature is flat-footed against your attacks until the end of your current turn.", [Trait.Divine, Trait.Enchantment, Trait.Manipulate, ThaumaturgeTraits.Thaumaturge]);
            divineDisharmonyFeat.WithActionCost(1);
            AddDivineDisharmonyLogic(divineDisharmonyFeat);
            yield return divineDisharmonyFeat;

            // Creates and adds the logic for the Root to Life feat
            TrueFeat rootToLifeFeat = new TrueFeat(ThaumaturgeFeatNames.RootToLife, 1, "Marigold, spider lily, pennyroyal—many primal traditions connect flowers and plants with the boundary between life and death, and you can leverage this association to keep an ally on this side of the line.", "You place a small plant or similar symbol on an adjacent dying creature, immediately stabilizing them; the creature is no longer dying and is instead unconscious at 0 Hit Points.\n\nIf you spend 2 actions instead of 1, you empower the act further by uttering a quick folk blessing to chase away ongoing pain, adding the auditory trait to the action. When you do so, attempt flat checks to remove each source of persistent damage affecting the target; due to the particularly effective assistance, the DC is 10 instead of the usual 15.", [Trait.Manipulate, Trait.Necromancy, Trait.Primal, ThaumaturgeTraits.Thaumaturge]);
            AddRootToLifeLogic(rootToLifeFeat);
            yield return rootToLifeFeat;

            // Creates and adds the logic for the Scroll Thaumaturgy feat
            TrueFeat scrollThaumaturgyFeat = new TrueFeat(ThaumaturgeFeatNames.ScrollThaumaturgy, 1, "Your multidisciplinary study of magic means you know how to activate the magic in scrolls with ease.", "{b}MOD NOTE: YOU CAN DRAG A SCROLL ONTO AN IMPLEMENT DURING THE EQUIPMENT SCRENE WITH THIS FEAT TO HOLD A SCROLL IN THE SAME HAND AS YOUR IMPLEMENT.{/b}\n\nYou can activate scrolls of any magical tradition, using your thaumaturge class DC for the scroll's DC, rather than a particular spell DC. You can draw and activate scrolls with the same hand holding an implement.", [ThaumaturgeTraits.Thaumaturge]);
            AddScrollThaumaturgyLogic(scrollThaumaturgyFeat);
            yield return scrollThaumaturgyFeat;

            // Creates and adds the logic for the Esoterica Seller feat
            TrueFeat esotericaSellerFeat = new TrueFeat(ThaumaturgeFeatNames.EsotericaSeller, 2, "You collect interesting trinkets wherever you go.", "At the end of each encounter you gain a \"Looted Esoterica\" item that's worth an amount of gold pieces equal to the combined level (levels 0 or below do not count) of all enemies you defeated in that encounter. This item has no use but you can sell it later in the shop", [ThaumaturgeTraits.Thaumaturge, Trait.Homebrew]);
            AddEsotericaSellerLogic(esotericaSellerFeat);
            yield return esotericaSellerFeat;

            // Creates and adds the logic for the Esoteric Warden feat
            TrueFeat esotericWardenFeat = new TrueFeat(ThaumaturgeFeatNames.EsotericWarden, 2, "When you apply antithetical material against a creature successfully, you also ward yourself against its next attacks.", "When you succeed at your check to Exploit a Vulnerability, you gain a +1 status bonus to your AC against the creature's next attack and a +1 status bonus to your next saving throw against the creature; if you critically succeed, these bonuses are +2 instead. You can gain these bonuses only once per day against a particular creature, and the benefit ends if you Exploit Vulnerability again.", [ThaumaturgeTraits.Thaumaturge]);
            AddEsotericWardenLogic(esotericWardenFeat);
            yield return esotericWardenFeat;

            //TrueFeat turnAwayMisfortuneFeat = new TrueFeat(ThaumaturgeFeatNames.TurnAwayMisfortune, 2, "You perform a superstition, such as casting salt over your shoulder to ward off bad luck.", "{b}Trigger{/b} You would attempt a roll affected by a misfortune effect.\n\nTurn Away Misfortune's fortune trait cancels out the misfortune effect, causing you to roll normally. As normal, you can apply only one fortune ability to a roll, so if you Turned Away Misfortune on an attack roll, you couldn't also use an ability like Halfling Luck to alter the roll further.", [Trait.Abjuration, Trait.Fortune, Trait.Manipulate, Trait.Occult, ThaumaturgeTraits.Thaumaturge]);
            //turnAwayMisfortuneFeat.WithActionCost(-1);
            //// HACK: This feat knowingly does nothing, since Misfortune is not in Dawnsbury Days. This should be fixed if added.
            //yield return turnAwayMisfortuneFeat;

            //TrueFeat breachedDefensesFeat = new TrueFeat(ThaumaturgeFeatNames.BreachedDefenses, 4, "You can find the one weak point in a creature's scales, wards, or armor to get past its resistances", "When you succeed at Exploit Vulnerability, you learn about the highest of the creature's resistances that can be bypassed (for example, if the creature has resistance to physical damage except silver), if the creature has one. If you prefer, you can choose the following benefit instead of one of the usual two benefits from Exploit Vulnerability.\n\n{b}Breached Defenses{/b} You can choose this benefit only if you succeeded at Exploit Vulnerability and learned the creature has at least one resistance that can be bypassed. Choose one such resistance. Your unarmed and weapon Strikes bypass the chosen resistance", [ThaumaturgeTraits.Thaumaturge]);
            //// HACK: Will only work in V3
            //yield return breachedDefensesFeat;

            TrueFeat instructiveStrikeFeat = new TrueFeat(ThaumaturgeFeatNames.InstructiveStrike, 4, "You attack your foe and analyze how it reacts.", "{b}Requirements{/b} You are holding your implement\n\nMake a Strike. On a hit, you can immediately attempt a check to Exploit Vulnerability on the target. On a critical hit, you gain a +2 circumstance bonus to that check.", [ThaumaturgeTraits.Thaumaturge]);
            instructiveStrikeFeat.WithActionCost(1);
            AddInstructiveStrikeLogic(instructiveStrikeFeat);
            yield return instructiveStrikeFeat;

            TrueFeat lingeringPainStrikeFeat = new TrueFeat(ThaumaturgeFeatNames.LingeringPainStrike, 4, "You attack with in such a way that your foes feel faint afterwards.", "{b}Requirements{/b} You are holding your implement\n\nMake a Strike. On a hit, the target also rolls a Fortitude save against your DC, and is sickened 1 on a failure.", [ThaumaturgeTraits.Thaumaturge, Trait.Homebrew]);
            lingeringPainStrikeFeat.WithActionCost(2);
            AddLingeringPainStrikeLogic(lingeringPainStrikeFeat);
            yield return lingeringPainStrikeFeat;

            TrueFeat oneMoreActivationFeat = new TrueFeat(ThaumaturgeFeatNames.OneMoreActivation, 6, "You've forged a deeper bond to your invested items, allowing you to activate them more than usual.", "Once each day, you can activate an non-consumable item that has already been used up.", [ThaumaturgeTraits.Thaumaturge]);
            AddOneMoreActivationLogic(oneMoreActivationFeat);
            yield return oneMoreActivationFeat;

            TrueFeat scrollEsotericaFeat = new TrueFeat(ThaumaturgeFeatNames.ScrollEsoterica, 6, "Your esoterica includes scraps of scriptures, magic tomes, druidic markings, and the like, which you can use to create temporary scrolls.", "Once each day, you can create a scroll you used this combat in the same hand you are holding your implement or your open hand. This scroll is temporary and will only last this encounter.", [ThaumaturgeTraits.Thaumaturge]);
            scrollEsotericaFeat.WithPrerequisite(ThaumaturgeFeatNames.ScrollThaumaturgy, "Requires Scroll Thaumaturgy");
            AddScrollEsotericaLogic(scrollEsotericaFeat);
            yield return scrollEsotericaFeat;

            TrueFeat sympatheticVulnerabilitiesFeat = new TrueFeat(ThaumaturgeFeatNames.SympatheticVulnerabilities, 6, "When you apply your will to invoke a vulnerability, the result is more powerful, and the vulnerability ripples out in a web from your main target to affect a broader range of creatures.", "When you Exploit Vulnerability and target a mortal weakness, your Strikes trigger against any creature with that weakness. If you Exploit Vulnerability and apply a personal antithesis, your strikes apply that custom weakness to any other creatures of the exact same type.", [ThaumaturgeTraits.Thaumaturge]);
            AddSympatheticVulnerabilitiesLogic(sympatheticVulnerabilitiesFeat);
            yield return sympatheticVulnerabilitiesFeat;

            TrueFeat profaneInsightFeat = new TrueFeat(ThaumaturgeFeatNames.ProfaneInsight, 6, "Your profound insight into your enemies means not just a blade can cut deep.", "You have a +2 circumstance bonus to checks to Demoralize the target of your Exploit Vulnerability.\n\nYou can repeatedly Demoalize the target of your Exploit Vulnerability during the same combat.", [ThaumaturgeTraits.Thaumaturge, Trait.Homebrew]);
            AddProfaneInsightLogic(profaneInsightFeat);
            yield return profaneInsightFeat;

            TrueFeat cursedEffigyFeat = new TrueFeat(ThaumaturgeFeatNames.CursedEffigy, 8, "After your attack, you grab a bit of blood, cut hair, or other piece of the creature's body.", "{b}Requirements{/b} You have successful hit the target of your Exploit Vulnerability with a strike this turn.\n\nThe target takes a -2 status penalty to all saving throws from you, as long as they remain a target of your Exploit Vulnerability.", [ThaumaturgeTraits.Thaumaturge]);
            cursedEffigyFeat.WithActionCost(1);
            AddCursedEffigyLogic(cursedEffigyFeat);
            yield return cursedEffigyFeat;

            TrueFeat knowItAllFeat = new TrueFeat(ThaumaturgeFeatNames.KnowitAll, 8, "You are a know it all, especially when it pertains to your potential enemies.", "The DC of your Exploit Vulnerability checks is calcaulted as if the creature was one level lower.", [ThaumaturgeTraits.Thaumaturge, Trait.Homebrew]);
            AddKnowItAllLogic(knowItAllFeat);
            yield return knowItAllFeat;

            TrueFeat magicalExploitsFeat = new TrueFeat(ThaumaturgeFeatNames.MagicalExploits, 8, "Even with magic, you are learning how to exploit a targets weakness.", "Attack spells you cast will trigger mortal weakness or personal antithesis if they deal damage.", [ThaumaturgeTraits.Thaumaturge, Trait.Homebrew]);
            AddMagicalExploitsLogic(magicalExploitsFeat);
            yield return magicalExploitsFeat;


            TrueFeat shareWeaknessFeat = new TrueFeat(ThaumaturgeFeatNames.ShareWeakness, 10, "You select an object from your esoterica that has great personal value to you, such as a locket or treasured ring, and you grant it to an adjacent ally, establishing a personal link that allows your ally to affect an enemy as if they were you.", "{b}Requirements{/b} You are Exploiting a creature's Vulnerability using mortal weakness.\n\nThe ally's Strikes apply the weakness from your mortal weakness the same way your Strikes do. This benefit ends when your Exploit Vulnerability ends or you Share Weakness again.", [Trait.Manipulate, ThaumaturgeTraits.Thaumaturge]);
            shareWeaknessFeat.WithActionCost(1);
            AddShareWeaknessLogic(shareWeaknessFeat);
            yield return shareWeaknessFeat;

            TrueFeat twinWeaknessFeat = new TrueFeat(ThaumaturgeFeatNames.TwinWeakness, 10, "As you make an attack augmented by your esoterica, you also press your implement against the creature, applying its weakness as your implement's energies sear the creature's flesh.", "{b}Requirements{/b} You're holding an implement and a weapon, you are using Exploit Vulnerability with mortal weakness or personal antithesis, and the target creature is within reach of both your implement and weapon.\n\nMake a melee Strike against the target of your Exploit Vulnerability. On any attack roll result but a critical failure, you also press your implement against the creature, automatically dealing the additional damage from Exploit Vulnerability. This is in addition to any damage from your Strike, including the weakness the Strike applies from Exploit Vulnerability. This counts as two attacks when calculating your multiple attack penalty.", [ThaumaturgeTraits.Thaumaturge]);
            twinWeaknessFeat.WithActionCost(2);
            AddTwinWeaknessLogic(twinWeaknessFeat);
            yield return twinWeaknessFeat;

            TrueFeat sharedWardingFeat = new TrueFeat(ThaumaturgeFeatNames.SharedWarding, 12, "You ward your allies from the attacks of your foes whenever you apply those protections to yourself.", "When you gain a status bonus to AC and saves from Esoteric Warden, you can choose to grant the same benefit to all allies within 30 feet.", [ThaumaturgeTraits.Thaumaturge]);
            sharedWardingFeat.WithPrerequisiteFeatName(ThaumaturgeFeatNames.EsotericWarden);
            AddSharedWardingLogic(sharedWardingFeat);
            yield return sharedWardingFeat;

            TrueFeat intensifyInvestitureFeat = new TrueFeat(ThaumaturgeFeatNames.IntensifyInvestiture, 12, "Your bond to your invested items enables you to put more of yourself into them.", "{b}Frequencey{/b} Once per combat\n\nChoose an item with a static DC. The next time this item is used, you can use your thaumaturge class DC instead of the item's DC if it is higher.", [ThaumaturgeTraits.Thaumaturge]);
            intensifyInvestitureFeat.WithActionCost(0);
            AddIntensifyInvestitureLogic(intensifyInvestitureFeat);
            yield return intensifyInvestitureFeat;

            TrueFeat esotericReflexesFeat = new TrueFeat(ThaumaturgeFeatNames.EsotericReflexes, 14, "Reacting with an implement becomes instinct.", "At the start of your turn, you gain an additional reaction, which you can use for only reactions granted by your implements.", [ThaumaturgeTraits.Thaumaturge]);
            esotericReflexesFeat.WithPrerequisite((CalculatedCharacterSheetValues values) => (values.HasFeat(ThaumaturgeFeatNames.AmuletAdept) || values.HasFeat(ThaumaturgeFeatNames.BellAdept) || values.HasFeat(ThaumaturgeFeatNames.WeaponAdept) || (values.HasFeat(ThaumaturgeFeatNames.ImplementInitiate) && (values.HasFeat(ThaumaturgeFeatNames.AmuletImplementDedication) || values.HasFeat(ThaumaturgeFeatNames.BellImplementDedication) || values.HasFeat(ThaumaturgeFeatNames.WeaponImplementDedication)))), "No Implement with a reaction");
            AddEsotericReflexesLogic(esotericReflexesFeat);
            yield return esotericReflexesFeat;

            TrueFeat trespassTeleportationFeat = new TrueFeat(ThaumaturgeFeatNames.TrespassTeleportation, 14, "You can hunt your foe to the ends of creation.", "{b}Trigger{/b} The target of your Exploit Vulnerability is within 120 feet and uses a teleportation effect.\n{b}Requirements{/b} You are benefiting from Exploit Vulnerability.\n\nYou teleport along with the enemy, appearing the same direction and distance from it as you were before it teleported (or the nearest unoccupied space if your destination is occupied). Any allies affected by Share Weakness or Ubiquitous Weakness, if you have those abilities, can spend their reaction to teleport along with the enemy if they're within 120 of the enemy and choose to do so.", [Trait.Occult, Trait.Teleportation, ThaumaturgeTraits.Thaumaturge]);
            trespassTeleportationFeat.WithActionCost(Dawnsbury.Constants.ACTION_COST_REACTION);
            AddTrespassTeleportationLogic(trespassTeleportationFeat);
            yield return trespassTeleportationFeat;

            // Dedication and Archetype
            string dedicationLeadInText = "{Red}NOTE: Your implement is only used for Glimpse Vulnerability and you gain no other benefit.\nIf you take Implement Initiate at level 6 or later you will gain the following benefit:{/Red}\n\n";
            Feat amuletDedication = new Feat(ThaumaturgeFeatNames.AmuletImplementDedication, amuletAdeptFeat.FlavorText, dedicationLeadInText + amuletAdeptFeat.RulesText, [], null);
            Feat bellDedication = new Feat(ThaumaturgeFeatNames.BellImplementDedication, bellAdeptFeat.FlavorText, dedicationLeadInText + bellAdeptFeat.RulesText, [], null);
            Feat chaliceDedication = new Feat(ThaumaturgeFeatNames.ChaliceImplementDedication, chaliceAdeptFeat.FlavorText, dedicationLeadInText + chaliceAdeptFeat.RulesText, [], null);
            Feat lanternDedication = new Feat(ThaumaturgeFeatNames.LanternImplementDedication, lanternAdeptFeat.FlavorText, dedicationLeadInText + lanternAdeptFeat.RulesText, [], null);
            Feat mirrorDedication = new Feat(ThaumaturgeFeatNames.MirrorImplementDedication, mirrorAdeptFeat.FlavorText, dedicationLeadInText + mirrorAdeptFeat.RulesText, [], null);
            Feat regaliaDedication = new Feat(ThaumaturgeFeatNames.RegaliaImplementDedication, regaliaAdeptFeat.FlavorText, dedicationLeadInText + regaliaAdeptFeat.RulesText, [], null);
            Feat tomeDedication = new Feat(ThaumaturgeFeatNames.TomeImplementDedication, tomeAdeptFeat.FlavorText, dedicationLeadInText + tomeAdeptFeat.RulesText, [], null);
            Feat wandDedication = new Feat(ThaumaturgeFeatNames.WandImplementDedication, wandAdeptFeat.FlavorText, dedicationLeadInText + wandAdeptFeat.RulesText, [], null);
            Feat weaponDedication = new Feat(ThaumaturgeFeatNames.WeaponImplementDedication, weaponAdeptFeat.FlavorText, dedicationLeadInText + weaponAdeptFeat.RulesText, [], null);
            Feat[] dedicationFeats = [amuletDedication, bellDedication, chaliceDedication, lanternDedication, mirrorDedication, regaliaDedication, tomeDedication, wandDedication, weaponDedication];
            foreach (Feat feat in dedicationFeats)
            {
                AddLevelTag(feat, true);
                AddImplementEnsureLogic(feat, true);
            }

            Feat thaumaturgeDedication = ArchetypeFeats.CreateMulticlassDedication(ThaumaturgeTraits.Thaumaturge, "You've uncovered basic thaumaturgy.", "You become trained in thaumaturge class DC. Choose an implement. You can use the action Glimpse Vulnerability.\n{b}Glimpse Vulnerability {icon:Action}{/b} (manipulate)\n{b}Frequency{/b} once per round, {b}Requirement{/b} You are holding your implement\n{b}Effect{/b} Select a creature you can see. Until you Glimpse Vulnerability again, that target gains weakness 2 against your unarmed and weapon Strikes.", dedicationFeats.ToList())
                .WithDemandsAbility14(Ability.Charisma)
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    AddThaumaturgeSkillDedicationLogic(sheet);
                    sheet.SetProficiency(ThaumaturgeTraits.Thaumaturge, Proficiency.Trained);
                });
            AddExploitVulnerabilityLogic(thaumaturgeDedication, true);

            yield return thaumaturgeDedication;

            foreach (Feat feat in ArchetypeFeats.CreateBasicAndAdvancedMulticlassFeatGrantingArchetypeFeats(ThaumaturgeTraits.Thaumaturge, "Thaumaturgy"))
            {
                yield return feat;
            }

            Feat implementInitiate = new TrueFeat(ThaumaturgeFeatNames.ImplementInitiate, 6, "You gain your implement's initiate benefit.", "If the benefit affects the target of Exploit Vulnerability, for you it affects the target of Glimpse Vulnerability instead.", [])
               .WithAvailableAsArchetypeFeat(ThaumaturgeTraits.Thaumaturge);
            implementInitiate.WithRulesTextCreator((CharacterSheet sheet) =>
            {
                CalculatedCharacterSheetValues values = sheet.Calculated;

                if (values.HasFeat(ThaumaturgeFeatNames.AmuletImplementDedication))
                {
                    return amuletAdeptFeat.RulesText;
                }
                if (values.HasFeat(ThaumaturgeFeatNames.BellImplementDedication))
                {
                    return bellAdeptFeat.RulesText;
                }
                if (values.HasFeat(ThaumaturgeFeatNames.ChaliceImplementDedication))
                {
                    return chaliceAdeptFeat.RulesText;
                }
                if (values.HasFeat(ThaumaturgeFeatNames.LanternImplementDedication))
                {
                    return lanternAdeptFeat.RulesText;
                }
                if (values.HasFeat(ThaumaturgeFeatNames.MirrorImplementDedication))
                {
                    return mirrorAdeptFeat.RulesText;
                }
                if (values.HasFeat(ThaumaturgeFeatNames.RegaliaImplementDedication))
                {
                    return regaliaAdeptFeat.RulesText;
                }
                if (values.HasFeat(ThaumaturgeFeatNames.TomeImplementDedication))
                {
                    return tomeAdeptFeat.RulesText;
                }
                if (values.HasFeat(ThaumaturgeFeatNames.WandImplementDedication))
                {
                    return wandAdeptFeat.RulesText;
                }
                if (values.HasFeat(ThaumaturgeFeatNames.WeaponImplementDedication))
                {
                    return weaponAdeptFeat.RulesText;
                }


                return null;
            });
            AddAmuletImplementLogic(implementInitiate, true);
            AddBellImplementLogic(implementInitiate, true);
            AddChaliceImplementLogic(implementInitiate, true);
            AddLanternImplementLogic(implementInitiate, true);
            AddMirrorImplementLogic(implementInitiate, true);
            AddRegaliaImplementLogic(implementInitiate, true);
            AddTomeImplementLogic(implementInitiate, true);
            AddWandImplementLogic(implementInitiate, true);
            AddWeaponImplementLogic(implementInitiate, true);

            yield return implementInitiate;

            Feat resolute = new TrueFeat(ThaumaturgeFeatNames.Resolute, 12, "You've tempered your mind and become resolute against effects that strain your willpower.", "Your proficiency rank for Will saves increases to master.", [])
               .WithAvailableAsArchetypeFeat(ThaumaturgeTraits.Thaumaturge)
               .WithPrerequisite((CalculatedCharacterSheetValues values) => values.GetProficiency(Trait.Will) == Proficiency.Expert, "Expert in Will");
            resolute.WithOnSheet((CalculatedCharacterSheetValues sheet) =>
            {
                sheet.SetProficiency(Trait.Will, Proficiency.Master);
            });

        }

        /// <summary>
        /// Adds the logic for the Exploit Vulnerability base class feature
        /// </summary>
        /// <param name="exploitVulnerabilityFeat">The Exploit Vulnerability feat object</param>
        public static void AddExploitVulnerabilityLogic(Feat exploitVulnerabilityFeat, bool useGlimpse = false)
        {
            exploitVulnerabilityFeat.WithPermanentQEffect("Esoteric Lore check to focus weakness", delegate (QEffect self)
            {
                self.ProvideMainAction = (QEffect exploitVulnerabilityEffect) =>
                {
                    if (ThaumaturgeUtilities.IsCreatureHoldingAnyImplement(self.Owner))
                    {
                        return new ActionPossibility(ThaumaturgeUtilities.CreateExploitVulnerabilityAction(exploitVulnerabilityEffect.Owner, useGlimpse).WithGoodnessAgainstEnemy((Target target, Creature attacker, Creature defender) =>
                        {
                            ExploitEffect? exploitEffect = (ExploitEffect?)attacker.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                            if (exploitEffect != null)
                            {
                                return AIConstants.NEVER;
                            }
                            else if (attacker.Actions.ActionHistoryThisTurn.Count != 0)
                            {
                                return AIConstants.NEVER;
                            }
                            else if (defender.HasEffect(ThaumaturgeQEIDs.ExploitVulnerabilityTarget))
                            {
                                return AIConstants.NEVER;
                            }

                            return AIConstants.EXTREMELY_PREFERRED + defender.MaxHP;
                        }));
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Intensify Vulnerability base class feature
        /// </summary>
        /// <param name="intensifyVulnerabilityFeat">The Intensify Vulnerability feat object</param>
        public static void AddIntensifyVulnerabilityLogic(Feat intensifyVulnerabilityFeat)
        {
            intensifyVulnerabilityFeat.WithPermanentQEffect("Use your implement to intensify your target's vulnerability", delegate (QEffect self)
            {
                self.ProvideActionIntoPossibilitySection = (QEffect intensifyVulnerabilityEffect, PossibilitySection possibilitySection) =>
                {
                    if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                    {
                        Creature owner = intensifyVulnerabilityEffect.Owner;
                        SubmenuPossibility intensifyVulnerabilityMenu = new SubmenuPossibility(ThaumaturgeModdedIllustrations.ExploitVulnerability, "Intensify Vulnerability");
                        if (ThaumaturgeUtilities.IsCreatureHoldingAnyImplement(self.Owner))
                        {
                            if (owner.CreatureId == CreatureId.MirrorEntity || owner.PersistentCharacterSheet != null)
                            {
                                List<CombatAction> implementIntensifyVulnerabilityActions = new List<CombatAction>();

                                FeatName[] implementFeats = [];
                                if (owner.CreatureId == CreatureId.MirrorEntity)
                                {
                                    implementFeats = [ThaumaturgeFeatNames.WeaponImplement, ThaumaturgeFeatNames.ChaliceImplement];
                                }
                                else
                                {
                                    implementFeats = owner.PersistentCharacterSheet!.Calculated.AllFeatNames.Where(featName => ThaumaturgeFeatNames.ImplementFeatNames.ToList().Contains(featName)).ToArray();
                                }

                                foreach (FeatName implementFeat in implementFeats)
                                {
                                    CombatAction? intensifyVulnerabilityAction = GetIntensifyVulnerabilityActionForImplement(owner, implementFeat);
                                    if (intensifyVulnerabilityAction != null)
                                    {
                                        intensifyVulnerabilityAction.WithGoodness((Target target, Creature attacker, Creature defender) =>
                                        {
                                            ExploitEffect? exploitEffect = (ExploitEffect?)attacker.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                            if (exploitEffect != null && attacker.Actions.ActionHistoryThisTurn.Count == 0)
                                            {
                                                if (implementFeat == ThaumaturgeFeatNames.WeaponImplement)
                                                {
                                                    return AIConstants.EXTREMELY_PREFERRED;
                                                }
                                                else if (implementFeat == ThaumaturgeFeatNames.ChaliceImplement)
                                                {
                                                    if ((defender.HP / defender.MaxHP) <= .3f)
                                                    {
                                                        return AIConstants.ALWAYS;
                                                    }
                                                }
                                            }

                                            return AIConstants.NEVER;
                                        });
                                        implementIntensifyVulnerabilityActions.Add(intensifyVulnerabilityAction);
                                    }
                                }

                                if (implementIntensifyVulnerabilityActions.Count > 0)
                                {
                                    PossibilitySection implementIntensifyVulnerabilitySection = new PossibilitySection("Implements");
                                    foreach (CombatAction action in implementIntensifyVulnerabilityActions)
                                    {
                                        implementIntensifyVulnerabilitySection.AddPossibility(new ActionPossibility(action));
                                    }

                                    intensifyVulnerabilityMenu.Subsections.Add(implementIntensifyVulnerabilitySection);
                                }
                            }
                        }

                        return intensifyVulnerabilityMenu;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for swapping implements
        /// </summary>
        /// <param name="creature">The creature containing the logic</param>
        public static void AddSecondImplementLogic(Creature creature)
        {
            creature.AddQEffect(new QEffect("Second Implement", "Swapping an Implement with another Implement is a free action, and Implement reactions prompt swapping.")
            {
                ProvideActionIntoPossibilitySection = (QEffect posibilityGeneration, PossibilitySection posibilitySection) =>
                {
                    Creature owner = posibilityGeneration.Owner;
                    List<Item> heldImplements = owner.HeldItems.Where(item => item.HasTrait(ThaumaturgeTraits.Implement)).ToList();
                    if (heldImplements.Count > 0 && posibilitySection.PossibilitySectionId == PossibilitySectionId.ItemActions)
                    {
                        Possibility? inventoryPossibility = posibilitySection.Possibilities.FirstOrDefault(possibility => possibility.Caption.ToLower() == "inventory");
                        if (inventoryPossibility != null && inventoryPossibility is SubmenuPossibility invetorySubMenu)
                        {
                            foreach (Item heldImplement in heldImplements)
                            {
                                int index = (owner.HeldItems[0] == heldImplement) ? 0 : 1;
                                var itemPossibility = invetorySubMenu.Subsections[0].Possibilities[index];
                                if (itemPossibility is SubmenuPossibility subItemMenu)
                                {
                                    PossibilitySection? replacePossibilitySection = subItemMenu.Subsections.FirstOrDefault(subSection => subSection.Name.ToLower().Contains("replace"));
                                    if (replacePossibilitySection != null)
                                    {
                                        foreach (Possibility possibility in replacePossibilitySection.Possibilities)
                                        {
                                            if (possibility is ActionPossibility actionPossibility)
                                            {
                                                CombatAction replaceAction = actionPossibility.CombatAction;
                                                if (replaceAction.Item != null && replaceAction.Item.HasTrait(ThaumaturgeTraits.Implement))
                                                {

                                                    replaceAction.WithActionCost(0);
                                                }
                                            }
                                        }
                                    }

                                }
                            }
                        }
                    }

                    return null;
                },
            });
        }

        /// <summary>
        /// Adds the logic for the Amulet Implement feature
        /// </summary>
        /// <param name="amuletImplementFeat">The Amulet Implement feat object</param>
        public static void AddAmuletImplementLogic(Feat amuletImplementFeat, bool isDedication = false)
        {
            if (!isDedication)
            {
                AddImplementEnsureLogic(amuletImplementFeat);
            }

            amuletImplementFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!isDedication || sheet.HasFeat(ThaumaturgeFeatNames.AmuletImplementDedication))
                {
                    self.AddQEffect(new QEffect(amuletImplementFeat.BaseName, ImplementDetails.AmuletInitiateBenefitName + " - Resistance to damage equal to 2 + your level")
                    {
                        StartOfCombat = async (QEffect startOfCombat) =>
                        {
                            Creature owner = startOfCombat.Owner;
                            Creature[] allies = owner.Battle.AllCreatures.Where(creature => creature.FriendOf(owner)).ToArray();
                            foreach (Creature ally in allies)
                            {
                                ally.AddQEffect(new QEffect(ExpirationCondition.Never)
                                {
                                    YouAreDealtDamage = async (QEffect effect, Creature attacker, DamageStuff damage, Creature defender) =>
                                    {
                                        if (attacker.HasEffect(ThaumaturgeQEIDs.ExploitVulnerabilityTarget))
                                        {
                                            QEffect exploitEffect = attacker.QEffects.First(qe => qe.Id == ThaumaturgeQEIDs.ExploitVulnerabilityTarget);
                                            if (exploitEffect.Tag != null && exploitEffect.Tag is Creature thaumaturge)
                                            {
                                                bool holdingAmulet = ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Amulet, owner);
                                                bool hasAmuletAdept = owner.HasFeat(ThaumaturgeFeatNames.AmuletAdept);

                                                string reactionText = (holdingAmulet ? "Use " : "Swap to Amulet to use ") + ImplementDetails.AmuletInitiateBenefitName + " to give resistance equal to " + (2 + owner.Level) + " against this attack?" + (hasAmuletAdept ? $" They will also gain 5 damage resistence to {damage.Kind} until the start of your turn." : string.Empty);

                                                if (thaumaturge == owner && owner.Actions.CanTakeReaction(reactionText, [ThaumaturgeTraits.ImplementReaction]) && ThaumaturgeUtilities.IsCreatureHoldingOrCarryingImplement(Enums.ImplementIDs.Amulet, owner) && ally.DistanceTo(owner) <= 3 && await owner.AskToUseReaction(reactionText, [ThaumaturgeTraits.ImplementReaction]))
                                                {
                                                    if (await ThaumaturgeUtilities.HeldImplementOrSwap(Enums.ImplementIDs.Amulet, owner, " use Amulet reaction"))
                                                    {
                                                        if (owner.HasFeat(ThaumaturgeFeatNames.AmuletAdept))
                                                        {
                                                            ally.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtStartOfSourcesTurn)
                                                            {
                                                                Source = owner,
                                                                Name = "Amulet Adept Resistence",
                                                                Description = $"5 damage resistence to {damage.Kind}",
                                                                Illustration = ThaumaturgeModdedIllustrations.Amulet,
                                                                StateCheck = (QEffect qfStateCheck) =>
                                                                {
                                                                    qfStateCheck.Owner.WeaknessAndResistance.AddResistance(damage.Kind, 5);
                                                                },
                                                            });
                                                        }

                                                        return new ReduceDamageModification(2 + owner.Level, "Amulet's Abeyance");
                                                    }
                                                    else
                                                    {
                                                        owner.Actions.RefundReaction();
                                                    }
                                                }
                                            }
                                        }

                                        return null;
                                    }
                                });
                            }
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds the logic for the Amulet Adept feature
        /// </summary>
        /// <param name="amuletAdeptFeat">The Amulet Adept feat object</param>
        public static void AddAmuletAdeptLogic(Feat amuletAdeptFeat)
        {
            amuletAdeptFeat.WithPermanentQEffect("Give 5 damage resistence when using the amulet's reaction.", delegate (QEffect self)
            {
            });
        }

        /// <summary>
        /// Adds the logic for the Bell Implement feature
        /// </summary>
        /// <param name="bellImplementFeat">The Bell Implement feat object</param>
        public static void AddBellImplementLogic(Feat bellImplementFeat, bool isDedication = false)
        {
            if (!isDedication)
            {
                AddImplementEnsureLogic(bellImplementFeat);
            }

            bellImplementFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!isDedication || sheet.HasFeat(ThaumaturgeFeatNames.BellImplementDedication))
                {
                    self.AddQEffect(new QEffect(bellImplementFeat.BaseName, ImplementDetails.BellInitiateBenefitName + " - Target saves or gains an effect")
                    {
                        StartOfCombat = async (QEffect startOfCombat) =>
                        {
                            Creature owner = startOfCombat.Owner;
                            Creature[] allies = owner.Battle.AllCreatures.Where(creature => creature.FriendOf(owner)).ToArray();
                            foreach (Creature ally in allies)
                            {
                                ally.AddQEffect(new QEffect(ExpirationCondition.Never)
                                {
                                    YouAreTargeted = async (QEffect targeted, CombatAction action) =>
                                    {
                                        bool actionIsSpell = action.SpellInformation != null;
                                        if (action.Owner.HasEffect(ThaumaturgeQEIDs.ExploitVulnerabilityTarget))
                                        {
                                            QEffect exploitEffect = action.Owner.QEffects.First(qe => qe.Id == ThaumaturgeQEIDs.ExploitVulnerabilityTarget);
                                            bool holdingBell = ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Bell, owner);

                                            string reactionText = (holdingBell ? "Use " : "Swap to Bell to use ") + ImplementDetails.BellInitiateBenefitName + ": " + (actionIsSpell ? " Target makes Fortitude save or becomes stupefied?" : " Target makes Will save or becomes your choice of enfeebled or clumsy?");

                                            if (exploitEffect.Tag != null && exploitEffect.Tag is Creature thaumaturge && thaumaturge == owner && owner.Actions.CanTakeReaction(reactionText, [ThaumaturgeTraits.ImplementReaction]) && ThaumaturgeUtilities.IsCreatureHoldingOrCarryingImplement(Enums.ImplementIDs.Bell, owner) && owner.DistanceTo(action.Owner) <= 6 && await owner.AskToUseReaction(reactionText, [ThaumaturgeTraits.ImplementReaction]))
                                            {
                                                if (await ThaumaturgeUtilities.HeldImplementOrSwap(Enums.ImplementIDs.Bell, owner, " use Bell reaction"))
                                                {
                                                    CheckResult savingThrowResult = await CommonSpellEffects.RollSavingThrowAsync(action.Owner, new CombatAction(owner, ThaumaturgeModdedIllustrations.Bell, ImplementDetails.BellInitiateBenefitName, [Trait.Auditory, Trait.Emotion, Trait.Enchantment, Trait.Magical, Trait.Manipulate, Trait.Mental, ThaumaturgeTraits.Thaumaturge], ImplementDetails.BellInitiateBenefitRulesText, Target.Touch()).WithActionId(ThaumaturgeActionIDs.RingBell), actionIsSpell ? Defense.Fortitude : Defense.Will, owner.ClassDC(ThaumaturgeTraits.Thaumaturge));
                                                    if (savingThrowResult <= CheckResult.Failure)
                                                    {
                                                        QEffect bellEffect = new QEffect(ExpirationCondition.CountsDownAtStartOfSourcesTurn);
                                                        bellEffect.Source = owner;
                                                        bellEffect.Value = owner.HasFeat(ThaumaturgeFeatNames.BellAdept) ? 3 : 1;
                                                        if (actionIsSpell)
                                                        {
                                                            bellEffect.StateCheck = (QEffect qfStateCheck) =>
                                                            {
                                                                action.Owner.AddQEffect(QEffect.Stupefied(savingThrowResult == CheckResult.CriticalFailure ? 2 : 1).WithExpirationEphemeral());
                                                            };
                                                        }
                                                        else
                                                        {
                                                            int debuffLevel = savingThrowResult == CheckResult.CriticalFailure ? 2 : 1;
                                                            ChoiceButtonOption userResponse = await owner.AskForChoiceAmongButtons(ThaumaturgeModdedIllustrations.Bell, "Add Enfeebled " + debuffLevel + " or Clumsy " + debuffLevel + " to " + action.Owner.Name, ["Enfeebled " + debuffLevel, "Clumsy " + debuffLevel]);
                                                            bellEffect.StateCheck = (QEffect qfStateCheck) =>
                                                            {
                                                                action.Owner.AddQEffect((userResponse.Index == 0) ? QEffect.Enfeebled(debuffLevel).WithExpirationEphemeral() : QEffect.Clumsy(debuffLevel).WithExpirationEphemeral());
                                                            };
                                                        }
                                                        owner.AddQEffect(bellEffect);
                                                    }
                                                }
                                                else
                                                {
                                                    owner.Actions.RefundReaction();
                                                }
                                            }
                                        }
                                    }
                                });
                            }
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds the logic for the Bell Adept feature
        /// </summary>
        /// <param name="bellAdeptFeat">The Bell Adept feat object</param>
        public static void AddBellAdeptLogic(Feat bellAdeptFeat)
        {
            bellAdeptFeat.WithPermanentQEffect("Conditions from Ring Bell last 3 rounds.", delegate (QEffect self)
            {
            });
        }

        /// <summary>
        /// Adds the logic for the Chalice Implement feature
        /// </summary>
        /// <param name="chaliceImplementFeat">The Chalice Implement feat object</param>
        public static void AddChaliceImplementLogic(Feat chaliceImplementFeat, bool isDedication = false)
        {
            if (!isDedication)
            {
                AddImplementEnsureLogic(chaliceImplementFeat);
            }

            chaliceImplementFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!isDedication || sheet.HasFeat(ThaumaturgeFeatNames.ChaliceImplementDedication))
                {
                    self.AddQEffect(new QEffect(chaliceImplementFeat.BaseName, ImplementDetails.ChaliceInitiateBenefitName + " - Sip to gain Temp HP and Drain to Heal")
                    {
                        ProvideActionIntoPossibilitySection = (QEffect chaliceImplementEffect, PossibilitySection possibilitySection) =>
                        {
                            if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                            {
                                PossibilitySection chaliceSection = new PossibilitySection("Chalice Possibilities");

                                Illustration chaliceIllustrationName = ThaumaturgeModdedIllustrations.Chalice;
                                List<Trait> chaliceTraits = [Trait.Magical, Trait.Manipulate, Trait.Necromancy, Trait.Basic, ThaumaturgeTraits.Thaumaturge];

                                bool holdingChalice = ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Chalice, self);
                                bool hasAdeptChalice = self.CreatureId == CreatureId.MirrorEntity || self.HasFeat(ThaumaturgeFeatNames.ChaliceAdept);
                                int additionalSipTempHP = (self.HasEffect(ThaumaturgeQEIDs.ChaliceIntensified)) ? ((int)Math.Floor(self.Level / 2.0)) : 0;
                                CombatAction sipAction = new CombatAction(self, chaliceIllustrationName, "Sip", chaliceTraits.ToArray(), (holdingChalice ? string.Empty : "{b}{Red}Swap to Chalice{/Red}{/b}\n\n") + string.Format(ImplementDetails.ChaliceInitiateBenefitSipUnformattedText, (2 + ((int)Math.Floor(self.Level / 2.0))) + additionalSipTempHP) + (hasAdeptChalice ? "\n\nIf the target has taken critical Piercing or Slashing damage or taken persistent damage within 30 feet of you since their last turn, you instead give {Blue}" + (2 + self.Abilities.Charisma + self.Level + additionalSipTempHP) + "{/Blue} temporary HP." : string.Empty), Target.AdjacentCreatureOrSelf()
                                    .WithAdditionalConditionOnTargetCreature((Creature user, Creature target) =>
                                    {
                                        if (user.QEffects.Any(qe => qe.Name == "Chalice Used this Round"))
                                        {
                                            return Usability.NotUsable("Already used this round.");
                                        }
                                        else if (!ThaumaturgeUtilities.IsCreatureHoldingOrCarryingImplement(Enums.ImplementIDs.Chalice, self))
                                        {
                                            return Usability.NotUsable("Not weilding Implement.");
                                        }
                                        return Usability.Usable;
                                    }));
                                sipAction.WithActionCost(1);
                                sipAction.WithGoodness((Target target, Creature user, Creature sipper) =>
                                {
                                    if (user.Actions.ActionHistoryThisTurn.Count > 1)
                                    {
                                        return AIConstants.NEVER;
                                    }
                                    else if (sipper.TemporaryHP > 0)
                                    {
                                        return AIConstants.NEVER;
                                    }

                                    return (sipper.HasEffect(ThaumaturgeQEIDs.AdeptChaliceBuff)) ? 2 + user.Abilities.Charisma + user.Level : 2 + (int)(Math.Floor(user.Level / 2.0)) + additionalSipTempHP;
                                });
                                sipAction.WithEffectOnChosenTargets(async delegate (Creature user, ChosenTargets targets)
                                {
                                    if (await ThaumaturgeUtilities.HeldImplementOrSwap(Enums.ImplementIDs.Chalice, user, " to sip from the Chalice"))
                                    {
                                        Creature? target = targets.ChosenCreature;
                                        if (target != null)
                                        {
                                            user.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtStartOfYourTurn)
                                            {
                                                Name = "Chalice Used this Round"
                                            });
                                            int tempHPAmount = (target.HasEffect(ThaumaturgeQEIDs.AdeptChaliceBuff)) ? 2 + user.Abilities.Charisma + user.Level : 2 + (int)(Math.Floor(user.Level / 2.0));
                                            tempHPAmount += additionalSipTempHP;
                                            target.GainTemporaryHP(tempHPAmount);
                                        }
                                    }
                                    else
                                    {
                                        sipAction.RevertRequested = true;
                                    }
                                });

                                int additionalDrainHealing = (self.HasEffect(ThaumaturgeQEIDs.ChaliceIntensified)) ? self.Level : 0;
                                CombatAction drainAction = new CombatAction(self, chaliceIllustrationName, "Drain", (chaliceTraits.Concat([Trait.Healing, Trait.Positive])).ToArray(), (holdingChalice ? string.Empty : "{b}{Red}Swap to Chalice{/Red}{/b}\n\n") + string.Format(ImplementDetails.ChaliceInitiateBenefitDrainUnformattedText, 3 * self.Level + additionalDrainHealing) + (hasAdeptChalice ? "\n\nIf the target has taken critical Piercing or Slashing damage or taken persistent damage within 30 feet of you since their last turn, you instead heal {Blue}" + ((5 * self.Level) + additionalDrainHealing) + "{/Blue} HP." : string.Empty), Target.AdjacentCreatureOrSelf()
                                    .WithAdditionalConditionOnTargetCreature((Creature user, Creature target) =>
                                    {
                                        if (user.QEffects.Any(qe => qe.Name == "Chalice Used this Round"))
                                        {
                                            return Usability.NotUsable("Already used this round.");
                                        }
                                        else if (user.QEffects.Any(qe => qe.Name == "Chalice is Drained"))
                                        {
                                            return Usability.NotUsable("Already drained this encounter.");
                                        }
                                        else if (!ThaumaturgeUtilities.IsCreatureHoldingOrCarryingImplement(Enums.ImplementIDs.Chalice, self))
                                        {
                                            return Usability.NotUsable("Not weilding Implement.");
                                        }
                                        return Usability.Usable;
                                    }));
                                drainAction.WithActionCost(1);
                                drainAction.WithGoodness((Target target, Creature user, Creature drinker) =>
                                {
                                    if (user.Actions.ActionHistoryThisTurn.Count != 0)
                                    {
                                        return AIConstants.NEVER;
                                    }

                                    return Math.Min(drinker.MaxHP - drinker.HP, (drinker.HasEffect(ThaumaturgeQEIDs.AdeptChaliceBuff)) ? 5 * user.Level : 3 * user.Level + additionalDrainHealing);
                                });
                                drainAction.WithEffectOnChosenTargets(async delegate (Creature user, ChosenTargets targets)
                                {
                                    if (await ThaumaturgeUtilities.HeldImplementOrSwap(Enums.ImplementIDs.Chalice, user, " to drain the Chalice"))
                                    {
                                        Creature? target = targets.ChosenCreature;
                                        if (target != null)
                                        {
                                            user.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtStartOfYourTurn)
                                            {
                                                Name = "Chalice Used this Round"
                                            });
                                            user.AddQEffect(new QEffect(ExpirationCondition.Never)
                                            {
                                                Name = "Chalice is Drained"
                                            });
                                            int hpToHeal = (target.HasEffect(ThaumaturgeQEIDs.AdeptChaliceBuff)) ? 5 * user.Level : 3 * user.Level;
                                            hpToHeal += additionalDrainHealing;
                                            await target.HealAsync("" + hpToHeal, drainAction);
                                        }
                                    }
                                    else
                                    {
                                        drainAction.RevertRequested = true;
                                    }
                                });

                                ActionPossibility sipActionPossibility = new ActionPossibility(sipAction);
                                chaliceSection.AddPossibility(sipActionPossibility);
                                ActionPossibility drainActionPossibility = new ActionPossibility(drainAction);
                                chaliceSection.AddPossibility(drainActionPossibility);

                                SubmenuPossibility chaliceMenu = new SubmenuPossibility(ThaumaturgeModdedIllustrations.Chalice, ImplementDetails.ChaliceInitiateBenefitName);
                                chaliceMenu.Subsections.Add(chaliceSection);
                                return chaliceMenu;
                            }

                            return null;
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds the logic for the Chalice Adept feature
        /// </summary>
        /// <param name="chaliceAdeptFeat">The Chalice Adept feat object</param>
        public static void AddChaliceAdeptLogic(Feat chaliceAdeptFeat)
        {
            chaliceAdeptFeat.WithPermanentQEffect("Blood empowers the healing powers of the chalice", delegate (QEffect self)
            {
                self.StateCheck = async (QEffect qfStateCheck) =>
                {
                    Creature owner = qfStateCheck.Owner;
                    foreach (Creature ally in owner.Battle.AllCreatures.Where(creature => owner.FriendOf(creature) && !creature.HasEffect(ThaumaturgeQEIDs.AdeptChaliceTracker)))
                    {
                        ally.AddQEffect(new QEffect()
                        {
                            Id = ThaumaturgeQEIDs.AdeptChaliceTracker,
                            AfterYouTakeDamageOfKind = async (QEffect youTakeDamage, CombatAction? action, DamageKind damageKind) =>
                            {
                                Creature damageTaker = youTakeDamage.Owner;
                                if (action != null && action.CheckResult == CheckResult.CriticalSuccess && !damageTaker.HasEffect(ThaumaturgeQEIDs.AdeptChaliceBuff) && damageTaker.HasLineOfEffectTo(owner.Occupies) < CoverKind.Blocked && damageTaker.DistanceTo(owner) <= 6 && (damageKind == DamageKind.Piercing || damageKind == DamageKind.Slashing))
                                {
                                    damageTaker.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn)
                                    {
                                        Id = ThaumaturgeQEIDs.AdeptChaliceBuff,
                                        Name = "Adept Chalice Blood Bonus",
                                        Description = "Adding temp HP when sipping the chalice, or additional healing when draining",
                                        Illustration = ThaumaturgeModdedIllustrations.Chalice,
                                        CannotExpireThisTurn = true
                                    });
                                }
                            },
                            YouAcquireQEffect = (QEffect acquireEffect, QEffect effectAdded) =>
                            {
                                if (effectAdded.Id == QEffectId.PersistentDamage && effectAdded.GetPersistentDamageKind() == DamageKind.Bleed)
                                {
                                    Creature bleeder = acquireEffect.Owner;
                                    if (!bleeder.HasEffect(ThaumaturgeQEIDs.AdeptChaliceBuff) && bleeder.HasLineOfEffectTo(owner.Occupies) < CoverKind.Blocked && bleeder.DistanceTo(owner) <= 6)
                                    {
                                        bleeder.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn)
                                        {
                                            Id = ThaumaturgeQEIDs.AdeptChaliceBuff,
                                            Name = "Adept Chalice Blood Bonus",
                                            Description = "Adding temp HP when sipping the chalice, or additional healing when draining",
                                            Illustration = ThaumaturgeModdedIllustrations.Chalice,
                                            CannotExpireThisTurn = true
                                        });
                                    }
                                }

                                return effectAdded;
                            }
                        });
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Lantern Implement feature
        /// </summary>
        /// <param name="lanternImplementFeat">The Lantern Implement feat object</param>
        public static void AddLanternImplementLogic(Feat lanternImplementFeat, bool isDedication = false)
        {
            if (!isDedication)
            {
                AddImplementEnsureLogic(lanternImplementFeat);
            }

            lanternImplementFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!isDedication || sheet.HasFeat(ThaumaturgeFeatNames.LanternImplementDedication))
                {
                    self.AddQEffect(new QEffect(lanternImplementFeat.BaseName, "Lantern Initiate Benefit" + " - Passive improved seeking")
                    {
                        //BonusToAttackRolls = (QEffect bonusToSeek, CombatAction action, Creature? creature) =>
                        //{
                        //    if (action.ActionId == ActionId.Seek && ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Lantern, action.Owner))
                        //    {
                        //        return new Bonus(1, BonusType.Status, "Lantern Initiate Benefit", true);
                        //    }

                        //    return null;
                        //},
                        StartOfCombat = async (QEffect startOfCombat) =>
                        {
                            startOfCombat.Owner.AddQEffect(new QEffect(ExpirationCondition.Never)
                            {
                                Id = ThaumaturgeQEIDs.LanternSearching,
                                Tag = new List<Tile>()
                            });
                            startOfCombat.Owner.AddQEffect(new QEffect(ExpirationCondition.Never)
                            {
                                Id = ThaumaturgeQEIDs.LocationTracking,
                                Tag = null
                            });
                        },
                        StateCheck = async (QEffect stateCheck) =>
                        {
                            Creature owner = stateCheck.Owner;
                            if (ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Lantern, owner))
                            {
                                bool hasLanternAdept = owner.HasFeat(ThaumaturgeFeatNames.LanternAdept);
                                int bonusAmount = (owner.HasEffect(ThaumaturgeQEIDs.LanternIntensified)) ? 2 : 1;
                                foreach (Creature allyOrSelf in owner.Battle.AllCreatures.Where(creature => creature == owner || (owner.FriendOfAndNotSelf(creature) && creature.DistanceTo(owner) < (hasLanternAdept ? 6 : 4) && creature.HasLineOfEffectTo(owner) < CoverKind.Blocked)))
                                {
                                    if (!allyOrSelf.HasEffect(ThaumaturgeQEIDs.LanternSeekBuff))
                                    {
                                        allyOrSelf.AddQEffect(new QEffect("Lantern's Light", $"You have a +{bonusAmount} status bonus to searching.")
                                        {
                                            Illustration = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Lantern),
                                            ExpiresAt = ExpirationCondition.Ephemeral,
                                            Id = ThaumaturgeQEIDs.LanternSeekBuff,
                                            BonusToAttackRolls = (QEffect bonusToSeek, CombatAction action, Creature? creature) =>
                                            {
                                                if (action.ActionId == ActionId.Seek)
                                                {
                                                    return new Bonus(1, BonusType.Status, "Lantern Initiate Benefit", true);
                                                }

                                                return null;
                                            }
                                        });
                                    }
                                }
                                if (hasLanternAdept)
                                {
                                    foreach (Creature invisibleCreature in owner.Battle.AllCreatures.Where(creature => creature.HasEffect(QEffectId.Invisible) && owner.HasLineOfEffectTo(creature.Occupies) < CoverKind.Blocked && owner.DistanceTo(creature) <= 6))
                                    {
                                        QEffect? invisibleEffect = invisibleCreature.QEffects.FirstOrDefault(qe => qe.Id == QEffectId.Invisible);
                                        if (invisibleEffect != null && !invisibleCreature.QEffects.Any(qe => qe.Id == QEffectId.FaerieFire && qe.Name == "Lantern Adept"))
                                        {
                                            QEffect lanternAdeptEffect = QEffect.FaerieFire("Lantern Adept", ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Lantern));
                                            lanternAdeptEffect.Description = "The latern is making this creature concealed instead of invisible. {i}(Everyone has an extra 20% miss chance against you.){/i}";
                                            lanternAdeptEffect.StateCheck = (QEffect stateCheck) =>
                                            {
                                                if (stateCheck.Owner.DistanceTo(owner) > 6 || !ThaumaturgeUtilities.AnyHeldImplementsMatchID(ImplementIDs.Lantern, owner))
                                                {
                                                    lanternAdeptEffect.ExpiresAt = ExpirationCondition.Immediately;
                                                }
                                            };
                                            invisibleCreature.AddQEffect(lanternAdeptEffect);
                                        }
                                    }
                                }

                                QEffect? lanternSearchingEffect = owner.FindQEffect(ThaumaturgeQEIDs.LanternSearching);
                                QEffect? locationTrackingEffect = owner.FindQEffect(ThaumaturgeQEIDs.LocationTracking);
                                if (locationTrackingEffect != null && (locationTrackingEffect.Tag == null || (locationTrackingEffect.Tag is Tile lastTile && lastTile != owner.Occupies)) && lanternSearchingEffect != null && lanternSearchingEffect.Tag != null && lanternSearchingEffect.Tag is List<Tile> searchedTiles && ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Lantern, owner))
                                {
                                    locationTrackingEffect.Tag = owner.Occupies;
                                    Tile[] tilesToSearch = owner.Battle.Map.AllTiles.Where(tile => tile.DistanceTo(owner.Occupies) <= (hasLanternAdept ? 6 : 4) && !searchedTiles.Contains(tile)).ToArray();
                                    foreach (Tile tile in tilesToSearch)
                                    {
                                        searchedTiles.Add(tile);
                                        foreach (TileQEffect tileQEffect in tile.TileQEffects)
                                        {
                                            if (tileQEffect.SeekDC != 0)
                                            {
                                                CombatAction seekAction = new CombatAction(owner, IllustrationName.Seek, "Lantern Seek", [Trait.Concentrate, Trait.Secret, Trait.Basic, Trait.IsNotHostile, Trait.DoesNotBreakStealth, Trait.AttackDoesNotTargetAC], ImplementDetails.LanternInitiateBenefitRulesText, Target.Self())
                                                    .WithActionId(ActionId.Seek)
                                                    .WithActionCost(0)
                                                    .WithActiveRollSpecification(new ActiveRollSpecification(Checks.Perception(), Checks.FlatDC(tileQEffect.SeekDC)));
                                                CheckBreakdown seekCheckBreakdown = CombatActionExecution.BreakdownAttack(seekAction, Creature.DefaultCreature);
                                                CheckBreakdownResult seekResult = new CheckBreakdownResult(seekCheckBreakdown);
                                                if (seekResult.CheckResult >= CheckResult.Success)
                                                {
                                                    owner.Overhead(seekResult.CheckResult.HumanizeTitleCase2(), Color.LightBlue, owner + " rolls " + seekResult.CheckResult.HumanizeTitleCase2() + " on Lantern Seek.", "Lantern Seek", seekCheckBreakdown.DescribeWithFinalRollTotal(seekResult));
                                                    await tileQEffect.WhenSeeked.InvokeIfNotNull();
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds the logic for the Lantern Adept feature
        /// </summary>
        /// <param name="lanternAdeptFeat">The Lantern Adept feat object</param>
        public static void AddLanternAdeptLogic(Feat lanternAdeptFeat)
        {
            lanternAdeptFeat.WithPermanentQEffect("Invisible creatures within the lantern's light are concealed instead.", delegate (QEffect self)
            {
            });
        }

        /// <summary>
        /// Adds the logic for the Mirror Implement feature
        /// </summary>
        /// <param name="mirrorImplementFeat">The Mirror Implement feat object</param>
        public static void AddMirrorImplementLogic(Feat mirrorImplementFeat, bool isDedication = false)
        {
            if (!isDedication)
            {
                AddImplementEnsureLogic(mirrorImplementFeat);
            }

            mirrorImplementFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!isDedication || sheet.HasFeat(ThaumaturgeFeatNames.MirrorImplementDedication))
                {
                    void SwapWithClone(Creature selfCreature, Creature pairedCreature)
                    {
                        selfCreature.SwapPositions(pairedCreature);

                        // Logic for Grabbed, Grappled, and Restrained
                        foreach (QEffect qEffect in selfCreature.QEffects.Where(qe => qe.Id == QEffectId.Grabbed || qe.Id == QEffectId.Grappled || qe.Id == QEffectId.Restrained))
                        {
                            qEffect.Owner = pairedCreature;
                            pairedCreature.AddQEffect(qEffect);
                        }
                        foreach (QEffect qEffect in pairedCreature.QEffects.Where(qe => qe.Id == QEffectId.Grabbed || qe.Id == QEffectId.Grappled || qe.Id == QEffectId.Restrained))
                        {
                            qEffect.Owner = selfCreature;
                            selfCreature.AddQEffect(qEffect);
                        }
                        foreach (Creature enemy in selfCreature.Battle.AllCreatures.Where(creature => !creature.FriendOfAndNotSelf(selfCreature)))
                        {
                            List<QEffect> qEffectsToChange = enemy.QEffects.Where(qe => (qe.Source == selfCreature || qe.Source == pairedCreature) && (qe.Id == QEffectId.Grabbed || qe.Id == QEffectId.Grappled || qe.Id == QEffectId.Restrained)).ToList();
                            foreach (QEffect qEffect in qEffectsToChange)
                            {
                                qEffect.Source = (qEffect.Source == selfCreature) ? pairedCreature : selfCreature;
                            }
                        }
                    }

                    self.AddQEffect(new QEffect(mirrorImplementFeat.BaseName, ImplementDetails.MirrorInitiateBenefitName + " - Make an illusory image of yourself")
                    {
                        ProvideMainAction = (QEffect mirrorsReflectionEffect) =>
                        {
                            Creature owner = mirrorsReflectionEffect.Owner;
                            if (!ThaumaturgeUtilities.IsCreatureHoldingOrCarryingImplement(Enums.ImplementIDs.Mirror, owner))
                            {
                                return null;
                            }

                            bool holdingMirror = ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Mirror, owner);

                            return new ActionPossibility(new CombatAction(owner, ThaumaturgeModdedIllustrations.Mirror, ImplementDetails.MirrorInitiateBenefitName, [Trait.Illusion, Trait.Magical, Trait.Manipulate, Trait.Basic, ThaumaturgeTraits.Thaumaturge], (holdingMirror ? string.Empty : "{b}{Red}Swap to Mirror{/Red}{/b}\n\n") + ImplementDetails.MirrorInitiateBenefitRulesText, Target.Tile((creature, tile) => tile.LooksFreeTo(creature) && creature.Occupies != null && creature.DistanceTo(tile) <= 3, (creature, tile) => (float)int.MinValue))
                                .WithActionCost(1)
                                .WithEffectOnChosenTargets(async delegate (CombatAction action, Creature attacker, ChosenTargets targets)
                                {
                                    if (await ThaumaturgeUtilities.HeldImplementOrSwap(Enums.ImplementIDs.Mirror, attacker, " to use " + ImplementDetails.MirrorInitiateBenefitName))
                                    {
                                        QEffect? mirrorTracking = owner.FindQEffect(ThaumaturgeQEIDs.MirrorTracking);
                                        if (mirrorTracking != null)
                                        {
                                            Creature pairedCreature = ((MirrorTrackingEffect)mirrorTracking).PairedCreature;
                                            pairedCreature.RemoveAllQEffects(qe => qe.Id == ThaumaturgeQEIDs.MirrorTracking);
                                            owner.Battle.RemoveCreatureFromGame(pairedCreature);
                                            owner.RemoveAllQEffects(qe => qe.Id == ThaumaturgeQEIDs.MirrorTracking);
                                        }
                                        if (targets.ChosenTile != null)
                                        {
                                            Tile chosenTile = targets.ChosenTile;
                                            Defenses ownerDefenses = owner.Defenses;
                                            Defenses cloneDefenses = new Defenses(
                                                ownerDefenses.GetBaseValue(Defense.AC) + ThaumaturgeUtilities.DetermineBonusIncreaseForDefense(owner, Defense.AC),
                                                ownerDefenses.GetBaseValue(Defense.Fortitude) + ThaumaturgeUtilities.DetermineBonusIncreaseForDefense(owner, Defense.Fortitude),
                                                ownerDefenses.GetBaseValue(Defense.Reflex) + ThaumaturgeUtilities.DetermineBonusIncreaseForDefense(owner, Defense.Reflex),
                                                ownerDefenses.GetBaseValue(Defense.Will) + ThaumaturgeUtilities.DetermineBonusIncreaseForDefense(owner, Defense.AC));
                                            Skills cloneSkills = new Skills();
                                            MirrorClone mirrorClone = new MirrorClone(owner.Illustration, owner.Name, owner.Traits, owner.Level, owner.Perception, owner.Speed, cloneDefenses, owner.MaxHP, owner.Abilities, cloneSkills);
                                            mirrorClone.SetDamageImmediately(owner.Damage);
                                            mirrorClone.PersistentCharacterSheet = owner.PersistentCharacterSheet;
                                            mirrorClone.BaseArmor = owner.BaseArmor;
                                            mirrorClone.RecalculateArmor();
                                            mirrorClone.EntersInitiativeOrder = false;

                                            if (owner.HasFeat(ThaumaturgeFeatNames.MirrorAdept))
                                            {
                                                owner.AddQEffect(new QEffect()
                                                {
                                                    AfterYouTakeDamage = async (QEffect qeffect, int amount, DamageKind kind, CombatAction? action, bool critical) =>
                                                    {
                                                        if (action != null && action.ChosenTargets.ChosenCreature != null && action.Owner != null && owner.EnemyOf(action.Owner) && action.Owner.IsAdjacentTo(action.ChosenTargets.ChosenCreature) && await owner.AskForConfirmation(ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Mirror), $"Shatter {qeffect.Owner} dealing {{Blue}}{2 + (int)(Math.Floor(owner.Level / 2.0))}{{/Blue}} slashing damage in a 5-foot emanation around {qeffect.Owner}?", "Yes"))
                                                        {
                                                            CombatAction mirrorShatter = new CombatAction(action.ChosenTargets.ChosenCreature, IllustrationName.GenericCombatManeuver, "Mirror Shatter", [], "Shatter the mirror to deal slashing damage.", Target.SelfExcludingEmanation(1))
                                                            .WithActionCost(0)
                                                            .WithEffectOnEachTarget(async (CombatAction action, Creature attacker, Creature defender, CheckResult result) =>
                                                            {
                                                                if (defender != owner && defender != mirrorClone)
                                                                {
                                                                    await CommonSpellEffects.DealDirectDamage(action, DiceFormula.FromText("" + (2 + (int)(Math.Floor(attacker.Level / 2.0)))), defender, result, DamageKind.Slashing);
                                                                }
                                                            });

                                                            EmanationTarget emanationTarget = (EmanationTarget)mirrorShatter.Target;
                                                            AreaSelection areaSelection = Areas.DetermineTiles(emanationTarget);
                                                            mirrorShatter.ChosenTargets.SetFromArea(emanationTarget, areaSelection?.TargetedTiles ?? new HashSet<Tile>());
                                                            await mirrorShatter.AllExecute();

                                                            if (owner == action.ChosenTargets.ChosenCreature)
                                                            {
                                                                SwapWithClone(owner, mirrorClone);
                                                            }

                                                            mirrorClone.RemoveAllQEffects(qe => qe.Id == ThaumaturgeQEIDs.MirrorTracking);
                                                            owner.Battle.RemoveCreatureFromGame(mirrorClone);
                                                            owner.RemoveAllQEffects(qe => qe.Id == ThaumaturgeQEIDs.MirrorTracking);
                                                        }
                                                    }
                                                });
                                            }

                                            foreach (QEffect effect in owner.QEffects)
                                            {
                                                mirrorClone.AddQEffect(new QEffectClone(effect));
                                            }

                                            foreach (Item item in owner.HeldItems)
                                            {
                                                Item mirrorItem = item.Duplicate();
                                                mirrorItem.Traits.Add(Trait.HandEphemeral);
                                                if (item.HasTrait(ThaumaturgeTraits.Implement))
                                                {
                                                    mirrorItem.Traits.Add(ThaumaturgeTraits.Implement);
                                                }

                                                mirrorClone.HeldItems.Add(mirrorItem);

                                            }

                                            owner.Battle.SpawnCreature(mirrorClone, owner.OwningFaction, chosenTile);

                                            MirrorTrackingEffect ownersTrackingEffect = new MirrorTrackingEffect(owner, mirrorClone);
                                            MirrorTrackingEffect mirrorTrackingEffect = new MirrorTrackingEffect(mirrorClone, owner);

                                            owner.SubscribeToAll(mirrorTrackingEffect);
                                            mirrorClone.SubscribeToAll(ownersTrackingEffect);

                                            owner.AddQEffect(ownersTrackingEffect);
                                            mirrorClone.AddQEffect(mirrorTrackingEffect);
                                        }
                                    }
                                    else
                                    {
                                        action.RevertRequested = true;
                                    }
                                }));
                        },
                        ProvideActionIntoPossibilitySection = (QEffect swapToClone, PossibilitySection possibilitySection) =>
                        {
                            Creature owner = swapToClone.Owner;
                            bool holdingMirror = ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Mirror, owner);
                            MirrorTrackingEffect? mirrorTracking = owner.FindQEffect(ThaumaturgeQEIDs.MirrorTracking) as MirrorTrackingEffect;
                            if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions && mirrorTracking != null)
                            {
                                if (!owner.Battle.AllCreatures.Contains(mirrorTracking.PairedCreature))
                                {
                                    return null;
                                }

                                Creature pairedCreature = mirrorTracking.PairedCreature;
                                return new ActionPossibility(new CombatAction(owner, ThaumaturgeModdedIllustrations.Mirror, "Swap to Clone", [Trait.Basic, ThaumaturgeTraits.Thaumaturge], (holdingMirror ? string.Empty : "{b}{Red}Swap to Mirror{/Red}{/b}\n\n") + "Swaps to the clone, in which you can continue your turn.", Target.Self())
                                    .WithActionCost(0)
                                    .WithEffectOnSelf(async (CombatAction action, Creature self) =>
                                    {
                                        if (await ThaumaturgeUtilities.HeldImplementOrSwap(Enums.ImplementIDs.Mirror, self, " to swap to clone"))
                                        {
                                            SwapWithClone(self, pairedCreature);
                                        }
                                        else
                                        {
                                            action.RevertRequested = true;
                                        }
                                    }));
                            }

                            return null;
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds the logic for the Mirror Adept feature
        /// </summary>
        /// <param name="mirrorAdeptFeat">The Mirror Adept feat object</param>
        public static void AddMirrorAdeptLogic(Feat mirrorAdeptFeat)
        {
            mirrorAdeptFeat.WithPermanentQEffect("You may shatter your reflect when it takes damage.", delegate (QEffect self)
            {
            });
        }

        /// <summary>
        /// Adds the logic for the Regalia Implement feature
        /// </summary>
        /// <param name="regaliaImplementFeat">The Regalia Implement feat object</param>
        public static void AddRegaliaImplementLogic(Feat regaliaImplementFeat, bool isDedication = false)
        {
            if (!isDedication)
            {
                AddImplementEnsureLogic(regaliaImplementFeat);
            }

            regaliaImplementFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!isDedication || sheet.HasFeat(ThaumaturgeFeatNames.RegaliaImplementDedication))
                {
                    self.AddQEffect(new QEffect(regaliaImplementFeat.BaseName, ImplementDetails.RegaliaInitiateBenefitName + " - Passively ward of fear")
                    {
                        StateCheck = async (QEffect stateCheck) =>
                        {
                            Creature owner = stateCheck.Owner;
                            foreach (Creature ally in owner.Battle.AllCreatures.Where(creature => owner.FriendOf(creature) && !creature.HasEffect(ThaumaturgeQEIDs.AdeptRegaliaTracker)))
                            {
                                ally.AddQEffect(new QEffect(ExpirationCondition.Never)
                                {
                                    Id = ThaumaturgeQEIDs.AdeptRegaliaTracker,
                                    BonusToDefenses = (QEffect bonusToDefenses, CombatAction? action, Defense defense) =>
                                    {
                                        if (ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Regalia, owner) && defense == Defense.Will && action != null && (action.HasTrait(Trait.Fear) || (owner.HasFeat(ThaumaturgeFeatNames.RegaliaAdept) && action.HasTrait(Trait.Mental))) && ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Regalia, owner) && owner.HasLineOfEffectTo(ally.Occupies) < CoverKind.Blocked && ally.DistanceTo(owner) <= 3)
                                        {

                                            return new Bonus(1, BonusType.Status, ImplementDetails.RegaliaInitiateBenefitName, true);
                                        }

                                        return null;
                                    },
                                    BonusToDamage = (QEffect bonusToDamage, CombatAction action, Creature defender) =>
                                    {
                                        if (owner.HasFeat(ThaumaturgeFeatNames.RegaliaAdept) && ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Regalia, owner) && owner.HasLineOfEffectTo(ally.Occupies) < CoverKind.Blocked && ally.DistanceTo(owner) <= 3)
                                        {
                                            return new Bonus(2, BonusType.Status, "Regalia Implement", true);
                                        }

                                        return null;
                                    }
                                });
                            }
                        },
                        EndOfYourTurnBeneficialEffect = async (QEffect endOfTurn, Creature self) =>
                        {
                            if (ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Regalia, self))
                            {
                                foreach (Creature ally in self.Battle.AllCreatures.Where(creature => self.FriendOf(creature) && self.DistanceTo(creature) <= 3 && creature.HasEffect(QEffectId.Frightened)))
                                {
                                    if (ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Regalia, self))
                                    {
                                        QEffect? frightened = ally.FindQEffect(QEffectId.Frightened);
                                        if (frightened != null)
                                        {
                                            frightened.Value -= 1;
                                            if (frightened.Value <= 0)
                                            {
                                                frightened.ExpiresAt = ExpirationCondition.Immediately;
                                            }
                                        }
                                    }
                                }
                            }
                        },
                        BonusToSkillChecks = (Skill skill, CombatAction action, Creature? target) =>
                        {
                            if (ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Regalia, self) && (skill == Skill.Deception || skill == Skill.Diplomacy || skill == Skill.Intimidation))
                            {
                                int bonusValue = (self.HasFeat(ThaumaturgeFeatNames.RegaliaAdept) && self.Proficiencies.Get(Skills.SkillToTrait(skill)) >= Proficiency.Master) ? 2 : 1;
                                return new Bonus(bonusValue, BonusType.Circumstance, ImplementDetails.RegaliaInitiateBenefitName, true);
                            }

                            return null;
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds the logic for the Regalia Adept feature
        /// </summary>
        /// <param name="regaliaAdeptFeat">The Regalia Adept feat object</param>
        public static void AddRegaliaAdeptLogic(Feat regaliaAdeptFeat)
        {
            regaliaAdeptFeat.WithPermanentQEffect("Your regalia bonuses are increased and you give a +2 status bonus to damage.", delegate (QEffect self)
            {
            });
        }

        /// <summary>
        /// Adds the logic for the Tome Implement feature
        /// </summary>
        /// <param name="tomeImplementFeat">The Tome Implement feat object</param>
        public static void AddTomeImplementLogic(Feat tomeImplementFeat, bool isDedication = false)
        {
            if (!isDedication)
            {
                AddImplementEnsureLogic(tomeImplementFeat);
            }

            tomeImplementFeat.WithOnSheet((CalculatedCharacterSheetValues sheet) =>
            {
                if (!isDedication || sheet.HasFeat(ThaumaturgeFeatNames.TomeImplementDedication))
                {
                    sheet.GrantFeat(ThaumaturgeFeatNames.TomePrimarySkill);
                    sheet.GrantFeat(ThaumaturgeFeatNames.TomeSecondarySkill);

                    //sheet.AddSelectionOption(new SingleFeatSelectionOption("Tome First Extra Skill", "Tome First Extra Skill", SelectionOption.MORNING_PREPARATIONS_LEVEL, (feat => feat is SkillSelectionFeat)));
                    //sheet.AddSelectionOption(new SingleFeatSelectionOption("Tome Second Extra Skill", "Tome Second Extra Skill", SelectionOption.MORNING_PREPARATIONS_LEVEL, (feat => feat is SkillSelectionFeat)));
                    //sheet.AddAtLevel(3, (CalculatedCharacterSheetValues character) =>
                    //{
                    //    AddTomeSkillIncreaseOption(character, "TomeLvl3Skill", SelectionOption.MORNING_PREPARATIONS_LEVEL);
                    //});
                    //sheet.AddAtLevel(5, (CalculatedCharacterSheetValues character) =>
                    //{
                    //    AddTomeSkillIncreaseOption(character, "TomeLvl5Skill", SelectionOption.MORNING_PREPARATIONS_LEVEL);
                    //});
                }
            });

            tomeImplementFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!isDedication || sheet.HasFeat(ThaumaturgeFeatNames.TomeImplementDedication))
                {
                    self.AddQEffect(new QEffect(tomeImplementFeat.BaseName, ImplementDetails.TomeInitiateBenefitName + " - Improved Exploit Vulnerability and extra skills")
                    {
                    });
                }
            });
        }

        /// <summary>
        /// Adds the logic for the Tome Adept feature
        /// </summary>
        /// <param name="tomeAdeptFeat">The Tome Adept feat object</param>
        public static void AddTomeAdeptLogic(Feat tomeAdeptFeat)
        {
            tomeAdeptFeat.WithPermanentQEffect("You may exploit vulnerability at the start of your turn as a free action, and if you succeed you gain a +1 circumstance bonus to attack rolls against them.", delegate (QEffect self)
            {
                self.StartOfYourPrimaryTurn = async (QEffect qfStartOfTurn, Creature owner) =>
                {
                    if (ThaumaturgeUtilities.AnyHeldImplementsMatchID(ImplementIDs.Tome, owner))
                    {
                        CombatAction exploitAction = ThaumaturgeUtilities.CreateExploitVulnerabilityAction(owner, false).WithActionCost(0);
                        await owner.Battle.GameLoop.FullCast(exploitAction);
                        Creature? exploitTarget = exploitAction.ChosenTargets.ChosenCreature;
                        if (!exploitAction.RevertRequested && exploitAction.CheckResult >= CheckResult.Success && exploitTarget != null)
                        {
                            owner.AddQEffect(new QEffect("Adept Tome", $"+1 circumstance bonus to your next attack roll against {exploitTarget.Name}")
                            {
                                ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn,
                                Illustration = ThaumaturgeModdedIllustrations.Tome,
                                BonusToAttackRolls = (QEffect qfBonusToAttack, CombatAction action, Creature? defender) =>
                                {
                                    if (defender != null && defender == exploitTarget && action.HasTrait(Trait.Attack))
                                    {
                                        return new Bonus(1, BonusType.Circumstance, "Tome Adept", true);
                                    }

                                    return null;
                                },
                                AfterYouTakeAction = async (QEffect qfAfterAction, CombatAction action) =>
                                {
                                    if (action.HasTrait(Trait.Attack) && action.ChosenTargets.Targets(exploitTarget))
                                    {
                                        qfAfterAction.ExpiresAt = ExpirationCondition.Immediately;
                                    }
                                }
                            });
                        }
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Wand Implement feature
        /// </summary>
        /// <param name="wandImplementFeat">The Wand Implement feat object</param>
        public static void AddWandImplementLogic(Feat wandImplementFeat, bool isDedication = false)
        {
            if (!isDedication)
            {
                AddImplementEnsureLogic(wandImplementFeat);
            }

            wandImplementFeat.WithOnSheet((CalculatedCharacterSheetValues sheet) =>
            {
                if (!isDedication || sheet.HasFeat(ThaumaturgeFeatNames.WandImplementDedication))
                {
                    List<FeatName> wandFeatNames = new List<FeatName>() { ThaumaturgeFeatNames.ColdWand, ThaumaturgeFeatNames.ElectricityWand, ThaumaturgeFeatNames.FireWand };
                    sheet.AddSelectionOption(new SingleFeatSelectionOption("Thaumaturge Wand Type", "Wand", -1, feat => wandFeatNames.Contains(feat.FeatName)));
                }
            });

            wandImplementFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!isDedication || sheet.HasFeat(ThaumaturgeFeatNames.WandImplementDedication))
                {
                    self.AddQEffect(new QEffect(wandImplementFeat.BaseName, ImplementDetails.WandInitiateBenefitName + " - Flind magic with your wand")
                    {
                        ProvideActionIntoPossibilitySection = (QEffect wandImplementEffect, PossibilitySection possibilitySection) =>
                        {
                            if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                            {
                                Creature owner = wandImplementEffect.Owner;
                                List<FeatName> wandTypesKnown = new List<FeatName>();
                                if (owner.HasFeat(ThaumaturgeFeatNames.ColdWand))
                                {
                                    wandTypesKnown.Add(ThaumaturgeFeatNames.ColdWand);
                                }
                                if (owner.HasFeat(ThaumaturgeFeatNames.ElectricityWand))
                                {
                                    wandTypesKnown.Add(ThaumaturgeFeatNames.ElectricityWand);
                                }
                                if (owner.HasFeat(ThaumaturgeFeatNames.FireWand))
                                {
                                    wandTypesKnown.Add(ThaumaturgeFeatNames.FireWand);
                                }

                                SubmenuPossibility wandMenu = new SubmenuPossibility(ThaumaturgeModdedIllustrations.Wand, ImplementDetails.WandInitiateBenefitName);
                                foreach (FeatName wandType in wandTypesKnown)
                                {
                                    void HandleWandAdeptEffect(DamageKind damageKind, Illustration wandIllustration, Creature attacker, Creature defender, CheckResult result)
                                    {
                                        if (attacker.HasFeat(ThaumaturgeFeatNames.WandAdept) && result <= CheckResult.Failure)
                                        {
                                            QEffect adeptEffect = new QEffect();
                                            switch (damageKind)
                                            {
                                                case DamageKind.Cold:
                                                    adeptEffect.Name = "Speed Debuff (Cold Adept Wand)";
                                                    adeptEffect.Description = $"-10-foot status penalty untill the start of {attacker.Name}'s turn";
                                                    adeptEffect.Source = attacker;
                                                    adeptEffect.ExpiresAt = ExpirationCondition.ExpiresAtStartOfSourcesTurn;
                                                    adeptEffect.BonusToAllSpeeds = (QEffect afSpeedDebuff) =>
                                                    {
                                                        return new Bonus(-2, BonusType.Status, "Adept Wand (Cold)", false);
                                                    };
                                                    break;
                                                case DamageKind.Electricity:
                                                    adeptEffect = QEffect.FlatFooted("Electricity Adept Wand");
                                                    adeptEffect.Name = "Flat-footed (Electricity Adept Wand)";
                                                    adeptEffect.Description = $"You have a -2 circumstance penalty to AC until the end of your next turn.";
                                                    adeptEffect.ExpiresAt = ExpirationCondition.ExpiresAtEndOfYourTurn;
                                                    break;
                                                case DamageKind.Fire:
                                                    string damage = (result == CheckResult.CriticalFailure) ? "2d10" : "1d10";
                                                    adeptEffect = QEffect.PersistentDamage(DiceFormula.FromText(damage), DamageKind.Fire);
                                                    break;
                                                default:
                                                    break;
                                            }

                                            if (damageKind != DamageKind.Untyped)
                                            {
                                                adeptEffect.Illustration = wandIllustration;
                                                defender.AddQEffect(adeptEffect);
                                            }
                                        }
                                    }

                                    DamageKind wandDamageKind = DamageKind.Untyped;
                                    Trait? wandTraitForType = null;
                                    Illustration wandIllustration = ThaumaturgeModdedIllustrations.Wand;
                                    IllustrationName? projectileIllustration = null;
                                    SfxName? wandSfx = null;

                                    if (wandType == ThaumaturgeFeatNames.ColdWand)
                                    {
                                        wandDamageKind = DamageKind.Cold;
                                        wandTraitForType = Trait.Cold;
                                        wandSfx = SfxName.RayOfFrost;
                                        wandIllustration = ThaumaturgeModdedIllustrations.WandCold;
                                        projectileIllustration = IllustrationName.RayOfFrost;
                                    }
                                    else if (wandType == ThaumaturgeFeatNames.ElectricityWand)
                                    {
                                        wandDamageKind = DamageKind.Electricity;
                                        wandTraitForType = Trait.Electricity;
                                        wandSfx = SfxName.ElectricArc;
                                        wandIllustration = ThaumaturgeModdedIllustrations.WandElectricity;
                                        projectileIllustration = IllustrationName.ElectricArc;
                                    }
                                    else if (wandType == ThaumaturgeFeatNames.FireWand)
                                    {
                                        wandDamageKind = DamageKind.Fire;
                                        wandTraitForType = Trait.Fire;
                                        wandSfx = SfxName.FireRay;
                                        wandIllustration = ThaumaturgeModdedIllustrations.WandFire;
                                        projectileIllustration = IllustrationName.FireRay;
                                    }

                                    bool hasWandAdept = owner.HasFeat(ThaumaturgeFeatNames.WandAdept);
                                    int wandRange = hasWandAdept ? 24 : 12;

                                    PossibilitySection wandSection = new PossibilitySection($"{wandDamageKind.HumanizeTitleCase2()}");
                                    List<Trait> wandTraits = [Trait.Concentrate, Trait.Evocation, Trait.Magical, Trait.Manipulate, Trait.Basic, ThaumaturgeTraits.Thaumaturge];
                                    if (wandTraitForType != null)
                                    {
                                        wandTraits.Add((Trait)wandTraitForType);
                                    }

                                    bool holdingWand = ThaumaturgeUtilities.AnyHeldImplementsMatchID(Enums.ImplementIDs.Wand, owner);
                                    int additionalDamage = (self.HasEffect(ThaumaturgeQEIDs.WandIntensified)) ? (1 + ((int)Math.Ceiling(owner.Level / 2.0))) : 0;
                                    string actionDescriptionLeadin = "{b}Requirements{/b} You are holding your wand implement.\n\n";
                                    string actionDescriptionUnfromatted = "You fling magical energy at a target within 60 feet, dealing {0}+{1} {2} damage.";
                                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                    string exploitTarget = (exploitEffect != null) ? exploitEffect.Target.Name : "the target of your Exploit Vulnerability";
                                    CombatAction flingMagicAction = new CombatAction(self, wandIllustration, $"Fling Magic  ({wandDamageKind.HumanizeTitleCase2()})", wandTraits.ToArray(), actionDescriptionLeadin + (holdingWand ? string.Empty : "{b}{Red}Swap to Wand{/Red}{/b}\n\n") + string.Format(actionDescriptionUnfromatted, $"{(int)Math.Ceiling(owner.Level / 2.0)}d4", $"{self.Abilities.Charisma}", $"{wandDamageKind}") + ((additionalDamage > 0) ? " {Blue}{i}(" + additionalDamage + " Additional damage against " + exploitTarget + ".){/i}{/Blue}" : string.Empty), Target.Ranged(wandRange)
                                        .WithAdditionalConditionOnTargetCreature((Creature user, Creature target) =>
                                        {
                                            if (!ThaumaturgeUtilities.IsCreatureHoldingOrCarryingImplement(Enums.ImplementIDs.Wand, self))
                                            {
                                                return Usability.NotUsable("Not weilding Implement.");
                                            }
                                            return Usability.Usable;
                                        }));
                                    flingMagicAction.WithActionCost(2);
                                    flingMagicAction.WithSavingThrow(new SavingThrow(Defense.Reflex, creature => owner.ClassDC(ThaumaturgeTraits.Thaumaturge)));
                                    flingMagicAction.WithEffectOnEachTarget(async delegate (CombatAction action, Creature attacker, Creature defender, CheckResult result)
                                    {
                                        if (wandDamageKind != DamageKind.Untyped && await ThaumaturgeUtilities.HeldImplementOrSwap(Enums.ImplementIDs.Wand, attacker, " to Fling Magic"))
                                        {
                                            int level = owner.Level;
                                            KindedDamage wandDamage = new KindedDamage(DiceFormula.FromText("" + (1 + (int)(Math.Floor((level - 1) / 2.0))) + "d4 + " + (attacker.Abilities.Charisma + additionalDamage), "Fling Magic"), (DamageKind)wandDamageKind);
                                            DamageEvent wandDamageEvent = new DamageEvent(action, defender, result, [wandDamage], result == CheckResult.CriticalFailure, result == CheckResult.Success);
                                            if (result <= CheckResult.Success)
                                            {
                                                await CommonSpellEffects.DealDirectDamage(wandDamageEvent);
                                                HandleWandAdeptEffect(wandDamageKind, wandIllustration, attacker, defender, result);
                                            }
                                        }
                                        else
                                        {
                                            action.RevertRequested = true;
                                        }
                                    });

                                    string boostDescription = "After you do so, the wand takes 1d4 rounds to recharge, during which you can't boost the wand's damage but can continue to Fling Magic normally. If you critically hit with a Strike, your wand recharges immediately as it draws in power from the clash.";
                                    CombatAction boostedFlingMagicAction = new CombatAction(self, wandIllustration, $"Boosted Fling Magic ({wandDamageKind.HumanizeTitleCase2()})", wandTraits.ToArray(), actionDescriptionLeadin + (holdingWand ? string.Empty : "{b}{Red}Swap to Wand{/Red}{/b}\n\n") + string.Format(actionDescriptionUnfromatted, "{Blue}" + (int)Math.Ceiling(owner.Level / 2.0) + "d6{/Blue}", $"{self.Abilities.Charisma}", $"{wandDamageKind}") + ((additionalDamage > 0) ? " {Blue}{i}(" + additionalDamage + " Additional damage against " + exploitTarget + ".){/i}{/Blue}" : string.Empty) + "\n\n" + boostDescription, Target.Ranged(wandRange)
                                        .WithAdditionalConditionOnTargetCreature((Creature user, Creature target) =>
                                        {
                                            if (owner.HasEffect(ThaumaturgeQEIDs.BoostedWandUsed))
                                            {
                                                int value = owner.GetQEffectValue(ThaumaturgeQEIDs.BoostedWandUsed);
                                                return Usability.NotUsable("Wand isn't charged yet. (" + value + " turns left)");
                                            }
                                            else if (!ThaumaturgeUtilities.IsCreatureHoldingOrCarryingImplement(Enums.ImplementIDs.Wand, self))
                                            {
                                                return Usability.NotUsable("Not weilding Implement.");
                                            }
                                            return Usability.Usable;
                                        }));
                                    boostedFlingMagicAction.WithActionCost(2);
                                    boostedFlingMagicAction.WithSavingThrow(new SavingThrow(Defense.Reflex, creature => owner.ClassDC(ThaumaturgeTraits.Thaumaturge)));
                                    boostedFlingMagicAction.WithEffectOnEachTarget(async delegate (CombatAction action, Creature attacker, Creature defender, CheckResult result)
                                    {
                                        if (wandDamageKind != DamageKind.Untyped && await ThaumaturgeUtilities.HeldImplementOrSwap(Enums.ImplementIDs.Wand, attacker, " to Boosted Fling Magic"))
                                        {
                                            int level = owner.Level;
                                            KindedDamage wandDamage = new KindedDamage(DiceFormula.FromText("" + (1 + (int)(Math.Floor((level - 1) / 2.0))) + "d6 + " + (attacker.Abilities.Charisma + additionalDamage), "Boosted Fling Magic"), (DamageKind)wandDamageKind);
                                            DamageEvent wandDamageEvent = new DamageEvent(action, defender, result, [wandDamage], result == CheckResult.CriticalFailure, result == CheckResult.Success);
                                            if (result <= CheckResult.Success)
                                            {
                                                await CommonSpellEffects.DealDirectDamage(wandDamageEvent);
                                                HandleWandAdeptEffect(wandDamageKind, wandIllustration, attacker, defender, result);
                                            }

                                            DiceFormula boostedRoll = DiceFormula.FromText("1d4", "Boosted Fling Magic");
                                            int boostedResult = boostedRoll.RollResult();
                                            owner.Battle.Log(owner.Name + " can't Boost again for " + boostedResult + " rounds.");
                                            owner.AddQEffect(new QEffect(ExpirationCondition.CountsDownAtStartOfSourcesTurn)
                                            {
                                                Id = ThaumaturgeQEIDs.BoostedWandUsed,
                                                Source = owner,
                                                Value = 1 + boostedResult
                                            });
                                        }
                                        else
                                        {
                                            action.RevertRequested = true;
                                        }
                                    });

                                    if (wandSfx != null)
                                    {
                                        flingMagicAction.WithSoundEffect((SfxName)wandSfx);
                                        boostedFlingMagicAction.WithSoundEffect((SfxName)wandSfx);
                                    }
                                    if (projectileIllustration != null)
                                    {
                                        flingMagicAction.ProjectileIllustration = projectileIllustration;
                                        boostedFlingMagicAction.ProjectileIllustration = projectileIllustration;
                                    }

                                    ActionPossibility flingMagicActionPossibility = new ActionPossibility(flingMagicAction);
                                    wandSection.AddPossibility(flingMagicActionPossibility);
                                    ActionPossibility boostedFlingMagicPossibility = new ActionPossibility(boostedFlingMagicAction);
                                    wandSection.AddPossibility(boostedFlingMagicPossibility);
                                    wandMenu.Subsections.Add(wandSection);
                                }

                                return wandMenu;
                            }

                            return null;
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds the logic for the Wand Adept feature
        /// </summary>
        /// <param name="wandAdeptFeat">The Wand Adept feat object</param>
        public static void AddWandAdeptLogic(Feat wandAdeptFeat)
        {
            wandAdeptFeat.OnSheet = (CalculatedCharacterSheetValues sheet) =>
            {
                List<FeatName> wandFeatNames = new List<FeatName>() { ThaumaturgeFeatNames.ColdWand, ThaumaturgeFeatNames.ElectricityWand, ThaumaturgeFeatNames.FireWand };
                sheet.AddSelectionOption(new SingleFeatSelectionOption("Thaumaturge Adept Wand Type", "Adept Wand", sheet.CurrentLevel, feat => wandFeatNames.Contains(feat.FeatName)));
                //ThaumaturgeUtilities.EnsureCorrectImplements(sheet, false, wandAdeptFeat);
            };
            wandAdeptFeat.WithPermanentQEffect("Creatures that fail their saves against your fling magic have an additiional effects.", delegate (QEffect self)
            {

            });
        }

        /// <summary>
        /// Adds the logic for the Weapon Implement feature
        /// </summary>
        /// <param name="weaponImplementFeat">The Weapon Implement feat object</param>
        public static void AddWeaponImplementLogic(Feat weaponImplementFeat, bool isDedication = false)
        {
            if (!isDedication)
            {
                AddImplementEnsureLogic(weaponImplementFeat);
            }

            weaponImplementFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!isDedication || sheet.HasFeat(ThaumaturgeFeatNames.WeaponImplementDedication))
                {
                    AttackOfOpportunityMechanics attackOfOpportunityMechanics = new AttackOfOpportunityMechanics()
                    {
                        Name = "Implements Interruption",
                        Description = "When you use Implement's Interruption and fail (but don't critically fail) the Strike, you deal 1 damage of the weapon's normal type, possibly applying any bonus damage due to the target's weakness.",
                        OverheadName = "*Implements Interruption*",
                        StrikeAndReactionTraits = [ThaumaturgeTraits.ImplementReaction, Trait.ReactiveAttack, Trait.AttackOfOpportunity, Trait.Magical],
                        RestrictToOnlyAgainstWhom = (QEffect restrictEffect, Creature provoker) =>
                        {
                            return provoker.QEffects.Any(qe => (qe.Id == ThaumaturgeQEIDs.ExploitVulnerabilityTarget && qe.Tag == restrictEffect.Owner));
                        },
                        IsWeaponPermissible = (Item weapon) => weapon.HasTrait(ThaumaturgeTraits.Implement),
                    };

                    self.AddQEffect(AttackOfOpportunityMechanics.AttackOfOpportunity(attackOfOpportunityMechanics));

                    self.AddQEffect(new QEffect(weaponImplementFeat.BaseName, ImplementDetails.WeaponInitiateBenefitName + " - Reactively Strike with your One-Hand weapon")
                    {
                        StartOfCombat = async (QEffect startOfCombat) =>
                        {
                            Creature owner = startOfCombat.Owner;
                            Item? weaponImplement = owner.HeldItems.FirstOrDefault(item => item.HasTrait(ThaumaturgeTraits.WeaponImplement));
                            if (weaponImplement == null)
                            {
                                weaponImplement = owner.CarriedItems.FirstOrDefault(item => item.HasTrait(ThaumaturgeTraits.WeaponImplement));
                            }

                            if (weaponImplement != null)
                            {
                                weaponImplement.Traits.Add(ThaumaturgeTraits.Implement);
                            }
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds the logic for the Weapon Adept feature
        /// </summary>
        /// <param name="weaponAdeptFeat">The Weapon Adept feat object</param>
        public static void AddWeaponAdeptLogic(Feat weaponAdeptFeat)
        {
            weaponAdeptFeat.WithPermanentQEffect("You deal 1 damage when you miss your Attack of Opportunity (Possibly triggering weaknesses)", delegate (QEffect self)
            {
                self.AfterYouTakeAction = async (QEffect afterYouTakeAction, CombatAction action) =>
                {
                    Creature attacker = action.Owner;
                    Creature? target = action.ChosenTargets.ChosenCreature;
                    Item? weaponImplement = attacker.HeldItems.FirstOrDefault(item => item.HasTrait(ThaumaturgeTraits.WeaponImplement));
                    if (action.Name == "Implements Interruption" && action.CheckResult == CheckResult.Failure && weaponImplement != null && target != null)
                    {
                        List<DamageKind> damageTypes = weaponImplement.DetermineDamageKinds();
                        SpecialResistance? specialWeakness = null;
                        QEffect? exploitEffect = attacker.QEffects.FirstOrDefault(qe => (qe is ExploitEffect exploitEffect && exploitEffect.Target.BaseName == target.BaseName) || (qe is QEffectClone clonedEffect && clonedEffect.OriginalEffect is ExploitEffect clonedExploitEffect && clonedExploitEffect.Target.BaseName == target.BaseName));

                        if (exploitEffect != null && exploitEffect is ExploitEffect actualExploitEffect)
                        {
                            if (actualExploitEffect.ExploitedWeakness is SpecialResistance specialWeak)
                            {
                                specialWeakness = specialWeak;
                            }
                            else
                            {
                                damageTypes.Add(actualExploitEffect.ExploitedWeakness.DamageKind);
                            }
                        }
                        else if (exploitEffect != null && exploitEffect is QEffectClone clonedEffect && clonedEffect.OriginalEffect is ExploitEffect clonedExploitEffect)
                        {
                            if (clonedExploitEffect.ExploitedWeakness is SpecialResistance specialWeak)
                            {
                                specialWeakness = specialWeak;
                            }
                            else
                            {
                                damageTypes.Add(clonedExploitEffect.ExploitedWeakness.DamageKind);
                            }
                        }
                        DamageKind damageKindToUse = target.WeaknessAndResistance.WhatDamageKindIsBestAgainstMe(damageTypes);
                        CombatAction simpleAction = CombatAction.CreateSimple(attacker, "Weapon Adept");
                        if (specialWeakness != null)
                        {
                            simpleAction.Name += $" ({specialWeakness.Name} {specialWeakness.Value} included)";
                        }
                        await CommonSpellEffects.DealDirectSplashDamage(simpleAction, DiceFormula.FromText(specialWeakness != null ? $"{1 + specialWeakness.Value}" : "1"), target, damageKindToUse);
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Implement's Empowerment base class feature
        /// </summary>
        /// <param name="implementsEmpowermentFeat">The Implement's Empowerment feat object</param>
        public static void AddImplementsEmpowermentLogic(Feat implementsEmpowermentFeat)
        {
            // Adds a permanent Bonus to Damage effect if the criteria matches
            implementsEmpowermentFeat.WithPermanentQEffect("2 additional damage per weapon damage die", delegate (QEffect self)
            {
                self.BonusToDamage = (QEffect self, CombatAction action, Creature defender) =>
                {
                    if (action.Item != null && action.Item.WeaponProperties != null && ThaumaturgeUtilities.IsCreatureHoldingAnyImplement(self.Owner))
                    {
                        return new Bonus(2 * action.Item.WeaponProperties.DamageDieCount, BonusType.Untyped, "Implements Empowerment");
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Root To Life feat
        /// </summary>
        /// <param name="rootToLifeFeat">The Root To Life feat object</param>
        public static void AddRootToLifeLogic(Feat rootToLifeFeat)
        {
            rootToLifeFeat.WithPermanentQEffect("Heal those that are dying", delegate (QEffect self)
            {
                self.ProvideActionIntoPossibilitySection = (QEffect rootToLifeEffect, PossibilitySection possibilitySection) =>
                {
                    if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                    {
                        Creature owner = rootToLifeEffect.Owner;
                        PossibilitySection rootToLifeSection = new PossibilitySection("Root to Life Possibilities");

                        IllustrationName rootToLifeIllustrationName = IllustrationName.Tree1;
                        List<Trait> rootToLifeTraits = [Trait.Manipulate, Trait.Necromancy, Trait.Primal, Trait.Basic, ThaumaturgeTraits.Thaumaturge];

                        CombatAction oneActionRootToLifeAction = new CombatAction(self.Owner, rootToLifeIllustrationName, "Root to Life", rootToLifeTraits.ToArray(), rootToLifeFeat.RulesText, Target.AdjacentFriend()
                            .WithAdditionalConditionOnTargetCreature((Creature user, Creature target) =>
                            {
                                if (!target.FriendOf(user) || !target.HasEffect(QEffectId.Dying))
                                {
                                    return Usability.CommonReasons.NotDying;
                                }

                                return Usability.Usable;
                            }));
                        oneActionRootToLifeAction.WithActionCost(1);
                        oneActionRootToLifeAction.WithEffectOnEachTarget(async delegate (CombatAction action, Creature attacker, Creature defender, CheckResult result)
                        {
                            QEffect? dyingEffect = defender.FindQEffect(QEffectId.Dying);
                            if (dyingEffect != null)
                            {
                                dyingEffect.Value = 0;
                            }
                        });

                        CombatAction twoActionRootToLifeAction = new CombatAction(self.Owner, rootToLifeIllustrationName, "Root to Life", rootToLifeTraits.Concat([Trait.Auditory]).ToArray(), rootToLifeFeat.RulesText, Target.AdjacentFriend()
                            .WithAdditionalConditionOnTargetCreature((Creature user, Creature target) =>
                            {
                                if (target.QEffects.Where(qe => qe.Id == QEffectId.PersistentDamage).Count() == 0 || !target.FriendOf(user) || !target.HasEffect(QEffectId.Dying))
                                {
                                    return Usability.CommonReasons.NotDying;
                                }

                                return Usability.Usable;
                            }));
                        twoActionRootToLifeAction.WithActionCost(2);
                        twoActionRootToLifeAction.WithEffectOnEachTarget(async delegate (CombatAction action, Creature attacker, Creature defender, CheckResult result)
                        {
                            QEffect? dyingEffect = defender.FindQEffect(QEffectId.Dying);
                            if (dyingEffect != null)
                            {
                                dyingEffect.Value = 0;
                            }

                            foreach (QEffect persistentDamageEffect in defender.QEffects.Where(qe => qe.Id == QEffectId.PersistentDamage))
                            {
                                persistentDamageEffect.RollPersistentDamageRecoveryCheck(true);
                            }
                        });

                        ActionPossibility oneActionRootToLifeActionPossibility = new ActionPossibility(oneActionRootToLifeAction);
                        rootToLifeSection.AddPossibility(oneActionRootToLifeActionPossibility);
                        ActionPossibility twoActionRootToLifeActionPossibility = new ActionPossibility(twoActionRootToLifeAction);
                        rootToLifeSection.AddPossibility(twoActionRootToLifeActionPossibility);

                        SubmenuPossibility rootToLifeMenu = new SubmenuPossibility(rootToLifeIllustrationName, "Root to Life");
                        rootToLifeMenu.Subsections.Add(rootToLifeSection);
                        return rootToLifeMenu;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Scroll Thaumaturgy feat
        /// </summary>
        /// <param name="scrollThaumaturgyFeat">The Scroll Thaumaturgy feat object</param>
        public static void AddScrollThaumaturgyLogic(Feat scrollThaumaturgyFeat)
        {
            scrollThaumaturgyFeat.OnSheet = (CalculatedCharacterSheetValues sheet) =>
            {
                sheet.SpellTraditionsKnown.Add(Trait.Spell);
                sheet.SetProficiency(Trait.Spell, Proficiency.Trained);
            };
            scrollThaumaturgyFeat.WithOnCreature(creature =>
            {
                creature.AddSpellcastingSource(SpellcastingKind.Innate, ThaumaturgeTraits.Thaumaturge, Ability.Charisma, Trait.Spell);
            });
            scrollThaumaturgyFeat.WithPermanentQEffect("Cast and hold scrolls with your Implement hand", delegate (QEffect self)
            {
                self.YouBeginAction = async (QEffect youBeginAction, CombatAction action) =>
                {
                    foreach (QEffect scrollAndImplementEffect in youBeginAction.Owner.QEffects.Where(qe => qe.Id == ThaumaturgeQEIDs.HeldScrollAndImplement))
                    {
                        if (action.CastFromScroll != null && scrollAndImplementEffect != null && scrollAndImplementEffect.Tag != null && scrollAndImplementEffect.Tag is ImplementAndHeldItem implementAndHeldItem && action.CastFromScroll == implementAndHeldItem.HeldItem && implementAndHeldItem.Illustration is SideBySideIllustration sideBySideIllustration)
                        {
                            implementAndHeldItem.Implement.Illustration = sideBySideIllustration.Left;
                            implementAndHeldItem.Implement.ProsaicName = implementAndHeldItem.OriginalImplementName;
                            scrollAndImplementEffect.ExpiresAt = ExpirationCondition.EphemeralAtEndOfImmediateAction;
                        }
                    }
                };
                self.StartOfCombatBeforeOpeningCutscene = async (QEffect startOfPreCutscene) =>
                {
                    Creature self = startOfPreCutscene.Owner;
                    List<Item> allItems = self.HeldItems.Concat(self.CarriedItems).ToList();
                    foreach (Item implement in allItems.Where(item => item.HasTrait(ThaumaturgeTraits.Implement) && item.StoredItems.Count == 1))
                    {
                        Item scroll = implement.StoredItems[0];
                        if (scroll.ScrollProperties?.Spell.CombatActionSpell.WhenCombatBegins != null)
                        {
                            scroll.Traits.Add(ThaumaturgeTraits.DuplicatedStartOfCombatScroll);
                            self.AddHeldItem(scroll);
                        }
                    }
                };
                self.StartOfCombat = async (QEffect startOfCombat) =>
                {
                    Creature self = startOfCombat.Owner;
                    List<Item> allItems = self.HeldItems.Concat(self.CarriedItems).ToList();
                    foreach (Item implement in allItems.Where(item => item.HasTrait(ThaumaturgeTraits.Implement) && item.StoredItems.Count == 1))
                    {
                        Item scroll = implement.StoredItems[0];
                        implement.StoredItems.Remove(scroll);
                        ImplementAndHeldItem implementAndScroll = new ImplementAndHeldItem(implement, scroll, wasStoredItem: true);
                        QEffect? matchingHeldScrollImplementEffect = self.QEffects.FirstOrDefault(qe => qe.Id == ThaumaturgeQEIDs.HeldScrollAndImplement && qe.Tag != null && qe.Tag is ImplementAndHeldItem implementAndHeldItem && implementAndHeldItem.Implement == implement);


                        if (matchingHeldScrollImplementEffect != null && matchingHeldScrollImplementEffect.Tag != null && matchingHeldScrollImplementEffect.Tag is ImplementAndHeldItem previousImplementAndHeldItem)
                        {
                            Item previousScroll = previousImplementAndHeldItem.HeldItem;
                            implementAndScroll.OriginalImplementName = previousImplementAndHeldItem.OriginalImplementName;
                            self.CarriedItems.Add(previousScroll);
                            self.RemoveAllQEffects(qe => qe.Id == ThaumaturgeQEIDs.HeldScrollAndImplement && qe == matchingHeldScrollImplementEffect);
                        }

                        self.AddQEffect(new QEffect(ExpirationCondition.Never)
                        {
                            Id = ThaumaturgeQEIDs.HeldScrollAndImplement,
                            Tag = implementAndScroll
                        });

                        implement.Illustration = implementAndScroll.Illustration;
                        implement.ProsaicName = implementAndScroll.OriginalImplementName + " " + scroll.Name;
                    }
                };
                self.EndOfCombat = async (QEffect endOfCombat, bool didWin) =>
                {
                    if (didWin)
                    {
                        Creature owner = endOfCombat.Owner;
                        owner.HeldItems.RemoveAll(item => item.HasTrait(ThaumaturgeTraits.DuplicatedStartOfCombatScroll));
                        foreach (QEffect scrollAndImplementEffect in owner.QEffects.Where(qe => qe.Id == ThaumaturgeQEIDs.HeldScrollAndImplement))
                        {
                            if (scrollAndImplementEffect != null && scrollAndImplementEffect.Tag != null && scrollAndImplementEffect.Tag is ImplementAndHeldItem implementAndHeldItem)
                            {
                                if (implementAndHeldItem.WasStoredItem)
                                {
                                    if (implementAndHeldItem.Implement.StoredItems.Count == 0)
                                    {
                                        implementAndHeldItem.Implement.StoredItems.Add(implementAndHeldItem.HeldItem);
                                    }
                                }
                                else
                                {
                                    owner.CarriedItems.Add(implementAndHeldItem.HeldItem);
                                    owner.HeldItems.RemoveAll(item => item == implementAndHeldItem.Implement);
                                    owner.CarriedItems.RemoveAll(item => item == implementAndHeldItem.Implement);
                                }
                            }
                        }
                    }
                };
                self.StartOfYourPrimaryTurn = async (QEffect startOfTurn, Creature owner) =>
                {
                    owner.HeldItems.RemoveAll(item => item.HasTrait(ThaumaturgeTraits.DuplicatedStartOfCombatScroll));
                };
                self.ProvideActionIntoPossibilitySection = (QEffect scrollThaumaturgyEffect, PossibilitySection possibilitySection) =>
                {
                    Creature owner = scrollThaumaturgyEffect.Owner;
                    if (possibilitySection.PossibilitySectionId == PossibilitySectionId.ItemActions && ThaumaturgeUtilities.IsCreatureHoldingAnyImplement(owner))
                    {
                        SubmenuPossibility? inventory = (SubmenuPossibility?)possibilitySection.Possibilities.FirstOrDefault(possibility => possibility is SubmenuPossibility submenuPossibility && submenuPossibility.Caption == "Inventory");
                        if (inventory != null)
                        {
                            PossibilitySection? drawOrStowPossibilitySection = inventory.Subsections.FirstOrDefault(possibility => possibility.Name == "Draw or stow items");
                            if (drawOrStowPossibilitySection != null)
                            {
                                List<int> implementIndexes = new List<int>();
                                for (int i = 0; i < owner.HeldItems.Count; i++)
                                {
                                    Item? heldItem = owner.HeldItems[i];
                                    if (heldItem != null && heldItem.HasTrait(ThaumaturgeTraits.Implement))
                                    {
                                        implementIndexes.Add(i);
                                    }
                                }

                                foreach (int implementIndex in implementIndexes)
                                {
                                    if (implementIndex >= 0 && implementIndex < drawOrStowPossibilitySection.Possibilities.Count)
                                    {
                                        Possibility possibility = drawOrStowPossibilitySection.Possibilities[implementIndex];
                                        if (possibility is SubmenuPossibility itemSubMenu)
                                        {

                                            string drawOrReplace = "Draw";
                                            QEffect? matchingHeldScrollImplementEffect = owner.QEffects.FirstOrDefault(qe => qe.Id == ThaumaturgeQEIDs.HeldScrollAndImplement && qe.Tag != null && qe.Tag is ImplementAndHeldItem implementAndHeldItem && implementAndHeldItem.Implement == owner.HeldItems[implementIndex]);
                                            if (matchingHeldScrollImplementEffect != null)
                                            {
                                                drawOrReplace = "Replace";
                                            }

                                            PossibilitySection drawScrollSection = new PossibilitySection(drawOrReplace + " scroll");
                                            foreach (Item scroll in owner.CarriedItems.Where(item => item.HasTrait(Trait.Scroll)))
                                            {
                                                CombatAction drawScrollImplementAction = new CombatAction(owner, scroll.Illustration, drawOrReplace + " " + scroll.Name, [Trait.Manipulate, Trait.Basic], drawOrReplace + " a scroll into the same hand you are holding this implement in.\n----\n" + scroll.Description, Target.Self())
                                                    .WithActionCost(1)
                                                    .WithEffectOnSelf(async (Creature self) =>
                                                    {
                                                        if (self.HeldItems[implementIndex].HasTrait(ThaumaturgeTraits.Implement))
                                                        {
                                                            Item implement = self.HeldItems[implementIndex];
                                                            ImplementAndHeldItem implementAndScroll = new ImplementAndHeldItem(implement, scroll);

                                                            self.CarriedItems.Remove(scroll);
                                                            if (matchingHeldScrollImplementEffect != null && matchingHeldScrollImplementEffect.Tag != null && matchingHeldScrollImplementEffect.Tag is ImplementAndHeldItem previousImplementAndHeldItem)
                                                            {
                                                                Item previousScroll = previousImplementAndHeldItem.HeldItem;
                                                                implementAndScroll.OriginalImplementName = previousImplementAndHeldItem.OriginalImplementName;
                                                                self.CarriedItems.Add(previousScroll);
                                                                self.RemoveAllQEffects(qe => qe.Id == ThaumaturgeQEIDs.HeldScrollAndImplement && qe == matchingHeldScrollImplementEffect);
                                                            }

                                                            self.AddQEffect(new QEffect(ExpirationCondition.Never)
                                                            {
                                                                Id = ThaumaturgeQEIDs.HeldScrollAndImplement,
                                                                Tag = implementAndScroll
                                                            });

                                                            implement.Illustration = implementAndScroll.Illustration;
                                                            implement.ProsaicName = implementAndScroll.OriginalImplementName + " " + scroll.Name;
                                                        }
                                                    });

                                                Possibility drawScrollPossibility = new ActionPossibility(drawScrollImplementAction);
                                                drawScrollSection.AddPossibility(drawScrollPossibility);
                                            }

                                            itemSubMenu.Subsections.Add(drawScrollSection);
                                        }
                                    }
                                }
                            }
                        }

                        foreach (QEffect heldItemAndImplementEffect in owner.QEffects.Where(qe => qe.Id == ThaumaturgeQEIDs.HeldScrollAndImplement))
                        {
                            if (heldItemAndImplementEffect != null && heldItemAndImplementEffect.Tag != null && heldItemAndImplementEffect.Tag is ImplementAndHeldItem scrollAndImplement && owner.HeldItems.Any(item => item == scrollAndImplement.Implement))
                            {
                                Item scroll = scrollAndImplement.HeldItem;
                                ScrollProperties scrollProperties = scroll.ScrollProperties;
                                if (scrollProperties != null)
                                {
                                    if (scrollProperties.Spell.CombatActionSpell.Owner != owner)
                                    {
                                        scroll.ScrollProperties.Spell = scroll.ScrollProperties.Spell.Duplicate(owner, scroll.ScrollProperties.Spell.SpellLevel, true);
                                        CombatAction itemSpell = scroll.ScrollProperties.Spell.CombatActionSpell;
                                        itemSpell.CastFromScroll = scroll;
                                        if (owner.Spellcasting != null)
                                            itemSpell.SpellcastingSource = owner.Spellcasting.Sources.FirstOrDefault<SpellcastingSource>((Func<SpellcastingSource, bool>)(source => itemSpell.Traits.Contains(source.SpellcastingTradition)));
                                        CharacterSheet persistentCharacterSheet2 = itemSpell.Owner.PersistentCharacterSheet;
                                        if (persistentCharacterSheet2 != null && !persistentCharacterSheet2.CanUse(scroll) && owner.HasEffect(QEffectId.TrickMagicItem) && itemSpell.ActionCost != 3 && owner.Spellcasting != null)
                                        {
                                            CommonSpellEffects.IncreaseActionCostByOne(itemSpell);
                                            itemSpell.Description += "\n\n{b}Uses Trick Magic Item.{/b} The spell costs 1 more action that normal, and you must succeed at a skill check to activate it.";
                                            itemSpell.SpellcastingSource = owner.Spellcasting.GetSourceByOrigin(Trait.UsesTrickMagicItem);
                                            itemSpell.Traits.Add(Trait.UsesTrickMagicItem);
                                        }
                                        if (itemSpell.SpellcastingSource == null)
                                            itemSpell.SpellcastingSource = SpellcastingSource.EmptySource;
                                    }

                                    Possibility spellPossibility = Possibilities.CreateSpellPossibility(scroll.ScrollProperties.Spell.CombatActionSpell);
                                    spellPossibility.Illustration = scroll.Illustration;
                                    spellPossibility.Caption = scroll.Name;
                                    spellPossibility.PossibilitySize = PossibilitySize.Full;
                                    spellPossibility.PossibilityGroup = "Use item";
                                    possibilitySection.AddPossibility(spellPossibility);
                                }
                            }
                        }
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Esoteric Warden base class feature
        /// </summary>
        /// <param name="esotericWardenFeat">The Esoteric Warden feat object</param>
        public static void AddEsotericWardenLogic(Feat esotericWardenFeat)
        {
            esotericWardenFeat.WithPermanentQEffect("Increase defenses after exploiting a vulnerability", delegate (QEffect self)
            {
                self.AfterYouTakeAction = async (QEffect afterYouTakeAction, CombatAction action) =>
                {
                    if (action.ActionId == ThaumaturgeActionIDs.ExploitVulnerability && action.CheckResult >= CheckResult.Success && action.ChosenTargets.ChosenCreature != null)
                    {
                        int esotericWardenValue = (action.CheckResult == CheckResult.Success) ? 1 : 2;
                        Creature? target = action.ChosenTargets.ChosenCreature;
                        if (target != null)
                        {
                            afterYouTakeAction.Owner.AddQEffect(new QEffect(ExpirationCondition.Never)
                            {
                                Id = ThaumaturgeQEIDs.EsotericWardenAC,
                                Source = afterYouTakeAction.Owner,
                                Illustration = ThaumaturgeModdedIllustrations.EsotericWarden,
                                Name = "Esoteric Warden AC (" + target.Name + ")",
                                Description = "+" + esotericWardenValue + " status bonus to AC against " + target.Name,
                                Value = esotericWardenValue,
                                Tag = action.ChosenTargets.ChosenCreature,
                                DoNotShowUpOverhead = true
                            });

                            afterYouTakeAction.Owner.AddQEffect(new QEffect(ExpirationCondition.Never)
                            {
                                Id = ThaumaturgeQEIDs.EsotericWardenSave,
                                Source = afterYouTakeAction.Owner,
                                Illustration = ThaumaturgeModdedIllustrations.EsotericWarden,
                                Name = "Esoteric Warden Saving Throw (" + target.Name + ")",
                                Description = "+" + esotericWardenValue + " status bonus to Saving Throws against " + target.Name,
                                Value = esotericWardenValue,
                                Tag = action.ChosenTargets.ChosenCreature,
                                DoNotShowUpOverhead = true
                            });
                        }
                    }
                };
                self.BonusToDefenses = (QEffect bonusToDefenses, CombatAction? action, Defense defense) =>
                {
                    if (action != null)
                    {
                        Creature owner = bonusToDefenses.Owner;
                        QEffect? esotericWardenACEffect = owner.FindQEffect(ThaumaturgeQEIDs.EsotericWardenAC);
                        QEffect? esotericWardenSaveEffect = owner.FindQEffect(ThaumaturgeQEIDs.EsotericWardenSave);

                        if (defense == Defense.AC && esotericWardenACEffect != null && esotericWardenACEffect.Tag != null && esotericWardenACEffect.Tag is Creature wardenACCreature && wardenACCreature == action.Owner)
                        {
                            return new Bonus(esotericWardenACEffect.Value, BonusType.Status, "Esoteric Warden", true);
                        }

                        if (defense.IsSavingThrow() && esotericWardenSaveEffect != null && esotericWardenSaveEffect.Tag != null && esotericWardenSaveEffect.Tag is Creature wardenSaveCreature && wardenSaveCreature == action.Owner)
                        {
                            return new Bonus(esotericWardenSaveEffect.Value, BonusType.Status, "Esoteric Warden", true);
                        }
                    }

                    return null;
                };
                self.YouAreTargeted = async (QEffect youAreTargeted, CombatAction action) =>
                {
                    Creature owner = youAreTargeted.Owner;
                    QEffect? esotericWardenACEffect = owner.FindQEffect(ThaumaturgeQEIDs.EsotericWardenAC);
                    QEffect? esotericWardenSaveEffect = owner.FindQEffect(ThaumaturgeQEIDs.EsotericWardenSave);
                    if (action.SavingThrow != null && esotericWardenSaveEffect != null && esotericWardenSaveEffect.Tag != null && esotericWardenSaveEffect.Tag is Creature wardenSaveCreature && wardenSaveCreature == action.Owner)
                    {
                        esotericWardenSaveEffect.ExpiresAt = ExpirationCondition.Immediately;
                    }
                    else if (esotericWardenACEffect != null && esotericWardenACEffect.Tag != null && esotericWardenACEffect.Tag is Creature wardenACCreature && wardenACCreature == action.Owner)
                    {
                        esotericWardenACEffect.ExpiresAt = ExpirationCondition.Immediately;
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Instructive Strike feat
        /// </summary>
        /// <param name="instructiveStrikeFeat">The Instructive Strike feat object</param>
        public static void AddInstructiveStrikeLogic(Feat instructiveStrikeFeat)
        {
            instructiveStrikeFeat.WithPermanentQEffect("Strike and Exploit Vulnerability", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    Creature owner = self.Owner;
                    if (item.WeaponProperties != null)
                    {
                        CombatAction instructiveStrike = owner.CreateStrike(item);
                        ((CreatureTarget)instructiveStrike.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                        {
                            if (!ThaumaturgeUtilities.IsCreatureHoldingAnyImplement(attacker))
                            {
                                return Usability.NotUsable("Not weilding Implement.");
                            }

                            return Usability.Usable;
                        });
                        instructiveStrike.Name = "Instructive Strike";
                        if (!instructiveStrike.HasTrait(Trait.Basic))
                        {
                            instructiveStrike.Traits.Add(Trait.Basic);
                        }
                        instructiveStrike.ActionId = ThaumaturgeActionIDs.InstructiveStrike;
                        instructiveStrike.Description = StrikeRules.CreateBasicStrikeDescription3(instructiveStrike.StrikeModifiers, additionalSuccessText: "You can immediately attempt a check to Exploit Vulnerability on the target.", additionalCriticalSuccessText: "You gain a +2 circumstance bonus to that check.");
                        return instructiveStrike;
                    }

                    return null;
                };

                self.AfterYouTakeAction = async (QEffect afterYouTakeAction, CombatAction action) =>
                {
                    Creature owner = self.Owner;
                    if (action.ActionId == ThaumaturgeActionIDs.InstructiveStrike && ThaumaturgeUtilities.IsCreatureHoldingAnyImplement(owner) && action.CheckResult >= CheckResult.Success)
                    {
                        QEffect instructiveStrikeEffect = new QEffect(ExpirationCondition.ExpiresAtStartOfYourTurn)
                        {
                            Id = ThaumaturgeQEIDs.InstructiveStrike,
                            Value = (action.CheckResult == CheckResult.Success ? 1 : 2)
                        };
                        Creature? target = action.ChosenTargets.ChosenCreature;
                        if (target != null)
                        {
                            owner.AddQEffect(instructiveStrikeEffect);
                            CombatAction exploitVulnerabilityAction = ThaumaturgeUtilities.CreateExploitVulnerabilityAction(owner, HasDedicationFeat(owner));
                            exploitVulnerabilityAction.ActionCost = 0;
                            exploitVulnerabilityAction.Target = action.Target;
                            exploitVulnerabilityAction.ChosenTargets.ChosenCreature = target;
                            await exploitVulnerabilityAction.AllExecute();
                            owner.RemoveAllQEffects(qe => qe.Id == ThaumaturgeQEIDs.InstructiveStrike);
                        }
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Ammunition Thaumaturgy feat
        /// </summary>
        /// <param name="instructiveStrikeFeat">The Ammunition Thaumaturgy feat object</param>
        public static void AddAmmunitionThaumaturgyLogic(Feat ammunitionThaumaturgyFeat)
        {
            ammunitionThaumaturgyFeat.WithPermanentQEffect("Use bows freely with your Implement hand", delegate (QEffect self)
            {
                self.StateCheck = (QEffect stateCheck) =>
                {
                    Creature owner = self.Owner;
                    if (ThaumaturgeUtilities.IsCreatureHoldingAnyImplement(owner))
                    {
                        foreach (Item item in owner.HeldItems)
                        {
                            if (item.HasTrait(Trait.OneHandPlus) && !item.HasTrait(ThaumaturgeTraits.TemporaryIgnoreOneHandPlus) && !item.HasTrait(ThaumaturgeTraits.Implement))
                            {
                                item.Traits.Remove(Trait.OneHandPlus);
                                item.Traits.Add(ThaumaturgeTraits.TemporaryIgnoreOneHandPlus);
                            }
                        }
                    }
                    else
                    {
                        foreach (Item item in owner.HeldItems)
                        {
                            if (item.HasTrait(ThaumaturgeTraits.TemporaryIgnoreOneHandPlus) && !item.HasTrait(Trait.OneHandPlus))
                            {
                                item.Traits.Remove(ThaumaturgeTraits.TemporaryIgnoreOneHandPlus);
                                item.Traits.Add(Trait.OneHandPlus);
                            }
                        }
                    }
                    foreach (Item item in owner.CarriedItems)
                    {
                        if (item.HasTrait(ThaumaturgeTraits.TemporaryIgnoreOneHandPlus))
                        {
                            item.Traits.Remove(ThaumaturgeTraits.TemporaryIgnoreOneHandPlus);
                            item.Traits.Add(Trait.OneHandPlus);
                        }
                    }
                    foreach (Tile tile in owner.Battle.Map.Tiles)
                    {
                        foreach (Item item in tile.DroppedItems)
                        {
                            if (item.HasTrait(ThaumaturgeTraits.TemporaryIgnoreOneHandPlus))
                            {
                                item.Traits.Remove(ThaumaturgeTraits.TemporaryIgnoreOneHandPlus);
                                item.Traits.Add(Trait.OneHandPlus);
                            }
                        }
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Divine Disharmony feat
        /// </summary>
        /// <param name="divineDisharmonyFeat">The Divine Disharmony feat object</param>
        public static void AddDivineDisharmonyLogic(Feat divineDisharmonyFeat)
        {
            divineDisharmonyFeat.WithPermanentQEffect("Make enemies flat-footed with you Divine knowledge", delegate (QEffect self)
            {
                self.ProvideMainAction = (QEffect provideMainAction) =>
                {
                    Creature owner = provideMainAction.Owner;
                    PossibilitySection divineDisharmonySection = new PossibilitySection("Divine Disharmony Possibilities");

                    CombatAction divineDisharmonyAction = new CombatAction(owner, ThaumaturgeModdedIllustrations.DivineDisharmony, "Divine Disharmony", [Trait.Divine, Trait.Enchantment, Trait.Manipulate, Trait.Basic, ThaumaturgeTraits.Thaumaturge], divineDisharmonyFeat.RulesText, Target.RangedCreature(12));
                    divineDisharmonyAction.WithActionCost(1);
                    divineDisharmonyAction.WithActionId(ThaumaturgeActionIDs.DivineDisharmony);
                    divineDisharmonyAction.WithActiveRollSpecification(new ActiveRollSpecification(TaggedChecks.SkillCheck(Skill.Deception, Skill.Intimidation), Checks.DefenseDC(Defense.Will)));
                    divineDisharmonyAction.WithEffectOnEachTarget(async delegate (CombatAction action, Creature attacker, Creature defender, CheckResult result)
                    {
                        if (result >= CheckResult.Success)
                        {
                            QEffect flatFooted = QEffect.FlatFooted("Divine Disharmony");
                            flatFooted.IsFlatFootedTo = (QEffect flatFootedEffect, Creature? attacker, CombatAction? action) =>
                            {
                                if (attacker == owner)
                                {
                                    return "Divine Disharmony";
                                }

                                return null;
                            };
                            flatFooted.Owner = defender;
                            flatFooted.ExpiresAt = ExpirationCondition.ExpiresAtEndOfYourTurn;
                            if (result == CheckResult.CriticalSuccess)
                            {
                                flatFooted.CannotExpireThisTurn = true;
                            }

                            defender.AddQEffect(flatFooted);
                        }
                    });

                    return new ActionPossibility(divineDisharmonyAction);
                };
                self.BonusToSkillChecks = (Skill skill, CombatAction action, Creature? target) =>
                {
                    if (action.ActionId == ThaumaturgeActionIDs.DivineDisharmony && target != null && target.Spellcasting != null && target.Spellcasting.PrimarySpellcastingSource != null && target.Spellcasting.PrimarySpellcastingSource.SpellcastingTradition == Trait.Divine)
                    {
                        return new Bonus(2, BonusType.Circumstance, "Divine Disharmony", true);
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Lingering Pain Strike feat
        /// </summary>
        /// <param name="lingeringPainStrikeFeat">The Lingering Pain Strike feat object</param>
        public static void AddLingeringPainStrikeLogic(Feat lingeringPainStrikeFeat)
        {
            lingeringPainStrikeFeat.WithPermanentQEffect("Strike and potentially sicken", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (item.WeaponProperties != null)
                    {
                        CombatAction lingeringPainStrikeStrike = self.Owner.CreateStrike(item);
                        lingeringPainStrikeStrike.WithActionCost(2);
                        lingeringPainStrikeStrike.Traits.Add(Trait.Mental);
                        lingeringPainStrikeStrike.Traits.Add(Trait.Fear);
                        lingeringPainStrikeStrike.Traits.Add(Trait.Emotion);
                        lingeringPainStrikeStrike.Traits.Add(Trait.Basic);
                        lingeringPainStrikeStrike.Illustration = (Illustration)new SideBySideIllustration(lingeringPainStrikeStrike.Illustration, (Illustration)IllustrationName.Sickened);
                        lingeringPainStrikeStrike.Name = "Lingering Pain Strike";
                        lingeringPainStrikeStrike.StrikeModifiers.OnEachTarget += (async (attacker, defender, checkResult) =>
                        {
                            if (checkResult >= CheckResult.Success)
                            {
                                ActiveRollSpecification activeRollSpecification = new ActiveRollSpecification(Checks.SavingThrow(Defense.Fortitude), Checks.FlatDC(attacker.ClassDC(ThaumaturgeTraits.Thaumaturge)));
                                int classDC = attacker.ClassDC(ThaumaturgeTraits.Thaumaturge);
                                CheckResult savingThrowResult = await CommonSpellEffects.RollSavingThrowAsync(defender, lingeringPainStrikeStrike, Defense.Fortitude, classDC);
                                if (savingThrowResult <= CheckResult.Failure)
                                {
                                    defender.AddQEffect(QEffect.Sickened(1, classDC));
                                }
                            }

                        });

                        return lingeringPainStrikeStrike;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Esoterica Seller feat
        /// </summary>
        /// <param name="esotericaSellerFeat">The Esoterica Seller feat object</param>
        public static void AddEsotericaSellerLogic(Feat esotericaSellerFeat)
        {
            esotericaSellerFeat.WithPermanentQEffect("Earn more money collecting esoterica", delegate (QEffect self)
            {
                self.StartOfCombat = async (QEffect startOfCombat) =>
                {
                    int totalWorth = 0;
                    foreach (Creature creature in startOfCombat.Owner.Battle.AllCreatures.Where(enemy => !startOfCombat.Owner.FriendOfAndNotSelf(enemy)))
                    {
                        totalWorth += Math.Max(creature.Level, 0);
                    }

                    self.Owner.AddQEffect(new QEffect(ExpirationCondition.Never)
                    {
                        Id = ThaumaturgeQEIDs.EsotericSeller,
                        Value = totalWorth
                    });
                };
                self.EndOfCombat = async (QEffect endOfCombat, bool didWin) =>
                {
                    if (didWin)
                    {
                        Creature owner = endOfCombat.Owner;
                        QEffect? esotericSeller = owner.FindQEffect(ThaumaturgeQEIDs.EsotericSeller);
                        if (esotericSeller != null && esotericSeller.Value > 0)
                        {
                            Item lootedEsoteric = Items.CreateNew(ThaumaturgeItemNames.LootedEsoterica);
                            lootedEsoteric.Price = esotericSeller.Value;
                            if (owner.PersistentCharacterSheet != null)
                            {
                                owner.PersistentCharacterSheet.CampaignInventory.AddAtEndOfBackpack(lootedEsoteric);
                                if (CampaignState.Instance != null)
                                {
                                    CampaignState.Instance.CommonLoot.Add(lootedEsoteric);
                                }
                            }
                        }
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the One More Activation feat
        /// </summary>
        /// <param name="oneMoreActivationFeat">The One More Activation feat object</param>
        public static void AddOneMoreActivationLogic(Feat oneMoreActivationFeat)
        {
            oneMoreActivationFeat.WithPermanentQEffect("Once per day, you can reactivate an item.", delegate (QEffect self)
            {
                self.ProvideActionIntoPossibilitySection = (QEffect qfProvideAction, PossibilitySection section) =>
                {
                    if (section.PossibilitySectionId == PossibilitySectionId.ItemActions)
                    {
                        Creature owner = qfProvideAction.Owner;

                        if (owner.PersistentUsedUpResources.UsedUpActions.Contains("One More Activation"))
                        {
                            return null;
                        }

                        List<Item> allItems = owner.HeldItems.Concat(owner.CarriedItems).ToList();
                        List<Item> usedUpItems = allItems.Where(item => item.IsUsedUp == true).ToList();
                        foreach (Item item in allItems)
                        {
                            foreach (Item subItem in item.StoredItems)
                            {
                                if (subItem.IsUsedUp)
                                {
                                    usedUpItems.Add(subItem);
                                }
                            }
                        }

                        if (usedUpItems.Count > 0)
                        {
                            SubmenuPossibility oneMoreActivationMenu = new SubmenuPossibility(IllustrationName.GenericCombatManeuver, "Reactivate an item that already been used up.");
                            PossibilitySection oneMoreActivationSection = new PossibilitySection($"One more activation");
                            foreach (Item item in usedUpItems)
                            {
                                CombatAction oneMoreActivationAction = new CombatAction(owner, item.Illustration, "One More Activation (" + item.Name + ")", [Trait.Basic], $"Reactivate {item.Name} so it can be used again today. You can not use 'One More Activation' again for the rest of the day.", Target.Self()
                                    .WithAdditionalRestriction((Creature user) =>
                                    {
                                        if (user.PersistentUsedUpResources.UsedUpActions.Contains("One More Activation"))
                                        {
                                            return "Already used 'One More Activation' today.";
                                        }

                                        return null;
                                    }))
                                    .WithActionCost(0)
                                    .WithEffectOnSelf(async (Creature self) =>
                                    {
                                        item.RevertUseUp();
                                        self.PersistentUsedUpResources.UsedUpActions.Add("One More Activation");
                                    });
                                ActionPossibility oneMoreActivationPossibility = new ActionPossibility(oneMoreActivationAction);
                                oneMoreActivationSection.AddPossibility(oneMoreActivationPossibility);
                            }

                            oneMoreActivationMenu.Subsections.Add(oneMoreActivationSection);
                            return oneMoreActivationMenu;
                        }
                    }
                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Scroll Esoterica feat
        /// </summary>
        /// <param name="scrollEsotericaFeat">The Scroll Esoterica feat object</param>
        public static void AddScrollEsotericaLogic(Feat scrollEsotericaFeat)
        {
            scrollEsotericaFeat.WithPermanentQEffect("Once per day, you recreate a scroll.", delegate (QEffect self)
            {
                self.StartOfCombat = async (QEffect startOfCombat) =>
                {
                    startOfCombat.Tag = new List<Item>();
                };

                self.AfterYouTakeAction = async (QEffect youTakeAction, CombatAction action) =>
                {
                    if (youTakeAction.Tag != null && youTakeAction.Tag is List<Item> usedScrollsThisCombat && action.CastFromScroll != null)
                    {
                        usedScrollsThisCombat.Add(action.CastFromScroll);
                    }
                };

                self.ProvideActionIntoPossibilitySection = (QEffect qfProvideAction, PossibilitySection section) =>
                {
                    if (section.PossibilitySectionId == PossibilitySectionId.ItemActions)
                    {
                        Creature owner = qfProvideAction.Owner;

                        if (owner.PersistentUsedUpResources.UsedUpActions.Contains("Scroll Esoterica"))
                        {
                            return null;
                        }

                        if (qfProvideAction.Tag != null && qfProvideAction.Tag is List<Item> usedScrollsThisCombat && usedScrollsThisCombat.Count > 0)
                        {
                            SubmenuPossibility scrollEsotericaMenu = new SubmenuPossibility(IllustrationName.Scroll, "Recreate a scroll you used this combat.");
                            PossibilitySection scrollEsotericaSection = new PossibilitySection($"Scroll Esoterica");
                            foreach (Item item in usedScrollsThisCombat)
                            {
                                CombatAction scrollEsotericaAction = new CombatAction(owner, item.Illustration, "Scroll Esoterica (" + item.Name + ")", [Trait.Basic], $"Recreate {item.Name} and place it in your hand holding your implement or a free hand. You can not use 'Scroll Esoterica' again for the rest of the day.", Target.Self()
                                    .WithAdditionalRestriction((Creature user) =>
                                    {
                                        if (user.PersistentUsedUpResources.UsedUpActions.Contains("Scroll Esoterica"))
                                        {
                                            return "Already used 'Scroll Esoterica' today.";
                                        }
                                        List<Item> implementAndHeldItems = owner.QEffects.Where(qe => qe.Id == ThaumaturgeQEIDs.HeldScrollAndImplement && qe.Tag is ImplementAndHeldItem implementAndHeldItem).Select(qe => ((ImplementAndHeldItem)qe.Tag).Implement).ToList();
                                        if (!user.HasFreeHand && !owner.HeldItems.Any(item => item.HasTrait(ThaumaturgeTraits.Implement) && !implementAndHeldItems.Contains(item)))
                                        {
                                            return "No free hand or implement without a scroll";
                                        }

                                        return null;
                                    }))
                                    .WithActionCost(0)
                                    .WithEffectOnSelf(async (Creature self) =>
                                    {
                                        if (self.HasFreeHand)
                                        {
                                            self.AddHeldItem(item);
                                        }

                                        Item? implement = self.HeldItems.FirstOrDefault(item => item.HasTrait(ThaumaturgeTraits.Implement) && item.StoredItems.Count == 0);
                                        if (implement != null)
                                        {

                                            ImplementAndHeldItem implementAndScroll = new ImplementAndHeldItem(implement, item, wasStoredItem: true);
                                            QEffect? matchingHeldScrollImplementEffect = self.QEffects.FirstOrDefault(qe => qe.Id == ThaumaturgeQEIDs.HeldScrollAndImplement && qe.Tag != null && qe.Tag is ImplementAndHeldItem implementAndHeldItem && implementAndHeldItem.Implement == implement);


                                            if (matchingHeldScrollImplementEffect != null && matchingHeldScrollImplementEffect.Tag != null && matchingHeldScrollImplementEffect.Tag is ImplementAndHeldItem previousImplementAndHeldItem)
                                            {
                                                Item previousScroll = previousImplementAndHeldItem.HeldItem;
                                                implementAndScroll.OriginalImplementName = previousImplementAndHeldItem.OriginalImplementName;
                                                self.CarriedItems.Add(previousScroll);
                                                self.RemoveAllQEffects(qe => qe.Id == ThaumaturgeQEIDs.HeldScrollAndImplement && qe == matchingHeldScrollImplementEffect);
                                            }

                                            self.AddQEffect(new QEffect(ExpirationCondition.Never)
                                            {
                                                Id = ThaumaturgeQEIDs.HeldScrollAndImplement,
                                                Tag = implementAndScroll
                                            });

                                            implement.Illustration = implementAndScroll.Illustration;
                                            implement.ProsaicName = implementAndScroll.OriginalImplementName + " " + item.Name;
                                        }

                                        self.PersistentUsedUpResources.UsedUpActions.Add("Scroll Esoterica");
                                    });
                                ActionPossibility scrollEsotericaPossibility = new ActionPossibility(scrollEsotericaAction);
                                scrollEsotericaSection.AddPossibility(scrollEsotericaPossibility);
                            }

                            scrollEsotericaMenu.Subsections.Add(scrollEsotericaSection);
                            return scrollEsotericaMenu;
                        }
                    }
                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Sympathetic Vulnerabilities class feat
        /// </summary>
        /// <param name="sympatheticVulnerabilitiesFeat">The Sympathetic Vulnerabilities feat object</param>
        public static void AddSympatheticVulnerabilitiesLogic(Feat sympatheticVulnerabilitiesFeat)
        {
            sympatheticVulnerabilitiesFeat.WithPermanentQEffect("Your mortal weaknesses and personal antithesis apply to more creatures.", delegate (QEffect self)
            {
            });
        }

        /// <summary>
        /// Adds the logic for the Profane Insight class feat
        /// </summary>
        /// <param name="profaneInsightFeat">The Profane Insight feat object</param>
        public static void AddProfaneInsightLogic(Feat profaneInsightFeat)
        {
            profaneInsightFeat.WithPermanentQEffect("You gain a +2 circumstance bonus to Demoalize against your Exploit Vulnerability targets.", delegate (QEffect self)
            {
                self.BonusToSkillChecks = (Skill skill, CombatAction action, Creature? defender) =>
                {
                    if (action.ActionId == ActionId.Demoralize && defender != null && defender.QEffects.Any(qe => qe.Id == ThaumaturgeQEIDs.ExploitVulnerabilityTarget && qe.Tag is Creature source && source == action.Owner))
                    {
                        return new Bonus(2, BonusType.Circumstance, "Profane insight", true);
                    }

                    return null;
                };
                self.AfterYouTakeActionAgainstTarget = async (QEffect afterAction, CombatAction action, Creature defender, CheckResult result) =>
                {
                    if (action.ActionId == ActionId.Demoralize && defender.QEffects.Any(qe => qe.Id == ThaumaturgeQEIDs.ExploitVulnerabilityTarget && qe.Tag is Creature source && source == action.Owner))
                    {
                        defender.RemoveAllQEffects(qe => qe.Id == QEffectId.ImmunityToTargeting && qe.SourceAction != null && qe.SourceAction.ActionId == ActionId.Demoralize && qe.Source == afterAction.Owner);
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Cursed Effigy class feat
        /// </summary>
        /// <param name="cursedEffigyFeat">The Cursed Effigy feat object</param>
        public static void AddCursedEffigyLogic(Feat cursedEffigyFeat)
        {
            cursedEffigyFeat.WithPermanentQEffect("You can give the targets of your Exploit Vulnerability a -2 status penalty.", delegate (QEffect self)
            {
                self.AfterYouTakeActionAgainstTarget = async (QEffect afterAction, CombatAction action, Creature defender, CheckResult result) =>
                {
                    if (action.HasTrait(Trait.Strike))
                    {
                        QEffect? exploitTargetEffect = defender.QEffects.FirstOrDefault(qe => qe.Id == ThaumaturgeQEIDs.ExploitVulnerabilityTarget && qe.Tag is Creature source && source == action.Owner);
                        if (exploitTargetEffect != null)
                        {
                            QEffect canUseCursedEffigy = new QEffect(ExpirationCondition.ExpiresAtEndOfSourcesTurn)
                            {
                                Id = ThaumaturgeQEIDs.CanUseCursedEffigy,
                                Source = afterAction.Owner
                            };

                            exploitTargetEffect.WhenExpires += (QEffect qfExpires) =>
                            {
                                canUseCursedEffigy.ExpiresAt = ExpirationCondition.Immediately;
                            };

                            defender.AddQEffect(canUseCursedEffigy);
                        }
                    }
                };
                self.ProvideMainAction = (QEffect provideMainAction) =>
                {
                    Creature owner = provideMainAction.Owner;
                    return new ActionPossibility(new CombatAction(owner, IllustrationName.GenericCombatManeuver, "Cursed Effight", [Trait.Curse], cursedEffigyFeat.RulesText, Target.Ranged(200)
                        .WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                        {
                            if (defender.QEffects.Any(qe => qe.Id == ThaumaturgeQEIDs.CanUseCursedEffigy && qe.Source != null && qe.Source == attacker))
                            {
                                return Usability.Usable;
                            }

                            return Usability.NotUsableOnThisCreature("Not valid");
                        }))
                        .WithActionCost(1)
                        .WithEffectOnEachTarget(async (CombatAction action, Creature attacker, Creature defender, CheckResult result) =>
                        {
                            QEffect? exploitTargetEffect = defender.QEffects.FirstOrDefault(qe => qe.Id == ThaumaturgeQEIDs.ExploitVulnerabilityTarget && qe.Tag is Creature source && source == action.Owner);
                            if (exploitTargetEffect != null)
                            {
                                QEffect savingThrowPenalty = new QEffect("Cursed Effigy", $"You have a -2 status penalty against saving throws from {attacker.Name}")
                                {
                                    Illustration = IllustrationName.GenericCombatManeuver,
                                    Source = attacker,
                                    BonusToDefenses = (QEffect penalty, CombatAction? action, Defense defense) =>
                                    {
                                        if (defense == Defense.Reflex || defense == Defense.Fortitude || defense == Defense.Will)
                                        {
                                            if (action != null && action.Owner == penalty.Source)
                                            {
                                                return new Bonus(-2, BonusType.Status, "Cursed Effigy", false);
                                            }
                                        }

                                        return null;
                                    }
                                };

                                exploitTargetEffect.WhenExpires += (QEffect qfExpires) =>
                                {
                                    savingThrowPenalty.ExpiresAt = ExpirationCondition.Immediately;
                                };

                                defender.AddQEffect(savingThrowPenalty);
                            }
                        }));
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Know It All class feat
        /// </summary>
        /// <param name="knowItAllFeat">The Know It All feat object</param>
        public static void AddKnowItAllLogic(Feat knowItAllFeat)
        {
            knowItAllFeat.WithPermanentQEffect("You can exploit vulnerabilities easier.", delegate (QEffect self)
            {
            });
        }

        /// <summary>
        /// Adds the logic for the Magical Exploits class feat
        /// </summary>
        /// <param name="magicalExploitsFeat">The Magical Exploits feat object</param>
        public static void AddMagicalExploitsLogic(Feat magicalExploitsFeat)
        {
            magicalExploitsFeat.WithPermanentQEffect("Attack spells trigger your weakness and antithesis.", delegate (QEffect self)
            {
            });
        }

        /// <summary>
        /// Adds the logic for the Share Weakness class feat
        /// </summary>
        /// <param name="shareWeaknessFeat">The Share Weakness feat object</param>
        public static void AddShareWeaknessLogic(Feat shareWeaknessFeat)
        {
            shareWeaknessFeat.WithPermanentQEffect("Let an ally's Strikes trigger your mortal weakness", delegate (QEffect self)
            {
                self.ProvideMainAction = (QEffect mainActionEffect) =>
                {
                    Creature owner = mainActionEffect.Owner;
                    CombatAction shareWeaknessAction = new CombatAction(owner, IllustrationName.Action, "Share Weakness", [Trait.Manipulate], shareWeaknessFeat.RulesText, Target.RangedCreature(1000)
                        .WithAdditionalConditionOnTargetCreature((Creature attacker, Creature target) =>
                        {
                            if (!attacker.FriendOfAndNotSelf(target))
                            {
                                return Usability.NotUsableOnThisCreature("not ally");
                            }
                            else if (!attacker.QEffects.Any(qEffect => qEffect is ExploitEffect exploitEffect && exploitEffect.IsARealWeakness()))
                            {
                                return Usability.NotUsable("Not Exploiting a creature's mortal weakness");
                            }

                            return Usability.Usable;
                        }))
                        .WithActionCost(1)
                        .WithActionId(ThaumaturgeActionIDs.ShareWeakness)
                        .WithEffectOnEachTarget(async (CombatAction action, Creature attacker, Creature ally, CheckResult result) =>
                        {
                            foreach (QEffect qEffect in attacker.QEffects.Where(qEffect => qEffect.Id == ThaumaturgeQEIDs.ShareWeakness))
                            {
                                qEffect.ExpiresAt = ExpirationCondition.Immediately;
                            }

                            ExploitEffect? exploitEffect = (ExploitEffect?)attacker.QEffects.FirstOrDefault(qEffect => qEffect is ExploitEffect expEffect && expEffect.IsARealWeakness());
                            if (exploitEffect != null)
                            {
                                ally.AddQEffect(exploitEffect);

                                QEffect shareWeaknessEffect = new QEffect()
                                {
                                    Id = ThaumaturgeQEIDs.ShareWeakness,
                                    Tag = ally,
                                    WhenExpires = (QEffect expireEffect) =>
                                    {
                                        if (expireEffect.Tag is Creature allyToRmove)
                                        {
                                            Action<QEffect>? originalWhenExpires = exploitEffect.WhenExpires;
                                            exploitEffect.WhenExpires = null;
                                            allyToRmove.RemoveAllQEffects(qEffect => qEffect == exploitEffect);
                                            exploitEffect.WhenExpires = originalWhenExpires;
                                        }
                                    }
                                };

                                exploitEffect.WhenExpires = (QEffect expiresEffect) =>
                                {
                                    shareWeaknessEffect.ExpiresAt = ExpirationCondition.Immediately;
                                };

                                attacker.AddQEffect(shareWeaknessEffect);
                            }
                        });

                    return new ActionPossibility(shareWeaknessAction);
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Twin Weakness class feat
        /// </summary>
        /// <param name="twinWeaknessFeat">The Twin Weakness feat object</param>
        public static void AddTwinWeaknessLogic(Feat twinWeaknessFeat)
        {
            twinWeaknessFeat.WithPermanentQEffect("Attack and use your implement to trigger the weakness again.", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    Creature owner = self.Owner;
                    CombatAction twinWeaknessAction = owner.CreateStrike(item)
                        .WithActionCost(2)
                        .WithActionId(ThaumaturgeActionIDs.TwinWeakness)
                        .WithName("Twin Weakness");
                    twinWeaknessAction.WithDescription(StrikeRules.CreateBasicStrikeDescription2(twinWeaknessAction.StrikeModifiers, additionalAttackRollText: "On any attack roll result but a critical failure, you also press your implement against the creature, automatically dealing the additional damage from Exploit Vulnerability. This is in addition to any damage from your Strike, including the weakness the Strike applies from Exploit Vulnerability. This counts as two attacks when calculating your multiple attack penalty."));
                    twinWeaknessAction.WithGoodnessAgainstEnemy((Target target, Creature attacker, Creature defender) =>
                    {
                        ExploitEffect? exploitEffect = (ExploitEffect?)attacker.QEffects.FirstOrDefault(qEffect => qEffect is ExploitEffect expEffect && expEffect.Target == defender);
                        if (exploitEffect == null)
                        {
                            return AIConstants.NEVER;
                        }
                        else if (exploitEffect.Target != defender)
                        {
                            return AIConstants.NEVER;
                        }

                        return attacker.AI.DealDamage(defender, (twinWeaknessAction.StrikeModifiers.CalculatedTrueDamageFormula?.ExpectedValueMinimumOne ?? 0) + exploitEffect.ExploitedWeakness.Value, target.OwnerAction);
                    });
                    twinWeaknessAction.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                    {
                        attacker.Actions.AttackedThisManyTimesThisTurn++;
                        ExploitEffect? exploitEffect = (ExploitEffect?)attacker.QEffects.FirstOrDefault(qEffect => qEffect is ExploitEffect expEffect && expEffect.Target == defender);
                        if (exploitEffect != null)
                        {
                            if (result != CheckResult.CriticalFailure)
                            {
                                //defender.WeaknessAndResistance.AddSpecialWeakness(new SpecialResistance(exploitEffect.ExploitedWeakness.DamageKind.ToString() + " (Twin Weakness)", (CombatAction? action, DamageKind damageKind) =>
                                //{
                                //    if (action == twinWeaknessAction)
                                //    {
                                //        return true;
                                //    }

                                //    return false;
                                //}, exploitEffect.ExploitedWeakness.Value * 2, null));
                                //defender.WeaknessAndResistance.AddWeakness(DamageKind.Positive, 10);
                                CombatAction dummyPressImplementAction = new CombatAction(attacker, IllustrationName.Action, "Twin Weakness", [], "[dummy]", twinWeaknessAction.Target);
                                await CommonSpellEffects.DealDirectDamage(dummyPressImplementAction, defender, exploitEffect.ExploitedWeakness.Value.ToString(), exploitEffect.ExploitedWeakness.DamageKind);
                                attacker.Actions.AttackedThisManyTimesThisTurn++;
                            }
                        }
                    };

                    ((CreatureTarget)twinWeaknessAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                    {
                        if (!ThaumaturgeUtilities.IsCreatureHoldingAnyImplement(attacker))
                        {
                            return Usability.NotUsable("Must be holding an implement");
                        }
                        else if (!attacker.QEffects.Any(qEffect => qEffect is ExploitEffect))
                        {
                            return Usability.NotUsable("Must be exploiting a creature");
                        }
                        else if (!attacker.QEffects.Any(qEffect => qEffect is ExploitEffect exploitEffect && exploitEffect.Target == defender))
                        {
                            return Usability.NotUsableOnThisCreature("Not Exploit Target");
                        }

                        return Usability.Usable;
                    });

                    return twinWeaknessAction;
                };
                self.AfterYouDealDamage = async (Creature attacker, CombatAction twinWeaknessAction, Creature defender) =>
                {
                    //if (twinWeaknessAction.ActionId == ThaumaturgeActionIDs.TwinWeakness)
                    //{
                    //    ExploitEffect? exploitEffect = (ExploitEffect?)attacker.QEffects.FirstOrDefault(qEffect => qEffect is ExploitEffect expEffect && expEffect.Target == defender);
                    //    if (exploitEffect != null)
                    //    {
                    //        if (twinWeaknessAction.CheckResult != CheckResult.CriticalFailure)
                    //        {
                    //            CombatAction dummyPressImplementAction = new CombatAction(attacker, IllustrationName.Action, "Twin Weakness", [], "[dummy]", twinWeaknessAction.Target);
                    //            await CommonSpellEffects.DealDirectDamage(dummyPressImplementAction, defender, "0", exploitEffect.ExploitedWeakness.DamageKind);
                    //        }
                    //    }
                    //}
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Shared Warding class feat
        /// </summary>
        /// <param name="sharedWardingFeat">The Shared Warding feat object</param>
        public static void AddSharedWardingLogic(Feat sharedWardingFeat)
        {
            sharedWardingFeat.WithPermanentQEffect("You share your Esoteric Warden bonuses with all allies in 30 feet.", delegate (QEffect self)
            {
                //self.StateCheckWithVisibleChanges = async (QEffect stateCheck) =>
                //{
                //    Creature owner = stateCheck.Owner;
                //    QEffect? wardingACEffect = owner.QEffects.FirstOrDefault(qEffect => qEffect.Id == ThaumaturgeQEIDs.EsotericWardenAC && qEffect.Source == owner);
                //    QEffect? wardingSaveEffect = owner.QEffects.FirstOrDefault(qEffect => qEffect.Id == ThaumaturgeQEIDs.EsotericWardenSave && qEffect.Source == owner);

                //    if (wardingACEffect != null && !owner.QEffects.Any(qEffect => qEffect.Name == "ESOTERIC WARDEN SHARE AC"))
                //    {
                //        QEffect acShareTracking = new QEffect() { Name = "ESOTERIC WARDEN SHARE AC" };
                //        owner.AddQEffect(acShareTracking);

                //        wardingACEffect.WhenExpires = async ()

                //    }
                //};

                self.YouAcquireQEffect = (QEffect youAccuireEffect, QEffect effectGained) =>
                {
                    Creature owner = youAccuireEffect.Owner;

                    if ((effectGained.Id == ThaumaturgeQEIDs.EsotericWardenAC || effectGained.Id == ThaumaturgeQEIDs.EsotericWardenSave) && effectGained.Source == owner)
                    {
                        foreach (Creature ally in owner.Battle.AllCreatures.Where(creature => owner.FriendOfAndNotSelf(creature) && owner.DistanceTo(creature) <= 6 && owner.HasLineOfEffectTo(creature) < CoverKind.Blocked))
                        {
                            if (!ally.QEffects.Any(qEffect => qEffect.Id == effectGained.Id && qEffect.Source == effectGained.Source))
                            {
                                ally.AddQEffect(effectGained);
                            }
                        }
                    }

                    return effectGained;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Intensify Investiture class feat
        /// </summary>
        /// <param name="intensifyInvestitureFeat">The Intensify Investiture feat object</param>
        public static void AddIntensifyInvestitureLogic(Feat intensifyInvestitureFeat)
        {
            intensifyInvestitureFeat.WithPermanentQEffect("You can use your class DC instead of an item's static dc.", delegate (QEffect self)
            {
                self.ProvideMainAction = (QEffect provideMainAction) =>
                {
                    Creature owner = provideMainAction.Owner;

                    CombatAction intensifyInvestitureAction = new CombatAction(owner, IllustrationName.FreeAction, "Intensify Investiture", [], intensifyInvestitureFeat.RulesText, Target.Self()
                        .WithAdditionalRestriction((Creature user) =>
                        {
                            if (user.HasEffect(ThaumaturgeQEIDs.IntensifyInvestiture))
                            {
                                return "Already used this combat";
                            }
                            else if (!user.AllItems.Any(item => item.StaticDC != 0 && item.StaticDC < user.ClassDC()))
                            {
                                return "No items with a lower static DC";
                            }

                            return null;
                        }))
                        .WithActionCost(0)
                        .WithEffectOnSelf(async (CombatAction action, Creature user) =>
                        {
                            Item[] items = user.AllItems.Where(item => item.StaticDC != 0 && item.StaticDC < user.ClassDC()).ToArray();
                            RequestResult requestResult = await user.Battle.SendRequest(new ComboBoxInputRequest<Item>(user, "", IllustrationName.FreeAction, "Fulltext search...", items, item => new ComboBoxInformation(item.Illustration, item.Name, item.Description ?? string.Empty, $"IntensifyInvestiture-{item.Name}"), item => $"Raise {item.Name}'s static dc of {item.StaticDC} to {user.ClassDC()}", "Cancel"));
                            
                            if (requestResult.ChosenOption is CancelOption)
                            {
                                action.RevertRequested = true;
                                return;
                            }

                            if (requestResult.ChosenOption is ComboBoxInputOption<Item> selectedOption)
                            {
                                if (selectedOption.SelectedObject is Item selectedItem)
                                {
                                    int originalStaticDC = selectedItem.StaticDC;

                                    user.AddQEffect(new QEffect()
                                    {
                                        Id = ThaumaturgeQEIDs.IntensifyInvestiture,
                                        YouBeginAction = async (QEffect youBeginAction, CombatAction action) =>
                                        {
                                            Creature itemUser = youBeginAction.Owner;
                                            if (action.Item != null && action.Item == selectedItem && action.Item.StaticDC != originalStaticDC)
                                            {
                                                action.Item.WithStaticDC(originalStaticDC);
                                            }
                                        }
                                    });

                                    selectedItem.WithStaticDC(user.ClassDC());
                                }
                            }
                        });

                    return new ActionPossibility(intensifyInvestitureAction);
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Esoteric Reflexes class feat
        /// </summary>
        /// <param name="esotericReflexesFeat">The Esoteric Reflexes feat object</param>
        public static void AddEsotericReflexesLogic(Feat esotericReflexesFeat)
        {
            esotericReflexesFeat.WithPermanentQEffect("You gain an additional reaction to use for implement reactions.", delegate (QEffect self)
            {
                self.OfferExtraReaction = (QEffect offerExtraReaction, string prompt, Trait[] traits) =>
                {
                    if (traits.Contains(ThaumaturgeTraits.ImplementReaction))
                    {
                        return "Esoteric Reflexes";
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Trespass Teleportation class feat
        /// </summary>
        /// <param name="trespassTeleportationFeat">The Trespass Teleportation feat object</param>
        public static void AddTrespassTeleportationLogic(Feat trespassTeleportationFeat)
        {
            trespassTeleportationFeat.WithPermanentQEffect("Follow a teleporting enemy.", delegate (QEffect self)
            {
                self.StateCheck = (QEffect stateCheck) =>
                {
                    Creature owner = self.Owner;
                    ExploitEffect? exploitEffect = (ExploitEffect?)owner.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                    if (exploitEffect != null)
                    {
                        Creature enemy = exploitEffect.Target;
                        enemy.AddQEffect(new QEffect(ExpirationCondition.Ephemeral)
                        {
                            YouBeginAction = async (QEffect beginAction, CombatAction action) =>
                            {
                                if (action.HasTrait(Trait.Teleportation) && owner.DistanceTo(enemy) <= 24 && owner.HasLineOfEffectTo(enemy) < CoverKind.Blocked && await owner.AskToUseReaction($"{enemy.Name} is using a Teleportation action, use Trespass Teleportation to follow?"))
                                {
                                    List<Creature> creaturesToTeleport = new List<Creature>() { owner };
                                    if (owner.HasFeat(ThaumaturgeFeatNames.ShareWeakness) || owner.HasFeat(ThaumaturgeFeatNames.UbiquitousWeakness))
                                    {
                                        foreach (Creature ally in owner.Battle.AllCreatures.Where(creature => owner.FriendOfAndNotSelf(creature) && creature.DistanceTo(enemy) <= 24 && creature.HasLineOfEffectTo(enemy) < CoverKind.Blocked))
                                        {
                                            if (await ally.AskToUseReaction($"{enemy.Name} is using a Teleportation action, use your reaction to follow from ally's Trespass Teleportation feature?"))
                                            {
                                                creaturesToTeleport.Add(ally);
                                            }
                                        }
                                    }

                                    Tile? sourceTeleportTile = action.ChosenTargets.ChosenTile;
                                    if (sourceTeleportTile != null)
                                    {
                                        int maxRange = 5;
                                        List<Tile> possibleTiles = owner.Battle.Map.AllTiles.Where(tile => tile != sourceTeleportTile && tile.DistanceTo(sourceTeleportTile) < maxRange)
                                        .OrderBy(tile => tile.DistanceTo(sourceTeleportTile))
                                        .ThenBy(tile => tile.Y)
                                        .ThenBy(tile => tile.X).ToList();

                                        foreach (Creature creatureToTeleport in creaturesToTeleport)
                                        {
                                            bool foundAFreeTile = false;
                                            foreach (Tile possibleTile in possibleTiles)
                                            {
                                                if (possibleTile.IsTrulyGenuinelyFreeTo(creatureToTeleport))
                                                {
                                                    foundAFreeTile = true;
                                                    await CommonSpellEffects.Teleport(creatureToTeleport, possibleTile);
                                                    break;
                                                }
                                            }

                                            if (!foundAFreeTile)
                                            {
                                                owner.Battle.Log($"Could not teleport {creatureToTeleport.Name} as there isn't a valid open tile for them close enough.");
                                            }
                                        }
                                    }
                                }
                            }
                        });
                    }
                };
            });
        }

        public static void AddMirrorEntityLogic()
        {
            MirrorEntity.RegisterClassTemplate(ThaumaturgeTraits.Thaumaturge, MirrorEntity.MirrorEntityBaseStatblock.Rogue, (Creature mirrorEntity) =>
            {
                mirrorEntity.WithFeat(ThaumaturgeFeatNames.ExploitVulnerability);
                mirrorEntity.WithFeat(ThaumaturgeFeatNames.ImplementsEmpowerment);
                mirrorEntity.WithFeat(ThaumaturgeFeatNames.IntensifyVulnerability);

                mirrorEntity.WithFeat(ThaumaturgeFeatNames.WeaponImplement);
                mirrorEntity.WithFeat(ThaumaturgeFeatNames.WeaponAdept);
                mirrorEntity.WithFeat(ThaumaturgeFeatNames.ChaliceImplement);
                mirrorEntity.WithFeat(ThaumaturgeFeatNames.ChaliceAdept);

                mirrorEntity.WithFeat(ThaumaturgeFeatNames.EsotericWarden);
                mirrorEntity.WithFeat(ThaumaturgeFeatNames.TwinWeakness);
                mirrorEntity.WithFeat(ThaumaturgeFeatNames.EsotericReflexes);
                mirrorEntity.WithFeat(ThaumaturgeFeatNames.SharedWarding);

                mirrorEntity.HeldItems.RemoveAll(item => true);
                mirrorEntity.HeldItems.Add(Items.CreateNew(ItemName.Rapier)
                    .WithModificationRune(ItemName.WeaponPotencyRunestone2)
                    .WithModificationRune(ItemName.GreaterStrikingRunestone)
                    .WithModificationRune(ItemName.FrostRunestoneGreater)
                    .WithModificationRune(ItemName.RootingRunestoneGreater)
                    .WithModificationRune(ThaumaturgeItemNames.WeaponImplementChoice));
                mirrorEntity.HeldItems.Add(Items.CreateNew(ThaumaturgeItemNames.Chalice));
            });
        }

        private static void AddImplementEnsureLogic(Feat implementFeat, bool isDedication = false)
        {
            implementFeat.WithOnSheet((character) =>
            {
                character.AtEndOfRecalculation += (charSheet) =>
                {
                    ThaumaturgeUtilities.EnsureCorrectImplements(charSheet, isDedication);
                };
            });
            //implementFeat.WithOnSheet((character) =>
            //{
            //    ThaumaturgeUtilities.EnsureCorrectImplements(character, isDedication);
            //});
            //implementFeat.WithOnCreature((character, creature) =>
            //{
            //    ThaumaturgeUtilities.EnsureCorrectImplements(character, isDedication);
            //});
        }

        private static void AddLevelTag(Feat feat, bool isDedication = false, bool thirdDedicationOverride = false)
        {
            feat.WithOnSheet(values =>
            {
                string tagName = "Dedication Implement";
                if (!isDedication)
                {
                    if (values.CurrentLevel == 1)
                    {
                        tagName = "First Implement";
                    }
                    else if (values.CurrentLevel < 15)
                    {
                        tagName = "Second Implement";
                    }
                    else
                    {
                        tagName = "Third Implement";
                    }
                }
                values.Tags[tagName] = feat.FeatName;
            });
        }
        private static void AddTomeSkillLogic(Feat skillFeat, bool isPrimary)
        {
            Trait traitNeeded = isPrimary ? ThaumaturgeTraits.PrimaryTomeSkill : ThaumaturgeTraits.SecondaryTomeSkill;
            skillFeat.WithOnSheet((CalculatedCharacterSheetValues sheet) =>
            {
                sheet.AddSelectionOption(new SingleFeatSelectionOption($"Tome{(isPrimary ? "Primary" : "Secondary")}Skill", $"Tome {(isPrimary ? "Primary" : "Secondary")} Skill", SelectionOption.MORNING_PREPARATIONS_LEVEL, (feat => feat.HasTrait(ThaumaturgeTraits.TomeSkill) && feat.HasTrait(traitNeeded))));
            });
        }

        private static IEnumerable<Feat> AddTomeSkillFeats()
        {
            Dictionary<Skill, Tuple<FeatName, FeatName, FeatName>> skillFeatLookup = new Dictionary<Skill, Tuple<FeatName, FeatName, FeatName>>()
            {
                { Skill.Acrobatics, Tuple.Create(FeatName.Acrobatics, FeatName.ExpertAcrobatics, FeatName.MasterAcrobatics) },
                { Skill.Arcana, Tuple.Create(FeatName.Arcana, FeatName.ExpertArcana, FeatName.MasterArcana) },
                { Skill.Athletics, Tuple.Create(FeatName.Athletics, FeatName.ExpertAthletics, FeatName.MasterAthletics) },
                { Skill.Crafting, Tuple.Create(FeatName.Crafting, FeatName.ExpertCrafting, FeatName.MasterCrafting) },
                { Skill.Deception, Tuple.Create(FeatName.Deception, FeatName.ExpertDeception, FeatName.MasterDeception) },
                { Skill.Diplomacy, Tuple.Create(FeatName.Diplomacy, FeatName.ExpertDiplomacy, FeatName.MasterDiplomacy) },
                { Skill.Intimidation, Tuple.Create(FeatName.Intimidation, FeatName.ExpertIntimidation, FeatName.MasterIntimidation) },
                { Skill.Medicine, Tuple.Create(FeatName.Medicine, FeatName.ExpertMedicine, FeatName.MasterMedicine) },
                { Skill.Nature, Tuple.Create(FeatName.Nature, FeatName.ExpertNature, FeatName.MasterNature) },
                { Skill.Occultism, Tuple.Create(FeatName.Occultism, FeatName.ExpertOccultism, FeatName.MasterOccultism) },
                { Skill.Performance, Tuple.Create(FeatName.Performance, FeatName.ExpertPerformance, FeatName.MasterPerformance) },
                { Skill.Religion, Tuple.Create(FeatName.Religion, FeatName.ExpertReligion, FeatName.MasterReligion) },
                { Skill.Society, Tuple.Create(FeatName.Society, FeatName.ExpertSociety, FeatName.MasterSociety) },
                { Skill.Stealth, Tuple.Create(FeatName.Stealth, FeatName.ExpertStealth, FeatName.MasterStealth) },
                { Skill.Survival, Tuple.Create(FeatName.Survival, FeatName.ExpertSurvival, FeatName.MasterSurvival) },
                { Skill.Thievery, Tuple.Create(FeatName.Thievery, FeatName.ExpertThievery, FeatName.MasterThievery) }
            };

            string[] skillTypes = ["Primary", "Secondary"];
            foreach (string skillType in skillTypes)
            {
                foreach (Skill skill in Skills.AllSkills)
                {
                    Trait skillTrait = Skills.SkillToTrait(skill);
                    bool isPrimary = skillType == "Primary";
                    string skillName = skill.ToStringOrTechnical();
                    List<Trait> skillTraits = [ThaumaturgeTraits.TomeSkill];
                    if (isPrimary)
                    {
                        skillTraits.Add(ThaumaturgeTraits.PrimaryTomeSkill);
                    }
                    else
                    {
                        skillTraits.Add(ThaumaturgeTraits.SecondaryTomeSkill);
                    }
                    yield return new Feat(ModManager.RegisterFeatName($"TomeTrait{skillType}Option{skillName}", skillName), Skills.GetSkillDescription(skill), skillName, skillTraits, null)
                        .WithRulesTextCreator((CharacterSheet sheet) =>
                        {
                            CalculatedCharacterSheetValues values = sheet.Calculated;

                            string additionalPrimaryExplination = $"\n\n{{b}}Level 1:{{/b}} Trained in {skillName}\n{{b}}Level 3:{{/b}} Expert in {skillName}\n{{b}}Level 7:{{/b}} If you have 'Tome Adept' you are Master in {skillName}";
                            string additionalSecondaryExplination = $"\n\n{{b}}Level 1:{{/b}} Trained in {skillName}\n{{b}}Level 5:{{/b}} Expert in {skillName}";

                            if (isPrimary)
                            {
                                if (values.CurrentLevel < 3)
                                {
                                    return $"You become trained in {skillName}. This will automatically advance to Expert at level 3." + additionalPrimaryExplination;
                                }
                                else if (values.CurrentLevel < 5 || (values.CurrentLevel >= 5 && !values.HasFeat(ThaumaturgeFeatNames.TomeAdept)))
                                {
                                    return $"You become an Expert in {skillName}. This will automatically advance to Master if you take the Tome Adept at level 7." + additionalPrimaryExplination;
                                }
                                else if (values.CurrentLevel >= 7 && values.HasFeat(ThaumaturgeFeatNames.TomeAdept))
                                {
                                    return $"You become an Master in {skillName}." + additionalPrimaryExplination;
                                }

                                return null;
                            }
                            else
                            {
                                if (values.CurrentLevel < 5)
                                {
                                    return $"You become trained in {skillName}. This will automatically advance to Expert at level 5." + additionalSecondaryExplination;
                                }
                                else if (values.CurrentLevel >= 5)
                                {
                                    return $"You become an Expert in {skillName}." + additionalSecondaryExplination;
                                }

                                return null;
                            }
                        })
                        .WithEquivalent((CalculatedCharacterSheetValues sheet) =>
                        {
                            FeatName? equivalentFeatName = null;
                            if (isPrimary)
                            {
                                if (sheet.CurrentLevel < 3)
                                {
                                    equivalentFeatName = skillFeatLookup[skill].Item1;
                                }
                                else if (sheet.CurrentLevel < 5 || (sheet.CurrentLevel >= 5 && !sheet.HasFeat(ThaumaturgeFeatNames.TomeAdept)))
                                {
                                    equivalentFeatName = skillFeatLookup[skill].Item2;
                                }
                                else if (sheet.CurrentLevel >= 7 && sheet.HasFeat(ThaumaturgeFeatNames.TomeAdept))
                                {
                                    equivalentFeatName = skillFeatLookup[skill].Item3;
                                }
                            }
                            else
                            {
                                if (sheet.CurrentLevel < 5)
                                {
                                    equivalentFeatName = skillFeatLookup[skill].Item1;
                                }
                                else if (sheet.CurrentLevel >= 5)
                                {
                                    equivalentFeatName = skillFeatLookup[skill].Item2;
                                }
                            }

                            string oppositeSkillType = isPrimary ? "Secondary" : "Primary";
                            return sheet.AllFeats.Any(feat =>
                            {
                                return feat.FeatName.ToStringOrTechnical() == $"TomeTrait{oppositeSkillType}Option{skillName}" ||
                                    (equivalentFeatName != null && feat.FeatName == equivalentFeatName);
                            });
                        })
                        .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                        {
                            Proficiency desiredProficiency = Proficiency.Untrained;
                            if (isPrimary)
                            {
                                if (sheet.CurrentLevel < 3)
                                {
                                    desiredProficiency = Proficiency.Trained;
                                }
                                else if (sheet.CurrentLevel < 5 || (sheet.CurrentLevel >= 5 && !sheet.HasFeat(ThaumaturgeFeatNames.TomeAdept)))
                                {
                                    desiredProficiency = Proficiency.Expert;
                                }
                                else if (sheet.CurrentLevel >= 7 && sheet.HasFeat(ThaumaturgeFeatNames.TomeAdept))
                                {
                                    desiredProficiency = Proficiency.Master;
                                }
                            }
                            else
                            {
                                if (sheet.CurrentLevel < 5)
                                {
                                    desiredProficiency = Proficiency.Trained;
                                }
                                else if (sheet.CurrentLevel >= 5)
                                {
                                    desiredProficiency = Proficiency.Expert;
                                }
                            }

                            sheet.SetProficiency(skillTrait, desiredProficiency);
                        })
                        .WithOnCreature((sheet, cr) =>
                        {
                            cr.Skills.Set(skill, sheet.FinalAbilityScores.TotalModifier(Skills.GetSkillAbility(skill)) + sheet.GetProficiency(skillTrait).ToNumber(cr.Level));
                        });


                }
            }
        }

        public static bool HasDedicationFeat(Creature owner)
        {
            List<FeatName> dedicationFeats = new List<FeatName>() { ThaumaturgeFeatNames.AmuletImplementDedication, ThaumaturgeFeatNames.BellImplementDedication, ThaumaturgeFeatNames.ChaliceImplementDedication, ThaumaturgeFeatNames.LanternImplementDedication, ThaumaturgeFeatNames.MirrorImplementDedication, ThaumaturgeFeatNames.RegaliaImplementDedication, ThaumaturgeFeatNames.TomeImplementDedication, ThaumaturgeFeatNames.WandImplementDedication, ThaumaturgeFeatNames.WeaponImplementDedication };
            return dedicationFeats.Any(feat => owner.HasFeat(feat));
        }

        private static void AddThaumaturgeSkillDedicationLogic(CalculatedCharacterSheetValues sheet)
        {
            List<FeatName> posibileSkills = new List<FeatName>() { Skills.SkillToFeat(Skill.Arcana), Skills.SkillToFeat(Skill.Nature), Skills.SkillToFeat(Skill.Occultism), Skills.SkillToFeat(Skill.Religion) };
            if (posibileSkills.Count(skill => sheet.HasFeat(skill)) == posibileSkills.Count())
            {
                sheet.AddSelectionOption(new SingleFeatSelectionOption("ThaumaturgeDedicationSkillSubstitute", "Thaumaturge Dedication Skill Substitute", -1, (Feat ft) => ft is SkillSelectionFeat).WithIsOptional());
            }
            else
            {
                sheet.AddSelectionOption(new SingleFeatSelectionOption("ThaumaturgeDedicationSkill", "Thaumaturge Dedication Skill", -1, (Feat ft) => posibileSkills.Contains(ft.FeatName)).WithIsOptional());
            }
        }

        private static SingleFeatSelectionOption CreateLimitedSkillFeatOption(CalculatedCharacterSheetValues sheet, string key, string name, int level, Skill[] allowedSkills)
        {
            return new SingleFeatSelectionOption(key, name, level, (Feat ft) =>
            {
                if (ft is SkillSelectionFeat selectionFeat && allowedSkills.Contains(selectionFeat.Skill)) return true;
                if (ft is SkillIncreaseFeat skillIncreaseFeat && allowedSkills.Contains(skillIncreaseFeat.Skill))
                {
                    var haveOriginalSelection = sheet.AllFeats.Any(selectionFeat => selectionFeat is SkillSelectionFeat skillSelectionFeat && skillIncreaseFeat.Skill == skillSelectionFeat.Skill);
                    if (!haveOriginalSelection) return false;
                    if (skillIncreaseFeat.TargetProficiency == Proficiency.Expert) return true;
                    if (level < 7) return false;
                    var haveExpert = sheet.AllFeats.Any(ft2 => ft2 is SkillIncreaseFeat previousIncreaseFeat && previousIncreaseFeat.TargetProficiency == Proficiency.Expert && skillIncreaseFeat.Skill == previousIncreaseFeat.Skill);
                    if (!haveExpert) return false;
                    if (skillIncreaseFeat.TargetProficiency == Proficiency.Master) return true;
                    if (level < 15) return false;
                    var haveMaster = sheet.AllFeats.Any(ft2 => ft2 is SkillIncreaseFeat previousIncreaseFeat && previousIncreaseFeat.TargetProficiency == Proficiency.Master && skillIncreaseFeat.Skill == previousIncreaseFeat.Skill);
                    if (!haveMaster) return false;
                    return true;
                }

                return false;
            });
        }

        private static CombatAction? GetIntensifyVulnerabilityActionForImplement(Creature owner, FeatName featName)
        {
            if (featName == ThaumaturgeFeatNames.AmuletImplement)
            {
                return CreateAmuletIntensifyVulnerabilityAction(owner);
            }
            else if (featName == ThaumaturgeFeatNames.BellImplement)
            {
                return CreateBellIntensifyVulnerabilityAction(owner);
            }
            else if (featName == ThaumaturgeFeatNames.ChaliceImplement)
            {
                return CreateChaliceIntensifyVulnerabilityAction(owner);
            }
            else if (featName == ThaumaturgeFeatNames.LanternImplement)
            {
                return CreateLanternIntensifyVulnerabilityAction(owner);
            }
            else if (featName == ThaumaturgeFeatNames.MirrorImplement)
            {
                return CreateMirrorIntensifyVulnerabilityAction(owner);
            }
            else if (featName == ThaumaturgeFeatNames.RegaliaImplement)
            {
                return CreateRegaliaIntensifyVulnerabilityAction(owner);
            }
            else if (featName == ThaumaturgeFeatNames.TomeImplement)
            {
                return CreateTomeIntensifyVulnerabilityAction(owner);
            }
            else if (featName == ThaumaturgeFeatNames.WandImplement)
            {
                return CreateWandIntensifyVulnerabilityAction(owner);
            }
            else if (featName == ThaumaturgeFeatNames.WeaponImplement)
            {
                return CreateWeaponIntensifyVulnerabilityAction(owner);
            }

            return null;
        }

        private static CombatAction CreateBaseIntensifyVulnerabilityAction(Creature owner, ImplementIDs implement, string description, Target target)
        {
            bool holdingImplement = ThaumaturgeUtilities.AnyHeldImplementsMatchID(implement, owner);
            CombatAction intensifyVulnerabilityAction = new CombatAction(owner, ThaumaturgeModdedIllustrations.GetIllustration(implement), $"{implement.HumanizeTitleCase2()} Intensify Vulnerability", [Trait.Concentrate, Trait.Divination, Trait.Magical], (holdingImplement ? string.Empty : "{b}{Red}Swap to " + implement.HumanizeTitleCase2() + "{/Red}{/b}\n\n") + "Till the start of your next turn. " + description, target)
                .WithActionCost(1)
                .WithEffectOnSelf((Creature self) =>
                {
                    self.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtStartOfYourTurn)
                    {
                        Id = ThaumaturgeQEIDs.UsedIntensifyVulnerability
                    });
                });

            if (target is SelfTarget selfTarget)
            {
                selfTarget.WithAdditionalRestriction((Creature self) =>
                {
                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);

                    if (exploitEffect == null)
                    {
                        return "No exploited targeted";
                    }
                    else if (owner.HasLineOfEffectTo(exploitEffect.Target) == CoverKind.Blocked)
                    {
                        return "No line of effect to target";
                    }
                    else if (owner.HasEffect(ThaumaturgeQEIDs.UsedExploitVulnerability))
                    {
                        return "Used 'Exploit Vulnerability' this turn";
                    }
                    else if (owner.HasEffect(ThaumaturgeQEIDs.UsedIntensifyVulnerability))
                    {
                        return "Used 'Intensify Vulnerability' this turn";
                    }

                    return null;
                });
            }

            return intensifyVulnerabilityAction;
        }

        private static CombatAction CreateAmuletIntensifyVulnerabilityAction(Creature owner)
        {
            CombatAction intensifyVulnerabilityAction = CreateBaseIntensifyVulnerabilityAction(owner, ImplementIDs.Amulet, $"You gain a +2 status bonus to AC and saves against the target of your Exploit Vulnerability.", Target.Self());
            intensifyVulnerabilityAction.EffectOnChosenTargets += async (CombatAction combatAction, Creature self, ChosenTargets chosenTargets) =>
            {
                if (await ThaumaturgeUtilities.HeldImplementOrSwap(ImplementIDs.Amulet, self, " to Intensify Vulnerability?"))
                {
                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                    if (exploitEffect != null)
                    {
                        Creature target = exploitEffect.Target;
                        self.AddQEffect(new QEffect("Intensify Vulnerability (Amulet)", $"+2 status bonus to AC and saves against {target.Name}")
                        {
                            ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn,
                            Illustration = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Amulet),
                            Tag = target,
                            StateCheck = async (QEffect stateCheck) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect == null)
                                {
                                    stateCheck.ExpiresAt = ExpirationCondition.Immediately;
                                }
                                else if (exploitEffect.Target != stateCheck.Tag)
                                {
                                    stateCheck.Tag = exploitEffect.Target;
                                    stateCheck.Description = $"+2 status bonus to AC and saves against {exploitEffect.Target.Name}";
                                }
                            },
                            BonusToDefenses = (QEffect bonusToDefenses, CombatAction? action, Defense defense) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect != null && action != null)
                                {
                                    Creature actionOwner = action.Owner;
                                    if (actionOwner == exploitEffect.Target)
                                    {
                                        if (defense == Defense.AC || action.SavingThrow != null)
                                        {
                                            return new Bonus(2, BonusType.Status, "Intensify Vulnerability (Amulet)", true);
                                        }
                                    }
                                }

                                return null;
                            }
                        });
                    }
                }
                else
                {
                    intensifyVulnerabilityAction.RevertRequested = true;
                }
            };

            return intensifyVulnerabilityAction;
        }

        private static CombatAction CreateBellIntensifyVulnerabilityAction(Creature owner)
        {
            CombatAction intensifyVulnerabilityAction = CreateBaseIntensifyVulnerabilityAction(owner, ImplementIDs.Bell, $"When you successfully Strike the target of your Exploit Vulnerability, your bell implement plays a haunting tone and the creature takes a –2 status penalty on saves against your Ring Bell for 1 round, or a –3 status penalty on a critical hit.", Target.Self());
            intensifyVulnerabilityAction.WithExtraTrait(Trait.Auditory);
            intensifyVulnerabilityAction.WithExtraTrait(Trait.Emotion);
            intensifyVulnerabilityAction.WithExtraTrait(Trait.Mental);
            intensifyVulnerabilityAction.EffectOnChosenTargets += async (CombatAction combatAction, Creature self, ChosenTargets chosenTargets) =>
            {
                if (await ThaumaturgeUtilities.HeldImplementOrSwap(ImplementIDs.Bell, self, " to Intensify Vulnerability?"))
                {
                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                    if (exploitEffect != null)
                    {
                        Creature target = exploitEffect.Target;
                        self.AddQEffect(new QEffect("Intensify Vulnerability (Bell)", $"Successful Strikes against {target.Name} will give them a penalty to your Ring Bell action.")
                        {
                            ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn,
                            Illustration = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Bell),
                            Tag = target,
                            StateCheck = async (QEffect stateCheck) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect == null)
                                {
                                    stateCheck.ExpiresAt = ExpirationCondition.Immediately;
                                }
                                else if (exploitEffect.Target != stateCheck.Tag)
                                {
                                    stateCheck.Tag = exploitEffect.Target;
                                    stateCheck.Description = $"Successful Strikes against {target.Name} will give them a penalty to your Ring Bell action.";
                                }
                            },
                            AfterYouTakeActionAgainstTarget = async (QEffect afterActionToTarget, CombatAction action, Creature target, CheckResult result) =>
                            {
                                if (result >= CheckResult.Success && action.HasTrait(Trait.Strike))
                                {
                                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                    if (exploitEffect != null && target == exploitEffect.Target)
                                    {
                                        int bonusAmount = (result == CheckResult.CriticalSuccess) ? -3 : -2;
                                        target.AddQEffect(new QEffect("Intensify Vulnerability (Bell)", $"You take a {bonusAmount} status penality to your saving throws from {self.Name}'s Ring Bell action.")
                                        {
                                            ExpiresAt = ExpirationCondition.ExpiresAtStartOfSourcesTurn,
                                            Source = self,
                                            Illustration = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Bell),
                                            BonusToDefenses = (QEffect bonusToDefenses, CombatAction? action, Defense defense) =>
                                            {
                                                if (action != null && action.ActionId == ThaumaturgeActionIDs.RingBell && action.Owner == self)
                                                {
                                                    return new Bonus(bonusAmount, BonusType.Status, "Intensify Vulnerability (Bell)", false);
                                                }

                                                return null;
                                            }
                                        });
                                    }
                                }
                            }
                        });
                    }
                }
                else
                {
                    intensifyVulnerabilityAction.RevertRequested = true;
                }
            };

            return intensifyVulnerabilityAction;
        }

        private static CombatAction CreateChaliceIntensifyVulnerabilityAction(Creature owner)
        {
            CombatAction intensifyVulnerabilityAction = CreateBaseIntensifyVulnerabilityAction(owner, ImplementIDs.Chalice, $"When you successfully Strike the target of your Exploit Vulnerability, you increase the effect if someone Drinks from the Chalice before the end of that turn. Add an additional half your level to the temporary HP if the drinker sips, or add your level to the HP regained if the drinker drains the chalice. This effect isn't cumulative if you hit with more than one Strike.", Target.Self());
            intensifyVulnerabilityAction.EffectOnChosenTargets += async (CombatAction combatAction, Creature self, ChosenTargets chosenTargets) =>
            {
                if (await ThaumaturgeUtilities.HeldImplementOrSwap(ImplementIDs.Chalice, self, " to Intensify Vulnerability?"))
                {
                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                    if (exploitEffect != null)
                    {
                        Creature target = exploitEffect.Target;
                        self.AddQEffect(new QEffect("Intensify Vulnerability (Chalice)", $"Successful Strikes against {target.Name} improve both the Sip and Drain actions.")
                        {
                            ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn,
                            Illustration = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Chalice),
                            Tag = target,
                            StateCheck = async (QEffect stateCheck) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect == null)
                                {
                                    stateCheck.ExpiresAt = ExpirationCondition.Immediately;
                                }
                                else if (exploitEffect.Target != stateCheck.Tag)
                                {
                                    stateCheck.Tag = exploitEffect.Target;
                                    stateCheck.Description = $"Successful Strikes against {target.Name} improve both the Sip and Drain actions.";
                                }
                            },
                            AfterYouTakeActionAgainstTarget = async (QEffect afterActionToTarget, CombatAction action, Creature target, CheckResult result) =>
                            {
                                if (result >= CheckResult.Success && action.HasTrait(Trait.Strike))
                                {
                                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                    if (exploitEffect != null && target == exploitEffect.Target)
                                    {
                                        afterActionToTarget.Description = "Until the end of this turn,\n\n{b}Sip{/b} Add an additional {Blue}" + ((int)Math.Floor(owner.Level / 2.0)) + "{/Blue} to the temporary HP if the drinker sips\n{b}Drain{/b} Add {Blue}" + owner.Level + "{/Blue} to the HP regained if the drinker drains";
                                        afterActionToTarget.ExpiresAt = ExpirationCondition.ExpiresAtEndOfYourTurn;
                                        owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn)
                                        {
                                            Id = ThaumaturgeQEIDs.ChaliceIntensified
                                        });
                                    }
                                }
                            }
                        });
                    }
                }
                else
                {
                    intensifyVulnerabilityAction.RevertRequested = true;
                }
            };

            return intensifyVulnerabilityAction;
        }

        private static CombatAction CreateLanternIntensifyVulnerabilityAction(Creature owner)
        {
            CombatAction intensifyVulnerabilityAction = CreateBaseIntensifyVulnerabilityAction(owner, ImplementIDs.Lantern, $"Your Strikes against the target of your Exploit Vulnerability ignore Concealment.\n\nThe status bonuses from the lantern's initiate benefit increase to +2. The target of your Exploit Vulnerability takes a –2 status penalty to Deception checks and Stealth checks as long as it's within the lantern's light.", Target.Self());
            intensifyVulnerabilityAction.EffectOnChosenTargets += async (CombatAction combatAction, Creature self, ChosenTargets chosenTargets) =>
            {
                if (await ThaumaturgeUtilities.HeldImplementOrSwap(ImplementIDs.Lantern, self, " to Intensify Vulnerability?"))
                {
                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                    if (exploitEffect != null)
                    {
                        Creature target = exploitEffect.Target;
                        self.AddQEffect(new QEffect("Intensify Vulnerability (Lantern)", $"Your Strikes against {target.Name} ignore Concealment.\nImproved Searching\n{target.Name} takes a –2 status penalty to Deception checks and Stealth checks in the lantern's light.")
                        {
                            Id = ThaumaturgeQEIDs.LanternIntensified,
                            ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn,
                            Illustration = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Lantern),
                            Tag = target,
                            StateCheck = async (QEffect stateCheck) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect == null)
                                {
                                    stateCheck.ExpiresAt = ExpirationCondition.Immediately;
                                }
                                else if (exploitEffect.Target != stateCheck.Tag)
                                {
                                    stateCheck.Tag = exploitEffect.Target;
                                    stateCheck.Description = $"Your Strikes against {exploitEffect.Target.Name} ignore Concealment.\nImproved Searching\n{exploitEffect.Target.Name} takes a –2 status penalty to Deception checks and Stealth checks in the lantern's light.";
                                }
                            },
                            YouBeginAction = async (QEffect startAction, CombatAction action) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (action.HasTrait(Trait.Strike) && !action.HasTrait(Trait.UnaffectedByConcealment) && exploitEffect != null && action.ChosenTargets.ChosenCreature != null && action.ChosenTargets.ChosenCreature == exploitEffect.Target)
                                {
                                    action.WithExtraTrait(Trait.UnaffectedByConcealment);
                                    action.WithExtraTrait(ThaumaturgeTraits.TemporaryUnaffectedByConcealment);
                                }
                            },
                            AfterYouTakeAction = async (QEffect afterAction, CombatAction action) =>
                            {
                                if (action.HasTrait(ThaumaturgeTraits.TemporaryUnaffectedByConcealment))
                                {
                                    action.Traits.Remove(ThaumaturgeTraits.TemporaryUnaffectedByConcealment);
                                    action.Traits.Remove(Trait.UnaffectedByConcealment);
                                }
                            }
                        });
                        int lightDistance = (owner.HasFeat(ThaumaturgeFeatNames.LanternAdept)) ? 6 : 4;
                        target.AddQEffect(new QEffect("Intensify Vulnerability (Lantern)", "–2 status penalty to Deception checks and Stealth checks within the lantern's light.")
                        {
                            ExpiresAt = ExpirationCondition.ExpiresAtStartOfSourcesTurn,
                            Source = owner,
                            BonusToSkillChecks = (Skill skill, CombatAction action, Creature? defender) =>
                            {
                                if ((skill == Skill.Deception || skill == Skill.Stealth) &&action.Owner.DistanceTo(owner) <= lightDistance && action.Owner.HasLineOfEffectTo(owner) < CoverKind.Blocked)
                                {
                                    return new Bonus(-2, BonusType.Status, "Intensify Vulnerability (Lantern)", false);
                                }

                                return null;
                            }
                        });
                    }
                }
                else
                {
                    intensifyVulnerabilityAction.RevertRequested = true;
                }
            };

            return intensifyVulnerabilityAction;
        }

        private static CombatAction CreateMirrorIntensifyVulnerabilityAction(Creature owner)
        {
            CombatAction intensifyVulnerabilityAction = CreateBaseIntensifyVulnerabilityAction(owner, ImplementIDs.Mirror, $"You become concealed to the target of your Exploit Vulnerability.", Target.Self());
            intensifyVulnerabilityAction.EffectOnChosenTargets += async (CombatAction combatAction, Creature self, ChosenTargets chosenTargets) =>
            {
                if (await ThaumaturgeUtilities.HeldImplementOrSwap(ImplementIDs.Mirror, self, " to Intensify Vulnerability?"))
                {
                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                    if (exploitEffect != null)
                    {
                        string tempEffectName = "TEMP MIRROR CONCEALMENT";
                        Creature target = exploitEffect.Target;
                        self.AddQEffect(new QEffect("Intensify Vulnerability (Mirror)", $"You are concealed from {target.Name}")
                        {
                            ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn,
                            Illustration = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Mirror),
                            Tag = target,
                            StateCheck = async (QEffect stateCheck) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect == null)
                                {
                                    stateCheck.ExpiresAt = ExpirationCondition.Immediately;
                                }
                                else if (exploitEffect.Target != stateCheck.Tag)
                                {
                                    stateCheck.Tag = exploitEffect.Target;
                                    stateCheck.Description = $"You are concealed from {target.Name}";
                                }
                            },
                            YouAreTargeted = async (QEffect beforeTargeted, CombatAction action) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect != null && action.Owner == exploitEffect.Target)
                                {
                                    owner.AddQEffect(new QEffect()
                                    {
                                        Name = tempEffectName,
                                        ThisCreatureCannotBeMoreVisibleThan = DetectionStrength.Concealed
                                    });
                                }
                            },
                            AfterYouAreTargeted = async (QEffect afterTargeted, CombatAction action) =>
                            {
                                owner.RemoveAllQEffects(qe => qe.Name == tempEffectName);
                            }
                        });
                    }
                }
                else
                {
                    intensifyVulnerabilityAction.RevertRequested = true;
                }
            };

            return intensifyVulnerabilityAction;
        }

        private static CombatAction CreateRegaliaIntensifyVulnerabilityAction(Creature owner)
        {
            CombatAction intensifyVulnerabilityAction = CreateBaseIntensifyVulnerabilityAction(owner, ImplementIDs.Regalia, $"When you successfully Strike the target of your Exploit Vulnerability, choose an ally that you can see. That ally gains a +1 circumstance bonus to its attack rolls against the creature until the beginning of your next turn. If the attack roll was a critical hit, the circumstance bonus increases to +2.", Target.Self());
            intensifyVulnerabilityAction.EffectOnChosenTargets += async (CombatAction combatAction, Creature self, ChosenTargets chosenTargets) =>
            {
                if (await ThaumaturgeUtilities.HeldImplementOrSwap(ImplementIDs.Regalia, self, " to Intensify Vulnerability?"))
                {
                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                    if (exploitEffect != null)
                    {
                        Creature target = exploitEffect.Target;
                        self.AddQEffect(new QEffect("Intensify Vulnerability (Regalia)", $"Successful Strikes against {target.Name} let an ally gain a bonus.")
                        {
                            ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn,
                            Illustration = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Regalia),
                            Tag = target,
                            StateCheck = async (QEffect stateCheck) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect == null)
                                {
                                    stateCheck.ExpiresAt = ExpirationCondition.Immediately;
                                }
                                else if (exploitEffect.Target != stateCheck.Tag)
                                {
                                    stateCheck.Tag = exploitEffect.Target;
                                    stateCheck.Description = $"Successful Strikes against {target.Name} let an ally gain a bonus.";
                                }
                            },
                            AfterYouTakeActionAgainstTarget = async (QEffect afterActionToTarget, CombatAction action, Creature target, CheckResult result) =>
                            {
                                if (result >= CheckResult.Success && action.HasTrait(Trait.Strike))
                                {
                                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                    if (exploitEffect != null && target == exploitEffect.Target)
                                    {
                                        int bonusAmount = (result == CheckResult.CriticalSuccess) ? 2 : 1;

                                        List<Option> possibilities = new List<Option>();
                                        foreach (Creature ally in owner.Battle.AllCreatures.Where(creature => owner != creature && owner.OwningFaction == creature.OwningFaction && owner.HasLineOfEffectTo(creature) < CoverKind.Blocked))
                                        {
                                            possibilities.Add(Option.ChooseCreature("Intensify Vulnerability (Regalia)", ally, async () =>
                                            {
                                                ally.AddQEffect(new QEffect("Intensify Vulnerability (Regalia)", $"+{bonusAmount} circumstance bonus to attack rolls against {exploitEffect.Target}")
                                                {
                                                    Illustration = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Regalia),
                                                    ExpiresAt = ExpirationCondition.ExpiresAtStartOfSourcesTurn,
                                                    Source = owner,
                                                    BonusToAttackRolls = (QEffect bonusToAttackRolls, CombatAction action, Creature? defender) =>
                                                    {
                                                        if (defender == exploitEffect.Target)
                                                        {
                                                            return new Bonus(bonusAmount, BonusType.Circumstance, "Intensify Vulnerability (Regalia)", true);
                                                        }

                                                        return null;
                                                    }
                                                });
                                            }, noConfirmation: true));
                                        }

                                        // Creates the possibilites and prompts for user selection
                                        if (possibilities.Count > 0)
                                        {
                                            Option chosenOption;
                                            if (possibilities.Count >= 2)
                                            {
                                                var requestResult = await owner.Battle.SendRequest(new AdvancedRequest(owner, $"Choose an ally to gain a +{bonusAmount} circumstance bonus to attack rolls against {exploitEffect.Target}.", possibilities)
                                                {
                                                    TopBarText = "Choose an ally.",
                                                    TopBarIcon = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Regalia)
                                                });
                                                chosenOption = requestResult.ChosenOption;
                                            }
                                            else
                                            {
                                                chosenOption = possibilities[0];
                                            }
                                            await chosenOption.Action();
                                        }
                                    }
                                }
                            }
                        });
                    }
                }
                else
                {
                    intensifyVulnerabilityAction.RevertRequested = true;
                }
            };

            return intensifyVulnerabilityAction;
        }

        private static CombatAction CreateTomeIntensifyVulnerabilityAction(Creature owner)
        {
            CombatAction intensifyVulnerabilityAction = CreateBaseIntensifyVulnerabilityAction(owner, ImplementIDs.Tome, $"Roll a d20 and set the result aside. Until the start of your next turn, you can use the d20 result you set aside for an attack roll to Strike the target of your Exploit Vulnerability, instead of rolling a new d20; this is a fortune effect.", Target.Self());
            intensifyVulnerabilityAction.WithExtraTrait(Trait.Fortune);
            intensifyVulnerabilityAction.EffectOnChosenTargets += async (CombatAction combatAction, Creature self, ChosenTargets chosenTargets) =>
            {
                if (await ThaumaturgeUtilities.HeldImplementOrSwap(ImplementIDs.Tome, self, " to Intensify Vulnerability?"))
                {
                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                    if (exploitEffect != null)
                    {
                        Creature target = exploitEffect.Target;
                        int rollResult = R.NextD20();
                        string tempTargetEffectName = "TEMP TOME ROLL SWAP";
                        owner.Battle.Log(owner + "'s can use a " + rollResult + " instead of rolling for a Strike's attack roll against the target of their Exploit Vulnerability.");
                        QEffect tomeIntensifyEffect = new QEffect("Intensify Vulnerability (Tome)", "{Blue}" + rollResult + "{/Blue} - You make a Strike attack roll a {Blue}" + rollResult + "{/Blue} against " + target.Name + " instead of rolling, until the end of your turn.")
                        {
                            ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn,
                            Illustration = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Tome),
                            Tag = target,
                            StateCheck = async (QEffect stateCheck) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect == null)
                                {
                                    stateCheck.ExpiresAt = ExpirationCondition.Immediately;
                                }
                                else if (exploitEffect.Target != stateCheck.Tag)
                                {
                                    stateCheck.Tag = exploitEffect.Target;
                                    stateCheck.Description = "{Blue}" + rollResult + "{/Blue} - You make a Strike attack roll a {Blue}" + rollResult + "{/Blue} against " + target.Name + " instead of rolling, until the end of your turn.";
                                }
                            },
                            YouBeginAction = async (QEffect startAction, CombatAction action) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect != null && action.ChosenTargets.ChosenCreature != null && action.ChosenTargets.ChosenCreature == exploitEffect.Target && action.HasTrait(Trait.Strike))
                                {
                                    if (await owner.AskForConfirmation(ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Tome), "Use a {Blue}" + rollResult + "{/Blue} for your attack roll instead of rolling?", "Yes", "No"))
                                    {
                                        action.Traits.Add(Trait.Fortune);
                                        exploitEffect.Target.AddQEffect(new QEffect(tempTargetEffectName, "The next Strike made against you this turn will use " + rollResult + " as the d20 result.")
                                        {
                                            Source = owner,
                                            Id = QEffectId.Stratagem,
                                            Value = rollResult
                                        });
                                        startAction.ExpiresAt = ExpirationCondition.Immediately;
                                    }
                                }
                            },
                            WhenExpires = (QEffect whenExpires) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect != null)
                                {
                                    exploitEffect.Target.RemoveAllQEffects(qe => qe.Name == tempTargetEffectName);
                                }
                                else
                                {
                                    foreach (Creature creature in owner.Battle.AllCreatures.Where(creature => creature.QEffects.Any(qe => qe.Name == tempTargetEffectName)))
                                    {
                                        creature.RemoveAllQEffects(qe => qe.Name == tempTargetEffectName);
                                    }
                                }
                            }
                        };
                        exploitEffect.WhenExpires += (QEffect whenExpires) =>
                        {
                            exploitEffect.Target.RemoveAllQEffects(qe => qe.Name == tempTargetEffectName);
                        };
                        self.AddQEffect(tomeIntensifyEffect);
                    }
                }
                else
                {
                    intensifyVulnerabilityAction.RevertRequested = true;
                }
            };

            return intensifyVulnerabilityAction;
        }

        private static CombatAction CreateWandIntensifyVulnerabilityAction(Creature owner)
        {
            CombatAction intensifyVulnerabilityAction = CreateBaseIntensifyVulnerabilityAction(owner, ImplementIDs.Wand, "When you Fling Magic to damage the target of your Exploit Vulnerability, you deal {Blue}" + (1 + ((int)Math.Ceiling(owner.Level / 2.0))) + "{/Blue} additional damage.", Target.Self());
            intensifyVulnerabilityAction.EffectOnChosenTargets += async (CombatAction combatAction, Creature self, ChosenTargets chosenTargets) =>
            {
                if (await ThaumaturgeUtilities.HeldImplementOrSwap(ImplementIDs.Wand, self, " to Intensify Vulnerability?"))
                {
                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                    if (exploitEffect != null)
                    {
                        Creature target = exploitEffect.Target;
                        self.AddQEffect(new QEffect("Intensify Vulnerability (Wand)", "Fling Magic against " + target.Name + " deals an additional {Blue}" + (1 + ((int)Math.Ceiling(owner.Level / 2.0))) + "{/Blue} damage.")
                        {
                            ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn,
                            Illustration = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Wand),
                            Tag = target,
                            Id = ThaumaturgeQEIDs.WandIntensified,
                            StateCheck = async (QEffect stateCheck) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect == null)
                                {
                                    stateCheck.ExpiresAt = ExpirationCondition.Immediately;
                                }
                                else if (exploitEffect.Target != stateCheck.Tag)
                                {
                                    stateCheck.Tag = exploitEffect.Target;
                                    stateCheck.Description = "Fling Magic against " + target.Name + " deals an additional {Blue}" + (1 + ((int)Math.Ceiling(owner.Level / 2.0))) + "{/Blue} damage.";
                                }
                            }
                        });
                    }
                }
                else
                {
                    intensifyVulnerabilityAction.RevertRequested = true;
                }
            };

            return intensifyVulnerabilityAction;
        }

        private static CombatAction CreateWeaponIntensifyVulnerabilityAction(Creature owner)
        {
            CombatAction intensifyVulnerabilityAction = CreateBaseIntensifyVulnerabilityAction(owner, ImplementIDs.Weapon, "You gain a +2 status bonus to attack rolls against the target of your Exploit Vulnerability.", Target.Self());
            intensifyVulnerabilityAction.EffectOnChosenTargets += async (CombatAction combatAction, Creature self, ChosenTargets chosenTargets) =>
            {
                if (await ThaumaturgeUtilities.HeldImplementOrSwap(ImplementIDs.Weapon, self, " to Intensify Vulnerability?"))
                {
                    ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                    if (exploitEffect != null)
                    {
                        Creature target = exploitEffect.Target;
                        self.AddQEffect(new QEffect("Intensify Vulnerability (Weapon)", $"+2 status bonus to attack rolls against {target.Name}")
                        {
                            ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn,
                            Illustration = ThaumaturgeModdedIllustrations.GetIllustration(ImplementIDs.Weapon),
                            Tag = target,
                            Id = ThaumaturgeQEIDs.WeaponIntensified,
                            StateCheck = async (QEffect stateCheck) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect == null)
                                {
                                    stateCheck.ExpiresAt = ExpirationCondition.Immediately;
                                }
                                else if (exploitEffect.Target != stateCheck.Tag)
                                {
                                    stateCheck.Tag = exploitEffect.Target;
                                    stateCheck.Description = $"+2 status bonus to attack rolls against {exploitEffect.Target.Name}";
                                }
                            },
                            BonusToAttackRolls = (QEffect bonusToAttackRolls, CombatAction action, Creature? defender) =>
                            {
                                ExploitEffect? exploitEffect = (ExploitEffect?)self.QEffects.FirstOrDefault(qe => qe is ExploitEffect);
                                if (exploitEffect != null && defender == exploitEffect.Target)
                                {
                                    return new Bonus(2, BonusType.Status, "Intensify Vulnerability (Weapon)", true);
                                }

                                return null;
                            }
                        });
                    }
                }
                else
                {
                    intensifyVulnerabilityAction.RevertRequested = true;
                }
            };

            return intensifyVulnerabilityAction;
        }
    }
}
