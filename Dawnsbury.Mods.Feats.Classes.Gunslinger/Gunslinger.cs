using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Transactions;
using Dawnsbury.Audio;
using Dawnsbury.Auxiliary;
using Dawnsbury.Campaign.Encounters;
using Dawnsbury.Core;
using Dawnsbury.Core.Animations;
using Dawnsbury.Core.CharacterBuilder;
using Dawnsbury.Core.CharacterBuilder.AbilityScores;
using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Core.CharacterBuilder.Feats.Features;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.Common;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb.Archetypes;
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
using Dawnsbury.Core.Mechanics.Rules;
using Dawnsbury.Core.Mechanics.Targeting;
using Dawnsbury.Core.Mechanics.Targeting.TargetingRequirements;
using Dawnsbury.Core.Mechanics.Targeting.Targets;
using Dawnsbury.Core.Mechanics.Treasure;
using Dawnsbury.Core.Possibilities;
using Dawnsbury.Core.Roller;
using Dawnsbury.Core.StatBlocks.Monsters.L15;
using Dawnsbury.Core.Tiles;
using Dawnsbury.Display;
using Dawnsbury.Display.Illustrations;
using Dawnsbury.Display.Text;
using Dawnsbury.IO;
using Dawnsbury.Modding;
using Dawnsbury.Mods.Feats.Classes.Gunslinger.Enums;
using Dawnsbury.Mods.Feats.Classes.Gunslinger.RegisteredComponents;
using Dawnsbury.Mods.Feats.Classes.Gunslinger.Ways;
using Dawnsbury.Mods.Items.Firearms;
using Dawnsbury.Mods.Items.Firearms.RegisteredComponents;
using Dawnsbury.Mods.Items.Firearms.Utilities;
using Microsoft.Xna.Framework;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb.BarbarianFeatsDb.AnimalInstinctFeat;
using static Dawnsbury.Core.Mechanics.Core.CalculatedNumber;

namespace Dawnsbury.Mods.Feats.Classes.Gunslinger
{
    /// <summary>
    /// The Gunslinger class
    /// TODO WHERE PR MERGED:
    /// - Remove Reflection
    /// - Use StrikeModifers4
    /// - Use Trait.Firearm
    /// </summary>
    public static class Gunslinger
    {
        /// <summary>
        /// The description text for what miss fire does
        /// </summary>
        private static string misfireDescriptionText = "{i}(A misfire will cause your firearm to jam requiring an interact action before use again, and any attack during the misfire will be a Critical Failure.){/i}";

        /// <summary>
        /// Creates the Gunslinger Feats
        /// </summary>
        /// <returns>The Enumerable of Gunslinger Feats</returns>
        public static IEnumerable<Feat> CreateGunslingerFeats()
        {
            // Creates each of the different Gunslinger Ways
            GunslingerWay wayOfTheDrifter = new GunslingerWay(GunslingerWayID.Drifter);
            GunslingerWay wayOfThePistolero = new GunslingerWay(GunslingerWayID.Pistolero);
            GunslingerWay wayOfTheSniper = new GunslingerWay(GunslingerWayID.Sniper);
            GunslingerWay wayOfTheVanguard = new GunslingerWay(GunslingerWayID.Vanguard);

            //// TODO
            ////Feat wayOfTheTriggerbrandFeat = new Feat(WayOfTheTriggerbrandFeatName, "You prefer firearms that work well as weapons in both melee and ranged combat, particularly those that allow you to exercise a bit of style and flair. You might be a survivor who cobbled your weapon together from the City of Smog's street scrap or a noble wielder of a master smith's bespoke commission for duels among Alkenstar's elite.",
            ////"You gain the {i}Slinger's Reload, Initial Deed, and Way Skill{/i} below:\n\n" +
            ////"{b}Slinger's Reload{/b} Touch and Go {icon:Action}\n{b}Requirements{/b} You're wielding a combination weapon.\n\nYou can Step toward an enemy, you can Interact to change your weapon between melee or ranged modes, and you then Interact to reload.\n\n" +
            ////"{b}Initial Deed{/b} Spring the Trap {icon:FreeAction}\n{b}Trigger{/b} You roll initiative\nYou choose which mode your combination weapon is set to. On your first turn, your movement and ranged attacks don't trigger reactions.\n\n" +
            ////"{b}Way Skill{/b} Thievery\nYou become trained in Thievery.", new List<Trait>(), null);

            // An additional character sheet selection for Stealth being rolled for initative
            yield return new Feat(GunslingerFeatNames.GunslingerSniperStealthInitiative, "You keep hidden or at a distance, staying out of the fray and bringing unseen death to your foes.", "You roll Stealth as initiative, you deal 1d6 percision damage with your first strike from a firearm or crossbow on your first turn.\n\nYou can begin hidden to creatures who rolled lower than you in initiative if you have standard cover or greater to them.", [], null);

            // An additional character sheet selection for Perception being rolled for initative
            yield return new Feat(GunslingerFeatNames.GunslingerSniperPerceptionInitiative, "You stay alert and ready for a fight.", "You will roll perception as initiative as normal, and will gain no other benefits from One Shot, One Kill.", [], null);

            yield return new Feat(GunslingerFeatNames.AdvancedShooterFirearm, "You've dedicated your training to the most complex and weird firearms.", "You gain proficiency with all advanced firearms as if they were martial firearms.", [], null)
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.Proficiencies.Autoupgrade([Trait.Martial], [Trait.Advanced, Trait.Firearm]);
                });

            yield return new Feat(GunslingerFeatNames.AdvancedShooterCrossbow, "You've dedicated your training to the most complex and weird crossbow.", " You gain proficiency with all advanced crossbows as if they were martial crossbows.", [], null)
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.Proficiencies.Autoupgrade([Trait.Martial], [Trait.Advanced, Trait.Crossbow]);
                });

            yield return new Feat(GunslingerFeatNames.PistoleroDedicationDeception, "The way of the Pistolero.", "You become trained in Deception.", [GunslingerTraits.PistoleroSkillChoice], null)
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.TrainInThisOrSubstitute(Skill.Deception);
                });

            yield return new Feat(GunslingerFeatNames.PistoleroDedicationIntimidation, "The way of the Pistolero.", "You become trained in Intimidation.", [GunslingerTraits.PistoleroSkillChoice], null)
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.TrainInThisOrSubstitute(Skill.Intimidation);
                });

            // Creates and adds the logic for the Singular Expertise class feature
            Feat singularExpertiseFeat = new Feat(GunslingerFeatNames.SingularExpertise, "You have particular expertise with guns and crossbows that grants you greater proficiency with them and the ability to deal more damage.", "You gain a +1 circumstance bonus to damage rolls with firearms and crossbows.", [], null);
            AddSingularExpertiseLogic(singularExpertiseFeat);
            yield return singularExpertiseFeat;

            // Creates the class selection feat for the Gunslinger
            yield return new ClassSelectionFeat(GunslingerFeatNames.GunslingerClass, "While some fear projectile weapons, you savor the searing flash, wild kick, and cloying smoke that accompanies a gunshot, or snap of the cable and telltale thunk of your crossbow just before your bolt finds purchase. Ready to draw a bead on an enemy at every turn, you rely on your reflexes, steady hand, and knowledge of your weapons to riddle your foes with holes.",
                GunslingerTraits.Gunslinger, new EnforcedAbilityBoost(Ability.Dexterity), 8,
                [Trait.Will, Trait.Unarmed, Trait.Simple, Trait.Martial,Trait.UnarmoredDefense, Trait.LightArmor, Trait.MediumArmor, GunslingerTraits.DummyAdvancedProf],
                [Trait.Perception, Trait.Fortitude, Trait.Reflex, GunslingerTraits.DummySimpleAndMartialProf],
                3,
                "{b}1. Gunslinger's Way{/b} All gunslingers have a particular way they follow, a combination of philosophy and combat style that defines both how they fight and the weapons they excel with. At 1st level, your way grants you an initial deed, a unique reload action called a slinger's reload, and proficiency with a particular skill. You also gain advanced and greater deeds at later levels, as well as access to way-specific feats.\n\n" +
                "{b}2. Singular Expertise{/b} You have particular expertise with guns and crossbows that grants you greater proficiency with them and the ability to deal more damage. You gain a +1 circumstance bonus to damage rolls with firearms and crossbows.\r\n\r\nThis intense focus on firearms and crossbows prevents you from reaching the same heights with other weapons. Your proficiency with unarmed attacks and with weapons other than firearms and crossbows can't be higher than trained, even if you gain an ability that would increase your proficiency in one or more other weapons to match your highest weapon proficiency (such as the weapon expertise feats many ancestries have). If you have gunslinger weapon mastery, the limit is expert, and if you have gunslinging legend, the limit is master.\n\n" +
                "{b}3. Gunslinger Feat{/b}",
                new List<Feat>() { wayOfTheDrifter.Feat, wayOfThePistolero.Feat, wayOfTheSniper.Feat, wayOfTheVanguard.Feat })
                .WithEffectiveClassFeatures(features => features
                    .AddFeature(3, WellKnownClassFeature.ExpertInWill)
                    .AddFeature(5, "Gunslinger weapon master", "Your proficiency rank increases to master with simple and martial firearms and crossbows. Your proficiency rank for advanced firearms and crossbows, simple weapons, martial weapons, and unarmed attacks increases to expert. You gain access to the critical specialization effects for firearms and crossbows.")
                    .AddFeature(7, WellKnownClassFeature.ExpertInPerception)
                    .AddFeature(7, WellKnownClassFeature.WeaponSpecialization)
                    .AddFeature(9, WellKnownClassFeature.ExpertInClassDC)
                    .AddFeature(9, "advanced deed", "You've learned a powerful new technique of your chosen way. You gain the advanced deed ability of the way you chose at 1st level.")
                    .AddFeature(11, "blast dodger", "Your proficiency rank for Reflex saves increases to master. When you roll a success on a Reflex save, you get a critical success instead.")
                    .AddFeature(13, WellKnownClassFeature.ExpertInUnarmoredDefenseAndLightArmorAndMediumArmor)
                    .AddFeature(13, "Gunslinging legend", "our proficiency rank increases to legendary with simple and martial firearms and crossbows and to master with advanced firearms and crossbows. Your proficiency rank for simple weapons, martial weapons, and unarmed attacks increases to master.")
                    .AddFeature(15, "greater deed", "You gain the greater deed ability of the way you chose at 1st level.")
                    .AddFeature(15, WellKnownClassFeature.GreaterWeaponSpecialization)
                )
                .WithOnSheet(delegate (CalculatedCharacterSheetValues sheet)
                {
                    // Base Prof
                    sheet.Proficiencies.Set([Trait.Firearm, Trait.Simple], Proficiency.Expert);
                    sheet.Proficiencies.Set([Trait.Firearm, Trait.Martial], Proficiency.Expert);
                    sheet.Proficiencies.Set([Trait.Firearm, Trait.Advanced], Proficiency.Trained);
                    sheet.Proficiencies.Set([Trait.Crossbow, Trait.Simple], Proficiency.Expert);
                    sheet.Proficiencies.Set([Trait.Crossbow, Trait.Martial], Proficiency.Expert);
                    sheet.Proficiencies.Set([Trait.Crossbow, Trait.Advanced], Proficiency.Trained);

                    // Adds the Singular Expertise base class feature, adds a Level 1 Gunslinger feat selection, and adds the Will Expert profeciency at level 3
                    sheet.AddFeat(singularExpertiseFeat, null);
                    sheet.AddSelectionOption(new SingleFeatSelectionOption("1stGunslingerFeat", "Gunslinger feat", 1, (Feat ft) => ft.HasTrait(GunslingerTraits.Gunslinger)));
                    sheet.AddAtLevel(5, delegate (CalculatedCharacterSheetValues values)
                    {
                        // Upgraded Prof
                        sheet.Proficiencies.Set([Trait.Firearm, Trait.Simple], Proficiency.Master);
                        sheet.Proficiencies.Set([Trait.Firearm, Trait.Martial], Proficiency.Master);
                        sheet.Proficiencies.Set([Trait.Firearm, Trait.Advanced], Proficiency.Expert);
                        sheet.Proficiencies.Set([Trait.Crossbow, Trait.Simple], Proficiency.Master);
                        sheet.Proficiencies.Set([Trait.Crossbow, Trait.Martial], Proficiency.Master);
                        sheet.Proficiencies.Set([Trait.Crossbow, Trait.Advanced], Proficiency.Expert);

                        values.SetProficiency(Trait.Unarmed, Proficiency.Expert);
                        values.SetProficiency(Trait.Simple, Proficiency.Expert);
                        values.SetProficiency(Trait.Martial, Proficiency.Expert);
                    });
                    sheet.AddAtLevel(7, delegate (CalculatedCharacterSheetValues values)
                    {
                        values.SetProficiency(Trait.Perception, Proficiency.Master);
                    });
                    sheet.AddAtLevel(9, delegate (CalculatedCharacterSheetValues values)
                    {
                        values.SetProficiency(GunslingerTraits.Gunslinger, Proficiency.Expert);
                    });
                    sheet.AddAtLevel(11, delegate (CalculatedCharacterSheetValues values)
                    {
                        values.SetProficiency(Trait.Reflex, Proficiency.Master);
                    });
                    sheet.AddAtLevel(13, delegate (CalculatedCharacterSheetValues values)
                    {
                        // Upgraded Prof
                        sheet.Proficiencies.Set([Trait.Firearm, Trait.Simple], Proficiency.Legendary);
                        sheet.Proficiencies.Set([Trait.Firearm, Trait.Martial], Proficiency.Legendary);
                        sheet.Proficiencies.Set([Trait.Firearm, Trait.Advanced], Proficiency.Master);
                        sheet.Proficiencies.Set([Trait.Crossbow, Trait.Simple], Proficiency.Legendary);
                        sheet.Proficiencies.Set([Trait.Crossbow, Trait.Martial], Proficiency.Legendary);
                        sheet.Proficiencies.Set([Trait.Crossbow, Trait.Advanced], Proficiency.Master);

                        values.SetProficiency(Trait.Unarmed, Proficiency.Master);
                        values.SetProficiency(Trait.Simple, Proficiency.Master);
                        values.SetProficiency(Trait.Martial, Proficiency.Master);
                    });
                })
                .WithOnCreature((creature) =>
                {
                    if (creature.Level >= 5)
                    {
                        creature.AddQEffect(new QEffect("Weapon Mastery", "Your firearm and crossbow attacks trigger {tooltip:criteffect}critical specialization effects{/}.")
                        {
                            YouHaveCriticalSpecialization = (QEffect specialization, Item item, CombatAction action, Creature defender) =>
                            {
                                return item.HasTrait(Trait.Firearm) || item.HasTrait(Trait.Crossbow);
                            }
                        });
                    }
                    if (creature.Level >= 11)
                    {
                        creature.AddQEffect(new QEffect("Blast Dodger", "When you roll a success on a Reflex save, you get a critical success instead.")
                        {
                            AdjustSavingThrowCheckResult = (QEffect savingThrowAdjust, Defense defense, CombatAction action, CheckResult result) =>
                            {
                                if (defense == Defense.Reflex && result == CheckResult.Success)
                                {
                                    return CheckResult.CriticalSuccess;
                                }

                                return result;
                            }
                        });
                    }
                });

            // Level 1 Class Feats
            TrueFeat coatedMunitionsFeat = new TrueFeat(GunslingerFeatNames.CoatedMunitions, 1, "You coat your munitions with mysterious alchemical mixed liquids you keep in small vials.", "{b}Requirements{/b} You're wielding a loaded firearm or crossbow.\n\nUntil the end of your turn, your next attack deals an addtional 1 persistent damage and 1 spalsh damage of your choice between acid, cold, electricity, fire or poison.", [GunslingerTraits.Gunslinger, Trait.Homebrew], null);
            coatedMunitionsFeat.WithActionCost(1);
            AddCoatedMunitionsLogic(coatedMunitionsFeat);
            yield return coatedMunitionsFeat;

            // Creates and adds the logic for the Cover Fire class feat
            TrueFeat coverFireFeat = new TrueFeat(GunslingerFeatNames.CoverFire, 1, "You lay down suppressive fire to protect allies by forcing foes to take cover from your wild attacks.", "{b}Frequency{/b} once per round\n\n{b}Requirements{/b} You're wielding a loaded firearm or crossbow.\n\nMake a firearm or crossbow Strike; the target must decide before you roll your attack whether it will duck out of the way.\n\nIf the target ducks, it gains a +2 circumstance bonus to AC against your attack, or a +4 circumstance bonus to AC if it has cover. It also takes a –2 circumstance penalty to ranged attack rolls until the end of its next turn.\n\nIf the target chooses not to duck, you gain a +1 circumstance bonus to your attack roll for that Strike.", [GunslingerTraits.Gunslinger]).WithActionCost(1);
            AddCoverFireLogic(coverFireFeat);
            yield return coverFireFeat;

            // Creates and adds the logic for the Crossbow Crackshot class feat
            TrueFeat crossbowCrackShotFeat = new TrueFeat(GunslingerFeatNames.CrossbowCrackShot, 1, "You're exceptionally skilled with the crossbow.", "The first time each round that you Interact to reload a crossbow you are wielding, including Interact actions as part of your slinger's reload and similar effects, you increase the range increment for your next Strike with that weapon by 10 feet and deal 1 additional precision damage per weapon damage die with that Strike.\n\nIf your crossbow has the backstabber trait and you are attacking an off-guard target, backstabber deals 2 additional precision damage per weapon damage die instead of its normal effects.", [GunslingerTraits.Gunslinger]);
            AddCrossbowCrackShotLogic(crossbowCrackShotFeat);
            yield return crossbowCrackShotFeat;

            // Creates and adds the logic for the Hit the Dirt class feat
            TrueFeat hitTheDirtFeat = new TrueFeat(GunslingerFeatNames.HitTheDirt, 1, "You fling yourself out of harm's way.", "{b}Trigger{/b} A creature you can see attempts a ranged Strike against you.\n\nYou Leap. Your movement gives you a +2 circumstance bonus to AC against the triggering attack. Regardless of whether or not the triggering attack hits, you land prone after completing your Leap.", [GunslingerTraits.Gunslinger]).WithActionCost(-2);
            AddHitTheDirtLogic(hitTheDirtFeat);
            yield return hitTheDirtFeat;

            // Creates and adds the logic for the Sword and Pistol class feat
            TrueFeat swordAndPistolFeat = new TrueFeat(GunslingerFeatNames.SwordAndPistol, 1, "You're comfortable wielding a firearm or crossbow in one hand and a melee weapon in the other, combining melee attacks with shots from the firearm.", "When you make a successful ranged Strike against an enemy within your reach with your one-handed firearm or one-handed crossbow, that enemy is flat-footed against your next melee attack with a one-handed melee weapon.\n\nWhen you make a successful melee Strike against an enemy with your one-handed melee weapon, the next ranged Strike you make against that enemy with a one-handed firearm or one-handed crossbow doesn't trigger reactions that would trigger on a ranged attack, such as Attack of Opportunity. Either of these benefits is lost if not used by the end of your next turn.", [GunslingerTraits.Gunslinger]);
            AddSwordAndPistolLogic(swordAndPistolFeat);
            yield return swordAndPistolFeat;

            // Level 2 Class Feats
            // Creates and adds the logic for the Defensive Armaments class feat
            TrueFeat defensiveAramentsFeat = new TrueFeat(GunslingerFeatNames.DefensiveArmaments, 2, "You use bulky firearms or crossbows to shield your body from your foes' attacks.", "Any two-handed firearms and two-handed crossbows you wield gain the parry trait. If an appropriate weapon already has the parry trait, increase the circumstance bonus to AC it grants when used to parry from +1 to +2.", [GunslingerTraits.Gunslinger]);
            AddDefensiveAramentsLogic(defensiveAramentsFeat);
            yield return defensiveAramentsFeat;

            // Creates and adds the logic for the Fake Out class feat
            TrueFeat fakeOutFeat = new TrueFeat(GunslingerFeatNames.FakeOut, 2, "With a skilled flourish of your weapon, you force an enemy to acknowledge you as a threat.", "{b}Trigger{/b} An ally is about to use an attack action, targeting a creature within your weapon's first range increment.\n\n{b}Requirements{/b} You're wielding a loaded firearm or crossbow.\n\nMake an attack roll to Aid the triggering attack. If you dealt damage to that enemy since the start of your last turn, you gain a +1 circumstance bonus to this roll.\n\n{i}Aid{/i}\n\n{b}Critical Success{/b} Your ally a +2 circumstance bonus\n{b}Success{/b} Your ally a +1 circumstance bonus\n{b}Critical Failure{/b} Your ally a -1 circumstance penalty\n", [GunslingerTraits.Gunslinger, Trait.Visual]).WithActionCost(-2);
            AddFakeOutLogic(fakeOutFeat);
            yield return fakeOutFeat;

            // Creates and adds the logic for the Pistol Twirl class feat
            TrueFeat pistolTwirlFeat = new TrueFeat(GunslingerFeatNames.PistolTwirl, 2, "Your quick gestures and flair for performance distract your opponent, leaving it vulnerable to your follow-up attacks.", "{b}Requirements{/b} You're wielding a loaded one-handed ranged weapon.\n\nYou Feint against an opponent within the required weapon's first range increment, rather than an opponent within melee reach. If you succeed, the foe is flat-footed against your melee and ranged attacks, rather than only your melee attacks. On a critical failure, you're flat-footed against the target's melee and ranged attacks, rather than only its melee attacks.", [GunslingerTraits.Gunslinger]).WithActionCost(1);
            pistolTwirlFeat.WithPrerequisite((CalculatedCharacterSheetValues sheet) => (sheet.Proficiencies.AllProficiencies.ContainsKey(Trait.Deception) && sheet.Proficiencies.AllProficiencies[Trait.Deception] >= Proficiency.Trained), "trained in Deception");
            AddPistolTwirlLogic(pistolTwirlFeat);
            yield return pistolTwirlFeat;

            // Creates and adds the logic for the Risky Reload class feat
            TrueFeat riskyReloadFeat = new TrueFeat(GunslingerFeatNames.RiskyReload, 2, "You've practiced a technique for rapidly reloading your firearm, but attempting to use this technique is a dangerous gamble with your firearm's functionality.", "{b}Requirements{/b} You're wielding a firearm.\n\nInteract to reload a firearm, then make a Strike with that firearm. If the Strike fails, the firearm misfires. " + misfireDescriptionText, [GunslingerTraits.Gunslinger, Trait.Flourish]).WithActionCost(1);
            AddRiskyReloadLogic(riskyReloadFeat);
            yield return riskyReloadFeat;

            // Creates and adds the logic for the Warning Shot class feat
            TrueFeat warningShotFeat = new TrueFeat(GunslingerFeatNames.WarningShot, 2, "Who needs words when the roar of a gun is so much more succinct?", "{b}Requirements{/b} You're wielding a loaded firearm.\n\nYou attempt to Demoralize a foe by firing your weapon into the air, using the firearm's maximum range rather than the usual range of 30 feet. This check doesn't take the –4 circumstance penalty if the target doesn't share a language with you.", [GunslingerTraits.Gunslinger]);
            warningShotFeat.WithActionCost(1).WithPrerequisite((CalculatedCharacterSheetValues sheet) => (sheet.Proficiencies.AllProficiencies.ContainsKey(Trait.Intimidation) && sheet.Proficiencies.AllProficiencies[Trait.Intimidation] >= Proficiency.Trained), "trained in Intimidation");
            AddWarningShotLogic(warningShotFeat);
            yield return warningShotFeat;

            // Level 4 Class Feats
            // Creates and adds the logic for the Alchemical Shot class feat
            TrueFeat alchemicalShotFeat = new TrueFeat(GunslingerFeatNames.AlchemicalShot, 4, "You've practiced a technique for mixing alchemical bombs with your loaded shot.", "{b}Requirements{/b} You have an alchemical bomb worn or in one hand, and are wielding a firearm or crossbow.\n\nYou Interact to retrieve the bomb (if it's not already in your hand) and pour its contents onto your ammunition, consuming the bomb, then resume your grip on the required weapon. Next, Strike with your firearm. The Strike deals damage of the same type as the bomb (for instance, fire damage for alchemist's fire), and it deals an additional 1d6 persistent damage of the same type as the bomb. If the Strike is a failure, you take 1d6 damage of the same type as the bomb you used, and the firearm misfires. " + misfireDescriptionText, [GunslingerTraits.Gunslinger]);
            alchemicalShotFeat.WithActionCost(2);
            AddAlchemicalShotLogic(alchemicalShotFeat);
            yield return alchemicalShotFeat;

            // Creates and adds the logic for the Black Powder Boost class feat
            TrueFeat blackPowderBoostFeat = new TrueFeat(GunslingerFeatNames.BlackPowderBoost, 4, "You fire your weapon as you jump, using the kickback to go farther.", "{b}Requirements{/b} You're wielding a loaded firearm.\n\nYou Leap and discharge your firearm to add a +10-foot status bonus to the distance traveled. If you spend 2 actions for Black Powder Boost, you Long Jump instead.", [GunslingerTraits.Gunslinger]);
            AddBlackPowderBoostLogic(blackPowderBoostFeat);
            yield return blackPowderBoostFeat;

            // Creates and adds the logic for the Paired Shots class feat
            TrueFeat pairedShotsFeat = new TrueFeat(GunslingerFeatNames.PairedShots, 4, "Your shots hit simultaneously.", "{b}Requirements{/b} You're wielding two weapons, each of which can be either a loaded one-handed firearm or loaded one-handed crossbow.\n\nMake two Strikes, one with each of your two ranged weapons, each using your current multiple attack penalty. Both Strikes must have the same target.\n\nIf both attacks hit, combine their damage and then add any applicable effects from both weapons. Combine the damage from both Strikes and apply resistances and weaknesses only once. This counts as two attacks when calculating your multiple attack penalty.", [GunslingerTraits.Gunslinger]).WithActionCost(2);
            AddPairedShotsLogic(pairedShotsFeat);
            yield return pairedShotsFeat;

            // Creates and adds the logic for the Running Reload class feat
            TrueFeat runningReloadFeat = new TrueFeat(GunslingerFeatNames.RunningReload, 4, "You can reload your weapon on the move.", "You Stride, Step, or Sneak, then Interact to reload.", [GunslingerTraits.Gunslinger]).WithActionCost(1);
            AddRunningReloadLogic(runningReloadFeat);
            yield return runningReloadFeat;

            // Level 6 Class Feats
            // Creates and adds the logic for the Drifter's Juke class feat
            TrueFeat driftersJuke = new TrueFeat(GunslingerFeatNames.DriftersJuke, 6, "You move in and out of range to complement your attacks.", "{b}Requirements{/b} You're wielding a firearm or crossbow in one hand, and your other hand is either wielding a melee weapon or is empty.\n\nYou may Step, make a Strike, Step, and make another Strike (Each is opptional). One Strike must be a ranged Strike using your firearm or crossbow, and the other must be a melee Strike using your melee weapon or unarmed attack.", [GunslingerTraits.Gunslinger]);
            driftersJuke.WithActionCost(2);
            driftersJuke.WithPrerequisite(GunslingerFeatNames.WayOfTheDrifter, "Way of the Drifter");
            AddDriftersJukeLogic(driftersJuke);
            yield return driftersJuke;

            // Creates and adds the logic for the Pistolero's Challenge class feat
            TrueFeat pistolerosChallenge = new TrueFeat(GunslingerFeatNames.PistolerosChallenge, 6, "With a stern call, carefully chosen barb, or some other challenging declaration, you demand your foe's attention in a duel.", "Make a Deception or Intimidation check against a creature within 30 feet against their Will DC. The target will be immune to this for the rest of the encounter. If you succeed, they are your challenged foe, and you can only have 1 challenged foe at a time.\n\n{b}Success{/b} You and the target gain a +2 status bonus to damage rolls with Strikes against each other. If you are a master in the skill you used for the check, the bonus increases to +3, and if you're legendary it is instead +4.\b{b}Critical Failure{/b} You become frightened 1 and can't use this again for 1 minute.", [Trait.Auditory, Trait.Flourish, Trait.Linguistic, Trait.Mental, GunslingerTraits.Gunslinger]);
            pistolerosChallenge.WithActionCost(1);
            pistolerosChallenge.WithPrerequisite(GunslingerFeatNames.WayOfThePistolero, "Way of the Pistolero");
            AddPistolerosChallengeLogic(pistolerosChallenge);
            yield return pistolerosChallenge;

            // Creates and adds the logic for the Sniper's Aim class feat
            TrueFeat snipersAim = new TrueFeat(GunslingerFeatNames.SnipersAim, 6, "You take an extra moment to carefully sync your aim and breathing, then fire a shot with great accuracy.", "Make a ranged weapon Strike. You gain a +2 circumstance bonus to this Strike's attack roll and ignore the target's concealment. If you're using a kickback firearm, you don't take the normal circumstance penalty on this Strike for not having the required Strength score or firing without using a stabilizer.", [Trait.Concentrate, GunslingerTraits.Gunslinger]);
            snipersAim.WithActionCost(2);
            snipersAim.WithPrerequisite(GunslingerFeatNames.WayOfTheSniper, "Way of the Sniper");
            AddSnipersAimLogic(snipersAim);
            yield return snipersAim;

            // Creates and adds the logic for the Phalanx Breaker class feat
            TrueFeat phalanxBreaker = new TrueFeat(GunslingerFeatNames.PhalanxBreaker, 6, "You know that to take out an enemy formation, you must punch a hole through its center.", "{b}Requirements{/b} You're wielding a two-handed firearm or a two-handed crossbow.\n\nMake a ranged Strike with the required weapon against a target within the weapon's first range increment. The target is pushed directly back 10 feet (20 feet on a critical hit), and if this pushes the target into an obstacle, the target takes bludgeoning damage equal to half your level.", [GunslingerTraits.Gunslinger]);
            phalanxBreaker.WithActionCost(2);
            phalanxBreaker.WithPrerequisite(GunslingerFeatNames.WayOfTheVanguard, "Way of the Vanguard");
            AddPhalanxBreakerLogic(phalanxBreaker);
            yield return phalanxBreaker;

            // Creates and adds the logic for the Advanced Shooter class feat
            TrueFeat advancedShooter = new TrueFeat(GunslingerFeatNames.AdvancedShooter, 6, "You've dedicated your training to the most complex and weird weapons of your favorite group.", "Choose firearms or crossbows. You gain proficiency with all advanced firearms as if they were martial firearms or with all advanced crossbows as if they were martial crossbows.", [GunslingerTraits.Gunslinger]);
            AddAdvancedShooterLogic(advancedShooter);
            yield return advancedShooter;

            // Creates and adds the logic for the Cauterize class feat
            TrueFeat cauterize = new TrueFeat(GunslingerFeatNames.Cauterize, 6, "You use the smoking barrel of your firearm to sear shut a bleeding wound.", "Make a Strike with your firearm. You then press the heated barrel to the wounds of you or an ally within reach that is taking persistent bleed damage, giving an immediate flat check to end the bleed with the lower DC for particularly effective assistance.", [Trait.Flourish, GunslingerTraits.Gunslinger]);
            AddCauterizeLogic(cauterize);
            yield return cauterize;

            // Creates and adds the logic for the Scatter Blast class feat
            // TODO: Figure out temp range increment increase - range increment increases by 20 feet and the 
            TrueFeat scatterBlast = new TrueFeat(GunslingerFeatNames.ScatterBlast, 6, "You pack your weapon with additional shot and powder, creating a risky but devastating wave of destruction.", "{b}Requirements{/b} You're wielding a loaded firearm that has the scatter trait.\n\nMake a ranged Strike with the firearm. The firearm's range increment increases by 20 feet and the radius of its scatter increases by 20 feet. The Strike gains the following failure conditions.\n\n{b}Failure{/b} The firearm misfires, but it doesn't cause the other critical failure effects listed below.\n{b}Critical Failure{/b} The firearm misfires and also explodes. It becomes broken, and it deals its normal weapon damage to all creatures in a 20-foot burst centered on the firearm, with a basic Reflex save against your class DC. This damage includes any from the weapon's fundamental and property runes.", [GunslingerTraits.Gunslinger]);
            scatterBlast.WithActionCost(2);
            AddScatterBlastLogic(scatterBlast);
            yield return scatterBlast;

            // Level 8 Class Feats
            // Creates and adds the logic for the Stab And Blast class feat
            TrueFeat stabAndBlast = new TrueFeat(GunslingerFeatNames.StabAndBlast, 8, "You slice or smash your opponent with the melee portion of your weapon before pulling the trigger at point-blank range.", "{b}Requirements{/b} You're wielding a loaded firearm that has a bayonet or stock attached.\n\nMake a melee Strike with the required weapon. If the Strike is successful, you can immediately make a ranged Strike against the same target with a +2 circumstance bonus to the attack roll. This counts as two attacks toward your multiple attack penalty, but you don't apply the multiple attack penalty until after making both attacks.", [Trait.Flourish, GunslingerTraits.Gunslinger]);
            stabAndBlast.WithActionCost(1);
            AddStabAndBlastLogic(stabAndBlast);
            yield return stabAndBlast;

            // Creates and adds the logic for the Smoke Curtain class feat
            TrueFeat smokeCurtain = new TrueFeat(GunslingerFeatNames.SmokeCurtain, 8, "You load an extra dose of powder into your shot, causing it to belch a cloud of smoke.", "{b}Requirements{/b} You're wielding a loaded firearm.\n\nYou make a Strike with your firearm and create a cloud of smoke in a 20-foot emanation centered on your location. Creatures are concealed while within the smoke. The smoke dissipates at the start of your next turn. If your Strike is a critical failure, your firearm misfires.", [GunslingerTraits.Gunslinger]);
            smokeCurtain.WithActionCost(2);
            AddSmokeCurtainLogic(smokeCurtain);
            yield return smokeCurtain;

            // Creates and adds the logic for the Leap And Fire class feat
            TrueFeat leapAndFire = new TrueFeat(GunslingerFeatNames.LeapAndFire, 8, "You're quick enough to line up a shot even while diving to the ground.", "When you use your Hit the Dirt! reaction, you may make a ranged Strike with a loaded firearm or crossbow, targeting the creature whose attack triggered the reaction. You can choose to make this strike before or after leaping. (Before you fall prone)", [GunslingerTraits.Gunslinger]);
            leapAndFire.WithPrerequisite(GunslingerFeatNames.HitTheDirt, "Hit the Dirt");
            AddLeapAndFireLogic(leapAndFire);
            yield return leapAndFire;

            // Creates and adds the logic for the Grit And Tenacity class feat
            TrueFeat gritAndTenacity = new TrueFeat(GunslingerFeatNames.GritAndTenacity, 8, "You call upon deep reserves of toughness and mental fortitude to power through an otherwise debilitating effect.", "{b}Trigger{/b} You fail a Fortitude or Will save.\n{b}Frequency{/b} once per combat\n\nReroll the triggering save with a +2 circumstance bonus; you must use the second result.", [Trait.Fortune, GunslingerTraits.Gunslinger]);
            gritAndTenacity.WithActionCost(-2);
            AddGritAndTenacityLogic(gritAndTenacity);
            yield return gritAndTenacity;

            // Creates and adds the logic for the Bullet Split class feat
            TrueFeat bulletSplit = new TrueFeat(GunslingerFeatNames.BulletSplit, 8, "You carefully align your weapon with the edge of your blade, splitting the projectile in two as you fire to attack two different targets.", "{b}Requirements{/b} You're wielding a firearm or crossbow in one hand and a slashing, versatile S, or bayonet melee weapon in the other.\n\nMake two Strikes, one each against two separate targets. The targets must be adjacent to each other and within your weapon's maximum range. Each of these attacks takes a –2 penalty to the attack roll, but the two count as only one attack when calculating your multiple attack penalty.", [Trait.Flourish, GunslingerTraits.Gunslinger]);
            bulletSplit.WithActionCost(1);
            AddBulletSplitLogic(bulletSplit);
            yield return bulletSplit;

            // Level 10 Class Feats
            // Creates and adds the logic for the Deflecting Shot class feat
            TrueFeat deflectingShot = new TrueFeat(GunslingerFeatNames.DeflectingShot, 10, "You're always ready to take a quick shot to deflect a weapon or distract a foe enough to render them off target.", "{b}Trigger{/b} An ally within the first range increment of your firearm or crossbow is hit by an attack, and you can see the attacker.\n{b}Requirements{/b} You're wielding a loaded firearm or crossbow.\n\nThe ally gains a +2 circumstance bonus to their AC against the triggering attack. You use this reaction after the result of the attack roll is revealed, so you know whether the +2 will make a sufficient difference.", [GunslingerTraits.Gunslinger]);
            deflectingShot.WithActionCost(Constants.ACTION_COST_REACTION);
            AddDeflectingShotLogic(deflectingShot);
            yield return deflectingShot;

            // Creates and adds the logic for the Called Shot class feat
            TrueFeat calledShot = new TrueFeat(GunslingerFeatNames.CalledShot, 10, "You target a specific area of your foe's anatomy to debilitating effect. Declare a part of your foe's anatomy to target and make a ranged weapon Strike.", "If you hit and deal damage, the target takes one of the following effects:\n\n{b}Arms{/b} The target is enfeebled 2 until the end of your next turn. On a critical hit, it's also enfeebled 1 for 1 minute.\n{b}Head{/b} The target is stupefied 2 until the end of your next turn. On a critical hit, it's also stupefied 1 for 1 minute.\n{b}Legs{/b} The target takes a –10-foot status penalty to its Speeds until the end of your next turn. On a critical hit, it also takes a –5-foot penalty to its Speeds for 1 minute.", [Trait.Flourish, GunslingerTraits.Gunslinger]);
            calledShot.WithActionCost(2);
            AddCalledShotLogic(calledShot);
            yield return calledShot;

            // Creates and adds the logic for the Twin Shot Knockdown class feat
            TrueFeat twinShotKnockdown = new TrueFeat(GunslingerFeatNames.TwinShotKnockdown, 10, "You fire at an enemy while targeting a part of its anatomy that will disrupt its balance.", "{b}Requirements{/b} You're wielding a loaded crossbow or loaded firearm in each hand.\n\nMake two Strikes against the same target, one with each of the required weapons. If both Strikes are successful, the target is also knocked prone.", [GunslingerTraits.Gunslinger]);
            twinShotKnockdown.WithActionCost(2);
            AddTwinShotKnockdownLogic(twinShotKnockdown);
            yield return twinShotKnockdown;

            // Creates and adds the logic for the Rebounding Assault class feat
            TrueFeat reboundingAssault = new TrueFeat(GunslingerFeatNames.ReboundingAssault, 10, "You hurl your melee weapon at an opponent, then fire a bullet into the weapon's hilt, making it bounce back to your grasp.", "{b}Requirements{/b} You're wielding a loaded firearm or loaded crossbow in one hand and a bludgeoning or slashing melee weapon in the other.\n\nMake a thrown ranged Strike with the melee weapon, then a ranged Strike with your firearm. Both Strikes use your current multiple attack penalty and this counts as two attacks when calculating your multiple attack penalty. If the melee weapon doesn't already have the thrown trait, it gains the thrown 10 feet trait during a Rebounding Assault.\n\nIf both attacks are successful, the bolt or bullet hits the thrown melee weapon instead of your target, adding its force into one attack. Combine the damage from both Strikes, using the thrown weapon's damage type, and add an additional 1d6 precision damage. The impact sends the melee weapon rebounding off the target and back to your hand.\n\nIn any circumstance other than both attacks hitting, carry out the individual Strikes normally. The thrown weapon doesn't rebound and remains in the target's space as normal for thrown weapons.", [GunslingerTraits.Gunslinger]);
            reboundingAssault.WithActionCost(2);
            AddReboundingAssultLogic(reboundingAssault);
            yield return reboundingAssault;

            // Level 12 Class Feats
            // Creates and adds the logic for the Flesh Wound class feat
            TrueFeat fleshWound = new TrueFeat(GunslingerFeatNames.FleshWound, 12, "You fling a bomb into the air and then shoot it with your gun before it falls, raining destruction down over a wide area.", "Make a ranged Strike. It gains the following effect on a failure (though not a critical failure).\n\n{b}Failure{/b} Though your attack misses, it still deals one die of damage plus any damage from your weapon specialization class feature. This uses your weapon's normal damage die and damage type. This attack doesn't add extra damage from any other sources or abilities.", [GunslingerTraits.Gunslinger]);
            fleshWound.WithActionCost(1);
            AddFleshWoundLogic(fleshWound);
            yield return fleshWound;

            // Creates and adds the logic for the Shattering Shot class feat
            TrueFeat shatteringShot = new TrueFeat(GunslingerFeatNames.ShatteringShot, 12, "You fling a bomb into the air and then shoot it with your gun before it falls, raining destruction down over a wide area.", "If necessary, you Interact to draw the bomb and regrip your weapon. You throw your bomb to the corner of a square within your firearm's first range increment and shoot it with your firearm. All creatures in a 15-foot burst of the bomb take the bomb's normal damage with a basic Reflex save against your class DC. They don't take any splash or persistent damage the bomb would deal normally.", [GunslingerTraits.Gunslinger]);
            shatteringShot.WithActionCost(1);
            AddShatteringShotLogic(shatteringShot);
            yield return shatteringShot;

            // Creates and adds the logic for the Unshakable Grit class feat
            TrueFeat unshakableGrit = new TrueFeat(GunslingerFeatNames.UnshakableGrit, 12, "You've become hardened by conflict after everything you've faced, and you possess a certain intractable stubbornness.", "If the reroll granted to you by your Grit and Tenacity reaction is a success, you get a critical success instead; if it's a critical failure, you get a failure instead.", [GunslingerTraits.Gunslinger]);
            unshakableGrit.WithPrerequisite(GunslingerFeatNames.GritAndTenacity, "Grit and Tenacity");
            AddUnshakableGritLogic(unshakableGrit);
            yield return unshakableGrit;

            // Creates and adds the logic for the Deadeye class feat
            TrueFeat deadeye = new TrueFeat(GunslingerFeatNames.Deadeye, 12, "You relax your eyes, taking in the smallest movements of objects, stirring of grass and leaves, and other signs of the presence of hidden things, granting you the ability to locate invisible creatures.", "Until the start of your next turn, you can see invisible creatures and objects as silhouettes defined by the movement of air, slight depressions in the ground, and other tells that less-keen eyes would overlook, which makes them merely concealed from you.", [GunslingerTraits.Gunslinger, Trait.Concentrate]);
            deadeye.WithActionCost(1);
            AddDeadeyeLogic(deadeye);
            yield return deadeye;

            // Level 14 Class Feats
            // Creates and adds the logic for the Blast Tackle class feat
            TrueFeat blastTackle = new TrueFeat(GunslingerFeatNames.BlastTackle, 14, "You throw yourself at an enemy, bracing your weapon against it and pulling it close before releasing a destructive shot.", "{b}Requirements{/b} You’re wielding a two-handed crossbow or a firearm that has the kickback or scatter trait.\n\nAttempt to Grapple; if you’re wielding your weapon in both hands, you Release one hand to do so. If your Grapple succeeds, you can immediately Strike the target of the Grapple with the required weapon, even if it’s a two-handed weapon you’re holding in one hand. This Strike deals an additional 3d6 precision damage.", [GunslingerTraits.Gunslinger]);
            blastTackle.WithPrerequisite(GunslingerFeatNames.WayOfTheVanguard, "Way of the Vanguard");
            blastTackle.WithActionCost(2);
            AddBlastTackleLogic(blastTackle);
            yield return blastTackle;

            // Creates and adds the logic for the Come at Me! class feat
            TrueFeat comeAtMe = new TrueFeat(GunslingerFeatNames.ComeAtMe, 14, "You're a legendary duelist, welcoming all challengers, enabling you to challenge many foes even while other challenges are active.", "There is no longer a limit to the number of Pistolero's Challenges you can have in effect at one time.", [GunslingerTraits.Gunslinger]);
            comeAtMe.WithPrerequisite(GunslingerFeatNames.WayOfThePistolero, "Way of the Pistolero");
            // No logic needed, the logic is in Pistolero's Challenge
            yield return comeAtMe;

            // Creates and adds the logic for the Headshot class feat
            TrueFeat headshot = new TrueFeat(GunslingerFeatNames.Headshot, 14, "You attempt to finish your target with a final, well-placed shot. Make a crossbow or firearm Strike.", "{b}Requirements{/b} You're wielding a loaded firearm or crossbow.\n\nIf you've damaged the target within the last minute with the same weapon and you get a critical success on your attack roll, the target must succeed at a Fortitude save against your class DC or die; this is a death and incapacitation effect. A creature that survives is temporarily immune for 1 day.", [Trait.Concentrate, GunslingerTraits.Gunslinger]);
            headshot.WithPrerequisite(GunslingerFeatNames.WayOfTheSniper, "Way of the Sniper");
            headshot.WithActionCost(2);
            AddHeadshotLogic(headshot);
            yield return headshot;

            // Creates and adds the logic for the Disruptive Blur class feat
            TrueFeat disruptiveBlur = new TrueFeat(GunslingerFeatNames.DisruptiveBlur, 14, "You use cacophonous blasts from your gun or distracting shots from your crossbow to cause momentary diversions, letting you move about the battlefield with impunity.", "After you make a Strike with a firearm or crossbow, creatures can't take reactions that would be triggered by your movement for the rest of your turn.", [GunslingerTraits.Gunslinger]);
            disruptiveBlur.WithPrerequisite(GunslingerFeatNames.WayOfTheDrifter, "Way of the Drifter");
            AddDisruptiveBlurLogic(disruptiveBlur);
            yield return disruptiveBlur;

            // Creates and adds the logic for the Two-Weapon Fusillade class feat
            TrueFeat twoWeaponFusillade = new TrueFeat(GunslingerFeatNames.TwoWeaponFusillade, 14, "You attack with both your weapons in a furious barrage.", "{b}Requirements{/b} You’re wielding two weapons, each in a different hand. At least one of these weapons must be a loaded firearm or loaded crossbow.", [Trait.Flourish, GunslingerTraits.Gunslinger]);
            AddTwoWeaponFusilladeLogic(twoWeaponFusillade);
            yield return twoWeaponFusillade;

            // Creates and adds the logic for the Showstopper class feat
            TrueFeat showstopper = new TrueFeat(GunslingerFeatNames.Showstopper, 14, "Your twirling weapons create a grand distraction that's difficult to look away from.", "When using Pistol Twirl to Feint, you can target all enemies within your weapon's first range increment who you can perceive and who can see you. You roll one Deception check and compare it against each target's Perception DC.", [GunslingerTraits.Gunslinger]);
            showstopper.WithPrerequisite(GunslingerFeatNames.PistolTwirl, "Pistol Twirl");
            showstopper.WithPrerequisite((CalculatedCharacterSheetValues values) => values.GetProficiency(Trait.Deception) >= Proficiency.Master, "master in Deception");
            AddShowstopperLogic(showstopper);
            yield return showstopper; // TODO: Currently rolls against each

            // Creates and adds the logic for the Dance of Thunder class feat
            TrueFeat danceOfThunder = new TrueFeat(GunslingerFeatNames.DanceOfThunder, 14, "Your steps echo with the thunderous retort of exploding black powder as you dance a dance of death.", "{b}Frequency{/b} once per minute\n{b}Requirements{/b} You’re wielding a loaded firearm or crossbow and are not fatigued.\n\nTake any of the following actions you choose in any order: Step, Strike against a target within your firearm’s first range increment, and Interact to reload. If you attempted a Strike and it succeeded, you can repeat these three actions again in any order. If you attempted a Strike in the second set and succeeded, you can repeat the actions one last time.\n\nAfter using Dance of Thunder, you become fatigued for 1 minute.", [Trait.Concentrate, GunslingerTraits.Gunslinger]);
            AddDanceOfThunderLogic(danceOfThunder);
            yield return danceOfThunder;

            // Dedication and Archetype
            Feat drifterDedication = new Feat(GunslingerFeatNames.WayOfTheDrifterDedication, "The way of the Drifter.", "You become trained in Acrobatics.", [], null)
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.AddFeatForPurposesOfPrerequisitesOnly(GunslingerFeatNames.WayOfTheDrifter);
                    sheet.TrainInThisOrSubstitute(Skill.Acrobatics);
                });
            Feat pistoleroDedication = new Feat(GunslingerFeatNames.WayOfThePistoleroDedication, "The way of the Pistolero.", "You become trained in Deception.", [], null)
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.AddFeatForPurposesOfPrerequisitesOnly(GunslingerFeatNames.WayOfThePistolero);
                    sheet.TrainInThisOrSubstitute(Skill.Deception);
                    sheet.AddSelectionOptionRightNow(new SingleFeatSelectionOption("PistoleroDedicationSkill", "Pistolero Skill Choice", -1, (Feat ft) => ft.HasTrait(GunslingerTraits.PistoleroSkillChoice)));
                });
            Feat sniperDedication = new Feat(GunslingerFeatNames.WayOfTheSniperDedication, "The way of the Sniper.", "You become trained in Stealth.", [], null)
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.AddFeatForPurposesOfPrerequisitesOnly(GunslingerFeatNames.WayOfTheSniper);
                    sheet.TrainInThisOrSubstitute(Skill.Stealth);
                });
            Feat vanguardDedication = new Feat(GunslingerFeatNames.WayOfTheVanguardDedication, "The way of the Vanguard.", "You become trained in Athletics.", [], null)
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.AddFeatForPurposesOfPrerequisitesOnly(GunslingerFeatNames.WayOfTheVanguard);
                    sheet.TrainInThisOrSubstitute(Skill.Athletics);
                });

            yield return ArchetypeFeats.CreateMulticlassDedication(GunslingerTraits.Gunslinger, "You excel in using specific types of ranged weapons.", "You have familiarity with martial crossbows and firearms, treating them as simple weapons for the purposes of proficiency. You become trained in gunslinger class DC.\n\nChoose a gunslinger way. You become trained in your way's associated skill; if you were already trained in this skill, you become trained in a skill of your choice. You don't gain any other abilities from your choice of way.",[drifterDedication, pistoleroDedication, sniperDedication, vanguardDedication])
                .WithDemandsAbility14(Ability.Dexterity)
                .WithOnSheet((CalculatedCharacterSheetValues sheet) =>
                {
                    sheet.Proficiencies.AddProficiencyAdjustment((List<Trait> traits) => traits.Contains(Trait.Martial) && (traits.Contains(Trait.Firearm) || traits.Contains(Trait.Crossbow)), Trait.Simple);
                    sheet.SetProficiency(GunslingerTraits.Gunslinger, Proficiency.Trained);
                });

            Feat slingersReadiness = new TrueFeat(GunslingerFeatNames.SlingersReadiness, 6, "You've learned a gunslinger's tricks for staking out your territory in a fight.", "You gain the initial deed for the way you selected with Gunslinger's Dedication.", [])
                .WithAvailableAsArchetypeFeat(GunslingerTraits.Gunslinger);
            slingersReadiness.WithRulesTextCreator((CharacterSheet sheet) =>
            {
                CalculatedCharacterSheetValues values = sheet.Calculated;

                if (values.HasFeat(GunslingerFeatNames.WayOfTheDrifterDedication))
                {
                    return wayOfTheDrifter.InitialDeedRulesText;
                }
                else if (values.HasFeat(GunslingerFeatNames.WayOfThePistoleroDedication))
                {
                    return wayOfThePistolero.InitialDeedRulesText;
                }
                else if (values.HasFeat(GunslingerFeatNames.WayOfTheSniperDedication))
                {
                    return wayOfTheSniper.InitialDeedRulesText;
                }
                else if (values.HasFeat(GunslingerFeatNames.WayOfTheVanguardDedication))
                {
                    return wayOfTheVanguard.InitialDeedRulesText;
                }

                return null;
            });
            GunslingerWayExtensions.AddDrifersIntoTheFrayLogic(slingersReadiness, true);
            GunslingerWayExtensions.AddPistolerosTenPacesLogic(slingersReadiness, true);
            GunslingerWayExtensions.AddSnipersOneShotOneKillLogic(slingersReadiness, true);
            GunslingerWayExtensions.AddVanguardLivingFortificationLogic(slingersReadiness, true);

            yield return slingersReadiness;

            Feat practicedReloads = new TrueFeat(GunslingerFeatNames.PracticedReloads, 10, "You've mastered the reloading techniques and methods usually practiced by only the most dedicated firearm professionals.", "You gain the slinger's reload for the way you selected with Gunslinger's Dedication.", [])
                .WithAvailableAsArchetypeFeat(GunslingerTraits.Gunslinger);
            practicedReloads.WithRulesTextCreator((CharacterSheet sheet) =>
            {
                CalculatedCharacterSheetValues values = sheet.Calculated;

                if (values.HasFeat(GunslingerFeatNames.WayOfTheDrifterDedication))
                {
                    return wayOfTheDrifter.SlingersReloadRulesText;
                }
                else if (values.HasFeat(GunslingerFeatNames.WayOfThePistoleroDedication))
                {
                    return wayOfThePistolero.SlingersReloadRulesText;
                }
                else if (values.HasFeat(GunslingerFeatNames.WayOfTheSniperDedication))
                {
                    return wayOfTheSniper.SlingersReloadRulesText;
                }
                else if (values.HasFeat(GunslingerFeatNames.WayOfTheVanguardDedication))
                {
                    return wayOfTheVanguard.SlingersReloadRulesText;
                }

                return null;
            });
            GunslingerWayExtensions.AddDrifersReloadingStrikeLogic(practicedReloads, true);
            GunslingerWayExtensions.AddPistolerosRaconteursReloadLogic(practicedReloads, true);
            GunslingerWayExtensions.AddSnipersCoveredReloadLogic(practicedReloads, true);
            GunslingerWayExtensions.AddVanguardClearAPathLogic(practicedReloads, true);

            yield return practicedReloads;

            Feat eagleEye = new TrueFeat(GunslingerFeatNames.EagleEye, 12, "Your practice with crossbows and firearms has sharpened your attention to detail.", "{b}Prerequisites{/b} expert in Perception\n\nYou become a master in Perception.", [])
                .WithAvailableAsArchetypeFeat(GunslingerTraits.Gunslinger);

            eagleEye.WithPrerequisite((CalculatedCharacterSheetValues values) => values.GetProficiency(Trait.Perception) == Proficiency.Expert, "expert in Deception");
            eagleEye.WithOnSheet((CalculatedCharacterSheetValues sheet) =>
            {
                sheet.SetProficiency(Trait.Perception, Proficiency.Master);
            });

            yield return eagleEye;

            foreach (Feat feat in ArchetypeFeats.CreateBasicAndAdvancedMulticlassFeatGrantingArchetypeFeats(GunslingerTraits.Gunslinger, "Shooting"))
            {
                yield return feat;
            }
        }

        /// <summary>
        /// Patches all feats for the Gunslinger
        /// </summary>
        /// <param name="feat">The feat to patch</param>
        public static void PatchFeat(Feat feat)
        {
            // Patches Quick Draw to be selectable by Gunslinger
            if (feat.FeatName == FeatName.QuickDraw)
            {
                PatchQuickDraw(feat);
            }
        }

        /// <summary>
        /// Adds the logic for the Singular Expertise base class feature
        /// </summary>
        /// <param name="singularExpertiseFeat">The Sinular Expertise feat object</param>
        private static void AddSingularExpertiseLogic(Feat singularExpertiseFeat)
        {
            // Adds a permanent Bonus to Damage effect if the criteria matches
            singularExpertiseFeat.WithPermanentQEffect("+1 Circumstance to Firearm/Crossbow damage", delegate (QEffect self)
            {
                self.BonusToDamage = (QEffect self, CombatAction action, Creature defender) =>
                {
                    if (action.HasTrait(Trait.Firearm) || action.HasTrait(Trait.Crossbow) || (action.Item != null && action.Item.WeaponProperties != null && FirearmUtilities.IsItemFirearmOrCrossbow(action.Item)))
                    {
                        return new Bonus(1, BonusType.Circumstance, "Singular Expertise");
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Cover Fire feat
        /// </summary>
        /// <param name="coverFireFeat">The Cover Fire true feat object</param>
        private static void AddCoverFireLogic(TrueFeat coverFireFeat)
        {
            // Adds a permanent Cover Fire action for items that match the criteria
            coverFireFeat.WithPermanentQEffect("+1 Circumstance to attack roll or target gets +2/+4 bonus to AC and range penalty", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (FirearmUtilities.IsItemFirearmOrCrossbow(item) && FirearmUtilities.IsItemLoaded(item) && item.WeaponProperties != null)
                    {
                        // Creates a technical effect to track using this only once per round and creates a basic strike for the item
                        QEffect technicalEffectForOncePerRound = new QEffect("Technical Cover Fire", "[this condition has no description]")
                        {
                            ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn
                        };
                        CombatAction basicStrike = self.Owner.CreateStrike(item);

                        // Creatres the Cover Fire action for the item with the logic for each chosen target
                        CombatAction coverFireAction = new CombatAction(self.Owner, new SideBySideIllustration(item.Illustration, IllustrationName.TakeCover), "Cover Fire", [Trait.Basic, Trait.IsHostile, Trait.Attack], coverFireFeat.RulesText, basicStrike.Target);
                        // HACK: Hotfix for null ref StrikeRules error
                        coverFireAction.StrikeModifiers = basicStrike.StrikeModifiers;
                        coverFireAction.WithActionCost(1);
                        coverFireAction.Item = item;
                        coverFireAction.WithGoodnessAgainstEnemy((Target target, Creature attacker, Creature defender) =>
                        {
                            if (attacker.Actions.AttackedThisManyTimesThisTurn == 0 && attacker.DistanceTo(defender) >= 6 && defender.HeldItems.Any(item => item.HasTrait(Trait.Ranged)))
                            {
                                return attacker.Level * 4f;
                            }

                            return AIConstants.NEVER;
                        });
                        coverFireAction.WithEffectOnChosenTargets(async delegate (Creature attacker, ChosenTargets targets)
                        {
                            // Adds the once per round restriction to the attacker
                            if (!attacker.QEffects.Any(qe => qe == technicalEffectForOncePerRound))
                            {
                                attacker.AddQEffect(technicalEffectForOncePerRound);
                            }

                            // Determines the target creature and the cover kind to that creature then creates the two possible effects for Cover Fire
                            Creature? target = targets.ChosenCreature;
                            if (target != null)
                            {
                                CoverKind cover = attacker.HasLineOfEffectTo(target.Occupies);

                                QEffect attackRollBonus = new QEffect(ExpirationCondition.ExpiresAtStartOfYourTurn)
                                {
                                    BonusToAttackRolls = (QEffect penalty, CombatAction action, Creature? defender) =>
                                    {
                                        return new Bonus(1, BonusType.Circumstance, "Cover Fire", true);
                                    }
                                };
                                QEffect acBonus = new QEffect(ExpirationCondition.ExpiresAtStartOfYourTurn)
                                {
                                    BonusToDefenses = (QEffect bonus, CombatAction? action, Defense defense) =>
                                    {
                                        return new Bonus(cover > 0 ? 4 : 2, BonusType.Circumstance, "Cover Fire", true);
                                    }
                                };

                                // Determines the logic for all non-human controlled creatures when Cover Fire targets them
                                bool shouldDodge = true;
                                if (!target.OwningFaction.IsControlledByHumanUser)
                                {
                                    if (cover <= 0 && target.WieldsItem(Trait.Ranged))
                                    {
                                        shouldDodge = false;

                                    }
                                    else
                                    {
                                        shouldDodge = true;
                                    }

                                }
                                else
                                {
                                    shouldDodge = await target.Battle.AskForConfirmation(target, IllustrationName.QuestionMark, "Duck to gain +" + (cover > 0 ? "4" : "2") + " circumstance bonus to AC against the attack, along with a -2 circumstance penalty to ranged attack rolls until the end of your next turn?", "Duck");
                                }

                                // If Dodging is selected AC bonus and the ranged penalty is applied
                                if (shouldDodge)
                                {
                                    target.AddQEffect(acBonus);
                                    target.AddQEffect(new QEffect("Cover Fired (Ducked)", "-2 circumstance penalty to ranged attack rolls until the end of your next turn", IllustrationName.ExclamationMark)
                                    {
                                        ExpiresAt = ExpirationCondition.ExpiresAtEndOfYourTurn,
                                        BonusToAttackRolls = (QEffect penalty, CombatAction action, Creature? defender) =>
                                        {
                                            if (basicStrike.HasTrait(Trait.Ranged))
                                            {
                                                return new Bonus(-2, BonusType.Circumstance, "Cover Fire", false);
                                            }

                                            return null;
                                        }
                                    });
                                }

                                // If dodging is not chosen the attack bonus is applied
                                else
                                {
                                    attacker.AddQEffect(attackRollBonus);
                                }

                                // Makes the strike and removes all needed effects
                                await attacker.MakeStrike(target, item);
                                attacker.RemoveAllQEffects(qe => qe == attackRollBonus);
                                target.RemoveAllQEffects(qe => qe == acBonus);
                            }
                        });

                        // Checks if the item needs to be reloaded
                        ((CreatureTarget)coverFireAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                        {
                            if (!FirearmUtilities.IsItemLoaded(item))
                            {
                                return Usability.NotUsable("Needs to be reloaded.");
                            }
                            else if (attacker.QEffects.Any(qe => qe.Name == technicalEffectForOncePerRound.Name))
                            {
                                return Usability.NotUsable("Already used this round.");
                            }

                            return Usability.Usable;
                        });

                        coverFireAction.WithTargetingTooltip((action, defender, index) => action.Description);

                        return coverFireAction;
                    }
                    ;

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Warning Shot feat
        /// </summary>
        /// <param name="pairedShotsFeat">The Warning Shot true feat object</param>
        private static void AddWarningShotLogic(TrueFeat warningShotFeat)
        {
            // Adds a permanent Warning Shot action for items that match the criteria
            warningShotFeat.WithPermanentQEffect("Ranged Demoralize with no language penalty", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (item.HasTrait(Trait.Firearm) && FirearmUtilities.IsItemLoaded(item) && item.WeaponProperties != null)
                    {
                        // Creates a demoarlize action that has the effect for Intimidating glare
                        CombatAction warningShotAction = CommonCombatActions.Demoralize(self.Owner);
                        warningShotAction.Name = "Warning Shot";
                        warningShotAction.Item = item;
                        warningShotAction.ActionCost = 1;
                        warningShotAction.ActionId = GunslingerActionIDs.WarningShot;
                        warningShotAction.Illustration = new SideBySideIllustration(item.Illustration, IllustrationName.Demoralize);
                        warningShotAction.Description = warningShotFeat.RulesText;
                        warningShotAction.Target = Target.Ranged(item.WeaponProperties.MaximumRange);
                        warningShotAction.StrikeModifiers.QEffectForStrike = new QEffect(ExpirationCondition.EphemeralAtEndOfImmediateAction)
                        {
                            Id = QEffectId.IntimidatingGlare,
                        };

                        return warningShotAction;
                    }

                    return null;
                };

                // Discharges the firearm
                self.YouBeginAction = async (QEffect dischargeEffect, CombatAction action) =>
                {
                    if (action.ActionId == GunslingerActionIDs.WarningShot && action.Item != null)
                    {
                        FirearmUtilities.DischargeItem(action.Item);
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Paired Shots feat
        /// </summary>
        /// <param name="pairedShotsFeat">The Paired Shots true feat object</param>
        private static void AddPairedShotsLogic(TrueFeat pairedShotsFeat)
        {
            // Adds a permanent Paired Shots action if both held items are Firearms or Crossbows
            pairedShotsFeat.WithPermanentQEffect("Stike with both weapons at same MAP", delegate (QEffect self)
            {
                self.ProvideMainAction = (QEffect pairedShotEffect) =>
                {
                    return new ActionPossibility(CreateActionForDoubleShooting(pairedShotEffect.Owner, "Paired Shots", [Trait.Basic, Trait.IsHostile], pairedShotsFeat.RulesText, 2, map: self.Owner.Actions.AttackedThisManyTimesThisTurn));
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Coated Munitions feat
        /// </summary>
        /// <param name="alchemicalShotFeat">The Coated Munitions true feat object</param>
        private static void AddCoatedMunitionsLogic(TrueFeat coatedMunitionsFeat)
        {
            // Adds a permanent Coated Munitions action if the appropiate weapon is held
            coatedMunitionsFeat.WithPermanentQEffect("Add 1 persistent and 1 splash damage of chosen type to next Strike", delegate (QEffect self)
            {
                self.ProvideActionIntoPossibilitySection = (QEffect coatedMunitionsEffect, PossibilitySection possibilitySection) =>
                {
                    if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                    {
                        DamageKind[] elementalDamageKinds = [DamageKind.Acid, DamageKind.Cold, DamageKind.Electricity, DamageKind.Fire, DamageKind.Poison];
                        Dictionary<DamageKind, IllustrationName> illustraions = new Dictionary<DamageKind, IllustrationName>()
                        {
                            {DamageKind.Acid, IllustrationName.ResistAcid}, {DamageKind.Cold, IllustrationName.ResistCold}, {DamageKind.Electricity, IllustrationName.ResistElectricity}, {DamageKind.Fire, IllustrationName.ResistFire}, {DamageKind.Poison, IllustrationName.ResistEnergy}
                        };
                        PossibilitySection elementalDamageSection = new PossibilitySection("Elemental Damage");
                        foreach (DamageKind damageKind in elementalDamageKinds)
                        {
                            string damageString = damageKind.ToString();
                            ActionPossibility damageAction = new ActionPossibility(new CombatAction(coatedMunitionsEffect.Owner, illustraions[damageKind], damageString, [Trait.Basic], "You deal an additional {Blue}1{/} persistent {Blue}" + damageString + "{/} damage and {Blue}1{/} {Blue}" + damageString + "{/} splash damage.", Target.Self()
                                .WithAdditionalRestriction((Creature user) =>
                                {
                                    if (user.QEffects.Any(qe => qe.Name == "Coated Munitions is Applied"))
                                    {
                                        return "Munitions are already coated.";
                                    }

                                    return null;
                                }))
                                .WithActionCost(1)
                                .WithEffectOnSelf(async (CombatAction damageEffect, Creature owner) =>
                                {
                                    owner.AddQEffect(new QEffect("Coated Munitions is Applied", "[This is a technical effect with no description]")
                                    {
                                        AddExtraKindedDamageOnStrike = (CombatAction action, Creature defender) =>
                                        {
                                            if (action.Item != null && FirearmUtilities.IsItemFirearmOrCrossbow(action.Item))
                                            {
                                                Map map = defender.Battle.Map;
                                                Tile? tile = map.AllTiles.FirstOrDefault(tile => tile.PrimaryOccupant == defender);
                                                foreach (Creature creature in tile.Neighbours.Creatures)
                                                {
                                                    CommonSpellEffects.DealDirectDamage(null, DiceFormula.FromText("1"), creature, CheckResult.Success, damageKind);
                                                }


                                                defender.AddQEffect(QEffect.PersistentDamage("1", damageKind));
                                                return null;
                                            }

                                            return null;
                                        },
                                        ExpiresAt = ExpirationCondition.ExpiresAtEndOfYourTurn
                                    });
                                }));
                            elementalDamageSection.AddPossibility(damageAction);
                        }

                        SubmenuPossibility coatedMunitionsMenu = new SubmenuPossibility(IllustrationName.Bomb, "Coated Munitions");
                        coatedMunitionsMenu.Subsections.Add(elementalDamageSection);
                        return coatedMunitionsMenu;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Black Powder Boost feat
        /// </summary>
        /// <param name="blackPowderBoostFeat">The Black Powder Boost true feat object</param>
        private static void AddBlackPowderBoostLogic(TrueFeat blackPowderBoostFeat)
        {
            // Adds a permanent Black Powder Boost action if the appropiate weapon is held
            blackPowderBoostFeat.WithPermanentQEffect("+10 ft status bonus to Leap and Long Jump", delegate (QEffect self)
            {
                self.ProvideActionIntoPossibilitySection = (QEffect blackPowderBoostEffect, PossibilitySection possibilitySection) =>
                {
                    if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                    {
                        Creature owner = blackPowderBoostEffect.Owner;
                        SubmenuPossibility blackPowderBoostMenu = new SubmenuPossibility(IllustrationName.Jump, "Black Powder Boost");

                        foreach (Item firearm in owner.HeldItems.Where(item => item.HasTrait(Trait.Firearm)))
                        {
                            // Creates a Black Powder Boost button and calculates the standard leap distance
                            PossibilitySection firearmBlackPowderBoostSection = new PossibilitySection(firearm.Name);
                            int leapDistance = (((owner.Speed >= 6) ? 3 : 2) + (owner.HasEffect(QEffectId.PowerfulLeap) ? 1 : 0) + 2);

                            // Adds the 1 action boost that acts as an extended leap
                            CombatAction blackPowderBoostOneAction = CommonCombatActions.Leap(owner, leapDistance);
                            blackPowderBoostOneAction.ActionId = GunslingerActionIDs.BlackPowderBoost;
                            blackPowderBoostOneAction.Item = firearm;
                            blackPowderBoostOneAction.Illustration = new SideBySideIllustration(firearm.Illustration, IllustrationName.Action);
                            blackPowderBoostOneAction.Name = "Boosted Leap";
                            blackPowderBoostOneAction.Description = "You Leap and discharge your firearm to add a +10-foot status bonus to the distance traveled.";
                            blackPowderBoostOneAction.WithActionCost(1);

                            // Checks if the item needs to be reloaded
                            ((TileTarget)blackPowderBoostOneAction.Target).AdditionalTargetingRequirement = ((Creature reloader, Tile tile) =>
                            {
                                if (!FirearmUtilities.IsItemLoaded(firearm))
                                {
                                    return Usability.NotUsable("Needs to be reloaded.");
                                }

                                return Usability.Usable;
                            });

                            firearmBlackPowderBoostSection.AddPossibility(new ActionPossibility(blackPowderBoostOneAction));

                            // Adds the 2 action boost that acts as an extended long jump
                            CombatAction blackPowderBoostTwoAction = new CombatAction(owner, new SideBySideIllustration(firearm.Illustration, IllustrationName.TwoActions), "Boosted Long Jump", [Trait.Basic, Trait.Move], "You Stride, then attempt a DC 15 Athletics check to make a long jump in the direction you were Striding.\n\nIf you didn't Stride at least 10 feet, you automatically fail your check.\n\n{b}Success{/b} You Leap up to a distance equal to your check result rounded down to the nearest 5 feet. You can't jump farther than your land Speed.\n{b}Failure{/b} You Leap.\n{b}Critical Failure{/b} You Leap, then fall and land prone.\n\nYou discharge your firearm to add a +10-foot status bonus to the distance traveled.", Target.Self());
                            blackPowderBoostTwoAction.WithActionCost(2);
                            blackPowderBoostTwoAction.ActionId = GunslingerActionIDs.BlackPowderBoost;
                            blackPowderBoostTwoAction.Item = firearm;
                            blackPowderBoostTwoAction.WithEffectOnSelf(async (Creature leaper) =>
                            {
                                // Collects the starting tile and handles the first stride
                                Tile startingTile = leaper.Occupies;
                                await leaper.StrideAsync("Choose a tile to Stride to. (1/2)");

                                // Gets the tile after striding and determines how far was moved
                                Tile currentTile = leaper.Occupies;
                                int distanceMoved = startingTile.DistanceTo(currentTile);
                                bool autoFailure = distanceMoved < 2 && (distanceMoved == 0 || !currentTile.DifficultTerrain);
                                CheckResult result;
                                int totalResult = -1;

                                // If the long jump isn't an auto failure an Ath
                                if (!autoFailure)
                                {
                                    int diceResult = R.NextD20();
                                    int athleticsMod = leaper.Skills.Get(Skill.Athletics);
                                    totalResult = diceResult + athleticsMod;
                                    result = (totalResult >= 15) ? CheckResult.Success : (totalResult <= 5) ? CheckResult.CriticalFailure : CheckResult.Failure;
                                    result = (diceResult == 1 && result != CheckResult.CriticalFailure) ? result - 1 : result;
                                    leaper.Battle.Log(leaper.ToString() + " " + ((result >= CheckResult.Success) ? "{Green}succeeds{/}" : "{Red}fails{/}") + " a long jump:");
                                    leaper.Battle.Log(athleticsMod.ToString() + "+" + diceResult + "=" + totalResult + " vs. 15");
                                }

                                // If an auto failure happened no need to do the check
                                else
                                {
                                    result = CheckResult.Failure;
                                    leaper.Battle.Log(leaper.ToString() + " {Red}fails{/} to long jump, since they did not stride at least 10 ft.");
                                }

                                // Sets the Failure distances to the leap distance but also updates the successful long jumps
                                int longJumpDistance = leapDistance;
                                if (result >= CheckResult.Success)
                                {
                                    int leapBasedOnSpeed = ((owner.Speed >= 6) ? 3 : 2);
                                    int longDistance = totalResult % 5;
                                    int longDistanceGained = (longDistance < leapBasedOnSpeed) ? leapBasedOnSpeed : (longDistance > owner.Speed) ? owner.Speed : longDistance;
                                    longJumpDistance = (longDistanceGained + (owner.HasEffect(QEffectId.PowerfulLeap) ? 1 : 0) + 2);
                                }

                                // Handles the Long Jump and lands prone on a critical failure
                                Tile? tileToLeapTo = await GetLongJumpTileWithinDistance(leaper, startingTile, "Choose the tile to leap to. (2/2)", longJumpDistance);
                                if (tileToLeapTo != null)
                                {
                                    await leaper.SingleTileMove(tileToLeapTo, null);
                                }
                                if (result == CheckResult.CriticalFailure)
                                {
                                    await leaper.FallProne();
                                }
                            });

                            // Checks if the item needs to be reloaded
                            ((SelfTarget)blackPowderBoostTwoAction.Target).WithAdditionalRestriction((Creature reloader) =>
                            {
                                if (!FirearmUtilities.IsItemLoaded(firearm))
                                {
                                    return "Needs to be reloaded.";
                                }

                                return null;
                            });

                            // Adds all the posibilites for each weapon and finalizes the button
                            firearmBlackPowderBoostSection.AddPossibility(new ActionPossibility(blackPowderBoostTwoAction));

                            blackPowderBoostMenu.Subsections.Add(firearmBlackPowderBoostSection);
                        }

                        return blackPowderBoostMenu;
                    }

                    return null;
                };
                self.AfterYouTakeAction = async (QEffect dischargeItem, CombatAction action) =>
                {
                    if (action.ActionId == GunslingerActionIDs.BlackPowderBoost && action.Item != null)
                    {
                        FirearmUtilities.DischargeItem(action.Item);
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Alchemical Shot feat
        /// </summary>
        /// <param name="alchemicalShotFeat">The Alchemical Shot true feat object</param>
        private static void AddAlchemicalShotLogic(TrueFeat alchemicalShotFeat)
        {
            // Adds to the creature a state check to add the Alchemical Shot action to appropiate held weapons with each alchemical bomb
            alchemicalShotFeat.WithOnCreature(creature =>
            {
                creature.AddQEffect(new QEffect("Alchemical Shot {icon:TwoActions}", "Changes damage to match selected bomb and deals an addition 1d6 persistent damage")
                {
                    StateCheck = (QEffect permanentState) =>
                    {
                        List<Item> uniqueBombsHeld = GetAllUniqueBombs(permanentState.Owner);

                        permanentState.ProvideActionIntoPossibilitySection = (QEffect alchemicalShotEffect, PossibilitySection possibilitySection) =>
                        {
                            if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                            {
                                Creature owner = alchemicalShotEffect.Owner;
                                SubmenuPossibility alchemicalShotMenu = new SubmenuPossibility(IllustrationName.Bomb, "Alchemical Shot");

                                foreach (Item item in owner.HeldItems.Where(item => FirearmUtilities.IsItemFirearmOrCrossbow(item) && FirearmUtilities.IsItemLoaded(item) && item.WeaponProperties != null))
                                {
                                    // Creates a Alchemical Shot button
                                    PossibilitySection alchemicalShotSection = new PossibilitySection(item.Name);

                                    // For each bomb the bomb will be added as a strike modifier for weapon
                                    foreach (Item bomb in uniqueBombsHeld)
                                    {
                                        // Adjusts the damage type and creates a tempory item that will be used instead of the normal weapon.
                                        DamageKind alchemicalDamageType = (bomb != null && bomb.WeaponProperties != null) ? bomb.WeaponProperties.DamageKind : item.WeaponProperties.DamageKind;
                                        Item alchemicalBombLoadedWeapon = new Item(item.Illustration, item.Name, item.Traits.ToArray())
                                        {
                                            WeaponProperties = new WeaponProperties(item.WeaponProperties.Damage, alchemicalDamageType) { Sfx = item.WeaponProperties.Sfx }.WithRangeIncrement(item.WeaponProperties.RangeIncrement)
                                        };

                                        string alchemicalDamageString = alchemicalDamageType.ToString();
                                        CombatAction alchemicalShotAction = new CombatAction(permanentState.Owner, new SideBySideIllustration(item.Illustration, bomb.Illustration), "Alchemical Shot (" + bomb.Name + ")", [Trait.Basic, Trait.Strike],
                                            "Make a Strike that deals {Blue}" + alchemicalDamageString + "{/} instead of its normal damage type, and deals an additional {Blue}1d6{/} persistent {Blue}" + alchemicalDamageString + "{/} damage.", Target.Ranged(item.WeaponProperties.MaximumRange));
                                        alchemicalShotAction.Item = item;
                                        alchemicalShotAction.ActionCost = 2;

                                        // The shot will be fired and remove the selected bomb
                                        alchemicalShotAction.WithEffectOnEachTarget(async delegate (CombatAction action, Creature attacker, Creature defender, CheckResult result)
                                        {
                                            if (defender != null)
                                            {
                                                result = await permanentState.Owner.MakeStrike(defender, alchemicalBombLoadedWeapon);
                                                action.CheckResult = result;
                                                FirearmUtilities.DischargeItem(item);
                                                for (int i = 0; i < permanentState.Owner.HeldItems.Count; i++)
                                                {
                                                    if (permanentState.Owner.HeldItems.Contains(bomb))
                                                    {
                                                        permanentState.Owner.HeldItems.Remove(bomb);
                                                        break;
                                                    }
                                                    else if (permanentState.Owner.CarriedItems.Contains(bomb))
                                                    {
                                                        permanentState.Owner.CarriedItems.Remove(bomb);
                                                    }
                                                }
                                                if (result >= CheckResult.Success)
                                                {
                                                    defender.AddQEffect(QEffect.PersistentDamage("1d6", alchemicalDamageType));
                                                }
                                                else if (result == CheckResult.CriticalFailure)
                                                {
                                                    attacker.AddQEffect(QEffect.PersistentDamage("1d6", alchemicalDamageType));
                                                    item.Traits.Add(FirearmTraits.Misfired);
                                                }
                                            }

                                        });

                                        // Checks if the item needs to be reloaded
                                        ((CreatureTarget)alchemicalShotAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                                        {
                                            if (!FirearmUtilities.IsItemLoaded(item))
                                            {
                                                return Usability.NotUsable("Needs to be reloaded.");
                                            }
                                            else if (GetAllHeldBombs(owner).Count == 0)
                                            {
                                                return Usability.NotUsable("You have no more alchemical bombs.");
                                            }

                                            return Usability.Usable;
                                        });

                                        alchemicalShotSection.AddPossibility(new ActionPossibility(alchemicalShotAction));
                                    }

                                    alchemicalShotMenu.Subsections.Add(alchemicalShotSection);
                                }

                                return alchemicalShotMenu;
                            }

                            return null;
                        };
                    }
                });
            });
        }

        /// <summary>
        /// Adds the logic for the Hit the Dirt feat
        /// </summary>
        /// <param name="hitTheDirtFeat">The Hit the Dirt true feat object</param>
        private static void AddHitTheDirtLogic(TrueFeat hitTheDirtFeat)
        {
            // Adds a permanent Hit the Dirt reaction
            hitTheDirtFeat.WithPermanentQEffect("+2 Circumstance to AC, then Leap and fall prone", delegate (QEffect self)
            {
                self.YouAreTargeted = async (QEffect hitTheDirtEffect, CombatAction action) =>
                {
                    if (action.Owner != null && action.Owner.Occupies != null && hitTheDirtEffect.Owner != null && hitTheDirtEffect.Owner.HasLineOfEffectTo(action.Owner.Occupies) < CoverKind.Blocked && action.Owner.VisibleToHumanPlayer && action.HasTrait(Trait.Ranged) && await hitTheDirtEffect.Owner.Battle.AskToUseReaction(hitTheDirtEffect.Owner, "Use reaction to gain +2 circumstance bonus to AC for this attack then leap and fall prone?"))
                    {
                        hitTheDirtEffect.Owner.Overhead("hit the dirt", Color.Lime, hitTheDirtEffect.Owner.Name + " used hit the dirt as a reaction.");
                        hitTheDirtEffect.Owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfAnyTurn)
                        {
                            Id = GunslingerQEIDs.HitTheDirt,
                            BonusToDefenses = (QEffect q, CombatAction? action, Defense defense) =>
                            {
                                if (action?.HasTrait(Trait.Ranged) ?? false)
                                {
                                    return new Bonus(2, BonusType.Circumstance, "Hit the Dirt", true);
                                }

                                return null;
                            }
                        });
                    }
                };

                // Prompts the user to leap and sets them to prone
                self.AfterYouAreTargeted = async (QEffect cleanupEffects, CombatAction action) =>
                {
                    Creature owner = cleanupEffects.Owner;
                    if (owner.HasEffect(GunslingerQEIDs.HitTheDirt) && owner.HP > 0)
                    {
                        async Task<Item?> GetStrikeWeapon(List<Item> weapons)
                        {
                            if (weapons.Count == 2)
                            {
                                ChoiceButtonOption choice = await owner.AskForChoiceAmongButtons(new SideBySideIllustration(weapons[0].Illustration, weapons[1].Illustration), $"Strike with which weapon?", weapons[0].Name, weapons[1].Name, "Pass");
                                if (choice.Index == 2)
                                {
                                    return null;
                                }

                                return weapons[choice.Index];
                            }

                            return weapons.FirstOrDefault();
                        }

                        List<Item> validWeapons = owner.HeldItems.Where(item => FirearmUtilities.IsItemFirearmOrCrossbow(item) && FirearmUtilities.IsItemLoaded(item)).ToList();
                        bool hasLeapAndFire = owner.HasFeat(GunslingerFeatNames.LeapAndFire);
                        bool strikeNeedsToBeMadeAfterLeap = false;
                        if (hasLeapAndFire && action.Owner != null)
                        {
                            if (validWeapons.Count > 0)
                            {
                                Illustration illustration = (validWeapons.Count == 2) ? new SideBySideIllustration(validWeapons[0].Illustration, validWeapons[1].Illustration) : validWeapons[0].Illustration;
                                ChoiceButtonOption choice = await owner.AskForChoiceAmongButtons(illustration, $"Make a Strike against {action.Owner} as a free action?", "Before Leaping", "After Leaping", "Pass");
                                if (choice.Index == 1)
                                {
                                    strikeNeedsToBeMadeAfterLeap = true;
                                }
                                else if (choice.Index == 0)
                                {
                                    Item? weapon = await GetStrikeWeapon(validWeapons);
                                    if (weapon != null)
                                    {
                                        await owner.MakeStrike(action.Owner, weapon);
                                    }
                                }
                            }
                        }
                        owner.RemoveAllQEffects(qe => qe.Id == GunslingerQEIDs.HitTheDirt);
                        int leapDistance = ((owner.Speed >= 6) ? 3 : 2) + (owner.HasEffect(QEffectId.PowerfulLeap) ? 1 : 0);
                        CombatAction leapAction = CommonCombatActions.Leap(owner);
                        leapAction.EffectOnChosenTargets = null;
                        Tile? tileToLeapTo = await GetLeapTileWithinDistance(cleanupEffects.Owner, "Choose the tile to leap to.", leapDistance);
                        if (tileToLeapTo != null)
                        {
                            await owner.SingleTileMove(tileToLeapTo, leapAction);
                            if (strikeNeedsToBeMadeAfterLeap && action.Owner != null)
                            {
                                Item? weapon = await GetStrikeWeapon(validWeapons);
                                if (weapon != null)
                                {
                                    await owner.MakeStrike(action.Owner, weapon);
                                }
                            }
                        }

                        await owner.FallProne();
                    }
                };
            });
        }

        // <summary>
        /// Adds the logic for the Running Reload feat
        /// </summary>
        /// <param name="runningReloadFeat">The Running Reload true feat object</param>
        private static void AddRunningReloadLogic(TrueFeat runningReloadFeat)
        {
            // Adds a permanent Running Reload action if the appropiate weapon is held
            runningReloadFeat.WithPermanentQEffect("Stride and reload", delegate (QEffect self)
            {
                self.ProvideActionIntoPossibilitySection = (QEffect runningReloadEffect, PossibilitySection possibilitySection) =>
                {
                    if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                    {
                        SubmenuPossibility runningReloadMenu = new SubmenuPossibility(IllustrationName.WarpStep, "Running Reload");

                        foreach (Item heldItem in runningReloadEffect.Owner.HeldItems)
                        {
                            if (FirearmUtilities.IsItemFirearmOrCrossbow(heldItem) && heldItem.WeaponProperties != null)
                            {
                                PossibilitySection runningReloadSection = new PossibilitySection(heldItem.Name);
                                CombatAction itemAction = new CombatAction(runningReloadEffect.Owner, new SideBySideIllustration(heldItem.Illustration, IllustrationName.WarpStep), "Running Reload", [Trait.Basic], runningReloadFeat.RulesText, Target.Self()
                                .WithAdditionalRestriction((Creature user) =>
                                {
                                    if (FirearmUtilities.IsItemLoaded(heldItem) && !FirearmUtilities.IsMultiAmmoWeaponReloadable(heldItem))
                                    {
                                        return "Can not be reloaded.";
                                    }

                                    return null;
                                })).WithActionCost(1).WithItem(heldItem).WithEffectOnSelf(async (action, self) =>
                                {
                                    if (!await self.StrideAsync("Choose where to Stride with Running Reload.", allowCancel: true))
                                    {
                                        action.RevertRequested = true;
                                    }
                                    else
                                    {
                                        await FirearmUtilities.AwaitReloadItem(self, heldItem);
                                    }
                                });
                                ActionPossibility itemPossibility = new ActionPossibility(itemAction);

                                runningReloadSection.AddPossibility(itemPossibility);
                                runningReloadMenu.Subsections.Add(runningReloadSection);
                            }
                        }

                        return runningReloadMenu;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Sword and Pistol feat
        /// </summary>
        /// <param name="swordAndPistolFeat">The Sword and Pistol true feat object</param>
        private static void AddSwordAndPistolLogic(TrueFeat swordAndPistolFeat)
        {
            // Adds a permanent Effect that will adjust depending on if you attacked in melee or ranged with appropiate weapons
            swordAndPistolFeat.WithPermanentQEffect("After melee Strikes the target is debuffed against ranged Strikes, and after ranged Strikes the enemy is debuffed against melee Strikes.", delegate (QEffect self)
            {
                self.BeforeYourActiveRoll = async (QEffect addingEffects, CombatAction action, Creature defender) =>
                {
                    // If you attack within your melee range with a ranged Firearm or Crossbow, you gain a Melee buff 
                    if (action.HasTrait(Trait.Ranged) && !action.HasTrait(Trait.TwoHanded) && (action.HasTrait(Trait.Firearm) || action.HasTrait(Trait.Crossbow)) && addingEffects.Owner.DistanceTo(defender) == 1 && !addingEffects.Owner.QEffects.Any(qe => qe.Id == GunslingerQEIDs.SwordAndPistolMeleeBuff && qe.Tag != null && qe.Tag == defender))
                    {
                        addingEffects.Owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn)
                        {
                            Id = GunslingerQEIDs.SwordAndPistolMeleeBuff,
                            CannotExpireThisTurn = true,
                            Tag = defender,
                            BeforeYourActiveRoll = async (QEffect rollEffect, CombatAction action, Creature attackedCreature) =>
                            {
                                if (action.HasTrait(Trait.Strike) && action.HasTrait(Trait.Melee) && !action.HasTrait(Trait.TwoHanded) && defender == attackedCreature)
                                {
                                    QEffect flatFooted = QEffect.FlatFooted("Sword and Pistol");
                                    flatFooted.ExpiresAt = ExpirationCondition.EphemeralAtEndOfImmediateAction;
                                    attackedCreature.AddQEffect(flatFooted);
                                    rollEffect.Owner.RemoveAllQEffects(qe => qe.Id == GunslingerQEIDs.SwordAndPistolMeleeBuff && qe.Tag != null && qe.Tag == defender);
                                }
                            }
                        });
                    }

                    // If you attack with melee you gain a Ranged buff 
                    else if (action.HasTrait(Trait.Melee) && !action.HasTrait(Trait.TwoHanded) && !addingEffects.Owner.QEffects.Any(qe => qe.Id == GunslingerQEIDs.SwordAndPistolRangedBuff && qe.Tag != null && qe.Tag == defender))
                    {
                        addingEffects.Owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn)
                        {
                            // Adds an effect that will prevent reactions to this effect
                            Id = GunslingerQEIDs.SwordAndPistolRangedBuff,
                            CannotExpireThisTurn = true,
                            Tag = defender,
                            StateCheck = (QEffect q) =>
                            {
                                if (addingEffects.Owner.HasEffect(GunslingerQEIDs.SwordAndPistolRangedBuff))
                                {
                                    foreach (Item item in addingEffects.Owner.HeldItems.Concat(addingEffects.Owner.CarriedItems))
                                    {
                                        if (!item.HasTrait(Trait.DoesNotProvoke) && item.HasTrait(Trait.Ranged) && !item.HasTrait(Trait.TwoHanded) && (item.HasTrait(Trait.Firearm) || item.HasTrait(Trait.Crossbow)))
                                        {
                                            item.Traits.Add(GunslingerTraits.TemporaryDoesNotProvoke);
                                            item.Traits.Add(Trait.DoesNotProvoke);
                                        }
                                    }
                                }
                            },

                            // Checks if the target the same as the effect, if they are not the same a reaction should be prompted
                            YouBeginAction = async (QEffect startAction, CombatAction action) =>
                            {
                                if (action.ChosenTargets.ChosenCreature != null && action.ChosenTargets.ChosenCreature != defender)
                                {
                                    await startAction.Owner.ProvokeOpportunityAttacks(action);
                                }
                            },

                            // After a valid attack is done the effects should be removed
                            BeforeYourActiveRoll = async (QEffect rollEffect, CombatAction action, Creature attackedCreature) =>
                            {
                                if (action.HasTrait(Trait.Strike) && action.HasTrait(Trait.Ranged) && !action.HasTrait(Trait.TwoHanded) && (action.HasTrait(Trait.Firearm) || action.HasTrait(Trait.Crossbow)) && defender == attackedCreature)
                                {
                                    foreach (Item item in addingEffects.Owner.HeldItems.Concat(addingEffects.Owner.CarriedItems))
                                    {
                                        if (item.HasTrait(GunslingerTraits.TemporaryDoesNotProvoke))
                                        {
                                            item.Traits.Remove(Trait.DoesNotProvoke);
                                            item.Traits.Remove(GunslingerTraits.TemporaryDoesNotProvoke);
                                        }
                                    }
                                    rollEffect.Owner.RemoveAllQEffects(qe => qe.Id == GunslingerQEIDs.SwordAndPistolRangedBuff && qe.Tag != null && qe.Tag == defender);
                                }
                            }
                        }); ;
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Pistol Twirl feat
        /// </summary>
        /// <param name="pistolTwirlFeat">The Pistol Twirl true feat object</param>
        private static void AddPistolTwirlLogic(TrueFeat pistolTwirlFeat)
        {
            // Adds a permananet Pistol Twirl action for the appropiate weapons
            pistolTwirlFeat.WithPermanentQEffect("Ranged Feint", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (FirearmUtilities.IsItemFirearmOrCrossbow(item) && FirearmUtilities.IsItemLoaded(item) && !item.HasTrait(Trait.TwoHanded) && item.WeaponProperties != null)
                    {
                        bool hasShowstopper = self.Owner.HasFeat(GunslingerFeatNames.Showstopper);

                        Target target = (hasShowstopper) ?
                            Target.EnemiesOnlyEmanation(item.WeaponProperties.RangeIncrement) :
                            Target.Ranged(item.WeaponProperties.RangeIncrement);

                        string description = pistolTwirlFeat.RulesText;
                        if (hasShowstopper)
                        {
                            description = pistolTwirlFeat.RulesText.Replace("an opponent", "{Blue}all opponents{/Blue}").Replace("If you succeed,", "{Blue}For each foe you succeed,{/Blue}").Replace("On a critical failure,", "{Blue}For each foe you critical fail,{/Blue}");
                        }

                        // Creates the action and handles the success results of the actions
                        CombatAction pistolTwirlAction = new CombatAction(self.Owner, new SideBySideIllustration(item.Illustration, IllustrationName.Feint), "Pistol Twirl", [Trait.Basic], description, target).WithActionCost(1).WithItem(item)
                        .WithActiveRollSpecification(new ActiveRollSpecification(TaggedChecks.SkillCheck(Skill.Deception), Checks.DefenseDC(Defense.Perception)))
                        .WithActionId(GunslingerActionIDs.PistolTwirl);
                        pistolTwirlAction.WithEffectOnEachTarget(async delegate (CombatAction pistolTwirl, Creature attacker, Creature defender, CheckResult result)
                        {
                            if (attacker.HasEffect(GunslingerQEIDs.ShowstopperRoll))
                            {
                                QEffect? showstopperRoll = attacker.QEffects.FirstOrDefault(qEffect => qEffect.Id == GunslingerQEIDs.ShowstopperRoll);

                                if (showstopperRoll != null && showstopperRoll.Tag != null && showstopperRoll.Tag is int d20Roll)
                                {
                                    CheckBreakdown breakdown = CombatActionExecution.BreakdownAttack(pistolTwirlAction, defender);
                                    CheckBreakdownResult breakdownResult = new CheckBreakdownResult(breakdown, d20Roll);
                                    string resultString = breakdown.DescribeWithFinalRollTotal(breakdownResult);
                                    defender.Battle.Log("Vs. " + defender + $" ({breakdownResult.D20Roll + breakdown.TotalCheckBonus.WithPlus()}={breakdownResult.D20Roll + breakdown.TotalCheckBonus} vs. {breakdown.TotalDC}).", pistolTwirlAction.Name, resultString);
                                    result = breakdownResult.CheckResult;
                                }
                            }

                            switch (result)
                            {
                                case CheckResult.CriticalSuccess:
                                    defender.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfSourcesTurn)
                                    {
                                        Name = "Pistol Twirl",
                                        Source = attacker,
                                        CannotExpireThisTurn = true,
                                        Illustration = item.Illustration,
                                        Description = "Falt-footed against " + attacker.Name + "'s next melee or ranged attack",
                                        YouAreTargeted = async (QEffect targeted, CombatAction action) =>
                                        {
                                            if (action.Owner != null && action.Owner == attacker && (action.HasTrait(Trait.Melee) || action.HasTrait(Trait.Ranged)))
                                            {
                                                QEffect flatFooted = QEffect.FlatFooted("Pistol Twirl");
                                                flatFooted.ExpiresAt = ExpirationCondition.Immediately;
                                                defender.AddQEffect(flatFooted);
                                            }
                                        }
                                    });
                                    break;
                                case CheckResult.Success:
                                    defender.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfSourcesTurn)
                                    {
                                        Name = "Pistol Twirl",
                                        Source = attacker,
                                        Illustration = item.Illustration,
                                        Description = "Falt-footed against " + attacker.Name + "'s next melee or ranged attack",
                                        YouAreTargeted = async (QEffect targeted, CombatAction action) =>
                                        {
                                            if (action.Owner != null && action.Owner == attacker && (action.HasTrait(Trait.Melee) || action.HasTrait(Trait.Ranged)))
                                            {
                                                QEffect flatFooted = QEffect.FlatFooted("Pistol Twirl");
                                                flatFooted.ExpiresAt = ExpirationCondition.Immediately;
                                                defender.AddQEffect(flatFooted);
                                            }
                                        }
                                    });
                                    break;
                                case CheckResult.CriticalFailure:
                                    attacker.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn)
                                    {
                                        CannotExpireThisTurn = true,
                                        YouAreTargeted = async (QEffect targeted, CombatAction action) =>
                                        {
                                            if (action.Owner != null && action.Owner == defender && (action.HasTrait(Trait.Melee) || action.HasTrait(Trait.Ranged)))
                                            {
                                                QEffect flatFooted = QEffect.FlatFooted("Pistol Twirl");
                                                flatFooted.ExpiresAt = ExpirationCondition.Immediately;
                                                attacker.AddQEffect(flatFooted);
                                            }
                                        }
                                    });
                                    break;
                            }
                        });

                        if (hasShowstopper)
                        {
                            pistolTwirlAction.WithNoSaveFor((CombatAction action, Creature creature) => true);
                        }

                        return pistolTwirlAction;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Risky Reload feat
        /// </summary>
        /// <param name="riskyReloadFeat">The Risky Reload true feat object</param>
        private static void AddRiskyReloadLogic(TrueFeat riskyReloadFeat)
        {
            // Adds a permanent Running Reload action if the appropiate weapon is held
            riskyReloadFeat.WithPermanentQEffect("Reload and Strike", delegate (QEffect self)
            {
                self.ProvideActionIntoPossibilitySection = (QEffect riskyReloadEffect, PossibilitySection possibilitySection) =>
                {
                    if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                    {
                        SubmenuPossibility riskyReloadMenu = new SubmenuPossibility(IllustrationName.GenericCombatManeuver, "Risky Reload");

                        foreach (Item heldItem in riskyReloadEffect.Owner.HeldItems)
                        {
                            if (FirearmUtilities.IsItemFirearmOrCrossbow(heldItem) && heldItem.WeaponProperties != null)
                            {
                                PossibilitySection riskyReloadSection = new PossibilitySection(heldItem.Name);
                                // Creates the strike and reloads and misfires the weapon if the attack misses
                                CombatAction basicStrike = riskyReloadEffect.Owner.CreateStrike(heldItem);
                                CombatAction riskyReloadAction = new CombatAction(riskyReloadEffect.Owner, new SideBySideIllustration(heldItem.Illustration, IllustrationName.TrueStrike), "Risky Reload", [Trait.Flourish, Trait.Basic], riskyReloadFeat.RulesText, basicStrike.Target).WithActionCost(1).WithItem(heldItem);
                                // HACK: Hotfix for null ref StrikeRules error
                                riskyReloadAction.StrikeModifiers = basicStrike.StrikeModifiers;
                                riskyReloadAction.Description = StrikeRules.CreateBasicStrikeDescription4(riskyReloadAction.StrikeModifiers, prologueText: "Reload your weapon.");
                                //riskyReloadAction.WithActiveRollSpecification(new ActiveRollSpecification(Checks.Attack(heldItem, self.Owner.Actions.AttackedThisManyTimesThisTurn), Checks.DefenseDC(Defense.AC)));
                                riskyReloadAction.WithEffectOnEachTarget(async delegate (CombatAction riskyReload, Creature attacker, Creature defender, CheckResult result)
                                {
                                    if (heldItem.HasTrait(FirearmTraits.DoubleBarrel))
                                    {
                                        heldItem.EphemeralItemProperties.AmmunitionLeftInMagazine++;
                                        heldItem.EphemeralItemProperties.NeedsReload = false;

                                    }
                                    else
                                    {
                                        await attacker.CreateReload(heldItem).WithActionCost(0).WithItem(heldItem).AllExecute();
                                    }

                                    if (!heldItem.EphemeralItemProperties.NeedsReload)
                                    {
                                        CheckResult strikeResult = await riskyReload.Owner.MakeStrike(defender, heldItem);
                                        if (strikeResult <= CheckResult.Failure && !heldItem.HasTrait(FirearmTraits.Misfired))
                                        {
                                            heldItem.Traits.Add(FirearmTraits.Misfired);
                                        }
                                    }
                                    else
                                    {
                                        riskyReloadEffect.Owner.Battle.Log("A strike with " + heldItem.Name + " could not be made.");
                                    }
                                });

                                // Checks if the item needs to be reloaded
                                ((CreatureTarget)riskyReloadAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                                {
                                    if (FirearmUtilities.IsItemLoaded(heldItem) && !FirearmUtilities.IsMultiAmmoWeaponReloadable(heldItem))
                                    {
                                        return Usability.NotUsable("Can not be reloaded.");
                                    }
                                    else if (heldItem.WeaponProperties != null && (heldItem.HasTrait(Trait.Repeating) || heldItem.HasTrait(Trait.Repeating6) || heldItem.HasTrait(Trait.Repeating8)) && heldItem.EphemeralItemProperties.ReloadActionsAlreadyTaken < (attacker.CarriesItem(ItemName.ShootistBandolier) ? 1 : 2))
                                    {
                                        return Usability.NotUsable("This repeating weapon needs to be reloaded more before you can reload and strike.");
                                    }


                                    return Usability.Usable;
                                });

                                ((CreatureTarget)riskyReloadAction.Target).CreatureTargetingRequirements.RemoveAll(requirement => requirement is WeaponIsLoadedCreatureTargetingRequirement);

                                riskyReloadAction.WithTargetingTooltip((action, defender, index) =>
                                {
                                    CombatAction strike = action.Owner.CreateStrike(heldItem);
                                    return CombatActionExecution.BreakdownAttackForTooltip(strike, defender).TooltipDescription;
                                });

                                ActionPossibility riskyReloadPossibility = new ActionPossibility(riskyReloadAction);

                                riskyReloadSection.AddPossibility(riskyReloadPossibility);
                                riskyReloadMenu.Subsections.Add(riskyReloadSection);
                            }
                        }

                        return riskyReloadMenu;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Crossbow Crack Shot feat
        /// </summary>
        /// <param name="crossbowCrackShotFeat">The Crossbow Crack Shot true feat object</param>
        private static void AddCrossbowCrackShotLogic(TrueFeat crossbowCrackShotFeat)
        {
            // Adds a Permanent effect for strikes that are crossbows
            crossbowCrackShotFeat.WithPermanentQEffect("Reloading increase range by +10 and adds +1/+2 precision damage", delegate (QEffect self)
            {
                self.AfterYouTakeAction = async (QEffect crossbowCrackshotEffect, CombatAction action) =>
                {
                    if (GetReloadAIDs().Contains(action.ActionId) && !crossbowCrackshotEffect.Owner.HasEffect(GunslingerQEIDs.CrossbowCrackShot))
                    {
                        if (action.Item == null)
                        {
                            action.Item = crossbowCrackshotEffect.Owner.HeldItems.FirstOrDefault(item => item.HasTrait(Trait.Crossbow) && FirearmUtilities.IsItemLoaded(item));
                        }
                        if (action.Item != null && action.Item.HasTrait(Trait.Crossbow) && action.Item.WeaponProperties != null) // Base Reload has null action.Item
                        {
                            Item crossbow = action.Item;
                            crossbow.WeaponProperties.WithRangeIncrement(crossbow.WeaponProperties.RangeIncrement + 2);
                            crossbowCrackshotEffect.Owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtStartOfYourTurn)
                            {
                                Id = GunslingerQEIDs.CrossbowCrackShot,
                                Tag = crossbow,
                                BonusToDamage = (QEffect bonusToDamage, CombatAction action, Creature defender) =>
                                {
                                    if (action.Item != null && action.Item == crossbow)
                                    {
                                        Creature attacker = bonusToDamage.Owner;
                                        QEffect? cbcsEffect = bonusToDamage.Owner.QEffects.FirstOrDefault(qe => qe.Id == GunslingerQEIDs.CrossbowCrackShot);
                                        if (cbcsEffect != null)
                                        {
                                            cbcsEffect.ExpiresAt = ExpirationCondition.Immediately;
                                        }

                                        int backstabberDamage = (crossbow.HasTrait(Trait.Backstabber) && defender.IsFlatFootedTo(attacker, action)) ? 2 : 0;
                                        crossbow.WeaponProperties.WithRangeIncrement(crossbow.WeaponProperties.RangeIncrement - 2);
                                        return new Bonus(crossbow.WeaponProperties.DamageDieCount + backstabberDamage, BonusType.Untyped, "Crossbow Crack Shot" + ((backstabberDamage > 0) ? " (Backstabber)" : string.Empty) + " precision damage", true);
                                    }

                                    return null;
                                },
                            });
                        }
                    }
                };

                // Cleans up the effect if effect was just used
                self.StateCheck = (QEffect state) =>
                {
                    QEffect? cbcsEffect = state.Owner.QEffects.FirstOrDefault(qe => qe.Id == GunslingerQEIDs.CrossbowCrackShot);
                    if (cbcsEffect != null && cbcsEffect.ExpiresAt == ExpirationCondition.Immediately && cbcsEffect.Tag != null && cbcsEffect.Tag is Item crossbow && crossbow.WeaponProperties != null)
                    {

                        state.Owner.RemoveAllQEffects(qe => qe.Id == GunslingerQEIDs.CrossbowCrackShot);
                    }
                };

                // If the effect is not used the adjustments still need to be cleaned up
                self.EndOfAnyTurn = (QEffect endOfTurn) =>
                {
                    if (endOfTurn.Owner.HasEffect(GunslingerQEIDs.CrossbowCrackShot))
                    {
                        QEffect? cbcsEffect = endOfTurn.Owner.QEffects.FirstOrDefault(qe => qe.Id == GunslingerQEIDs.CrossbowCrackShot);
                        if (cbcsEffect != null && cbcsEffect.Tag != null && cbcsEffect.Tag is Item crossbow && crossbow.WeaponProperties != null)
                        {
                            crossbow.WeaponProperties.WithRangeIncrement(crossbow.WeaponProperties.RangeIncrement - 2);
                        }
                        if (cbcsEffect != null)
                        {
                            endOfTurn.Owner.RemoveAllQEffects(qe => qe.Id == GunslingerQEIDs.CrossbowCrackShot);
                        }
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Defensive Araments feat
        /// </summary>
        /// <param name="defensiveAramentsFeat">The Defensive Araments true feat object</param>
        private static void AddDefensiveAramentsLogic(TrueFeat defensiveAramentsFeat)
        {
            // Adds a permananet effect that adds the Parry trait to items that don't have it when appropiate
            defensiveAramentsFeat.WithPermanentQEffect("Adds or increase Parry trait", delegate (QEffect self)
            {
                self.StateCheck = (QEffect state) =>
                {
                    foreach (Item item in state.Owner.HeldItems)
                    {
                        if (!item.HasTrait(FirearmTraits.Parry) && FirearmUtilities.IsItemFirearmOrCrossbow(item) && item.HasTrait(Trait.TwoHanded))
                        {
                            item.Traits.Add(FirearmTraits.Parry);
                            item.Traits.Add(GunslingerTraits.TemporaryParry);
                        }
                    }
                };

                // Adjusts the bonus for items that already have the parry trait
                self.BonusToDefenses = (QEffect bonusToAC, CombatAction? action, Defense defense) =>
                {
                    QEffect? parryQEffect = bonusToAC.Owner.QEffects.FirstOrDefault(qe => qe.Id == FirearmQEIDs.Parry);
                    if (defense == Defense.AC && bonusToAC.Owner.HasEffect(FirearmQEIDs.Parry) && parryQEffect != null && parryQEffect.Tag != null && parryQEffect.Tag is Item item)
                    {
                        if (item.HasTrait(FirearmTraits.Parry) && !item.HasTrait(GunslingerTraits.TemporaryParry))
                        {
                            return new Bonus(2, BonusType.Circumstance, "Parry (Defensive Armaments)", true);
                        }
                    }

                    return null;
                };

                // Handles cleanup for when you drop or stow
                self.YouBeginAction = async (QEffect actionTakenCleanup, CombatAction action) =>
                {
                    // Checks if the last action was a drop or stow
                    string actionName = action.Name.ToLower();
                    if (actionName != null && (actionName.Contains("drop") || actionName.Contains("stow")))
                    {
                        // Collects all the temporary parry items for cleanup and handles it
                        Item? tempParrytem = self.Owner.HeldItems.FirstOrDefault(item => item.HasTrait(GunslingerTraits.TemporaryParry));
                        if (tempParrytem != null && actionName.Contains(tempParrytem.Name.ToLower()) && tempParrytem.HasTrait(GunslingerTraits.TemporaryParry))
                        {
                            tempParrytem.Traits.Remove(FirearmTraits.Parry);
                            tempParrytem.Traits.Remove(GunslingerTraits.TemporaryParry);
                            self.Owner.HeldItems.Remove(tempParrytem);
                        }
                    }
                };

                // Handles cleanup when you fall unconsious
                self.YouAreDealtLethalDamage = async (QEffect self, Creature attacker, DamageStuff damage, Creature defender) =>
                {
                    // Collects all the temporary parry items for cleanup and handles it
                    Item? tempParrytem = self.Owner.HeldItems.FirstOrDefault(item => item.HasTrait(GunslingerTraits.TemporaryParry));
                    if (tempParrytem != null && tempParrytem.HasTrait(GunslingerTraits.TemporaryParry))
                    {
                        tempParrytem.Traits.Remove(FirearmTraits.Parry);
                        tempParrytem.Traits.Remove(GunslingerTraits.TemporaryParry);
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Fake Out feat
        /// </summary>
        /// <param name="fakeOutFeat">The Fake Out true feat object</param>
        private static void AddFakeOutLogic(TrueFeat fakeOutFeat)
        {
            // Adds a permanent effect with various pieces for each segment of the game state
            fakeOutFeat.WithPermanentQEffect("Aid ally Attack with a Strike", delegate (QEffect fakeOutEffect)
            {
                // Start of combat the tracking Fakeout effect is added
                fakeOutEffect.StartOfCombat = async (QEffect startOfCombat) =>
                {
                    fakeOutEffect.Owner.AddQEffect(new QEffect()
                    {
                        Id = GunslingerQEIDs.FakeOut,
                        Tag = new List<Creature>()
                    });
                };

                // Add the start of the turn the tracking effect has it's list of creatures cleared
                fakeOutEffect.StartOfYourPrimaryTurn = async (QEffect startOfTurn, Creature self) =>
                {
                    QEffect? fakeOutTrackingEffect = startOfTurn.Owner.QEffects.FirstOrDefault(qe => qe.Id == GunslingerQEIDs.FakeOut);
                    if (fakeOutTrackingEffect != null)
                    {
                        fakeOutTrackingEffect.Tag = new List<Creature>();
                    }
                };

                // After attacking that defender is adding to the tacking effect
                fakeOutEffect.BeforeYourActiveRoll = async (QEffect beforeAttackRoll, CombatAction action, Creature defender) =>
                {
                    QEffect? fakeOutTrackingEffect = beforeAttackRoll.Owner.QEffects.FirstOrDefault(qe => qe.Id == GunslingerQEIDs.FakeOut);
                    if (fakeOutTrackingEffect != null && fakeOutEffect.Tag != null && fakeOutEffect.Tag is List<Creature> creatures)
                    {
                        creatures.Add(defender);
                    }
                };
            });

            // Handles the aid reaction for all allies
            ModManager.RegisterActionOnEachCreature(creature =>
            {
                if (creature.OwningFaction == null || creature.OwningFaction.IsPlayer)
                {
                    creature.AddQEffect(new QEffect()
                    {
                        // When an ally contains the Fakeout action and take a reaction a prompt is asked if Fakeout should be used
                        BeforeYourActiveRoll = async (QEffect beforeAttackRoll, CombatAction action, Creature defender) =>
                        {
                            Creature[] alliesWithFakeout = beforeAttackRoll.Owner.Battle.AllCreatures.Where(battleCreature => battleCreature.OwningFaction == beforeAttackRoll.Owner.OwningFaction && battleCreature.HasEffect(GunslingerQEIDs.FakeOut) && battleCreature.Actions.CanTakeReaction()).ToArray();
                            foreach (Creature ally in alliesWithFakeout)
                            {
                                if (ally == beforeAttackRoll.Owner || action.Name == "Aid Strike" || ally.HasLineOfEffectTo(defender.Occupies) == CoverKind.Blocked || !defender.VisibleToHumanPlayer)
                                {
                                    continue;
                                }

                                // Collects the effects and items from the ally using Fakeout and begins building that aid strike subaction
                                QEffect? fakeOutTrackingEffect = ally.QEffects.FirstOrDefault(qe => qe.Id == GunslingerQEIDs.FakeOut);
                                Item? mainWeapon = ally.HeldItems.FirstOrDefault(item => FirearmUtilities.IsItemFirearmOrCrossbow(item));
                                if (mainWeapon != null && FirearmUtilities.IsItemLoaded(mainWeapon) && fakeOutTrackingEffect != null && fakeOutTrackingEffect.Tag != null && fakeOutTrackingEffect.Tag is List<Creature> creaturesAttacked)
                                {
                                    // Prompts the user to use the reaction for this effect
                                    string fakeOutTargetTextAddition = (creaturesAttacked.Contains(defender)) ? " (+1 circumstance bonus to this)" : string.Empty;
                                    if (action.HasTrait(Trait.Attack) && !action.Name.StartsWith("Aid Strike") && ally.HasLineOfEffectTo(defender.Occupies) < CoverKind.Blocked && ally.DistanceTo(defender) <= mainWeapon.WeaponProperties?.RangeIncrement && await creature.Battle.AskToUseReaction(ally, "Make an attack roll to Aid the triggering attack." + fakeOutTargetTextAddition))
                                    {
                                        CombatAction aidStrike = ally.CreateStrike(mainWeapon);
                                        aidStrike.ActionCost = 0;
                                        aidStrike.WithExtraTrait(FirearmTraits.IgnoreDoubleBarrel);
                                        aidStrike.ProjectileKind = ProjectileKind.None;
                                        aidStrike.WithSoundEffect(ally.HasTrait(Trait.Female) ? SfxName.Intimidate : SfxName.MaleIntimidate);
                                        // HACK: Since Aid is not in base DD, this name should not be changed for mod support
                                        aidStrike.Name = "Aid Strike (" + mainWeapon.Name + ")";
                                        aidStrike.Traits.Add(Trait.ReactiveAttack);
                                        aidStrike.Item = mainWeapon;
                                        aidStrike.ChosenTargets = action.ChosenTargets;
                                        aidStrike.StrikeModifiers.AdditionalBonusesToAttackRoll = [(creaturesAttacked.Contains(defender)) ? new Bonus(1, BonusType.Circumstance, "Attacked last round") : null];
                                        aidStrike.WithActiveRollSpecification(new ActiveRollSpecification(Checks.Attack(mainWeapon, ally.Actions.AttackedThisManyTimesThisTurn), Checks.FlatDC((PlayerProfile.Instance.IsBooleanOptionEnabled("MoreBasicActions.AidDCIs15") ? 15 : 20))));
                                        aidStrike.EffectOnOneTarget = null;
                                        aidStrike.EffectOnChosenTargets = null;
                                        aidStrike.WithEffectOnEachTarget(async delegate (CombatAction aidAction, Creature attacker, Creature defender, CheckResult result)
                                        {
                                            QEffect createAidQEffect(CheckResult checkResult, Proficiency proficiency)
                                            {
                                                int bonusAmount = 0;
                                                switch (result)
                                                {
                                                    case CheckResult.CriticalSuccess:
                                                        if (proficiency == Proficiency.Legendary)
                                                        {
                                                            bonusAmount = 4;
                                                        }
                                                        else if (proficiency == Proficiency.Master)
                                                        {
                                                            bonusAmount = 3;
                                                        }
                                                        else
                                                        {
                                                            bonusAmount = 2;
                                                        }
                                                        break;
                                                    case CheckResult.Success:
                                                        bonusAmount = 1;
                                                        break;
                                                    case CheckResult.CriticalFailure:
                                                        bonusAmount = -1;
                                                        break;
                                                }


                                                return new QEffect("Aid", $"You gain a {(bonusAmount < 1 ? "-" : "+")}{bonusAmount} Circumstance bonus to the next attack roll.")
                                                {
                                                    BonusToAttackRolls = (QEffect bonusToAttackRoll, CombatAction action, Creature? creature) =>
                                                    {
                                                        return new Bonus(bonusAmount, BonusType.Circumstance, "Aid", bonusAmount >= 0);
                                                    },
                                                    AfterYouMakeAttackRoll = (QEffect afterAttackRoll, CheckBreakdownResult result) =>
                                                    {
                                                        afterAttackRoll.ExpiresAt = ExpirationCondition.Immediately;
                                                    },
                                                    Illustration = IllustrationName.GenericCombatManeuver
                                                };
                                            }

                                            // Depending on the attacks result the original attacker gains a bonus
                                            beforeAttackRoll.Owner.AddQEffect(createAidQEffect(result, beforeAttackRoll.Owner.Proficiencies.Get(mainWeapon.Traits)));
                                        });


                                        //// Builds the strike for the aid strike
                                        //CombatAction aidStrike = new CombatAction(ally, new SimpleIllustration(IllustrationName.None), "Aid Strike (" + mainWeapon.Name + ")", [Trait.Ranged], "{b}Critical Success{/b} Your ally gains a +2 circumstance bonus to the triggering action.\n\n\"{b}Success{/b} Your ally gains a +1 circumstance bonus to the triggering action.\n\n\"{b}Critical Failure{/b} Your ally gains a -1 circumstance penalty to the triggering action.\n\n", Target.Ranged(mainWeapon.WeaponProperties.MaximumRange));
                                        //aidStrike.ActionCost = 0;
                                        //aidStrike.Item = mainWeapon;
                                        //aidStrike.Traits.CombatAction = aidStrike;
                                        //aidStrike.ChosenTargets = action.ChosenTargets;
                                        //CalculatedNumberProducer attackCheck = Checks.Attack(mainWeapon);
                                        //attackCheck.WithExtraBonus((Func<CombatAction, Creature, Creature?, Bonus?>)((combatAction, demoralizer, target) => ((creaturesAttacked.Contains(defender)) ? new Bonus(1, BonusType.Circumstance, "Attacked last round") : (Bonus)null)));
                                        //aidStrike.WithActiveRollSpecification(new ActiveRollSpecification(attackCheck, Checks.FlatDC(15)));
                                        //aidStrike.WithEffectOnEachTarget(async delegate (CombatAction aidAction, Creature attacker, Creature defender, CheckResult result)
                                        //{
                                        //    // Depending on the attacks result the original attacker gains a bonus
                                        //    switch (result)
                                        //    {
                                        //        case CheckResult.CriticalSuccess:
                                        //            beforeAttackRoll.Owner.AddQEffect(new QEffect(ExpirationCondition.Never)
                                        //            {
                                        //                BonusToAttackRolls = (QEffect bonusToAttackRoll, CombatAction action, Creature? creature) =>
                                        //                {
                                        //                    return new Bonus(2, BonusType.Circumstance, "Aid", true);
                                        //                }
                                        //            });
                                        //            break;
                                        //        case CheckResult.Success:
                                        //            beforeAttackRoll.Owner.AddQEffect(new QEffect(ExpirationCondition.Never)
                                        //            {
                                        //                BonusToAttackRolls = (QEffect bonusToAttackRoll, CombatAction action, Creature? creature) =>
                                        //                {
                                        //                    return new Bonus(1, BonusType.Circumstance, "Aid", true);
                                        //                }
                                        //            });
                                        //            break;
                                        //        case CheckResult.CriticalFailure:
                                        //            beforeAttackRoll.Owner.AddQEffect(new QEffect(ExpirationCondition.Never)
                                        //            {
                                        //                BonusToAttackRolls = (QEffect bonusToAttackRoll, CombatAction action, Creature? creature) =>
                                        //                {
                                        //                    return new Bonus(-1, BonusType.Circumstance, "Aid", false);
                                        //                }
                                        //            });
                                        //            break;
                                        //    }
                                        //});

                                        await aidStrike.AllExecute();
                                    }
                                }
                            }
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds the logic for the Drifter's Juke feat
        /// </summary>
        /// <param name="driftersJukeFeat">The Drifter's Juke true feat object</param>
        private static void AddDriftersJukeLogic(TrueFeat driftersJukeFeat)
        {
            // Provides the effect that adds the Drifter's Juke as a main action
            driftersJukeFeat.WithPermanentQEffect("Step, Strike, Step, Strike (One Melee Strike, One Ranged Strike)", delegate (QEffect self)
            {
                self.ProvideMainAction = (QEffect driftersJukeEffect) =>
                {
                    Creature owner = driftersJukeEffect.Owner;

                    // Hides the action if the requirements of holding a loaded firearm and a melee weapon or empty
                    if (owner.HeldItems.Count(item => FirearmUtilities.IsItemFirearmOrCrossbow(item) && FirearmUtilities.IsItemLoaded(item) && !item.HasTrait(FirearmTraits.Misfired) && item.WeaponProperties != null) != 1)
                    {
                        return null;
                    }

                    Item firearm = FirearmUtilities.IsItemFirearmOrCrossbow(owner.HeldItems[0]) ? owner.HeldItems[0] : owner.HeldItems[1];
                    Item otherWeapon = (owner.HeldItems.Count > 1) ? (owner.HeldItems[0] == firearm) ? owner.HeldItems[1] : owner.HeldItems[0] : owner.UnarmedStrike;

                    if (firearm.HasTrait(FirearmTraits.Bayonet) && firearm.Tag != null && firearm.Tag is Item bayonet)
                    {
                        otherWeapon = bayonet;
                    }

                    if (!otherWeapon.HasTrait(Trait.Melee))
                    {
                        return null;
                    }

                    // Returns the main action
                    return new ActionPossibility(new CombatAction(driftersJukeEffect.Owner, new SideBySideIllustration(firearm.Illustration, otherWeapon.Illustration), "Drifter's Juke", [Trait.Flourish], "{b}Requirements{/b} You're wielding a firearm or crossbow in one hand, and your other hand is either wielding a melee weapon or is empty.\n\nYou may Step, make a Strike, Step, and make another Strike (Each is opptional). One Strike must be a ranged Strike using your firearm or crossbow, and the other must be a melee Strike using your melee weapon or unarmed attack.", Target.Self())
                        .WithActionCost(2)
                        .WithEffectOnSelf(async (CombatAction action, Creature innerSelf) =>
                        {
                            // A helper method to handle the strikes and steps
                            async Task HandleStrikes(Item weapon)
                            {
                                // Adds the weapon to useage
                                CombatAction strike = innerSelf.CreateStrike(weapon).WithActionCost(0);
                                List<Option> possibilities = new List<Option>();
                                GameLoop.AddDirectUsageOnCreatureOptions(strike, possibilities, true);

                                // Creates the possibilites and prompts for user selection
                                if (possibilities.Count > 0)
                                {
                                    Option chosenOption;
                                    if (possibilities.Count >= 2)
                                    {
                                        var result = await innerSelf.Battle.SendRequest(new AdvancedRequest(innerSelf, "Choose a creature to Strike.", possibilities)
                                        {
                                            TopBarText = "Choose a creature to Strike.",
                                            TopBarIcon = weapon.Illustration
                                        });
                                        chosenOption = result.ChosenOption;
                                    }
                                    else
                                    {
                                        chosenOption = possibilities[0];
                                    }
                                    await chosenOption.Action();
                                }
                            }

                            // Steps then, Strikes with a choice, then Step then strike with the remianing choice
                            bool didMove = await innerSelf.StrideAsync("Choose where to step.", allowStep: true, maximumFiveFeet: true, allowPass: true, allowCancel: true);
                            if (didMove)
                            {
                                ChoiceButtonOption choice = await innerSelf.AskForChoiceAmongButtons(IllustrationName.QuestionMark, "Choose which Strike to use first.", firearm.BaseItemName.HumanizeTitleCase2(), otherWeapon.BaseItemName.HumanizeTitleCase2(), "Pass");
                                Item remainingWeapon = firearm;
                                if (choice.Index != 2)
                                {
                                    Item weapon = (choice.Index == 0) ? firearm : otherWeapon;
                                    remainingWeapon = (choice.Index == 0) ? otherWeapon : firearm;
                                    await HandleStrikes(weapon);
                                }
                                await innerSelf.StrideAsync("Choose where to step.", allowStep: true, maximumFiveFeet: true, allowPass: true, allowCancel: false);
                                if (await innerSelf.AskForConfirmation(remainingWeapon.Illustration, "Make a strike?", "Yes"))
                                {
                                    await HandleStrikes(remainingWeapon);
                                }
                            }
                            else
                            {
                                action.RevertRequested = true;
                            }
                        }));
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Pistolero's Challenge feat
        /// </summary>
        /// <param name="pistolerosChallengeFeat">The Pistolero's Challenge true feat object</param>
        private static void AddPistolerosChallengeLogic(TrueFeat pistolerosChallengeFeat)
        {
            // Provides the effect that adds the Pistolero's Challenge as a main action
            pistolerosChallengeFeat.WithPermanentQEffect("Callenge an emeny to gain increased damage against them.", delegate (QEffect self)
            {
                self.ProvideMainAction = (QEffect pistolerosChallengeEffect) =>
                {
                    PossibilitySection challengeSection = new PossibilitySection("Challenge");

                    CombatAction CreateChallengeAction(string actionName, Trait skill)
                    {
                        Skill skillToUse = (skill == Trait.Deception) ? Skill.Intimidation : Skill.Deception;

                        return new CombatAction(pistolerosChallengeEffect.Owner, IllustrationName.GenericCombatManeuver, actionName, [Trait.Auditory, Trait.Flourish, Trait.Linguistic, Trait.Mental], "Make a " + actionName + " check against a creature within 30 feet against their Will DC. The target will be immune to this for the rest of the encounter. If you succeed, they are your challenged foe, and you can only have 1 challenged foe at a time.\n\n{b}Success{/b} You and the target gain a +2 status bonus to damage rolls with Strikes against each other. If you are a master " + actionName + ", the bonus increases to +3, and if you're legendary it is instead +4.\n{b}Critical Failure{/b} You become frightened 1 and can't use this again for 1 minute.", Target.Ranged(30))
                        .WithActionCost(1)
                        .WithActionId(GunslingerActionIDs.PistolerosChallenge)
                        .WithActiveRollSpecification(new ActiveRollSpecification(TaggedChecks.SkillCheck(skillToUse), Checks.DefenseDC(Defense.Will)))
                        .WithEffectOnEachTarget(async delegate (CombatAction challenge, Creature attacker, Creature defender, CheckResult result)
                        {
                            defender.AddQEffect(new QEffect()
                            {
                                PreventTargetingBy = (CombatAction action) =>
                                {
                                    if (action.ActionId == GunslingerActionIDs.PistolerosChallenge)
                                    {
                                        return "Immune for the day.";
                                    }

                                    return null;
                                }
                            });

                            if (result >= CheckResult.Success)
                            {
                                QEffect createPistolerosChallenge(Creature foe, int additionalBonus = 0)
                                {
                                    return new QEffect()
                                    {
                                        Name = $"Pistolero's Challenge ({foe.Name})",
                                        Description = $"You have a +{2 + additionalBonus} status bonus to damage with Strikes against {foe.Name}",
                                        Illustration = IllustrationName.GenericCombatManeuver,
                                        Id = GunslingerQEIDs.PistolerosChallenge,
                                        Tag = foe,
                                        BonusToDamage = (QEffect _, CombatAction action, Creature _) =>
                                        {
                                            if (action.HasTrait(Trait.Strike) && action.ChosenTargets.ChosenCreature == foe)
                                            {
                                                return new Bonus(2 + additionalBonus, BonusType.Circumstance, "Pistolero's Challenge", true);
                                            }

                                            return null;
                                        },
                                        YouBeginAction = async (QEffect qfYouTakeAction, CombatAction action) =>
                                        {
                                            if (action.ActionId == GunslingerActionIDs.PistolerosChallenge)
                                            {
                                                if (!qfYouTakeAction.Owner.HasFeat(GunslingerFeatNames.ComeAtMe))
                                                {
                                                    qfYouTakeAction.ExpiresAt = ExpirationCondition.Immediately;
                                                }
                                                else
                                                {
                                                    foreach (QEffect qEffect in qfYouTakeAction.Owner.QEffects.Where(qEffect => qEffect.Id == GunslingerQEIDs.PistolerosChallenge && qEffect.Tag == action.ChosenTargets?.ChosenCreature))
                                                    {
                                                        qEffect.ExpiresAt = ExpirationCondition.Immediately;
                                                    }
                                                }
                                            }
                                        }
                                    };
                                }

                                Proficiency proficiency = attacker.Proficiencies.Get(skill);
                                int additionalAttackerBonus = 0;
                                if (proficiency >= Proficiency.Master)
                                {
                                    additionalAttackerBonus = (proficiency == Proficiency.Legendary) ? 2 : 1;
                                }

                                QEffect attackersChallenge = createPistolerosChallenge(defender, additionalAttackerBonus);
                                QEffect defendersChallenge = createPistolerosChallenge(attacker);

                                attackersChallenge.WhenExpires = (QEffect qfExpires) =>
                                {
                                    if (qfExpires.Tag is Creature foe)
                                    {
                                        QEffect? foesChallenge = foe.FindQEffect(GunslingerQEIDs.PistolerosChallenge);
                                        if (foesChallenge != null)
                                        {
                                            foesChallenge.ExpiresAt = ExpirationCondition.Immediately;
                                        }
                                    }
                                };
                                defendersChallenge.WhenExpires = (QEffect qfExpires) =>
                                {
                                    if (qfExpires.Tag is Creature foe)
                                    {
                                        QEffect? foesChallenge = foe.FindQEffect(GunslingerQEIDs.PistolerosChallenge);
                                        if (foesChallenge != null)
                                        {
                                            foesChallenge.ExpiresAt = ExpirationCondition.Immediately;
                                        }
                                    }
                                };

                                attacker.AddQEffect(attackersChallenge);
                                defender.AddQEffect(defendersChallenge);
                            }
                            else if (result == CheckResult.CriticalFailure)
                            {
                                attacker.AddQEffect(QEffect.Frightened(1));
                                attacker.AddQEffect(new QEffect(ExpirationCondition.CountsDownAtEndOfYourTurn)
                                {
                                    Value = 10,
                                    PreventTakingAction = (CombatAction action) =>
                                    {
                                        if (action.ActionId == GunslingerActionIDs.PistolerosChallenge)
                                        {
                                            return $"You can not use {action.Name} for 1 minute after a Critical Failure";
                                        }

                                        return null;
                                    }
                                });
                            }
                        });
                    }

                    challengeSection.AddPossibility(new ActionPossibility(CreateChallengeAction("Pistolero's Challenge (Deception)", Trait.Deception).WithPistolerosChallengeGoodness(Skill.Deception)));
                    challengeSection.AddPossibility(new ActionPossibility(CreateChallengeAction("Pistolero's Challenge (Intimidation)", Trait.Intimidation).WithPistolerosChallengeGoodness(Skill.Intimidation)));
                    SubmenuPossibility pistolerosChallengeMenu = new SubmenuPossibility(IllustrationName.GenericCombatManeuver, "Pistolero's Challenge");
                    pistolerosChallengeMenu.Subsections.Add(challengeSection);
                    return pistolerosChallengeMenu;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Sniper's Aim feat
        /// </summary>
        /// <param name="snipersAimFeat">The Sniper's Aim true feat object</param>
        private static void AddSnipersAimLogic(TrueFeat snipersAimFeat)
        {
            // Provides the effect that adds the Sniper's Aim as a strike modifier
            snipersAimFeat.WithPermanentQEffect("Make a ranged Strike with a +2 circumstance bonus and ignoring concealment.", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (item.HasTrait(Trait.Ranged))
                    {
                        Creature owner = self.Owner;
                        CombatAction snipersAimAction = owner.CreateStrike(item);
                        snipersAimAction.Name = $"Sniper's Aim ({item.Name})";
                        snipersAimAction.Traits.AddRange([Trait.Concentrate, Trait.UnaffectedByConcealment, FirearmTraits.IgnoreKickbackPenalty]);
                        snipersAimAction.WithActionCost(2);
                        snipersAimAction.Illustration = new SideBySideIllustration(item.Illustration, IllustrationName.GenericCombatManeuver);
                        snipersAimAction.Item = item;
                        snipersAimAction.Description = StrikeRules.CreateBasicStrikeDescription2(snipersAimAction.StrikeModifiers, additionalAttackRollText: "You gain a +2 circumstance bonus to this Strike's attack roll and ignore the target's concealment. If you're using a kickback firearm, you will take no circumstance penalty if you do not meet the Strength requirement.");
                        snipersAimAction.StrikeModifiers.AdditionalBonusesToAttackRoll = [new Bonus(2, BonusType.Circumstance, "Sniper's Aim")];

                        // Checks if the item needs to be reloaded
                        ((CreatureTarget)snipersAimAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                        {
                            if (FirearmUtilities.IsItemFirearmOrCrossbow(item) && !FirearmUtilities.IsItemLoaded(item))
                            {
                                return Usability.NotUsable("Needs to be reloaded.");
                            }

                            return Usability.Usable;
                        });

                        return snipersAimAction;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Phalanx Breaker feat
        /// </summary>
        /// <param name="phalanxBreakerFeat">The Phalanx Breaker true feat object</param>
        private static void AddPhalanxBreakerLogic(TrueFeat phalanxBreakerFeat)
        {
            // Provides the effect that adds the Phalanx Breaker as a main action
            phalanxBreakerFeat.WithPermanentQEffect("Make a ranged Strike that pushes the target back and deals damage if the target hits a obsticle.", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (FirearmUtilities.IsItemFirearmOrCrossbow(item) && item.HasTrait(Trait.TwoHanded) && item.WeaponProperties != null)
                    {
                        Creature owner = self.Owner;
                        CombatAction phalanxBreakerAction = owner.CreateStrike(item);
                        phalanxBreakerAction.Name = $"Phalanx Breaker ({item.Name})";
                        phalanxBreakerAction.WithActionCost(2);
                        phalanxBreakerAction.Illustration = new SideBySideIllustration(item.Illustration, IllustrationName.GenericCombatManeuver);
                        phalanxBreakerAction.Item = item;
                        phalanxBreakerAction.Description = StrikeRules.CreateBasicStrikeDescription2(phalanxBreakerAction.StrikeModifiers, additionalAttackRollText: "This strike must be within the weapon's first range increment.", additionalSuccessText: "The target is pushed directly back 10 feet.", additionalCriticalSuccessText: "The target is pushed directly back 20 feet.", additionalAftertext: "If the target is pushed into a obsticle, the target takes bludgeoning damage equal to half your level.");
                        phalanxBreakerAction.Target = Target.Ranged(item.WeaponProperties.RangeIncrement); // TODO: Check
                        phalanxBreakerAction.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                        {
                            if (!defender.WeaknessAndResistance.ImmunityToForcedMovement)
                            {
                                if (result >= CheckResult.Success)
                                {
                                    int distanceToMove = (result == CheckResult.CriticalSuccess) ? 4 : 2;
                                    Tile startingTile = defender.Occupies;
                                    await attacker.PushCreature(defender, distanceToMove);
                                    if (startingTile.DistanceTo(defender.Occupies) < distanceToMove)
                                    {
                                        await CommonSpellEffects.DealDirectDamage(null, DiceFormula.FromText($"{Math.Floor(attacker.Level / 2.0)}"), defender, result, DamageKind.Bludgeoning);
                                    }
                                }
                            }
                        };

                        // Checks if the item needs to be reloaded
                        ((CreatureTarget)phalanxBreakerAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                        {
                            if (!FirearmUtilities.IsItemLoaded(item))
                            {
                                return Usability.NotUsable("Needs to be reloaded.");
                            }

                            return Usability.Usable;
                        });

                        return phalanxBreakerAction;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Advanced Shooter feat
        /// </summary>
        /// <param name="advancedShooterFeat">The Advanced Shooter true feat object</param>
        private static void AddAdvancedShooterLogic(TrueFeat advancedShooterFeat)
        {
            // Provides the effect that adds the Advanced Shooter as a main action
            advancedShooterFeat.WithOnSheet((CalculatedCharacterSheetValues sheet) =>
            {
                sheet.AddSelectionOption(new SingleFeatSelectionOption("Advanced Shooter Choice", "Advanced Shooter", sheet.CurrentLevel, feat => feat.FeatName == GunslingerFeatNames.AdvancedShooterFirearm || feat.FeatName == GunslingerFeatNames.AdvancedShooterCrossbow));
            });
        }

        /// <summary>
        /// Adds the logic for the Cauterize feat
        /// </summary>
        /// <param name="phalanxBreakerFeat">The Cauterize true feat object</param>
        private static void AddCauterizeLogic(TrueFeat cauterizeFeat)
        {
            // Provides the effect that adds the Cauterize as a strike modifier
            cauterizeFeat.WithPermanentQEffect("Make a ranged Strike then give an ally with persistent bleed an aided recovery check.", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (item.HasTrait(Trait.Firearm))
                    {
                        bool IsAnAllyAdjacentAndBleeding(Creature self, Creature ally)
                        {
                            return self.FriendOf(ally) && (self == ally || self.IsAdjacentTo(ally)) && ally.QEffects.Any(qf => qf.Id == QEffectId.PersistentDamage && qf.Key != null && qf.Key.ContainsIgnoreCase("bleed"));
                        }

                        Creature owner = self.Owner;
                        CombatAction cauterizeAction = owner.CreateStrike(item);
                        cauterizeAction.Name = $"Cauterize ({item.Name})";
                        cauterizeAction.Traits.AddRange([Trait.Flourish, FirearmTraits.IgnoreKickbackPenalty]);
                        cauterizeAction.WithActionCost(1);
                        cauterizeAction.Illustration = new SideBySideIllustration(item.Illustration, IllustrationName.PersistentBleed);
                        cauterizeAction.Item = item;
                        cauterizeAction.Description = StrikeRules.CreateBasicStrikeDescription2(cauterizeAction.StrikeModifiers, additionalAftertext: "You then press the heated barrel to the wounds of you or an ally within reach that is taking persistent bleed damage, giving an immediate flat check to end the bleed with the lower DC for particularly effective assistance.");
                        cauterizeAction.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                        {
                            List<Option> possibilities = new List<Option>();
                            foreach (Creature ally in attacker.Battle.AllCreatures.Where(creature => IsAnAllyAdjacentAndBleeding(attacker, creature)))
                            {
                                possibilities.Add(Option.ChooseCreature("Assisted Recover Check", ally, async () =>
                                {
                                    CombatAction recoveryCheck = new CombatAction(attacker, IllustrationName.PersistentBleed, "Recovery Check", [Trait.Manipulate, Trait.AttackDoesNotTargetAC, Trait.Basic], "", Target.AdjacentFriendOrSelf())
                                        .WithActionCost(0)
                                        .WithEffectOnEachTarget(async delegate (CombatAction assistedAid, Creature attacker, Creature defender, CheckResult result)
                                        {
                                            defender.QEffects.Where(qf => qf.Id == QEffectId.PersistentDamage && qf.Key!.ContainsIgnoreCase("bleed")).ToList().ForEach(qf => qf.RollPersistentDamageRecoveryCheck(true));
                                        });
                                    await ally.Battle.GameLoop.FullCast(recoveryCheck, ChosenTargets.CreateSingleTarget(ally));
                                }));
                            }

                            // Creates the possibilites and prompts for user selection
                            if (possibilities.Count > 0)
                            {
                                Option chosenOption;
                                if (possibilities.Count >= 2)
                                {
                                    var requestResult = await attacker.Battle.SendRequest(new AdvancedRequest(attacker, "Choose an ally with persistent bleed.", possibilities)
                                    {
                                        TopBarText = "Choose an ally with persistent bleed.",
                                        TopBarIcon = IllustrationName.PersistentBleed
                                    });
                                    chosenOption = requestResult.ChosenOption;
                                }
                                else
                                {
                                    chosenOption = possibilities[0];
                                }
                                await chosenOption.Action();
                            }
                        };

                        // Checks if the item needs to be reloaded
                        ((CreatureTarget)cauterizeAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                        {
                            if (!FirearmUtilities.IsItemLoaded(item))
                            {
                                return Usability.NotUsable("Needs to be reloaded.");
                            }
                            else if (!attacker.Battle.AllCreatures.Any(creature => IsAnAllyAdjacentAndBleeding(attacker, creature)))
                            {
                                return Usability.NotUsable("No adjacent ally with persistent bleed damge.");
                            }

                            return Usability.Usable;
                        });

                        return cauterizeAction;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Scatter Blast feat
        /// </summary>
        /// <param name="scatterBlastFeat">The Scatter Blast true feat object</param>
        private static void AddScatterBlastLogic(TrueFeat scatterBlastFeat)
        {
            // Provides the effect that adds the Cauterize as a strike modifier
            scatterBlastFeat.WithPermanentQEffect("Make a ranged Strike with a scatter firearm that has an increased scatter range but can misfire or break on failure.", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (item.HasTrait(Trait.Firearm) && item.WeaponProperties != null && (item.HasTrait(FirearmTraits.Scatter5) || item.HasTrait(FirearmTraits.Scatter10)))
                    {
                        Creature owner = self.Owner;
                        Item dupItem = item.Duplicate();
                        dupItem.WeaponProperties!.WithRangeIncrement(dupItem.WeaponProperties!.RangeIncrement + 4);
                        CombatAction scatterBlastAction = owner.CreateStrike(dupItem);
                        scatterBlastAction.Name = $"Scatter Blast ({item.Name})";
                        scatterBlastAction.Traits.Add(FirearmTraits.IgnoreScatter);
                        scatterBlastAction.WithActionCost(2);
                        scatterBlastAction.Illustration = new SideBySideIllustration(item.Illustration, IllustrationName.GenericCombatManeuver);
                        scatterBlastAction.Item = item;
                        scatterBlastAction.Description = StrikeRules.CreateBasicStrikeDescription4(scatterBlastAction.StrikeModifiers, prologueText: "The firearm's range increment increases by 20 feet and the radius of its scatter increases by 20 feet.", additionalFailureText: "The firearm misfires", additionalCriticalFailureText: "The item breaks and is not useable for the remainder of this combat. It also deals its normal weapon damage to all creatures in a 20-foot burst centered on the firearm, with a basic Reflex save against your class DC. This damage includes any from the weapon's fundamental and property runes.");
                        scatterBlastAction.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                        {
                            CombatAction CreateScatterExplosion(Creature source, int addedScatterRange)
                            {
                                return new CombatAction(source, IllustrationName.GenericCombatManeuver, "Scatter Damage", [Trait.DoNotShowInCombatLog], "The scatter explosion from Scatter Blast", Target.Emanation(4 + addedScatterRange))
                                    .WithActionCost(0);
                            }
                            if (result >= CheckResult.Success)
                            {
                                int addedScatterRange = (item.HasTrait(FirearmTraits.Scatter5)) ? 1 : 2;
                                CombatAction explosion = CreateScatterExplosion(defender, addedScatterRange);
                                explosion.WithEffectOnEachTarget(async delegate (CombatAction scatterExplosion, Creature attacker, Creature defender, CheckResult result)
                                {
                                    await CommonSpellEffects.DealDirectDamage(scatterExplosion, DiceFormula.FromText($"{item.WeaponProperties.DamageDieCount}"), defender, result, DamageKind.Untyped);
                                });

                                await attacker.Battle.GameLoop.FullCast(explosion);
                            }
                            else if (result == CheckResult.Failure)
                            {
                                item.Traits.Add(FirearmTraits.Misfired);
                            }
                            else if (result == CheckResult.CriticalFailure)
                            {
                                attacker.AddQEffect(new QEffect()
                                {
                                    PreventTakingAction = (CombatAction action) =>
                                    {
                                        if (action.Item != null && action.Item == item)
                                        {
                                            return $"{item.Name} is broken";
                                        }

                                        return null;
                                    }
                                });
                                CombatAction explosion = CreateScatterExplosion(attacker, 0);
                                explosion.WithSavingThrow(new SavingThrow(Defense.Reflex, 2 + attacker.Level + attacker.Abilities.Dexterity));
                                explosion.WithEffectOnEachTarget(async delegate (CombatAction scatterExplosion, Creature attacker, Creature defender, CheckResult result)
                                {
                                    await CommonSpellEffects.DealBasicDamage(scatterExplosion, attacker, defender, result, DiceFormula.FromText(item.WeaponProperties.Damage), item.DetermineDamageKinds()[0]);
                                });
                                EmanationTarget emanationTarget = (EmanationTarget)explosion.Target;
                                AreaSelection areaSelection = Areas.DetermineTiles(emanationTarget);
                                explosion.ChosenTargets.SetFromArea(emanationTarget, areaSelection?.TargetedTiles ?? new HashSet<Tile>());
                                await explosion.AllExecute();
                            }

                            FirearmUtilities.DischargeItem(item);
                        };

                        // Checks if the item needs to be reloaded
                        ((CreatureTarget)scatterBlastAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                        {
                            if (!FirearmUtilities.IsItemLoaded(item))
                            {
                                return Usability.NotUsable("Needs to be reloaded.");
                            }

                            return Usability.Usable;
                        });

                        return scatterBlastAction;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Stab And Blast feat
        /// </summary>
        /// <param name="scatterBlastFeat">The Stab And Blast true feat object</param>
        private static void AddStabAndBlastLogic(TrueFeat stabAndBlastFeat)
        {
            // Provides the effect that adds the Stab And Blast as a strike modifier
            stabAndBlastFeat.WithPermanentQEffect("Make a melee strike with your Bayonet or Stock then a ranged stike.", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (item is AttachedWeapon attachedWeapon && (item.HasTrait(FirearmTraits.Bayonet) || item.HasTrait(FirearmTraits.ReinforcedStock)))
                    {
                        Item rangedWeapon = attachedWeapon.ItemAttachedTo;

                        Creature owner = self.Owner;
                        CombatAction stabAndBlastAction = owner.CreateStrike(item);
                        stabAndBlastAction.Name = $"Stab and Blast";
                        stabAndBlastAction.Traits.Add(Trait.Flourish);
                        stabAndBlastAction.WithActionCost(1);
                        stabAndBlastAction.Illustration = new SideBySideIllustration(item.Illustration, rangedWeapon.Illustration);
                        stabAndBlastAction.Item = rangedWeapon;
                        stabAndBlastAction.Description = StrikeRules.CreateBasicStrikeDescription3(stabAndBlastAction.StrikeModifiers, additionalSuccessText: "Make a ranged Strike against the same target with a +2 circumstance bonus to the attack roll. This counts as two attacks toward your multiple attack penalty, but you don't apply the multiple attack penalty until after making both attacks.");
                        stabAndBlastAction.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                        {
                            if (result >= CheckResult.Success)
                            {
                                CombatAction rangedStrike = attacker.CreateStrike(rangedWeapon);
                                rangedStrike.WithActionCost(0);
                                rangedStrike.StrikeModifiers.QEffectForStrike = new QEffect(ExpirationCondition.EphemeralAtEndOfImmediateAction)
                                {
                                    BonusToAttackRolls = (QEffect qfAttackRoll, CombatAction action, Creature? target) =>
                                    {
                                        return new Bonus(2, BonusType.Circumstance, "Stab and Blast", true);
                                    }
                                };
                                await attacker.MakeStrike(rangedStrike, defender);
                            }
                        };

                        // Checks if the item needs to be reloaded
                        ((CreatureTarget)stabAndBlastAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                        {
                            if (!FirearmUtilities.IsItemLoaded(rangedWeapon))
                            {
                                return Usability.NotUsable("Needs to be reloaded.");
                            }

                            return Usability.Usable;
                        });

                        return stabAndBlastAction;
                    }
                    //if ((item.HasTrait(FirearmTraits.Bayonet) || item.HasTrait(FirearmTraits.ReinforcedStock)) && item.Tag != null && item.Tag is Item rangedWeapon && FirearmUtilities.IsItemFirearmOrCrossbow(rangedWeapon))
                    //{
                    //    Creature owner = self.Owner;
                    //    CombatAction stabAndBlastAction = owner.CreateStrike(item);
                    //    stabAndBlastAction.Name = $"Stab and Blast";
                    //    stabAndBlastAction.Traits.Add(Trait.Flourish);
                    //    stabAndBlastAction.WithActionCost(1);
                    //    stabAndBlastAction.Illustration = new SideBySideIllustration(item.Illustration, rangedWeapon.Illustration);
                    //    stabAndBlastAction.Item = rangedWeapon;
                    //    stabAndBlastAction.Description = StrikeRules.CreateBasicStrikeDescription3(stabAndBlastAction.StrikeModifiers, additionalSuccessText: "Make a ranged Strike against the same target with a +2 circumstance bonus to the attack roll. This counts as two attacks toward your multiple attack penalty, but you don't apply the multiple attack penalty until after making both attacks.");
                    //    stabAndBlastAction.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                    //    {
                    //        if (result >= CheckResult.Success)
                    //        {
                    //            CombatAction meleeStrike = attacker.CreateStrike(rangedWeapon);
                    //            meleeStrike.WithActionCost(0);
                    //            meleeStrike.StrikeModifiers.QEffectForStrike = new QEffect(ExpirationCondition.EphemeralAtEndOfImmediateAction)
                    //            {
                    //                BonusToAttackRolls = (QEffect qfAttackRoll, CombatAction action, Creature? target) =>
                    //                {
                    //                    return new Bonus(2, BonusType.Circumstance, "Stab and Blast", true);
                    //                }
                    //            };
                    //            attacker.Actions.AttackedThisManyTimesThisTurn--;
                    //            await attacker.MakeStrike(meleeStrike, defender);
                    //            attacker.Actions.AttackedThisManyTimesThisTurn++;
                    //        }
                    //    };

                    //    // Checks if the item needs to be reloaded
                    //    ((CreatureTarget)stabAndBlastAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                    //    {
                    //        if (!FirearmUtilities.IsItemLoaded(rangedWeapon))
                    //        {
                    //            return Usability.NotUsable("Needs to be reloaded.");
                    //        }

                    //        return Usability.Usable;
                    //    });

                    //    return stabAndBlastAction;
                    //}

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Scatter Blast feat
        /// </summary>
        /// <param name="scatterBlastFeat">The Scatter Blast true feat object</param>
        private static void AddSmokeCurtainLogic(TrueFeat scatterBlastFeat)
        {
            // Provides the effect that adds the Scatter Blast as a strike modifier
            scatterBlastFeat.WithPermanentQEffect("Make a ranged Strike and create a cloud of smoke around yourself.", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (item.HasTrait(Trait.Firearm))
                    {
                        Creature owner = self.Owner;
                        CombatAction scatterBlastAction = owner.CreateStrike(item);
                        scatterBlastAction.Name = $"Smoke Curtain ({item.Name})";
                        scatterBlastAction.WithActionCost(2);
                        scatterBlastAction.Illustration = new SideBySideIllustration(item.Illustration, IllustrationName.GenericCombatManeuver);
                        scatterBlastAction.Item = item;
                        scatterBlastAction.Description = StrikeRules.CreateBasicStrikeDescription4(scatterBlastAction.StrikeModifiers, prologueText: "Create a cloud of smoke in a 20-foot emanation centered on your location. Creatures are concealed while within the smoke. The smoke dissipates at the start of your next turn.", additionalCriticalFailureText: "The firearm misfires");
                        scatterBlastAction.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                        {
                            Tile origin = attacker.Occupies;
                            List<TileQEffect> effectsToRemoveAtStartOfTurn = new List<TileQEffect>();
                            foreach (Tile tile in attacker.Battle.Map.AllTiles.Where(tile => tile.HasLineOfEffectToIgnoreLesser(origin) < CoverKind.Blocked && tile.DistanceTo(origin) <= 4))
                            {
                                TileQEffect tileQEffect = new TileQEffect()
                                {
                                    StateCheck = source =>
                                    {
                                        source.Owner.FoggyTerrain = true;
                                    }
                                };
                                effectsToRemoveAtStartOfTurn.Add(tileQEffect);
                                tile.AddQEffect(tileQEffect);
                            }
                            attacker.AddQEffect(new QEffect()
                            {
                                StartOfYourPrimaryTurn = async (QEffect startOfTurn, Creature me) =>
                                {
                                    foreach (TileQEffect tileEffect in effectsToRemoveAtStartOfTurn)
                                    {
                                        tileEffect.ExpiresAt = ExpirationCondition.Immediately;
                                    }
                                    startOfTurn.ExpiresAt = ExpirationCondition.Immediately;
                                }
                            });
                            if (result == CheckResult.CriticalFailure)
                            {
                                item.Traits.Add(FirearmTraits.Misfired);
                            }
                        };

                        // Checks if the item needs to be reloaded
                        ((CreatureTarget)scatterBlastAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                        {
                            if (!FirearmUtilities.IsItemLoaded(item))
                            {
                                return Usability.NotUsable("Needs to be reloaded.");
                            }

                            return Usability.Usable;
                        });

                        return scatterBlastAction;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Leap and Fire feat
        /// </summary>
        /// <param name="leapAndFireFeat">The Leap and Fire true feat object</param>
        private static void AddLeapAndFireLogic(TrueFeat leapAndFireFeat)
        {
            // Provides the effect that adds the Leap and Fire as a strike modifier
            leapAndFireFeat.WithPermanentQEffect("Make a ranged Strike when you Hit the Dirt!", delegate (QEffect self)
            {
            });
        }

        /// <summary>
        /// Adds the logic for the Grit and Tenacity feat
        /// </summary>
        /// <param name="gritAndTenacityFeat">The Grit and Tenacity true feat object</param>
        private static void AddGritAndTenacityLogic(TrueFeat gritAndTenacityFeat)
        {
            // Provides the effect that adds the Grit and Tenacity as a strike modifier
            gritAndTenacityFeat.WithPermanentQEffect("When you fail a Fortitude or Will save you can reroll with a +2 circumstance bonus.", delegate (QEffect self)
            {
                self.Tag = true;
                self.RerollSavingThrow = async (QEffect reroll, CheckBreakdownResult result, CombatAction action) =>
                {
                    if ((action.SavingThrow?.Defense == Defense.Fortitude || action.SavingThrow?.Defense == Defense.Will) && result.CheckResult <= CheckResult.Failure && reroll.Tag is bool canUse && canUse)
                    {
                        Creature owner = reroll.Owner;
                        if (await owner.AskToUseReaction("You rolled a " + result.CheckResult.HumanizeLowerCase2() + " against " + action + ". Use Grit and Tenacity to reroll the save with a +2 circumstance bonus?"))
                        {
                            owner.AddQEffect(new QEffect(ExpirationCondition.Ephemeral)
                            {
                                Id = GunslingerQEIDs.GritAndTenacity,
                                BonusToDefenses = (QEffect bonusToSave, CombatAction? action, Defense defense) =>
                                {
                                    return new Bonus(2, BonusType.Circumstance, "Grit and Tenacity", true);
                                }
                            });

                            return RerollDirection.RerollAndKeepSecond;
                        }
                    }

                    return RerollDirection.DoNothing;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Bullet Split feat
        /// </summary>
        /// <param name="bulletSplitFeat">The Bullet Split true feat object</param>
        private static void AddBulletSplitLogic(TrueFeat bulletSplitFeat)
        {
            // Provides the effect that adds the Bullet Split as a main action
            bulletSplitFeat.WithPermanentQEffect("Make a ranged strike against two adjacent enemies with a -2 circumstance penality.", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (FirearmUtilities.IsItemFirearmOrCrossbow(item))
                    {
                        Creature owner = self.Owner;
                        CombatAction bulletSplitAction = owner.CreateStrike(item);
                        bulletSplitAction.Name = $"Bullet Split ({item.Name})";
                        bulletSplitAction.WithActionCost(1);
                        bulletSplitAction.Illustration = new SideBySideIllustration(item.Illustration, IllustrationName.GenericCombatManeuver);
                        bulletSplitAction.Item = item;
                        bulletSplitAction.Description = StrikeRules.CreateBasicStrikeDescription3(bulletSplitAction.StrikeModifiers, prologueText: "Make two Strikes, one each against two separate targets. The targets must be adjacent to each other and within your weapon's maximum range. Each of these attacks takes a –2 penalty to the attack roll, but the two count as only one attack when calculating your multiple attack penalty.");
                        bulletSplitAction.StrikeModifiers.QEffectForStrike = new QEffect(ExpirationCondition.Ephemeral)
                        {
                            BonusToAttackRolls = (QEffect attackRoll, CombatAction action, Creature? defender) =>
                            {
                                return new Bonus(-2, BonusType.Circumstance, "Bullet Split", false);
                            }
                        };
                        bulletSplitAction.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                        {
                            Item duplicatedItem = item.Duplicate();
                            // Adds the weapon to useage
                            CombatAction strike = attacker.CreateStrike(duplicatedItem).WithActionCost(0);
                            ((CreatureTarget)strike.Target).WithAdditionalConditionOnTargetCreature((Creature a, Creature d) =>
                            {
                                if (d == defender || !defender.IsAdjacentTo(d))
                                {
                                    return Usability.NotUsableOnThisCreature("not adjacent");
                                }

                                return Usability.Usable;
                            });
                            strike.StrikeModifiers.QEffectForStrike = new QEffect(ExpirationCondition.Ephemeral)
                            {
                                BonusToAttackRolls = (QEffect attackRoll, CombatAction action, Creature? defender) =>
                                {
                                    return new Bonus(-2, BonusType.Circumstance, "Bullet Split", false);
                                }
                            };
                            List<Option> possibilities = new List<Option>();
                            GameLoop.AddDirectUsageOnCreatureOptions(strike, possibilities, true);

                            // Creates the possibilites and prompts for user selection
                            if (possibilities.Count > 0)
                            {
                                Option chosenOption;
                                if (possibilities.Count >= 2)
                                {
                                    var requestResult = await attacker.Battle.SendRequest(new AdvancedRequest(attacker, "Choose a creature to Strike.", possibilities)
                                    {
                                        TopBarText = "Choose a creature to Strike.",
                                        TopBarIcon = duplicatedItem.Illustration
                                    });
                                    chosenOption = requestResult.ChosenOption;
                                }
                                else
                                {
                                    chosenOption = possibilities[0];
                                }

                                attacker.Actions.AttackedThisManyTimesThisTurn--;
                                await chosenOption.Action();
                                attacker.Actions.AttackedThisManyTimesThisTurn++;
                            }
                        };

                        // Checks if the item needs to be reloaded
                        ((CreatureTarget)bulletSplitAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                        {
                            if (!FirearmUtilities.IsItemLoaded(item))
                            {
                                return Usability.NotUsable("Needs to be reloaded.");
                            }
                            else if (!owner.HeldItems.Any(heldItem => heldItem != item && (heldItem.WeaponProperties != null && (heldItem.WeaponProperties.DamageKind == DamageKind.Slashing || heldItem.HasTrait(Trait.VersatileS)) || heldItem.HasTrait(FirearmTraits.Bayonet))))
                            {
                                return Usability.NotUsable("You must be holding a Slashing, Versatile S or Bayonet weapon in the other hand.");
                            }
                            else if (!attacker.Battle.AllCreatures.Any(creature => defender != creature && !attacker.FriendOf(creature) && creature.IsAdjacentTo(defender)))
                            {
                                return Usability.NotUsableOnThisCreature("not adjacent");
                            }

                            return Usability.Usable;
                        });

                        return bulletSplitAction;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Deflecting Shot feat
        /// </summary>
        /// <param name="deflectingShotFeat">The Deflecting Shot true feat object</param>
        private static void AddDeflectingShotLogic(TrueFeat deflectingShotFeat)
        {
            // Provides the effect that adds the Deflecting Shot as a reaction
            deflectingShotFeat.WithPermanentQEffect("Give an ally +2 AC to triggering attacks", delegate (QEffect self)
            {
                self.StateCheck = async (QEffect stateCheck) =>
                {
                    Creature owner = stateCheck.Owner;

                    foreach (Creature ally in owner.Battle.AllCreatures.Where(creature => owner.FriendOfAndNotSelf(creature)))
                    {
                        ally.AddQEffect(new QEffect(ExpirationCondition.Ephemeral)
                        {
                            YouAreTargetedByARoll = async (deflectingShotEffect, action, result) =>
                            {
                                Creature allyOwner = deflectingShotEffect.Owner;

                                List<Item> heldFirearmsOrCrossbows = owner.HeldItems.Where(item => FirearmUtilities.IsItemFirearmOrCrossbow(item)).ToList();

                                if (result.CheckResult >= CheckResult.Success &&
                                    (action.HasTrait(Trait.Strike) || action.HasTrait(Trait.Attack)) &&
                                    action.ActiveRollSpecification != null &&
                                    owner.HasLineOfEffectTo(action.Owner) < CoverKind.Blocked &&
                                    owner.Actions.CanTakeReaction() &&
                                    heldFirearmsOrCrossbows.Where(weapon => weapon.WeaponProperties != null).Any(weapon => owner.DistanceTo(action.Owner) <= weapon.WeaponProperties!.RangeIncrement)
                                    )
                                {
                                    if (result.GetCircumstanceBonusThresholdNeededToDowngrade() <= 2)
                                    {
                                        CheckResult lesser = result.CheckResult - 1;
                                        if (await owner.AskToUseReaction($"{allyOwner.Name} is about to be hit by " + action.Name + ".\n"
                                                                                  + "Use Deflecting Shot and downgrade the " + result.CheckResult.HumanizeTitleCase2() + " into a " + lesser.HumanizeTitleCase2() + "?"))
                                        {
                                            QEffect allyQEffect = new QEffect("DeflectingShotBonus", "[technical]")
                                            {
                                                Tag = action,
                                                BonusToDefenses = (QEffect bonusToDefense, CombatAction? actionForDefense, Defense defense) =>
                                                {
                                                    if (defense == Defense.AC && action == actionForDefense)
                                                    {
                                                        return new Bonus(2, BonusType.Circumstance, "Deflecting Shot");
                                                    }

                                                    return null;
                                                }
                                            };
                                            action.Owner.AddQEffect(new QEffect()
                                            {
                                                AfterYouTakeAction = async (QEffect afterActionEffect, CombatAction afterAction) =>
                                                {
                                                    if (afterAction == action)
                                                    {
                                                        afterActionEffect.ExpiresAt = ExpirationCondition.Immediately;
                                                    }
                                                },
                                                WhenExpires = (QEffect expires) =>
                                                {
                                                    allyQEffect.ExpiresAt = ExpirationCondition.Immediately;
                                                }
                                            });

                                            allyOwner.AddQEffect(allyQEffect);
                                            owner.Overhead("deflecting shot", Color.Lime, owner + " used deflecting shot as a reaction.");
                                            return true;
                                        }
                                    }
                                }

                                return false;
                            },
                        });
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Deflecting Shot feat
        /// </summary>
        /// <param name="deflectingShotFeat">The Deflecting Shot true feat object</param>
        private static void AddCalledShotLogic(TrueFeat deflectingShotFeat)
        {
            // Provides the effect that adds the Deflecting Shot as a action
            deflectingShotFeat.WithPermanentQEffect("Strike and give a chosen effect on hit", delegate (QEffect self)
            {
                self.YouBeginAction = async (QEffect actionEffect, CombatAction action) =>
                {
                    if (action.ActionId == GunslingerActionIDs.CalledShot)
                    {
                        ChoiceButtonOption chosenOption = await actionEffect.Owner.AskForChoiceAmongButtons(action.Illustration, "Call your shot:\n`{b}Arms{/b} The target is enfeebled 2 until the end of your next turn. On a critical hit, it's also enfeebled 1 for 1 minute\n{b}Head{/b} The target is stupefied 2 until the end of your next turn. On a critical hit, it's also stupefied 1 for 1 minute.\n{b}Legs{/b} The target takes a –10-foot status penalty to its Speeds until the end of your next turn. On a critical hit, it also takes a –5-foot penalty to its Speeds for 1 minute.", "Arms", "Head", "Legs");
                        actionEffect.Tag = chosenOption.Index;
                    }
                };
                self.AfterYouTakeAction = async (QEffect actionEffect, CombatAction action) =>
                {
                    if (action.ActionId == GunslingerActionIDs.CalledShot && actionEffect.Tag != null)
                    {
                        actionEffect.Tag = null;
                    }
                };
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (!item.HasTrait(Trait.Melee))
                    {
                        Creature owner = self.Owner;
                        CombatAction calledShotAction = owner.CreateStrike(item);
                        calledShotAction.Name = $"Called Shot";
                        calledShotAction.WithActionCost(2);
                        calledShotAction.WithActionId(GunslingerActionIDs.CalledShot);
                        calledShotAction.Illustration = new SideBySideIllustration(item.Illustration, IllustrationName.TripleShot);
                        calledShotAction.Item = item;
                        calledShotAction.Description = StrikeRules.CreateBasicStrikeDescription3(calledShotAction.StrikeModifiers, prologueText: "Choose arms, head or legs which will give the following effects:\n{b}Arms{/b} The target is enfeebled 2 until the end of your next turn. On a critical hit, it's also enfeebled 1 for 1 minute\n{b}Head{/b} The target is stupefied 2 until the end of your next turn. On a critical hit, it's also stupefied 1 for 1 minute.\n{b}Legs{/b} The target takes a –10-foot status penalty to its Speeds until the end of your next turn. On a critical hit, it also takes a –5-foot penalty to its Speeds for 1 minute.\n\n");
                        calledShotAction.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                        {
                            if (self.Tag != null && self.Tag is int choiceIndex)
                            {
                                QEffect? successEffect = null;

                                if (choiceIndex == 2)
                                {
                                    successEffect = QEffect.PenaltyToSpeed(2, BonusType.Status);
                                }
                                else if (choiceIndex == 1)
                                {


                                    successEffect = QEffect.Stupefied(2);
                                }
                                else
                                {
                                    successEffect = QEffect.Enfeebled(2);
                                }

                                if (successEffect != null && result >= CheckResult.Success)
                                {
                                    successEffect.ExpiresAt = ExpirationCondition.ExpiresAtEndOfSourcesTurn;
                                    successEffect.CannotExpireThisTurn = true;
                                    successEffect.Source = attacker;
                                    defender.AddQEffect(successEffect);

                                    if (result == CheckResult.CriticalSuccess)
                                    {
                                        if (choiceIndex == 2)
                                        {
                                            QEffect critSpeedPenalty = QEffect.PenaltyToSpeed(1, BonusType.Status);
                                            critSpeedPenalty.ExpiresAt = ExpirationCondition.Never;
                                            critSpeedPenalty.Source = attacker;
                                            defender.AddQEffect(critSpeedPenalty);

                                            attacker.AddQEffect(new QEffect(ExpirationCondition.CountsDownAtStartOfSourcesTurn)
                                            {
                                                Value = 10,
                                                Source = attacker,
                                                WhenExpires = (QEffect expires) =>
                                                {
                                                    critSpeedPenalty.ExpiresAt = ExpirationCondition.Immediately;
                                                }
                                            });
                                        }
                                        else
                                        {
                                            attacker.AddQEffect(new QEffect(ExpirationCondition.CountsDownAtStartOfSourcesTurn)
                                            {
                                                Value = 10,
                                                Source = attacker,
                                                StateCheck = (QEffect stateCheck) =>
                                                {
                                                    QEffect critSpenalty = (choiceIndex == 0) ? QEffect.Enfeebled(1) : QEffect.Stupefied(1);
                                                    critSpenalty.ExpiresAt = ExpirationCondition.Ephemeral;
                                                    defender.AddQEffect(critSpenalty);
                                                }
                                            });
                                        }
                                    }
                                }
                            }
                        };

                        return calledShotAction;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Twin Shot Knockdown feat
        /// </summary>
        /// <param name="twinShotKnockdownFeat">The Twin Shot Knockdown true feat object</param>
        private static void AddTwinShotKnockdownLogic(TrueFeat twinShotKnockdownFeat)
        {
            // Provides the effect that adds the Twin Shot Knockdown as a action
            twinShotKnockdownFeat.WithPermanentQEffect("Make two Strikes with two weapons and potentially knock the target prone.", delegate (QEffect self)
            {
                self.ProvideMainAction = (QEffect pairedShotEffect) =>
                {
                    return new ActionPossibility(CreateActionForDoubleShooting(pairedShotEffect.Owner, "Twin Shot Knockdown", [Trait.Basic, Trait.IsHostile], twinShotKnockdownFeat.RulesText, 2, twinShotKnockdown: true));
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Rebounding Assult feat
        /// </summary>
        /// <param name="reboundingAssultFeat">The Rebounding Assult true feat object</param>
        private static void AddReboundingAssultLogic(TrueFeat reboundingAssultFeat)
        {
            // Provides the effect that adds the Rebounding Assult as a action
            reboundingAssultFeat.WithPermanentQEffect("Strike with a melee weapon and a shot for additional damage.", delegate (QEffect self)
            {
                self.ProvideMainAction = (QEffect reboundingAssultEffect) =>
                {
                    Creature owner = reboundingAssultEffect.Owner;
                    // Sets up the action effect by grabbing both items, and determining the minimum max range between them
                    Illustration illustration = IllustrationName.TwoActions;
                    int maxRange = -1;

                    List<Item> heldFirearmsOrCrossbows = owner.HeldItems.Where(item => FirearmUtilities.IsItemFirearmOrCrossbow(item)).ToList();
                    Item? firearm = owner.HeldItems.FirstOrDefault(item => FirearmUtilities.IsItemFirearmOrCrossbow(item) && !item.HasTrait(Trait.TwoHanded));
                    Item? melee = owner.HeldItems.FirstOrDefault(item => item.HasTrait(Trait.Melee) && item.WeaponProperties != null && (item.WeaponProperties.DamageKind == DamageKind.Bludgeoning || item.WeaponProperties.DamageKind == DamageKind.Slashing) && !item.HasTrait(Trait.TwoHanded));

                    if (firearm != null && melee != null)
                    {
                        illustration = new SideBySideIllustration(firearm.Illustration, melee.Illustration);
                        int throwRange = melee.WeaponProperties?.Throwable ?? false ? melee.WeaponProperties.MaximumRange : 2;
                        maxRange = Math.Min(firearm.WeaponProperties?.MaximumRange ?? -1, throwRange);
                    }
                    else if (firearm != null && firearm.WeaponProperties != null)
                    {
                        illustration = firearm.Illustration;
                        maxRange = firearm.WeaponProperties.MaximumRange;
                    }
                    else if (melee != null && melee.WeaponProperties != null)
                    {
                        illustration = melee.Illustration;
                        maxRange = melee.WeaponProperties.Throwable ? melee.WeaponProperties.MaximumRange : 2;
                    }

                    CombatAction reboundingAssultAction = new CombatAction(owner, illustration, "Rebounding Assult", [Trait.Basic, Trait.IsHostile], reboundingAssultFeat.RulesText, Target.Ranged(maxRange)
                        .WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                        {
                            if (firearm == null && melee == null)
                            {
                                return Usability.NotUsable("No matching firearm or melee weapon");
                            }
                            else if (firearm == null)
                            {
                                return Usability.NotUsable("No matching firearm");
                            }
                            else if (melee == null)
                            {
                                return Usability.NotUsable("No matching meleee weapon");
                            }
                            else if (!FirearmUtilities.IsItemLoaded(firearm))
                            {
                                return Usability.NotUsable("Firearm is not loaded");
                            }
                            else if (firearm.HasTrait(FirearmTraits.Misfired))
                            {
                                return Usability.NotUsable("Firearm is jammed");
                            }

                            return Usability.Usable;
                        }))
                        .WithActionCost(2)
                        .WithEffectOnChosenTargets(async (Creature attacker, ChosenTargets targets) =>
                        {
                            Creature? target = targets.ChosenCreature;
                            if (target != null && firearm != null && melee != null)
                            {
                                bool tempThrowable = false;
                                if (melee.WeaponProperties != null && !melee.WeaponProperties.Throwable)
                                {
                                    tempThrowable = true;
                                    melee.WeaponProperties.Throwable = true;
                                    melee.WeaponProperties.WithRangeIncrement(2);
                                }

                                int originalMap = owner.Actions.AttackedThisManyTimesThisTurn;

                                CombatAction firearmStrike = owner.CreateStrike(firearm, originalMap +1).WithActionCost(0);
                                CheckResult rangedResult = await owner.MakeStrike(firearmStrike, target);

                                CombatAction thrownStrike = StrikeRules.CreateStrike(attacker, melee, RangeKind.Ranged, originalMap, true).WithActionCost(0);

                                if (rangedResult >= CheckResult.Success)
                                {
                                    thrownStrike.WithExtraTrait(Trait.ReturnOnHit);
                                    thrownStrike.StrikeModifiers.QEffectForStrike = new QEffect()
                                    {
                                        YourStrikeMayDealPrecisionDamage = (QEffect percisionEffect, CombatAction action, Creature defender) =>
                                        {
                                            if (action == thrownStrike)
                                            {
                                                return DiceFormula.FromText("1d6", "Rebounding Assault");
                                            }
                                            return null;
                                        }
                                    };
                                }

                                CheckResult meleeResult = await owner.MakeStrike(thrownStrike, target);

                                if (tempThrowable && melee.WeaponProperties != null)
                                {
                                    melee.WeaponProperties.Throwable = false;
                                    melee.WeaponProperties.WithRangeIncrement(-1);
                                }

                                owner.Battle.Log(new LogLine("{b}NOTE:{/b} Melee-thrown Strike was made first, the animations and log are out of order due to technical limitations."));
                            }
                        });

                    return new ActionPossibility(reboundingAssultAction);
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Flesh Wound feat
        /// </summary>
        /// <param name="fleshWoundFeat">The Flesh Wound true feat object</param>
        private static void AddFleshWoundLogic(TrueFeat fleshWoundFeat)
        {
            // Provides the effect that adds the Flesh Wound as a action
            fleshWoundFeat.WithPermanentQEffect("Make a ranged Strike that deals damage even on a miss.", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    Creature owner = self.Owner;

                    if (!item.HasTrait(Trait.Melee) || item.HasTrait(Trait.Ranged))
                    {
                        CombatAction fleshWoundAction = owner.CreateStrike(item).WithActionCost(1);
                        fleshWoundAction.Illustration = new SideBySideIllustration(item.Illustration, IllustrationName.PersistentBleed);
                        fleshWoundAction.Name = "Flesh Wound";
                        fleshWoundAction.Description = StrikeRules.CreateBasicStrikeDescription3(fleshWoundAction.StrikeModifiers, additionalFailureText: "Though your attack misses, it still deals one die of damage plus any damage from your weapon specialization class feature. This uses your weapon's normal damage die and damage type. This attack doesn't add extra damage from any other sources or abilities.");
                        fleshWoundAction.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                        {
                            if (result == CheckResult.Failure && item.WeaponProperties != null) 
                            {
                                CombatAction dummyFleshWoundAction = new CombatAction(owner, item.Illustration, "Flesh Wound", [], "Dummy Flesh Wound", fleshWoundAction.Target);
                                int weaponSpecDamage = attacker.Proficiencies.Get(item.Traits) switch { Proficiency.Expert => 2, Proficiency.Master => 3, Proficiency.Legendary => 4, _ => 0 };
                                await CommonSpellEffects.DealDirectDamage(dummyFleshWoundAction, defender, $"1d{item.WeaponProperties.DamageDieSize}+{weaponSpecDamage}", item.WeaponProperties.DamageKind);
                            }
                        };

                        return fleshWoundAction;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Shattering Shot feat
        /// </summary>
        /// <param name="shatteringShotFeat">The Shattering Shot true feat object</param>
        private static void AddShatteringShotLogic(TrueFeat shatteringShotFeat)
        {
            // Provides the effect that adds the Shattering Shot as a action
            shatteringShotFeat.WithPermanentQEffect("Throw a bomb and shot it to damage all within 15 ft", delegate (QEffect self)
            {
                self.StateCheck = (QEffect stateCheck) =>
                {
                    Creature owner = stateCheck.Owner;

                    List<Item> heldBombs = GetAllHeldBombs(owner);
                    List<Item> uniqueBombsHeld = GetAllUniqueBombs(owner);

                    stateCheck.ProvideActionIntoPossibilitySection = (QEffect possibilitySectionEffect, PossibilitySection possibilitySection) =>
                    {
                        if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                        {
                            SubmenuPossibility alchemicalShotMenu = new SubmenuPossibility(IllustrationName.Bomb, "Shattering Shot");

                            foreach (Item item in owner.HeldItems.Where(item => FirearmUtilities.IsItemFirearmOrCrossbow(item) && item.WeaponProperties != null))
                            {
                                // Creates a Alchemical Shot button
                                PossibilitySection alchemicalShotSection = new PossibilitySection(item.Name);

                                // For each bomb the bomb will be added as a strike modifier for weapon
                                foreach (Item bomb in uniqueBombsHeld)
                                {
                                    if (item.WeaponProperties != null)
                                    {
                                        // TODO: flag
                                        if (bomb.WeaponProperties == null)
                                        {
                                            continue;
                                        }

                                        // Adjusts the damage type and creates a tempory item that will be used instead of the normal weapon.
                                        DamageKind alchemicalDamageType = (bomb != null && bomb.WeaponProperties != null) ? bomb.WeaponProperties.DamageKind : item.WeaponProperties.DamageKind;
                                        Item alchemicalBombLoadedWeapon = new Item(item.Illustration, item.Name, item.Traits.ToArray())
                                        {
                                            WeaponProperties = new WeaponProperties(item.WeaponProperties.Damage, alchemicalDamageType) { Sfx = item.WeaponProperties.Sfx }.WithRangeIncrement(item.WeaponProperties.RangeIncrement)
                                        };

                                        DamageKind bombDamageKind = bomb.WeaponProperties.DamageKind;
                                        string bombDamage = bomb.WeaponProperties.Damage;
                                        if (bomb.WeaponProperties.AdditionalFlatBonus > 0)
                                        {
                                            bombDamage += $"+{bomb.WeaponProperties.AdditionalFlatBonus}";
                                        }
                                        CombatAction shatteringShotAction = new CombatAction(owner, new SideBySideIllustration(item.Illustration, bomb.Illustration), "Shattering Shot (" + bomb.Name + ")", [],
                                            "You fling a {Blue}" + bomb.BaseHumanName + "{/Blue} into the air and then shoot it with your gun before it falls, raining destruction down over a wide area. If necessary, you Interact to draw the bomb and regrip your weapon. You throw your bomb to the corner of a square within {Blue}" + (5 * item.WeaponProperties.RangeIncrement).ToString() + " ft{/Blue} and shoot it with your firearm. All creatures in a 15-foot burst of the bomb take {Blue}" + bombDamage + " " + bombDamageKind.ToString()  + "{/Blue} damage with a basic Reflex save against your class DC {Blue}(" + owner.ClassDC().ToString() + "){/Blue}. They don't take any splash or persistent damage the bomb would deal normally.", Target.Burst(item.WeaponProperties.RangeIncrement, 3)
                                            .WithAdditionalRequirementOnCaster((Creature attacker) =>
                                            {
                                                if (!FirearmUtilities.IsItemLoaded(item))
                                                {
                                                    return Usability.NotUsable($"{item.BaseHumanName} is not loaded");
                                                }
                                                else if (item.HasTrait(FirearmTraits.Misfired))
                                                {
                                                    return Usability.NotUsable($"{item.BaseHumanName} is jammed from a misfire");
                                                }

                                                return Usability.Usable;
                                            }))
                                            .WithActionCost(1)
                                            .WithSavingThrow(new SavingThrow(Defense.Reflex, owner.ClassDC()));

                                        // The shot will be fired and remove the selected bomb
                                        shatteringShotAction.WithEffectOnEachTarget(async delegate (CombatAction action, Creature attacker, Creature defender, CheckResult result)
                                        {
                                            await CommonSpellEffects.DealBasicDamage(action, attacker, defender, result, bombDamage, bombDamageKind);

                                            for (int i = 0; i < owner.HeldItems.Count; i++)
                                            {
                                                if (owner.HeldItems.Contains(bomb))
                                                {
                                                    owner.HeldItems.Remove(bomb);
                                                    break;
                                                }
                                                else if (owner.CarriedItems.Contains(bomb))
                                                {
                                                    owner.CarriedItems.Remove(bomb);
                                                }
                                            }
                                        });
                                        shatteringShotAction.WithEffectOnSelf((Creature attacker) =>
                                        {
                                            FirearmUtilities.DischargeItem(item);
                                        }); 

                                        alchemicalShotSection.AddPossibility(new ActionPossibility(shatteringShotAction));
                                    }

                                }
                                alchemicalShotMenu.Subsections.Add(alchemicalShotSection);
                            }

                            return alchemicalShotMenu;
                        }

                        return null;
                    };
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Unshakable Grit feat
        /// </summary>
        /// <param name="unshakableGritFeat">The Unshakable Grit true feat object</param>
        private static void AddUnshakableGritLogic(TrueFeat unshakableGritFeat)
        {
            // Provides the effect that adds the Unshakable Grit as a action
            unshakableGritFeat.WithPermanentQEffect("If the reroll granted to you by your Grit and Tenacity reaction is a success, you get a critical success instead; if it's a critical failure, you get a failure instead.", delegate (QEffect self)
            {
                self.AdjustSavingThrowCheckResult = (QEffect savingThrowAdjustEffect, Defense defense, CombatAction action, CheckResult result) =>
                {
                    if (self.Owner.HasEffect(GunslingerQEIDs.GritAndTenacity))
                    {
                        if (result == CheckResult.CriticalFailure)
                        {
                            return CheckResult.Failure;
                        }
                        else if (result == CheckResult.Success)
                        {
                            return CheckResult.CriticalSuccess;
                        }
                    }

                    return result;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Deadeye feat
        /// </summary>
        /// <param name="deadeyeFeat">The Deadeye true feat object</param>
        private static void AddDeadeyeLogic(TrueFeat deadeyeFeat)
        {
            // Provides the effect that adds the Deadeye as a action
            deadeyeFeat.WithPermanentQEffect("See invisible creatures as only concealed until start of your next turn.", delegate (QEffect self)
            {
                self.ProvideMainAction = (QEffect deadeyeEffect) =>
                {
                    Creature owner = deadeyeEffect.Owner;
                    return new ActionPossibility(new CombatAction(owner, IllustrationName.Action, "Deadeye", [Trait.Concentrate], deadeyeFeat.RulesText, Target.Self())
                        .WithActionCost(1)
                        .WithEffectOnSelf(async (Creature self) =>
                        {
                            self.AddQEffect(QEffect.SeeInvisibility().WithExpirationAtStartOfOwnerTurn());
                            CommonStealthActions.ThisCreatureGainedTheAbilityToSeeInvisible(self);
                        }));
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Blast Tackle feat
        /// </summary>
        /// <param name="deadeyeFeat">The Blast Tackle true feat object</param>
        private static void AddBlastTackleLogic(TrueFeat blastTackleFeat)
        {
            // Provides the effect that adds the Blast Tackle as a action
            blastTackleFeat.WithPermanentQEffect("See invisible creatures as only concealed until start of your next turn.", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (item.HasTrait(Trait.TwoHanded) && FirearmUtilities.IsItemFirearmOrCrossbow(item))
                    {
                        Creature owner = self.Owner;
                        CombatAction blastTackleAction = new CombatAction(owner, IllustrationName.TwoActions, "Blast Tackle", [], blastTackleFeat.RulesText, Target.ReachWithWeaponOfTrait(Trait.Grapple)
                            .WithAdditionalConditionOnTargetCreature(new TargetMustNotBeTwoSizesAboveYouCreatureTargetingRequirement())
                            .WithAdditionalConditionOnTargetCreature(new CombatManeuverCorporealityCreatureTargetingRequirement())
                            .WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                            {
                                if (!item.HasTrait(FirearmTraits.Kickback) && !item.HasTrait(FirearmTraits.Scatter5) && !item.HasTrait(FirearmTraits.Scatter10))
                                {
                                    return Usability.NotUsable($"{item.Name} doesn't have Kickback or Scatter");
                                }
                                else if (!FirearmUtilities.IsItemLoaded(item))
                                {
                                    return Usability.NotUsable($"{item.Name} is not loaded");
                                }
                                else if (item.HasTrait(FirearmTraits.Misfired))
                                {
                                    return Usability.NotUsable($"{item.Name} is jammed from a misfire");
                                }

                                return Usability.Usable;
                            }))
                            .WithActionCost(2)
                            .WithEffectOnEachTarget(async (CombatAction action, Creature attacker, Creature defender, CheckResult result) =>
                            {
                                if (item.WieldedInTwoHands)
                                {
                                    HandednessRules.MakeSingleGrip(item);
                                }

                                CheckResult? grappleResult = null;

                                // HACK: Copied the Create Grapple Action from Possibilities
                                CombatAction grappleAction = new CombatAction(owner, IllustrationName.Grapple, "Grapple", [Trait.Attack, Trait.Basic, Trait.AttackDoesNotTargetAC, Trait.Restraining],
                                        $"Make an Athletics check ({S.SkillBonus(owner, Skill.Athletics)}) against the target's Fortitude DC. You must have a hand free." + CommonAbilityEffects.GrappleDescription,
                                        Target.Self())
                                    .WithActionCost(0)
                                    .WithItem(owner.UnarmedStrike)
                                    .WithActionId(ActionId.Grapple)
                                    .WithSoundEffect(SfxName.Grapple)
                                    .WithActiveRollSpecification(new ActiveRollSpecification(TaggedChecks.SkillCheck(Skill.Athletics), TaggedChecks.DefenseDC(Defense.Fortitude)))
                                    .WithEffectOnEachTarget(async (action, grappler, target, checkResult) =>
                                    {
                                        grappleResult = checkResult;
                                        await Possibilities.Grapple(grappler, defender, checkResult);
                                    });

                                await owner.Battle.GameLoop.FullCast(grappleAction);

                                if (grappleResult >= CheckResult.Success)
                                {
                                    HandednessRules.MakeDoubleGrip(item);

                                    CombatAction blastTackleStrike = owner.CreateStrike(item).WithActionCost(0);
                                    blastTackleStrike.StrikeModifiers.QEffectForStrike = new QEffect(ExpirationCondition.Ephemeral)
                                    {
                                        YourStrikeMayDealPrecisionDamage = (QEffect precisionEffect, CombatAction action, Creature defender) =>
                                        {
                                            if (action == blastTackleStrike)
                                            {
                                                return DiceFormula.FromText("3d6", "Blast Tackle");
                                            }

                                            return null;
                                        }
                                    };

                                    await owner.MakeStrike(blastTackleStrike, defender);
                                    HandednessRules.MakeSingleGrip(item);
                                }

                            });

                        return blastTackleAction;
                    }

                    return null;
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Headshot feat
        /// </summary>
        /// <param name="headshotFeat">The Headshot true feat object</param>
        private static void AddHeadshotLogic(TrueFeat headshotFeat)
        {
            // Provides the effect that adds the Headshot as a action
            headshotFeat.WithPermanentQEffect("Strike and if your Crit and they fail a save they just die.", delegate (QEffect self)
            {
                self.ProvideStrikeModifier = (Item item) =>
                {
                    if (FirearmUtilities.IsItemFirearmOrCrossbow(item))
                    {
                        Creature owner = self.Owner;

                        CombatAction headshotAction = owner.CreateStrike(item)
                            .WithActionCost(2);
                        headshotAction.Name = "Headshot";
                        headshotAction.Description = StrikeRules.CreateBasicStrikeDescription3(headshotAction.StrikeModifiers, additionalCriticalSuccessText: "If you've damaged the target within the last minute with the same weapon, the target must succeed at a Fortitude save against your class DC or die; this is a death and incapacitation effect. A creature that survives is temporarily immune for 1 day.");
                        headshotAction.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                        {
                            Tuple<Item, Creature> trackingDetails = new Tuple<Item, Creature>(item, defender);
                            if (result == CheckResult.CriticalSuccess && !defender.HasEffect(GunslingerQEIDs.HeadshotImmunity) && attacker.QEffects.Any(qEffect => qEffect.Id == GunslingerQEIDs.Headshot && (qEffect.Tag is Tuple<Item, Creature> trackingDetails && trackingDetails.Item1 == item && trackingDetails.Item2 == defender))) // && attacker.Level >= defender.Level && !defender.IsImmuneTo(Trait.Death))
                            {
                                CombatAction headshotDeathAction = new CombatAction(attacker, IllustrationName.LesserDeath, "Headshot (Death Effect)", [Trait.Death, Trait.Incapacitation], "The target must succeed at a Fortitude save against your class DC or die", headshotAction.Target);
                                if (await CommonSpellEffects.RollSavingThrowAsync(defender, headshotDeathAction, Defense.Fortitude, attacker.ClassDC()) <= CheckResult.Failure)
                                {
                                    defender.Die();
                                }
                                else
                                {
                                    defender.AddQEffect(new QEffect("Headshot Immunity", $"{defender.Name} is immune to {attacker.Name}'s Headshots", IllustrationName.LesserDeath)
                                    {
                                        Id = GunslingerQEIDs.HeadshotImmunity
                                    });
                                }
                            }
                        };

                        ((CreatureTarget)headshotAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                        {
                            if (!FirearmUtilities.IsItemLoaded(item))
                            {
                                return Usability.NotUsable("Needs to be reloaded.");
                            }
                            else if (item.HasTrait(FirearmTraits.Misfired))
                            {
                                return Usability.NotUsable($"{item.Name} is jammed by a misfire");
                            }

                            return Usability.Usable;
                        });

                        return headshotAction;
                    }

                    return null;
                };
                self.AfterYouDealDamage = async (Creature attacker, CombatAction action, Creature defender) =>
                {
                    if (action.Item != null)
                    {
                        foreach (QEffect qEffect in attacker.QEffects.Where(qEffect => qEffect.Id == GunslingerQEIDs.Headshot && qEffect.Tag is Tuple<Item, Creature> trackingDetails && trackingDetails.Item1 == action.Item && trackingDetails.Item2 == defender))
                        {
                            qEffect.ExpiresAt = ExpirationCondition.Immediately;
                        }

                        attacker.AddQEffect(new QEffect(ExpirationCondition.CountsDownAtStartOfSourcesTurn)
                        {
                            Name = "Headshot (Tracking)",
                            Description = $"Damaged {defender.Name} with {action.Item.BaseHumanName}",
                            Illustration = action.Item.Illustration,
                            Source = attacker,
                            Id = GunslingerQEIDs.Headshot,
                            Tag = new Tuple<Item, Creature>(action.Item, defender),
                            Value = 10
                        });
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Disruptive Blur feat
        /// </summary>
        /// <param name="disruptiveBlurFeat">The Disruptive Blur true feat object</param>
        private static void AddDisruptiveBlurLogic(TrueFeat disruptiveBlurFeat)
        {
            // Provides the effect that adds the Disruptive Blur as a action
            disruptiveBlurFeat.WithPermanentQEffect("After you make a Strike with a firearm or crossbow, creatures can't take reactions that would be triggered by your movement for the rest of your turn", delegate (QEffect self)
            {
                self.AfterYouTakeAction = async (QEffect disruptiveBlurEffect, CombatAction action) =>
                {
                    Creature owner = disruptiveBlurEffect.Owner;
                    if ((action.HasTrait(Trait.Strike) || action.HasTrait(Trait.Attack)) && action.Item != null && FirearmUtilities.IsItemFirearmOrCrossbow(action.Item))
                    {
                        if (!owner.HasEffect(GunslingerQEIDs.DisruptiveBlur))
                        {
                            owner.AddQEffect(new QEffect("Disruptive Blur", "Creatures can't take reactions that would be triggered by your movement for the rest of your turn.", IllustrationName.Blur)
                            {
                                Id = GunslingerQEIDs.DisruptiveBlur,
                                ExpiresAt = ExpirationCondition.ExpiresAtEndOfYourTurn,
                            });
                            owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn) { Id = QEffectId.IgnoreAoOWhenMoving });
                        }
                    }
                };
                self.ModifyActionPossibility = (QEffect actionPossibility, CombatAction action) =>
                {
                    Creature owner = actionPossibility.Owner;
                    if (owner.HasEffect(GunslingerQEIDs.DisruptiveBlur) && action.HasTrait(Trait.Move))
                    {
                        action.Traits.Add(Trait.DoesNotProvoke);
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Two-Weapon Fusillade feat
        /// </summary>
        /// <param name="twinShotKnockdownFeat">The Two-Weapon Fusillade true feat object</param>
        private static void AddTwoWeaponFusilladeLogic(TrueFeat twoWeaponFusilladeFeat)
        {
            // Provides the effect that adds the Two-Weapon Fusillade as a action
            twoWeaponFusilladeFeat.WithPermanentQEffect("Make two Strikes with both your weapons.", delegate (QEffect self)
            {
                self.ProvideMainAction = (QEffect twoWeaponFusilladeEffect) =>
                {
                    Creature owner = twoWeaponFusilladeEffect.Owner;

                    Illustration illustration = IllustrationName.Action;

                    List<Item> heldWeapons = owner.HeldItems.Where(item => item.WeaponProperties != null).ToList();

                    if (heldWeapons.Count == 1)
                    {
                        illustration = heldWeapons[0].Illustration;
                    }
                    else if (heldWeapons.Count >= 2)
                    {
                        illustration = new SideBySideIllustration(heldWeapons[0].Illustration, heldWeapons[1].Illustration);
                    }

                    CombatAction twoWeaponFusilladeAction = new CombatAction(owner, illustration, "Two-Weapon Fusillade", [Trait.Flourish], "Make two Strikes with both your weapons.", Target.Self()
                        .WithAdditionalRestriction((Creature attacker) =>
                        {
                            if (heldWeapons.Count != 2)
                            {
                                return "Holding two weapons is required";
                            }
                            else if (!heldWeapons.Any(item => FirearmUtilities.IsItemFirearmOrCrossbow(item, true)))
                            {
                                return "A loaded firearm or crossbow is required.";
                            }
                            
                            return null;
                        }))
                        .WithActionCost(1)
                        .WithEffectOnSelf(async (Creature attacker) =>
                        {
                            Item? firstStrikeItem = null;
                            Item? secondStrikeItem = null;
                            if (await attacker.AskForConfirmation(illustration, "Which weapon do you want to strike with first?", heldWeapons[0].Name, heldWeapons[1].Name))
                            {
                                firstStrikeItem = heldWeapons[0];
                                secondStrikeItem = heldWeapons[1];
                            }
                            else
                            {
                                firstStrikeItem = heldWeapons[1];
                                secondStrikeItem = heldWeapons[0];
                            }

                            if (firstStrikeItem != null && secondStrikeItem != null)
                            {
                                await attacker.Battle.GameLoop.FullCast(attacker.CreateStrike(firstStrikeItem).WithActionCost(0));
                                await attacker.Battle.GameLoop.FullCast(attacker.CreateStrike(secondStrikeItem).WithActionCost(0));
                            }
                        });

                    return new ActionPossibility(twoWeaponFusilladeAction);
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Showstopper feat
        /// </summary>
        /// <param name="showstopperFeat">The Showstopper true feat object</param>
        private static void AddShowstopperLogic(TrueFeat showstopperFeat)
        {
            // Provides the effect that adds the Showstopper as a action
            showstopperFeat.WithPermanentQEffect(string.Empty, delegate (QEffect self)
            {
                self.YouBeginAction = async (QEffect youBeginAction, CombatAction action) =>
                {
                    if (action.ActionId == GunslingerActionIDs.PistolTwirl)
                    {
                        int d20Roll = R.NextD20();
                        youBeginAction.Owner.AddQEffect(new QEffect() { Id = GunslingerQEIDs.ShowstopperRoll, Tag = d20Roll });
                    }
                };

                self.AfterYouTakeAction = async (QEffect youTookAction, CombatAction action) =>
                {
                    if (action.ActionId == GunslingerActionIDs.PistolTwirl)
                    {
                        foreach (QEffect qEffect in youTookAction.Owner.QEffects.Where(qEffect => qEffect.Id == GunslingerQEIDs.ShowstopperRoll))
                        {
                            qEffect.ExpiresAt = ExpirationCondition.Immediately;
                        }
                    }
                };
            });
        }

        /// <summary>
        /// Adds the logic for the Dance of Thunder feat
        /// </summary>
        /// <param name="danceOfThunderFeat">TheDance of Thunder true feat object</param>
        private static void AddDanceOfThunderLogic(TrueFeat danceOfThunderFeat)
        {
            // Provides the effect that adds the Dance of Thunder as a action
            danceOfThunderFeat.WithPermanentQEffect("Make two Strikes with two weapons and potentially knock the target prone.", delegate (QEffect self)
            {
                self.ProvideMainAction = (QEffect danceOfThunderEffect) =>
                {
                    Creature owner = danceOfThunderEffect.Owner;

                    CombatAction danceOfThunderAction = new CombatAction(owner, IllustrationName.ThreeActions, "Dance of Thunder", [Trait.Concentrate], danceOfThunderFeat.RulesText, Target.Self()
                        .WithAdditionalRestriction((Creature attacker) =>
                        {
                            if (attacker.HasEffect(QEffectId.Fatigued))
                            {
                                return "Can't use Dance of Thunder while Fatigued";
                            }
                            else if (!attacker.HeldItems.Any(item => FirearmUtilities.IsItemFirearmOrCrossbow(item, true) && !item.HasTrait(FirearmTraits.Misfired)))
                            {
                                return "Must be wielding a loaded firearm or crossbow";
                            }

                            return null;
                        }))
                        .WithActionCost(3)
                        .WithEffectOnEachTarget(async (CombatAction action, Creature attacker, Creature defender, CheckResult result) =>
                        {
                            bool checkRemainingDanceOfThunderActionsThisPass((bool hasStep, bool hasStrike, bool hasReload) danceOfThunderTracking, bool checkForAll = true)
                            {
                                if (checkForAll)
                                {
                                    return danceOfThunderTracking.hasStep && danceOfThunderTracking.hasStrike && danceOfThunderTracking.hasReload;
                                }
                                else
                                {
                                    return danceOfThunderTracking.hasStep || danceOfThunderTracking.hasStrike || danceOfThunderTracking.hasReload;
                                }
                            }

                            (bool hasStep, bool hasStrike, bool hasReload) danceOfThunderTracking = (true, true, true);
                            bool wasASuccessfulStrike = false;
                            int numberOfDances = 0;
                            do
                            {
                                numberOfDances++;
                                wasASuccessfulStrike = false;
                                danceOfThunderTracking = (true, true, true);
                                while (checkRemainingDanceOfThunderActionsThisPass(danceOfThunderTracking, false))
                                {
                                    await attacker.Battle.GameLoop.StateCheck();
                                    List<Option> possibilities = new List<Option>();

                                    Option? stepOption = null;
                                    Option? reloadOption = null;

                                    if (danceOfThunderTracking.hasStrike)
                                    {
                                        foreach (Item item in attacker.HeldItems.Where(item => FirearmUtilities.IsItemLoaded(item) && !item.HasTrait(FirearmTraits.Misfired)))
                                        {
                                            CombatAction strike = attacker.CreateStrike(item).WithActionCost(0);
                                            strike.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                                            {
                                                if (result >= CheckResult.Success)
                                                {
                                                    wasASuccessfulStrike = true;
                                                }
                                            };

                                            ((CreatureTarget)strike.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                                            {
                                                if (attacker.DistanceTo(defender) <= item.WeaponProperties?.RangeIncrement)
                                                {
                                                    return Usability.Usable;
                                                }

                                                return Usability.NotUsableOnThisCreature("Not within first range increment");
                                            });

                                            GameLoop.AddDirectUsageOnCreatureOptions(strike, possibilities, true);
                                        }
                                    }

                                    if (danceOfThunderTracking.hasStep)
                                    {
                                        stepOption = Option.ChooseCreature("Step", attacker, async () => await attacker.StepAsync("Where to Step?", allowCancel: true, allowPass: true));
                                        possibilities.Add(stepOption);
                                    }

                                    if (danceOfThunderTracking.hasReload)
                                    {
                                        List<Item> weaponsThatCanBeReloaded = owner.HeldItems.Where(item => item.WeaponProperties != null && !FirearmUtilities.IsItemLoaded(item)).ToList();

                                        reloadOption = Option.ChooseCreature(weaponsThatCanBeReloaded.Count > 0 ? "Reload" : "Reload (No Item to Reload)", attacker, async () =>
                                        {
                                            if (weaponsThatCanBeReloaded.Count > 0)
                                            {
                                                Item itemToReload = weaponsThatCanBeReloaded[0];
                                                if (weaponsThatCanBeReloaded.Count == 2)
                                                {
                                                    if (!await attacker.AskForConfirmation(itemToReload.Illustration, "Which weapon should be reloaded?", weaponsThatCanBeReloaded[0].Name, weaponsThatCanBeReloaded[1].Name))
                                                    {
                                                        itemToReload = weaponsThatCanBeReloaded[1];
                                                    }
                                                }

                                                await FirearmUtilities.AwaitReloadItem(attacker, itemToReload);
                                            }
                                        });
                                        possibilities.Add(reloadOption);
                                    }

                                    if (possibilities.Count > 0)
                                    {
                                        possibilities.Add(new CancelOption(true));
                                        Option chosenOption;
                                        string stepText = danceOfThunderTracking.hasStep ? "Step available (Click yourself to use), " : "Step used this dance, ";
                                        string reloadText = danceOfThunderTracking.hasReload ? "Reload available (Click yourself to use), " : "Reload used this dance, ";
                                        string strikeText = danceOfThunderTracking.hasStrike ? "Strike available (Click a target to use)\n" : $"Strike used this dance and was a {(wasASuccessfulStrike ? "success" : "failure")}\n";

                                        string cancelText = "Right-click to ";
                                        if (danceOfThunderTracking.hasStrike)
                                        {
                                            if (wasASuccessfulStrike && numberOfDances < 3)
                                            {
                                                cancelText += "advance to the next dance, and refresh your Step, Strike and Reload action.";
                                            }
                                            else
                                            {
                                                cancelText += "stop dance.";
                                            }
                                        }
                                        else
                                        {
                                            if (numberOfDances == 1 && checkRemainingDanceOfThunderActionsThisPass(danceOfThunderTracking))
                                            {
                                                cancelText += "cancel dance and refund actions used.";
                                            }
                                            else
                                            {
                                                cancelText += "stop dance.";
                                            }
                                        }

                                        string closingDanceText = $"{numberOfDances}/3 dances are used, {cancelText}";

                                        string overheadText = $"Dance of Thunder\n{stepText}{reloadText}{strikeText}{closingDanceText}";
                                        RequestResult choiceResult = await attacker.Battle.SendRequest(new AdvancedRequest(attacker, "Dance of Thunder", possibilities)
                                        {
                                            TopBarText = overheadText,
                                            TopBarIcon = IllustrationName.ThreeActions
                                        });
                                        chosenOption = choiceResult.ChosenOption;

                                        if (chosenOption is CancelOption)
                                        {
                                            if (numberOfDances == 1 && checkRemainingDanceOfThunderActionsThisPass(danceOfThunderTracking))
                                            {
                                                action.RevertRequested = true;
                                                return;
                                            }
                                            else
                                            {
                                                danceOfThunderTracking.hasStep = false;
                                                danceOfThunderTracking.hasReload = false;
                                                danceOfThunderTracking.hasStrike = false;
                                            }
                                        }
                                        else if (chosenOption == stepOption)
                                        {
                                            danceOfThunderTracking.hasStep = false;
                                        }
                                        else if (chosenOption == reloadOption)
                                        {
                                            danceOfThunderTracking.hasReload = false;
                                        }
                                        else
                                        {
                                            danceOfThunderTracking.hasStrike = false;
                                        }

                                        if (chosenOption is not CancelOption)
                                        {
                                            await chosenOption.Action();
                                        }
                                    }
                                }


                            } while (wasASuccessfulStrike && numberOfDances < 3);

                            QEffect fatiguedEffect = QEffect.Fatigued();
                            attacker.AddQEffect(new QEffect(ExpirationCondition.CountsDownAtStartOfSourcesTurn)
                            {
                                Value = 10,
                                Source = attacker,
                                WhenExpires = (QEffect qEffect) =>
                                {
                                    fatiguedEffect.ExpiresAt = ExpirationCondition.Immediately;
                                }
                            });
                            attacker.AddQEffect(fatiguedEffect);
                            
                        });

                    return new ActionPossibility(danceOfThunderAction);
                };
            });
        }

        public static void AddMirrorEntityLogic()
        {
            MirrorEntity.RegisterClassTemplate(GunslingerTraits.Gunslinger, MirrorEntity.MirrorEntityBaseStatblock.Rogue, (Creature mirrorEntity) =>
            {
                mirrorEntity.WithFeat(GunslingerFeatNames.SingularExpertise);
                mirrorEntity.WithFeat(GunslingerFeatNames.WayOfThePistolero);
                mirrorEntity.AddQEffect(new QEffect() { Innate = true }.WithPistolerosPistolersRetortLogic());
                mirrorEntity.Skills.Set(Skill.Intimidation, 18);
                mirrorEntity.Skills.Set(Skill.Stealth, 21);

                // 4 Feats
                mirrorEntity.WithFeat(GunslingerFeatNames.PairedShots);
                mirrorEntity.WithFeat(GunslingerFeatNames.CoverFire);
                mirrorEntity.WithFeat(GunslingerFeatNames.PistolerosChallenge);
                mirrorEntity.WithFeat(GunslingerFeatNames.HitTheDirt);

                mirrorEntity.HeldItems.RemoveAll(item => true);
                mirrorEntity.HeldItems.Add(Core.Mechanics.Treasure.Items.CreateNew(FirearmItemNames.LongAirRepeater)
                    .WithModificationRune(ItemName.WeaponPotencyRunestone2)
                    .WithModificationRune(ItemName.GreaterStrikingRunestone)
                    .WithModificationRune(ItemName.ShockRunestoneGreater)
                    .WithModificationRune(ItemName.ImpactfulRunestone));
                mirrorEntity.HeldItems.Add(Core.Mechanics.Treasure.Items.CreateNew(FirearmItemNames.SlidePistol)
                    .WithModificationRune(ItemName.WeaponPotencyRunestone2)
                    .WithModificationRune(ItemName.GreaterStrikingRunestone)
                    .WithModificationRune(ItemName.FlamingRunestoneGreater)
                    .WithModificationRune(ItemName.NightmareRunestone));
            });
        }

        private static CombatAction WithPistolerosChallengeGoodness(this CombatAction pistolerosChallenge, Skill skill)
        {
            Creature owner = pistolerosChallenge.Owner;

            float goodness = AIConstants.NEVER;

            switch (skill)
            {
                case Skill.Deception:
                    if (owner.Skills.Get(skill) > owner.Skills.Get(Skill.Intimidation))
                    {
                        goodness = AIConstants.ALWAYS;
                    }
                    break;
                case Skill.Intimidation:
                    if (owner.Skills.Get(skill) > owner.Skills.Get(Skill.Deception))
                    {
                        goodness = AIConstants.ALWAYS;
                    }
                    break;
                default:
                    break;
            }

            return pistolerosChallenge.WithGoodnessAgainstEnemy((Target target, Creature attacker, Creature defender) =>
            {
                if (attacker.HasEffect(GunslingerQEIDs.PistolerosChallenge) || !defender.HasTrait(GunslingerTraits.Gunslinger))
                {
                    return AIConstants.NEVER;
                }

                return goodness;
            });
        }

        /// <summary>
        /// Patches Quick Draw to be selectable by Gunslinger
        /// </summary>
        /// <param name="quickDrawFeat">The Quick Draw feat</param>
        private static void PatchQuickDraw(Feat quickDrawFeat)
        {
            // Adds the Gunslinger trait and cycles through the Class Prerequisites that don't have Gunslinger and adds it
            quickDrawFeat.Traits.Add(GunslingerTraits.Gunslinger);
            for (int i = 0; i < quickDrawFeat.Prerequisites.Count; i++)
            {
                Prerequisite prereq = quickDrawFeat.Prerequisites[i];
                if (prereq is ClassPrerequisite classPrerequisite)
                {
                    if (!classPrerequisite.AllowedClasses.Contains(GunslingerTraits.Gunslinger))
                    {
                        List<Trait> updatedAllowedClasses = classPrerequisite.AllowedClasses;
                        updatedAllowedClasses.Add(GunslingerTraits.Gunslinger);
                        quickDrawFeat.Prerequisites[i] = new ClassPrerequisite(updatedAllowedClasses);
                    }
                }


            }
        }

        /// <summary>
        /// Gets the Reload Action IDs
        /// </summary>
        /// <returns>A list of Reload Action IDs</returns>
        private static List<ActionId> GetReloadAIDs()
        {
            return [ActionId.Reload, FirearmActionIDs.DoubleBarrelReload];
        }

        /// <summary>
        /// Asyncronisly gets a tile for leaping witin the distance
        /// </summary>
        /// <param name="self">The creature leaping</param>
        /// <param name="messageString">The message displayed while leaping</param>
        /// <param name="range">The max distance</param>
        /// <returns>The tile selected or null otherwise</returns>
        public static async Task<Tile?> GetLeapTileWithinDistance(Creature self, string messageString, int range)
        {
            // Gets the starting tile, initatlizes the options and collects the possible tiles within range that the user can reach
            Tile startingTile = self.Occupies;
            List<Option> options = new List<Option>();
            foreach (Tile tile in self.Battle.Map.AllTiles)
            {
                if (tile.IsFree && tile.CanIStopMyMovementHere(self) && startingTile.DistanceTo(tile) <= range)
                {
                    options.Add(new TileOption(tile, "Tile (" + tile.X + "," + tile.Y + ")", null, (AIUsefulness)int.MinValue, true));
                }
            }

            // Prompts the user to select a valid tile and returns it or null
            Option selectedOption = (await self.Battle.SendRequest(new AdvancedRequest(self, messageString, options)
            {
                IsMainTurn = false,
                IsStandardMovementRequest = false,
                TopBarIcon = IllustrationName.Jump,
                TopBarText = messageString

            })).ChosenOption;

            if (selectedOption != null)
            {
                if (selectedOption is CancelOption cancel)
                {
                    return null;
                }

                return ((TileOption)selectedOption).Tile;
            }

            return null;
        }

        /// <summary>
        /// Asyncronisly gets a tile for long jumping witin the distance
        /// </summary>
        /// <param name="self">The creature long jumping</param>
        /// <param name="originalTileBeforeStride">The original tile that must be further from</param>
        /// <param name="messageString">The message displayed while long jumping</param>
        /// <param name="range">The max distance</param>
        /// <returns>The tile selected or null otherwise</returns>
        public static async Task<Tile?> GetLongJumpTileWithinDistance(Creature self, Tile originalTileBeforeStride, string messageString, int range)
        {
            // Gets the starting tile, initatlizes the options and collects the possible tiles within range that the user can reach
            Tile startingTile = self.Occupies;
            List<Option> options = new List<Option>();
            foreach (Tile tile in self.Battle.Map.AllTiles)
            {
                if (tile.IsFree && tile.CanIStopMyMovementHere(self) && startingTile.DistanceTo(tile) <= range && originalTileBeforeStride.DistanceTo(tile) > originalTileBeforeStride.DistanceTo(startingTile))
                {
                    options.Add(new TileOption(tile, "Tile (" + tile.X + "," + tile.Y + ")", null, (AIUsefulness)int.MinValue, true));
                }
            }

            // Prompts the user to select a valid tile and returns it or null
            Option selectedOption = (await self.Battle.SendRequest(new AdvancedRequest(self, messageString, options)
            {
                IsMainTurn = false,
                IsStandardMovementRequest = false,
                TopBarIcon = IllustrationName.Jump,
                TopBarText = messageString

            })).ChosenOption;

            if (selectedOption != null)
            {
                if (selectedOption is CancelOption cancel)
                {
                    return null;
                }

                return ((TileOption)selectedOption).Tile;
            }

            return null;
        }

        private static CombatAction CreateActionForDoubleShooting(Creature owner, string actionName, Trait[] traits, string description, int actionCost, int map = -1, Target? target = null, bool twinShotKnockdown = false)
        {
            // Sets up the action effect by grabbing both items, and determining the minimum max range between them
            Illustration illustration = actionCost switch { 0 => IllustrationName.FreeAction, 1 => IllustrationName.Action, 2 => IllustrationName.TwoActions, 3 => IllustrationName.ThreeActions, _ => IllustrationName.Action };
            int maxRange = -1;

            List<Item> heldFirearmsOrCrossbows = owner.HeldItems.Where(item => FirearmUtilities.IsItemFirearmOrCrossbow(item)).ToList();
            Item? firstHeldItem = null;
            Item? secondHeldItem = null;

            if (heldFirearmsOrCrossbows.Count >= 1)
            {
                if (heldFirearmsOrCrossbows.Count == 1)
                {
                    firstHeldItem = heldFirearmsOrCrossbows[0];
                    illustration = firstHeldItem.Illustration;
                    maxRange = firstHeldItem?.WeaponProperties?.MaximumRange ?? -1;
                }
                else
                {
                    firstHeldItem = heldFirearmsOrCrossbows[0];
                    secondHeldItem = heldFirearmsOrCrossbows[1];
                    illustration = new SideBySideIllustration(firstHeldItem.Illustration, secondHeldItem.Illustration);
                    maxRange = Math.Min(firstHeldItem?.WeaponProperties?.MaximumRange ?? -1, secondHeldItem?.WeaponProperties?.MaximumRange ?? -1);
                }
            }

            if (target == null)
            {
                target = Target.Ranged(maxRange);
            }

            // Returns the action which will make two strikes, one with each weapon
            CombatAction doubleShootingAction = new CombatAction(owner, illustration, actionName, traits, description, target).WithActionCost(actionCost).WithEffectOnChosenTargets(async delegate (Creature attacker, ChosenTargets targets)
            {
                Creature? target = targets.ChosenCreature;
                if (target != null && firstHeldItem != null && secondHeldItem != null)
                {
                    CheckResult firstStrikeResult = await owner.MakeStrike(target, firstHeldItem, map);
                    CheckResult secondStrikeResult = await owner.MakeStrike(target, secondHeldItem, map);

                    if (twinShotKnockdown && firstStrikeResult >= CheckResult.Success && secondStrikeResult >= CheckResult.Success)
                    {
                        target.AddQEffect(QEffect.Prone());
                    }
                }
            })
                .WithGoodnessAgainstEnemy((Target target, Creature attacker, Creature defender) =>
                {
                    return attacker.Level * 3.5f;
                });

            // Checks if the item needs to be reloaded
            ((CreatureTarget)doubleShootingAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
            {
                if (owner.HeldItems.Count(item => FirearmUtilities.IsItemFirearmOrCrossbow(item) && FirearmUtilities.IsItemLoaded(item) && !item.HasTrait(FirearmTraits.Misfired) && item.WeaponProperties != null) != 2)
                {
                    return Usability.NotUsable("Not weilding two valid weapons.");
                }

                return Usability.Usable;
            });

            return doubleShootingAction;
        }

        private static List<Item> GetAllHeldBombs(Creature owner)
        {
            return owner.HeldItems.Concat(owner.CarriedItems).Where(item => item.HasTrait(Trait.Alchemical) && item.HasTrait(Trait.Bomb)).ToList();
        }

        /// <summary>
        /// Gets the list of unique bombs from the owner
        /// </summary>
        /// <param name="owner">The owner of the bombs</param>
        private static List<Item> GetAllUniqueBombs(Creature owner)
        {
            // Collects the unique bombs carried or held
            List<Item> heldBombs = GetAllHeldBombs(owner);
            HashSet<string> uniqueBombNames = new HashSet<string>(heldBombs.Select(bomb => bomb.Name).ToList());
            List<Item> uniqueBombsHeld = new List<Item>();
            foreach (string bombName in uniqueBombNames)
            {
                Item? matchingBomb = heldBombs.FirstOrDefault(bomb => bomb.Name == bombName);
                if (matchingBomb != null)
                {
                    uniqueBombsHeld.Add(matchingBomb);
                }
            }

            return uniqueBombsHeld;
        }
    }
}
