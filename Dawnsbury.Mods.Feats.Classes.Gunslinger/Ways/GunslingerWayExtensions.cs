using Dawnsbury.Audio;
using Dawnsbury.Auxiliary;
using Dawnsbury.Core;
using Dawnsbury.Core.Animations.Movement;
using Dawnsbury.Core.CharacterBuilder;
using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.Common;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb;
using Dawnsbury.Core.CharacterBuilder.Selections.Options;
using Dawnsbury.Core.CombatActions;
using Dawnsbury.Core.Coroutines;
using Dawnsbury.Core.Coroutines.Options;
using Dawnsbury.Core.Coroutines.Requests;
using Dawnsbury.Core.Creatures;
using Dawnsbury.Core.Creatures.Parts;
using Dawnsbury.Core.Intelligence;
using Dawnsbury.Core.Mechanics;
using Dawnsbury.Core.Mechanics.Core;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Core.Mechanics.Rules;
using Dawnsbury.Core.Mechanics.Targeting;
using Dawnsbury.Core.Mechanics.Targeting.TargetingRequirements;
using Dawnsbury.Core.Mechanics.Targeting.Targets;
using Dawnsbury.Core.Mechanics.Treasure;
using Dawnsbury.Core.Possibilities;
using Dawnsbury.Core.Roller;
using Dawnsbury.Core.StatBlocks.Monsters.L12;
using Dawnsbury.Core.Tiles;
using Dawnsbury.Display;
using Dawnsbury.Display.Illustrations;
using Dawnsbury.Modding;
using Dawnsbury.Mods.Feats.Classes.Gunslinger.Enums;
using Dawnsbury.Mods.Feats.Classes.Gunslinger.RegisteredComponents;
using Dawnsbury.Mods.Items.Firearms;
using Dawnsbury.Mods.Items.Firearms.RegisteredComponents;
using Dawnsbury.Mods.Items.Firearms.Utilities;
using Microsoft.Xna.Framework;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace Dawnsbury.Mods.Feats.Classes.Gunslinger.Ways
{
    /// <summary>
    /// Extension methods for the Gunslinger Ways that all take a Feat for a Gunslinger.
    /// </summary>
    public static class GunslingerWayExtensions
    {
        /// <summary>
        /// Grants the feat the Trained feat for the given skill
        /// </summary>
        /// <param name="gunslingerWay">The Gunslinger way</param>
        /// <param name="waySkillFeat">The Skill being trained</param>
        public static void WithWaySkill(this GunslingerWay gunslingerWay, FeatName waySkillFeat)
        {
            Feat wayFeat = gunslingerWay.Feat;
            wayFeat.WithOnSheet((character) =>
            {
                if (!character.HasFeat(waySkillFeat))
                {
                    character.GrantFeat(waySkillFeat);
                }
            });
        }

        /// <summary>
        /// Grants onf of the provided feats the Trained feat for the given skill
        /// </summary>
        /// <param name="gunslingerWay">The Gunslinger way</param>
        /// <param name="waySkillFeats">The Skill options being trained</param>
        public static void WithWaySkillOptions(this GunslingerWay gunslingerWay, List<FeatName> waySkillFeats)
        {
            Feat wayFeat = gunslingerWay.Feat;
            wayFeat.WithOnSheet((character) =>
            {
                character.AddSelectionOption(new SingleFeatSelectionOption(wayFeat.Name + " Way Skill Selection", "Way Skill", 1, feat => waySkillFeats.Contains(feat.FeatName)));
            });
        }

        /// <summary>
        /// Adds the logic for Reloading Strike
        /// </summary>
        /// <param name="driftersWay">The Drifter way</param>
        public static void WithDrifersReloadingStrikeLogic(this GunslingerWay driftersWay)
        {
            Feat drifterFeat = driftersWay.Feat;
            // Adds a permanent effect for the Reloading Strike action
            AddDrifersReloadingStrikeLogic(drifterFeat);
        }

        public static void AddDrifersReloadingStrikeLogic(Feat drifterFeat, bool asDedication = false)
        {
            drifterFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature owner) =>
            {
                if (!asDedication || sheet.HasFeat(GunslingerFeatNames.WayOfTheDrifterDedication))
                {
                    owner.AddQEffect(new QEffect(drifterFeat.BaseName, "Reload and melee Strike")
                    {
                        ProvideStrikeModifier = (Item item) =>
                        {
                            if (item.HasTrait(Trait.Melee))
                            {
                                Item? rangedWeapon = owner.HeldItems.FirstOrDefault(heldItem => FirearmUtilities.IsItemFirearmOrCrossbow(heldItem) && !FirearmUtilities.IsItemLoaded(heldItem));
                                CombatAction reloadingStrike = owner.CreateStrike(item);
                                reloadingStrike.Name = $"Reloading Strike";
                                reloadingStrike.WithActionCost(1);
                                reloadingStrike.Illustration = (rangedWeapon != null) ? new SideBySideIllustration(item.Illustration, rangedWeapon.Illustration) : item.Illustration;
                                reloadingStrike.Item = rangedWeapon;
                                reloadingStrike.Description = StrikeRules.CreateBasicStrikeDescription3(reloadingStrike.StrikeModifiers, prologueText: "Reload your weapon, this does not trigger reactions.");
                                reloadingStrike.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                                {
                                    if (rangedWeapon != null)
                                    {
                                        await FirearmUtilities.AwaitReloadItem(attacker, rangedWeapon, true);
                                    }
                                };

                                // Checks if the item needs to be reloaded
                                ((CreatureTarget)reloadingStrike.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                                {
                                    Item? itemToReload = owner.HeldItems.FirstOrDefault(heldItem => FirearmUtilities.IsItemFirearmOrCrossbow(heldItem) && !FirearmUtilities.IsItemLoaded(heldItem));
                                    if (itemToReload == null)
                                    {
                                        return Usability.NotUsable("No item to reload");
                                    }
                                    else if (owner.HeldItems.Count(item => FirearmUtilities.IsItemFirearmOrCrossbow(item)) > 1)
                                    {
                                        return Usability.NotUsable("You can't have two firearms held.");
                                    }
                                    return Usability.Usable;
                                });

                                return reloadingStrike;
                            }

                            return null;
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds Into the Fray logic
        /// </summary>
        /// <param name="driftersWay">The Drifter way</param>
        public static void WithDrifersIntoTheFrayLogic(this GunslingerWay driftersWay)
        {
            Feat drifterFeat = driftersWay.Feat;
            AddDrifersIntoTheFrayLogic(drifterFeat);
        }

        public static void AddDrifersIntoTheFrayLogic(Feat drifterFeat, bool asDedication = false)
        {
            drifterFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!asDedication || sheet.HasFeat(GunslingerFeatNames.WayOfTheDrifterDedication))
                {
                    self.AddQEffect(new QEffect(drifterFeat.BaseName, "Stride as free action on Initiative")
                    {
                        StartOfCombat = async (startOfCombat) =>
                        {
                            startOfCombat.Owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn)
                            {
                                StartOfYourPrimaryTurn = async (QEffect startOfTurn, Creature owner) =>
                                {
                                    // Prompts for reaction, then has the user select a tile closer to the enemy then strides towards it.
                                    if (await owner.Battle.AskForConfirmation(owner, IllustrationName.FreeAction, "Stride as a free action towards a creature?", "Yes"))
                                    {
                                        owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn)
                                        {
                                            PreventTakingAction = (CombatAction action) =>
                                            {
                                                if (action.ActionId == ActionId.Delay)
                                                {
                                                    return "Used Into the Fray this turn.";
                                                }

                                                return null;
                                            }
                                        });
                                        Tile? tileToStrideTo = await GetTileCloserToEnemy(owner, "Stride towards the selected enemy or right-click to cancel.", owner.HasEffect(QEffectId.Prone));
                                        if (tileToStrideTo != null)
                                        {
                                            await owner.MoveTo(tileToStrideTo, null, new MovementStyle()
                                            {
                                                MaximumSquares = owner.Speed,
                                            });
                                        }
                                    }

                                    startOfTurn.ExpiresAt = ExpirationCondition.Immediately;
                                }
                            });
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds Finish the Job logic
        /// </summary>
        /// <param name="driftersWay">The Pistolero way</param>
        public static void WithDriftersFinishTheJobLogic(this GunslingerWay driftersWay)
        {
            Feat drifterFeat = driftersWay.Feat;
            drifterFeat.WithOnCreature((Creature creature) =>
            {
                if (creature.Level >= 9)
                {
                    creature.AddQEffect(new QEffect("Finish the Job", "Make a follow-up melee strike at the same MAP after a failed ranged strike.")
                    {
                        AfterYouTakeAction = async (QEffect afterAction, CombatAction action) =>
                        {
                            Creature owner = afterAction.Owner;
                            if (owner.HasEffect(GunslingerQEIDs.FinishTheJob))
                            {
                                owner.RemoveAllQEffects(qe => qe.Id == GunslingerQEIDs.FinishTheJob);
                            }

                            if (action.Item != null && action.HasTrait(Trait.Strike) && action.CheckResult == CheckResult.Failure && !action.Item.HasTrait(Trait.TwoHanded) && FirearmUtilities.IsItemFirearmOrCrossbow(action.Item))
                            {
                                bool addFinishTheJob = false;
                                if (owner.HeldItems.Count > 1)
                                {
                                    addFinishTheJob = owner.HeldItems.Any(item => item != action.Item && item.HasTrait(Trait.Melee) && !item.HasTrait(Trait.TwoHanded));
                                }
                                else if (owner.HeldItems.Count == 1)
                                {
                                    addFinishTheJob = owner.HeldItems.Any(item => item == action.Item);
                                }

                                if (addFinishTheJob)
                                {
                                    owner.AddQEffect(new QEffect("Finish the Job", "Finish the Job's criteria is met.")
                                    {
                                        Id = GunslingerQEIDs.FinishTheJob,
                                        Illustration = IllustrationName.GenericCombatManeuver
                                    });
                                }
                            }
                        },
                        ProvideStrikeModifier = (Item item) =>
                        {
                            if (item.HasTrait(Trait.TwoHanded) || (!item.HasTrait(Trait.Unarmed) && !item.HasTrait(Trait.Melee)))
                            {
                                return null;
                            }

                            CombatAction finishTheJobAction = creature.CreateStrike(item, creature.Actions.AttackedThisManyTimesThisTurn - 1);
                            finishTheJobAction.Name = "Finish the Job";
                            finishTheJobAction.Description = StrikeRules.CreateBasicStrikeDescription4(finishTheJobAction.StrikeModifiers, additionalAttackRollText: "This attack uses the same multiple attack penalty as the last Strike. Afterward, increase your multiple attack penalty normally.");

                            ((CreatureTarget)finishTheJobAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                            {
                                if (!attacker.HasEffect(GunslingerQEIDs.FinishTheJob))
                                {
                                    return Usability.NotUsable("Your last action wasn't a failed Strike with a one handed firearm or crossbow.");
                                }

                                return Usability.Usable;
                            });

                            return finishTheJobAction;
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds Drifter's Wake logic
        /// </summary>
        /// <param name="driftersWay">The Pistolero way</param>
        public static void WithDriftersDriftersWakeLogic(this GunslingerWay driftersWay)
        {
            Feat drifterFeat = driftersWay.Feat;
            drifterFeat.WithOnCreature((Creature creature) =>
            {
                if (creature.Level >= 15)
                {
                    creature.AddQEffect(new QEffect("Drifter's Wake", "Stide, without triggering reactions, and Strike up to three times during the movement.")
                    {
                        ProvideMainAction = (QEffect driftersWakeEffect) =>
                        {
                        Creature owner = driftersWakeEffect.Owner;

                            CombatAction driftersWakeAction = new CombatAction(owner, IllustrationName.ThreeActions, "Drifter's Wake", [], driftersWay.GreaterDeedRulesText, Target.Self())
                                .WithActionCost(3)
                                .WithShortDescription("Stide, without triggering reactions, and Strike up to three times during the movement.");
                            driftersWakeAction.WithEffectOnSelf(async (CombatAction action, Creature self) =>
                            {
                                int stepsRemaining = self.Speed;
                                int strikesRemaining = 3;
                                List<Creature> targetedCreatures = new List<Creature>();
                                int mapOfAllAttacks = self.Actions.AttackedThisManyTimesThisTurn;
                                while (stepsRemaining > 0 || strikesRemaining > 0)
                                {
                                    await self.Battle.GameLoop.StateCheck();

                                    List<Option> possibilities = new List<Option>();
                                    Dictionary<Tile, List<Tile>> tilePathing = new Dictionary<Tile, List<Tile>>();

                                    if (stepsRemaining > 0)
                                    {
                                        CombatAction driftersWakeStrideAction = new CombatAction(self, IllustrationName.ThreeActions, "Drifter's Wake Stride", [Trait.DoesNotTriggerAnyReactions, Trait.Move], "Drifter's Wake Stride", Target.Self());
                                        GetTilesWithRange(self, stepsRemaining, driftersWakeStrideAction, out tilePathing).ForEach(possibility => possibilities.Add(possibility));
                                    }
                                    if (strikesRemaining > 0)
                                    {
                                        foreach (Item item in self.Weapons.Where(weapon => Monk.CountsAsUnarmed(self, weapon) || weapon.Traits.Contains(Trait.Melee) || weapon.Traits.Contains(Trait.Firearm) || weapon.Traits.Contains(Trait.Crossbow)))
                                        {
                                            CombatAction weaponStrike = self.CreateStrike(item, mapOfAllAttacks);
                                            weaponStrike.WithActionCost(0);
                                            weaponStrike.Traits.Add(GunslingerTraits.DriftersWakeTarget);
                                            GameLoop.AddDirectUsageOnCreatureOptions(weaponStrike, possibilities);
                                        }
                                    }

                                    possibilities.Add(new CancelOption(true));

                                    if (possibilities.Count > 0)
                                    { 
                                        bool canBeRefunded = strikesRemaining == 3 && stepsRemaining == self.Speed;
                                        Option chosenOption;

                                        string stopText = (canBeRefunded ? "cancel" : "stop");
                                        string strikeText = (strikesRemaining > 0) ? "a creature to Strike" : string.Empty;
                                        string movementText = (stepsRemaining > 0) ? "a tile to Stide" : string.Empty;
                                        string joiningText = (strikesRemaining > 0 && stepsRemaining > 0) ? " or " : string.Empty;
                                        string helpText = $"Choose {strikeText}{joiningText}{movementText}.";

                                        string strikesRemainingText = (strikesRemaining > 0) ? $" Strikes left: {strikesRemaining}" : string.Empty;
                                        string movementRemainingText = (stepsRemaining > 0) ? $" Movement left: {stepsRemaining}" : string.Empty;

                                        string endingText = $"{strikesRemainingText}{movementRemainingText}(Right Click to {stopText})";

                                        string fullText = helpText + endingText;

                                        RequestResult result = await self.Battle.SendRequest(new AdvancedRequest(self, $"Drifter's Wake - Movement left: {stepsRemaining} Strikes left: {strikesRemaining}", possibilities)
                                        {
                                            TopBarText = fullText,
                                            TopBarIcon = IllustrationName.ThreeActions
                                        });
                                        chosenOption = result.ChosenOption;

                                        if (chosenOption is ConfirmOption)
                                        {
                                            return;
                                        }

                                        else if (chosenOption is CancelOption)
                                        {
                                            action.RevertRequested = canBeRefunded;
                                            return;
                                        }

                                        await chosenOption.Action();

                                        if (chosenOption is TileOption tileOption)
                                        {
                                            Tile tileToMoveTo = tileOption.Tile;
                                            if (tilePathing.Keys.Contains(tileToMoveTo))
                                            {
                                                int distance = tilePathing[tileToMoveTo].Sum(tile => tile.GetWalkDifficulty(self));
                                                stepsRemaining -= distance;
                                            }
                                        }
                                        else if (chosenOption is CreatureOption creatureOption)
                                        {
                                            creatureOption.Creature.AddQEffect(new QEffect("Drifter's Wake Immunity", "Drifter's Wake Immunity")
                                            {
                                                PreventTargetingBy = (CombatAction action) =>
                                                {
                                                    if (action.HasTrait(GunslingerTraits.DriftersWakeTarget))
                                                    {
                                                        return "Already targeted for Drifter's Wake";
                                                    }

                                                    return null;
                                                }
                                            });
                                            targetedCreatures.Add(creatureOption.Creature);
                                            strikesRemaining--;
                                        }
                                    }
                                }

                                foreach (Creature creature in targetedCreatures)
                                {
                                    creature.RemoveAllQEffects(qEffect => qEffect.Name == "Drifter's Wake Immunity");
                                }
                            });

                            ActionPossibility driftersWakePossibility = new ActionPossibility(driftersWakeAction);

                            return driftersWakePossibility;
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds Reconteurs Reload logic
        /// </summary>
        /// <param name="pistoleroWay">The Pistolero way</param>
        public static void WithPistolerosRaconteursReloadLogic(this GunslingerWay pistoleroWay)
        {
            Feat pistoleroFeat = pistoleroWay.Feat;
            // Adds a permanent Raconteurs Reload action if the appropiate weapon is held
            AddPistolerosRaconteursReloadLogic(pistoleroFeat);
        }

        public static void AddPistolerosRaconteursReloadLogic(Feat pistoleroFeat, bool asDedication = false)
        {
            // Adds a permanent bonus to initiative and a start of combat stide with no reaction of 10 ft.
            pistoleroFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!asDedication || sheet.HasFeat(GunslingerFeatNames.WayOfThePistoleroDedication))
                {
                    self.AddQEffect(new QEffect(pistoleroFeat.BaseName, "Reload and Create a Diversion or Demoralize")
                    {
                        ProvideActionIntoPossibilitySection = (QEffect raconteursReloadEffect, PossibilitySection possibilitySection) =>
                        {
                            if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                            {
                                Creature owner = raconteursReloadEffect.Owner;
                                SubmenuPossibility raconteursReloadMenu = new SubmenuPossibility(IllustrationName.GenericCombatManeuver, "Raconteurs Reload");

                                foreach (Item item in owner.HeldItems.Where(item => FirearmUtilities.IsItemFirearmOrCrossbow(item) && item.WeaponProperties != null))
                                {
                                    // Creates a Raconteurs Reload button
                                    PossibilitySection raconteursReloadSection = new PossibilitySection(item.Name);

                                    // Adds the 1 action boost that acts as an extended leap
                                    CombatAction demoralizeAction = CommonCombatActions.Demoralize(owner);
                                    demoralizeAction.ActionCost = 1;
                                    demoralizeAction.Item = item;
                                    demoralizeAction.Name = "Raconteur's Reload (Demoralize)";
                                    demoralizeAction.Illustration = new SideBySideIllustration(item.Illustration, demoralizeAction.Illustration);
                                    demoralizeAction.Description = "Interact to reload and then attempt an Intimidation check to Demoralize.\n\n" + demoralizeAction.Description;
                                    demoralizeAction.WithEffectOnSelf(async innerSelf =>
                                    {
                                        await FirearmUtilities.AwaitReloadItem(owner, item);
                                    });
                                    demoralizeAction.WithGoodnessAgainstEnemy((Target target, Creature attacker, Creature defender) =>
                                    {
                                        if (FirearmUtilities.IsItemLoaded(item))
                                        {
                                            return AIConstants.NEVER;
                                        }
                                        
                                        if (attacker.AI.IsTargetNotWorthwhileToFrightened(defender))
                                        {
                                            return AIConstants.NEVER;
                                        }

                                        return AIConstants.EXTREMELY_PREFERRED + 1;
                                    });

                                    // Checks if the item needs to be reloaded
                                    ((CreatureTarget)demoralizeAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                                    {
                                        if (FirearmUtilities.IsItemLoaded(item) && !FirearmUtilities.IsMultiAmmoWeaponReloadable(item))
                                        {
                                            return Usability.NotUsable("Item is already loaded.");
                                        }

                                        return Usability.Usable;
                                    });

                                    ActionPossibility demoralizePossibility = new ActionPossibility(demoralizeAction);
                                    raconteursReloadSection.AddPossibility(demoralizePossibility);

                                    CombatAction createADiversion = CommonCombatActions.CreateADiversion(owner);

                                    createADiversion.ActionCost = 1;
                                    createADiversion.Item = item;
                                    createADiversion.Name = "Raconteur's Reload (Diversion)";
                                    createADiversion.Illustration = new SideBySideIllustration(item.Illustration, createADiversion.Illustration);
                                    createADiversion.Description = "Interact to reload and then attempt a Deception check to Create a Diversion.\n\n" + createADiversion.Description;

                                    createADiversion.WithGoodnessAgainstEnemy((Target target, Creature attacker, Creature defender) =>
                                    {
                                        if (FirearmUtilities.IsItemLoaded(item))
                                        {
                                            return AIConstants.NEVER;
                                        }

                                        return AIConstants.EXTREMELY_PREFERRED;
                                    });

                                    if (createADiversion.Target != null && createADiversion.Target is MultipleCreatureTargetsTarget createADiversionTarget)
                                    {
                                        createADiversionTarget.WithAdditionalRequirementOnSelf((restrictionOwner, targets) =>
                                        {
                                            if (FirearmUtilities.IsItemLoaded(item) && !FirearmUtilities.IsMultiAmmoWeaponReloadable(item))
                                            {
                                                return Usability.NotUsable("Item is already loaded.");
                                            }

                                            return Usability.Usable;
                                        });
                                    }

                                    // Adds all the posibilites for each weapon and finalizes the button
                                    raconteursReloadSection.AddPossibility(new ActionPossibility(createADiversion));

                                    raconteursReloadMenu.Subsections.Add(raconteursReloadSection);
                                }

                                return raconteursReloadMenu;
                            }

                            return null;
                        },
                        AfterYouTakeAction = async (QEffect dischargeItem, CombatAction action) =>
                        {
                            if (action.ActionId == GunslingerActionIDs.BlackPowderBoost && action.Item != null)
                            {
                                FirearmUtilities.DischargeItem(action.Item);
                            }
                        },
                        YouBeginAction = async (QEffect reloadItem, CombatAction action) =>
                        {
                            if (action.Name == "Raconteur's Reload (Diversion)" && action.Item != null)
                            {
                                await FirearmUtilities.AwaitReloadItem(reloadItem.Owner, action.Item);
                            }
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds Ten Paces logic
        /// </summary>
        /// <param name="pistoleroWay">The Pistolero way</param>
        public static void WithPistolerosTenPacesLogic(this GunslingerWay pistoleroWay)
        {
            Feat pistoleroFeat = pistoleroWay.Feat;
            AddPistolerosTenPacesLogic(pistoleroFeat);
        }

        public static void AddPistolerosTenPacesLogic(Feat pistoleroFeat, bool asDedication = false)
        {
            // Adds a permanent bonus to initiative and a start of combat stide with no reaction of 10 ft.
            pistoleroFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!asDedication || sheet.HasFeat(GunslingerFeatNames.WayOfThePistoleroDedication))
                {
                    self.AddQEffect(new QEffect(pistoleroFeat.BaseName, "Step 10 ft on Initiative")
                    {
                        StartOfCombat = async (startOfCombat) =>
                        {
                            startOfCombat.Owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn)
                            {
                                StartOfYourPrimaryTurn = async (QEffect startOfTurn, Creature owner) =>
                                {
                                    if (await owner.Battle.AskForConfirmation(owner, IllustrationName.FreeAction, "Step up to 10 ft as a free action?", "Yes"))
                                    {
                                        owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn)
                                        {
                                            PreventTakingAction = (CombatAction action) =>
                                            {
                                                if (action.ActionId == ActionId.Delay)
                                                {
                                                    return "Used Ten Paces this turn.";
                                                }

                                                return null;
                                            }
                                        });
                                        Tile? tileToStepTo = await GetStepableTileWithinRange(owner, "Choose which tile to step to or right-click to cancel.", owner.HasEffect(QEffectId.Prone) ? 1 : 2);
                                        if (tileToStepTo != null)
                                        {
                                            await owner.MoveTo(tileToStepTo, null, new MovementStyle()
                                            {
                                                MaximumSquares = 2,
                                                PermitsStep = true
                                            });
                                        }
                                    }

                                    startOfTurn.ExpiresAt = ExpirationCondition.Immediately;
                                }
                            });
                        },
                        BonusToInitiative = (bonusToInitiative) =>
                        {
                            return new Bonus(2, BonusType.Untyped, "Ten Paces", true);
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds Pistoler's Retort logic
        /// </summary>
        /// <param name="pistoleroWay">The Pistolero way</param>
        public static void WithPistolerosPistolersRetortLogic(this GunslingerWay pistoleroWay)
        {
            Feat pistoleroFeat = pistoleroWay.Feat;
            pistoleroFeat.WithOnCreature((Creature creature) =>
            {
                if (creature.Level >= 9)
                {
                    creature.AddQEffect(new QEffect().WithPistolerosPistolersRetortLogic());
                }
            });
        }

        public static QEffect WithPistolerosPistolersRetortLogic(this QEffect pistolersRetortEffect)
        {
            pistolersRetortEffect.Name = "Pistoler's Retort";
            pistolersRetortEffect.Description = "Make a ranged Strike when a fow critically fails an attack.";
            pistolersRetortEffect.AfterYouAreTargeted = async (QEffect afterTarget, CombatAction action) =>
            {
                Creature owner = afterTarget.Owner;
                Creature attacker = action.Owner;
                if (attacker != null && owner.HasLineOfEffectTo(attacker) < CoverKind.Blocked)
                {
                    Item[] itemsThatCanBeUsedInReaciton = owner.HeldItems.Where(item => FirearmUtilities.IsItemFirearmOrCrossbow(item, true) && item.WeaponProperties != null && attacker.DistanceTo(owner) <= item.WeaponProperties.RangeIncrement).ToArray();
                    if (action.ChosenTargets.GetResultFor(owner) == CheckResult.CriticalFailure && (action.HasTrait(Trait.Strike) || (action.SpellcastingSource != null && action.HasTrait(Trait.Attack))) && itemsThatCanBeUsedInReaciton.Length > 0)
                    {
                        if (itemsThatCanBeUsedInReaciton.Length == 1)
                        {
                            Item itemBeingUsed = itemsThatCanBeUsedInReaciton[0];
                            if (await owner.AskToUseReaction($"Use your reaction to make a Strike with {itemBeingUsed.Name} against {attacker.Name}?", itemBeingUsed.Illustration))
                            {
                                await owner.MakeStrike(attacker, itemBeingUsed, 0);
                            }
                        }
                        else
                        {
                            Item selectedItem = itemsThatCanBeUsedInReaciton[0];
                            ChoiceButtonOption choice = await owner.AskForChoiceAmongButtons(selectedItem.Illustration, $"Use your reaction to make a Strike against {attacker.Name}?", itemsThatCanBeUsedInReaciton.Select(item => item.Name).ToList().Append("Pass").ToArray());
                            if (choice.Index != itemsThatCanBeUsedInReaciton.Length)
                            {
                                selectedItem = itemsThatCanBeUsedInReaciton[choice.Index];
                                owner.Actions.UseUpReaction();
                                await owner.MakeStrike(attacker, selectedItem, 0);
                            }
                        }
                    }
                }
            };

            return pistolersRetortEffect;
        }

        /// <summary>
        /// Adds Grim Swagger logic
        /// </summary>
        /// <param name="pistoleroWay">The Pistolero way</param>
        public static void WithPistolerosGrimSwaggerLogic(this GunslingerWay pistoleroWay)
        {
            Feat pistoleroFeat = pistoleroWay.Feat;
            pistoleroFeat.WithOnCreature((Creature creature) =>
            {
                if (creature.Level >= 15)
                {
                    creature.AddQEffect(new QEffect("Grim Swagger", "Make a Deception or Intimidation check to Frighten enemies within 30 ft.")
                    {
                        ProvideActionIntoPossibilitySection = (QEffect grimSwaggerEffect, PossibilitySection possibilitySection) =>
                        {
                            if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                            {
                                CombatAction createGrimSwaggerCombatAction(Creature owner, Skill skill)
                                {
                                    string skillName = skill.HumanizeTitleCase2();
                                    CombatAction grimSwaggerAction = new CombatAction(owner, (skill == Skill.Deception) ? IllustrationName.Feint : IllustrationName.Demoralize, $"Grim Swagger ({skillName})", [], pistoleroWay.GreaterDeedRulesText.Replace("Deception or Intimidation", "skillName"), EmanationTarget.EnemiesOnlyEmanation(6))
                                    .WithActionCost(2)
                                    .WithActionId(GunslingerActionIDs.GrimSwagger)
                                    .WithActiveRollSpecification(new ActiveRollSpecification(
                                        TaggedChecks.SkillCheck(skill),
                                        TaggedChecks.DefenseDC(Defense.Will)))
                                    .WithNoSaveFor((CombatAction action, Creature target) =>
                                    {
                                        return target.QEffects.Any(qEffect => qEffect.Id == QEffectId.ImmunityToTargeting && (qEffect.Tag is ActionId qEffectActionId && qEffectActionId == GunslingerActionIDs.GrimSwagger) && qEffect.Source == owner);
                                    })
                                    .WithEffectOnEachTarget(async delegate (CombatAction action, Creature attacker, Creature defender, CheckResult result)
                                    {
                                        defender.AddQEffect(QEffect.ImmunityToTargeting(GunslingerActionIDs.GrimSwagger, attacker).WithExpirationAtStartOfSourcesTurn(attacker, 60));

                                        QEffect frightenedEffect = QEffect.Frightened(2);
                                        if (result == CheckResult.CriticalSuccess)
                                        {
                                            frightenedEffect.Value = 3;
                                            if (defender.Level < attacker.Level)
                                            {
                                                defender.AddQEffect(QEffect.Fleeing(attacker).WithExpirationAtStartOfSourcesTurn(attacker, 1));
                                            }
                                        }

                                        defender.AddQEffect(frightenedEffect);
                                    });

                                    // Checks if the item needs to be reloaded
                                    ((AreaTarget)grimSwaggerAction.Target).WithAdditionalRequirementOnCaster((Creature attacker) =>
                                    {
                                        bool holdingOne = attacker.HeldItems.Any(item => !item.HasTrait(Trait.TwoHanded) && (item.HasTrait(Trait.Firearm) || item.HasTrait(Trait.Crossbow)));
                                        bool carryingOne = attacker.CarriedItems.Any(item => !item.HasTrait(Trait.TwoHanded) && (item.HasTrait(Trait.Firearm) || item.HasTrait(Trait.Crossbow)));

                                        if (holdingOne || carryingOne)
                                        {
                                            return Usability.Usable;
                                        }


                                        return Usability.NotUsable("No one-handed firearms or crossbows");
                                    });

                                    return grimSwaggerAction;
                                }

                                Creature owner = grimSwaggerEffect.Owner;
                                SubmenuPossibility grimSwaggerMenu = new SubmenuPossibility(IllustrationName.TwoActions, "Grim Swagger");

                                // Creates the Grim Swagger button
                                PossibilitySection grimSwaggerSection = new PossibilitySection("Grim Swagger");

                                CombatAction grimSwaggerDeceptionAction = createGrimSwaggerCombatAction(owner, Skill.Deception);


                                grimSwaggerSection.AddPossibility(new ActionPossibility(grimSwaggerDeceptionAction));

                                CombatAction grimSwaggerIntimidationnAction = createGrimSwaggerCombatAction(owner, Skill.Intimidation);

                                grimSwaggerSection.AddPossibility(new ActionPossibility(grimSwaggerIntimidationnAction));

                                grimSwaggerMenu.Subsections.Add(grimSwaggerSection);
                                return grimSwaggerMenu;
                            }

                            return null;
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds Covered Reload Logic
        /// </summary>
        /// <param name="sniperWay">The Sniper way</param>
        public static void WithSnipersCoveredReloadLogic(this GunslingerWay sniperWay)
        {
            Feat sniperFeat = sniperWay.Feat;
            // Adds a permanent Covered Reload action if the appropiate weapon is held
            AddSnipersCoveredReloadLogic(sniperFeat);
        }

        public static void AddSnipersCoveredReloadLogic(Feat sniperFeat, bool asDedication = false)
        {
            sniperFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!asDedication || sheet.HasFeat(GunslingerFeatNames.WayOfTheSniperDedication))
                {
                    self.AddQEffect(new QEffect(sniperFeat.BaseName, "Reload and Take Cover or Hide")
                    {
                        ProvideActionIntoPossibilitySection = (QEffect coveredReloadEffect, PossibilitySection possibilitySection) =>
                        {
                            if (possibilitySection.PossibilitySectionId == PossibilitySectionId.MainActions)
                            {
                                Creature owner = coveredReloadEffect.Owner;
                                SubmenuPossibility coveredReloadMenu = new SubmenuPossibility(IllustrationName.GenericCombatManeuver, "Covered Reload");

                                foreach (Item item in owner.HeldItems.Where(item => FirearmUtilities.IsItemFirearmOrCrossbow(item) && item.WeaponProperties != null))
                                {
                                    // Creates a Raconteurs Reload button
                                    PossibilitySection raconteursReloadSection = new PossibilitySection(item.Name);

                                    // Gets the self creature and checks if it can either hide, take cover, or both
                                    Creature self = coveredReloadEffect.Owner;
                                    bool canHide = self.Battle.AllCreatures.Any(cr => cr.EnemyOf(self) && HiddenRules.HasCoverOrConcealment(self, cr));
                                    bool canTakeCover = !self.HasEffect(QEffectId.TakingCover);

                                    CombatAction takeCoverAction = CommonCombatActions.TakeCover(self);
                                    takeCoverAction.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                                    {
                                        await FirearmUtilities.AwaitReloadItem(attacker, item);
                                    };

                                    takeCoverAction.ActionCost = 1;
                                    takeCoverAction.Item = item;
                                    takeCoverAction.Name = "Covered Reload (Take Cover)";
                                    takeCoverAction.Illustration = new SideBySideIllustration(item.Illustration, takeCoverAction.Illustration);
                                    takeCoverAction.Description = "Interact to reload and then Take Cover.\n\n" + takeCoverAction.Description;

                                    if (takeCoverAction.Target != null && takeCoverAction.Target is SelfTarget takeCoverTarget)
                                    {
                                        takeCoverTarget.WithAdditionalRestriction((restrictionOwner) =>
                                        {
                                            if (FirearmUtilities.IsItemLoaded(item) && !FirearmUtilities.IsMultiAmmoWeaponReloadable(item))
                                            {
                                                return "Item is already loaded";
                                            }
                                            return null;
                                        });
                                    }

                                    ActionPossibility takeCoverPossibility = new ActionPossibility(takeCoverAction);
                                    raconteursReloadSection.AddPossibility(takeCoverPossibility);

                                    CombatAction hideAction = CommonCombatActions.CreateHide(self);

                                    hideAction.ActionCost = 1;
                                    hideAction.Item = item;
                                    hideAction.Name = "Covered Reload (Hide)";
                                    hideAction.Illustration = new SideBySideIllustration(item.Illustration, hideAction.Illustration);
                                    hideAction.Description = "Interact to reload and then attempt a Stealth check to Hide.\n\n" + hideAction.Description;
                                    hideAction.EffectOnChosenTargets += async delegate (CombatAction hideAction, Creature user, ChosenTargets target)
                                    {
                                        await FirearmUtilities.AwaitReloadItem(user, item);
                                    };

                                    if (hideAction.Target != null && hideAction.Target is SelfTarget hideTarget)
                                    {
                                        hideTarget.WithAdditionalRestriction((restrictionOwner) =>
                                        {
                                            if (FirearmUtilities.IsItemLoaded(item) && !FirearmUtilities.IsMultiAmmoWeaponReloadable(item))
                                            {
                                                return "Item is already loaded";
                                            }
                                            else if (!restrictionOwner.Battle.AllCreatures.Any(cr => cr.EnemyOf(restrictionOwner) && cr.Occupies.FogOfWar != FogOfWar.Blackened && HiddenRules.CountsAsHavingCoverOrConcealment(restrictionOwner, cr)))
                                            {
                                                return "You don't have cover or concealment from any enemy.";
                                            }
                                            return null;
                                        });
                                    }

                                    // Adds all the posibilites for each weapon and finalizes the button
                                    raconteursReloadSection.AddPossibility(new ActionPossibility(hideAction));

                                    coveredReloadMenu.Subsections.Add(raconteursReloadSection);
                                }

                                return coveredReloadMenu;
                            }

                            return null;
                        },
                        AfterYouTakeAction = async (QEffect dischargeItem, CombatAction action) =>
                        {
                            if (action.ActionId == GunslingerActionIDs.BlackPowderBoost && action.Item != null)
                            {
                                FirearmUtilities.DischargeItem(action.Item);
                            }
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds One Shot, One Kill logic
        /// </summary>
        /// <param name="sniperWay">The Sniper way</param>
        public static void WithSnipersOneShotOneKillLogic(this GunslingerWay sniperWay)
        {
            Feat sniperFeat = sniperWay.Feat;
            AddSnipersOneShotOneKillLogic(sniperFeat);
        }

        public static void AddSnipersOneShotOneKillLogic(Feat sniperFeat, bool asDedication = false)
        {
            // Adds a choice between rolling Stealth or Perception for initiative
            sniperFeat.WithOnSheet((CalculatedCharacterSheetValues sheet) =>
            {
                if (!asDedication || sheet.HasFeat(GunslingerFeatNames.WayOfTheSniperDedication))
                {
                    // Adds a choice between rolling Stealth or Perception for initiative
                    sheet.AddSelectionOption(new SingleFeatSelectionOption("Sniper Initiative Choice", "Sniper Initiative", SelectionOption.PRECOMBAT_PREPARATIONS_LEVEL, feat => feat.FeatName == GunslingerFeatNames.GunslingerSniperStealthInitiative || feat.FeatName == GunslingerFeatNames.GunslingerSniperPerceptionInitiative));
                }
            });

            // Adds a permanent bonus to initiaitve bonus/penalty depending on your stealth. And the start of combat effect for hiding and dealing more damage.
            sniperFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!asDedication || sheet.HasFeat(GunslingerFeatNames.WayOfTheSniperDedication))
                {
                    self.AddQEffect(new QEffect(sniperFeat.BaseName, "Can roll Stealth as Initiative and gain 1d6 (2d6 at level 9) percision on first Strike")
                    {
                        StartOfCombat = async (startOfCombat) =>
                        {
                            // If you are rolling stealth for initiative effects have to be applied
                            if (startOfCombat.Owner.HasFeat(GunslingerFeatNames.GunslingerSniperStealthInitiative))
                            {
                                string coverText = string.Empty;
                                if (!startOfCombat.Owner.Battle.AllCreatures.Any(cr => cr.EnemyOf(startOfCombat.Owner) && cr.Occupies.FogOfWar != FogOfWar.Blackened && HiddenRules.CountsAsHavingCoverOrConcealment(startOfCombat.Owner, cr)))
                                {
                                    coverText = ". You don't have cover or concealment from any enemy, so no stealth was applied";
                                }

                                // Handles the hiding on stealth initiative rolls
                                int stealthDC = startOfCombat.Owner.Initiative;
                                foreach (Creature enemy in startOfCombat.Owner.Battle.AllCreatures.Where(creature => !startOfCombat.Owner.FriendOf(creature) && HiddenRules.HasCoverOrConcealment(startOfCombat.Owner, creature) && creature.Initiative < stealthDC))
                                {
                                    startOfCombat.Owner.DetectionStatus.HiddenTo.Add(enemy);
                                }

                                startOfCombat.Owner.Battle.Log(startOfCombat.Owner.Name + " has rolled Stealth for initiative" + coverText + (startOfCombat.Owner.DetectionStatus.EnemiesYouAreHiddenFrom.Count() > 0 ? "and is hidden to:\n" + string.Join(",", startOfCombat.Owner.DetectionStatus.EnemiesYouAreHiddenFrom) : "."));

                                // If a Firearm or Crossbow is held the bonus damage is applied
                                if (startOfCombat.Owner.HeldItems.Any(item => FirearmUtilities.IsItemFirearmOrCrossbow(item)))
                                {
                                    startOfCombat.Owner.AddQEffect(CreateOneShotOneKillDamageQEffect(startOfCombat.Owner));
                                }
                            }
                        },
                        BonusToInitiative = (bonusToInitiative) =>
                        {
                            if (bonusToInitiative.Owner.HasFeat(GunslingerFeatNames.GunslingerSniperStealthInitiative))
                            {
                                int stealthAndPerceptionDifference = bonusToInitiative.Owner.Skills.Get(Skill.Stealth) - bonusToInitiative.Owner.Perception;
                                if (stealthAndPerceptionDifference != 0)
                                {
                                    return new Bonus(stealthAndPerceptionDifference, BonusType.Untyped, "One Shot, One Kill (Stealth)", stealthAndPerceptionDifference > 0);
                                }
                            }

                            return null;
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds Vital Shot logic
        /// </summary>
        /// <param name="sniperWay">The Sniper way</param>
        public static void WithSnipersVitalShotLogic(this GunslingerWay sniperWay)
        {
            Feat sniperWayFeat = sniperWay.Feat;
            sniperWayFeat.WithOnCreature((Creature creature) =>
            {
                if (creature.Level >= 9)
                {
                    creature.AddQEffect(new QEffect("Vital Shot", "Make a ranged Strike against a flat-footed creature that deals more damage.")
                    {
                        ProvideStrikeModifier = (Item item) =>
                        {
                            if (item.HasTrait(Trait.Ranged))
                            {
                                int numberOfDice = (creature.Level >= 15) ? 3 : 2;

                                CombatAction vitalShotAction = creature.CreateStrike(item, -1, new StrikeModifiers() { AdditionalWeaponDamageDice = 1 });
                                vitalShotAction.WithActionCost(2);
                                vitalShotAction.Name = "Vital Shot";
                                vitalShotAction.Description = StrikeRules.CreateBasicStrikeDescription4(vitalShotAction.StrikeModifiers, additionalSuccessText: $"Deals {numberOfDice}d6 persistent bleed damage.");
                                vitalShotAction.StrikeModifiers.QEffectForStrike = new QEffect(ExpirationCondition.Ephemeral)
                                {
                                    AddExtraKindedDamageOnStrike = (CombatAction action, Creature defender) =>
                                    {
                                        CheckResult result = action.ChosenTargets.GetResultFor(defender);
                                        if (result >= CheckResult.Success)
                                        {
                                            numberOfDice = (result == CheckResult.CriticalSuccess) ? numberOfDice * 2 : numberOfDice;
                                            defender.AddQEffect(QEffect.PersistentDamage(DiceFormula.FromText($"{numberOfDice}d6", "Vital Shot"), DamageKind.Bleed));
                                        }

                                        return null;
                                    }
                                };

                                ((CreatureTarget)vitalShotAction.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                                {
                                    if (!defender.IsFlatFootedTo(attacker, vitalShotAction))
                                    {
                                        return Usability.NotUsableOnThisCreature("Not flat-footed");
                                    }

                                    return Usability.Usable;
                                });

                                return vitalShotAction;
                            }

                            return null;
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds Ghost Shot logic
        /// </summary>
        /// <param name="sniperWay">The Sniper way</param>
        public static void WithSnipersGhostShotLogic(this GunslingerWay sniperWay)
        {
            Feat sniperFeat = sniperWay.Feat;
            sniperFeat.WithOnCreature((Creature creature) =>
            {
                if (creature.Level >= 15)
                {
                    creature.AddQEffect(new QEffect("Ghost Shot", "Make a stealthy Strike.")
                    {
                        ProvideStrikeModifier = (Item item) =>
                        {
                            if (FirearmUtilities.IsItemFirearmOrCrossbow(item))
                            {
                                CombatAction ghostShotAction = creature.CreateStrike(item, -1, new StrikeModifiers() { AdditionalWeaponDamageDice = 1 });
                                ghostShotAction.WithActionCost(1);
                                ghostShotAction.ActionId = GunslingerActionIDs.GhostShot;
                                ghostShotAction.Name = "Ghost Shot";
                                ghostShotAction.Description = StrikeRules.CreateBasicStrikeDescription4(ghostShotAction.StrikeModifiers, additionalAttackRollText: sniperWay.GreaterDeedRulesText.Replace("Ghost Shot {icon:Action}\nMake a firearm or crossbow Strike. ", string.Empty));

                                return ghostShotAction;
                            }

                            return null;
                        },
                        YouBeginAction = async (QEffect youBeginAction, CombatAction action) =>
                        {
                            if (action.ActionId == GunslingerActionIDs.GhostShot)
                            {
                                Creature owner = youBeginAction.Owner;
                                Creature? actionTarget = action.ChosenTargets.ChosenCreature;
                                if (!owner.HasEffect(GunslingerQEIDs.OneShotOneKill) && actionTarget != null && (owner.DetectionStatus.IsUndetectedTo(actionTarget) || owner.DetectionStatus.HiddenTo.Contains(actionTarget)))
                                {
                                    youBeginAction.Owner.AddQEffect(CreateOneShotOneKillDamageQEffect(creature, "Ghost Shot"));
                                }
                                bool ghostShotWithSilencer = action.Item != null && action.Item.HasTrait(FirearmTraits.Silencer) && !owner.QEffects.Any(qEffect => qEffect.Id == FirearmQEIDs.SilencerSpent && qEffect.Tag == action.Item);
                                HashSet<Creature> undetectedTo = new HashSet<Creature>(owner.DetectionStatus.UndetectedTo);
                                List<QEffect> invisibilitityEffects = owner.QEffects.Where(qEffect => qEffect.Id == QEffectId.Invisible).ToList();
                                Dictionary<QEffect, ExpirationCondition> invisibilityMapping = new Dictionary<QEffect, ExpirationCondition>();
                                foreach (QEffect invisibilityEffect in invisibilitityEffects)
                                {
                                    invisibilityMapping.Add(invisibilityEffect, invisibilityEffect.ExpiresAt);
                                }

                                Tuple<bool, bool, HashSet<Creature>, Dictionary<QEffect, ExpirationCondition>> detectionDetails = new Tuple<bool, bool, HashSet<Creature>, Dictionary<QEffect, ExpirationCondition>>(ghostShotWithSilencer, owner.DetectionStatus.Undetected, undetectedTo, invisibilityMapping);
                                youBeginAction.Tag = detectionDetails;
                            }
                        },
                        AfterYouTakeAction = async (QEffect youTakeAction, CombatAction action) =>
                        {
                            if (action.ActionId == GunslingerActionIDs.GhostShot)
                            {
                                Creature owner = youTakeAction.Owner;
                                if (youTakeAction.Tag is Tuple<bool, bool, HashSet<Creature>, Dictionary<QEffect, ExpirationCondition>> detectionDetails)
                                {
                                    var debug = owner.QEffects.Where(q => q.Id == QEffectId.Invisible);

                                    if (detectionDetails.Item1)
                                    {
                                        foreach (QEffect qEffect in detectionDetails.Item4.Keys)
                                        {
                                            qEffect.ExpiresAt = detectionDetails.Item4[qEffect];
                                        }
                                    }
                                    else if (detectionDetails.Item4.Keys.Count > 0)
                                    {
                                        foreach (Creature creatureToAlter in owner.Battle.AllCreatures.Where(potentialEnemy => owner.EnemyOf(potentialEnemy)))
                                        {
                                            if (!owner.DetectionStatus.HiddenTo.Contains(creatureToAlter))
                                            {
                                                owner.DetectionStatus.HiddenTo.Add(creatureToAlter);
                                            }
                                        }
                                    }

                                    if (detectionDetails.Item2)
                                    {
                                        if (detectionDetails.Item1)
                                        {
                                            owner.DetectionStatus.Undetected = true;
                                        }
                                        else
                                        {
                                            foreach (Creature creatureToAlter in owner.Battle.AllCreatures.Where(potentialEnemy => owner.EnemyOf(potentialEnemy)))
                                            {
                                                if (!owner.DetectionStatus.HiddenTo.Contains(creatureToAlter))
                                                {
                                                    owner.DetectionStatus.HiddenTo.Add(creatureToAlter);
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        foreach (Creature creatureToAlter in detectionDetails.Item3)
                                        {
                                            if (detectionDetails.Item1 && !owner.DetectionStatus.UndetectedTo.Contains(creatureToAlter))
                                            {
                                                owner.DetectionStatus.UndetectedTo.Add(creatureToAlter);
                                            }
                                            else if (!detectionDetails.Item1 && !owner.DetectionStatus.HiddenTo.Contains(creatureToAlter))
                                            {
                                                owner.DetectionStatus.HiddenTo.Add(creatureToAlter);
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
        /// Adds Clear a Path logic
        /// </summary>
        /// <param name="vanguardWay">The vanguard way</param>
        public static void WithVanguardClearAPathLogic(this GunslingerWay vanguardWay)
        {
            Feat vanguardFeat = vanguardWay.Feat;
            // Adds to the creature a state check to add the clear a path action to appropiate held weapons
            AddVanguardClearAPathLogic(vanguardFeat);
        }

        public static void AddVanguardClearAPathLogic(Feat vanguardFeat, bool asDedication = false)
        {
            vanguardFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!asDedication || sheet.HasFeat(GunslingerFeatNames.WayOfTheVanguardDedication))
                {
                    string wanguardWayReloadText = "Clear a Path {icon:Action}\n{b}Requirements{/b} You're wielding a two-handed firearm or two-handed crossbow.\n\nYou make an Athletics check to Shove an opponent within your reach using your weapon, then Interact to reload. For this Shove, you don't need a free hand, and you add the weapon's item bonus on attack rolls (if any) to the Athletics check. If your last action was a ranged Strike with the weapon, use the same multiple attack penalty as that Strike for the Shove; the Shove still counts toward your multiple attack penalty on further attacks as normal.";
                    self.AddQEffect(new QEffect(vanguardFeat.BaseName, "Reload and Shove")
                    {
                        StateCheck = (permanentState) =>
                        {
                            Creature owner = permanentState.Owner;
                            owner.AddQEffect(new QEffect(ExpirationCondition.Ephemeral)
                            {
                                ProvideMainAction = (clearAPathEffect) =>
                                {
                                    Item? item = owner.HeldItems.FirstOrDefault(item => FirearmUtilities.IsItemFirearmOrCrossbow(item));
                                    if (item == null)
                                    {
                                        return null;
                                    }

                                    // Creates a shove action and updates it's properties to match Clear a Path
                                    CombatAction clearAPathAction = CombatManeuverPossibilities.CreateShoveAction(owner, item);
                                    clearAPathAction.Name = "Clear a Path";
                                    clearAPathAction.Item = item;
                                    clearAPathAction.ActionCost = 1;
                                    clearAPathAction.Illustration = new SideBySideIllustration(item.Illustration, clearAPathAction.Illustration);
                                    clearAPathAction.Description = wanguardWayReloadText.Substring(wanguardWayReloadText.IndexOf('\n') + 1);
                                    clearAPathAction.Target = Target.Touch().WithAdditionalConditionOnTargetCreature((Creature a, Creature d) =>
                                    {
                                        if (!item.HasTrait(Trait.TwoHanded))
                                        {
                                            return Usability.NotUsable("" + item.Name + " is NOT two-handed.");
                                        }
                                        else if (FirearmUtilities.IsItemLoaded(item) && !FirearmUtilities.IsMultiAmmoWeaponReloadable(item))
                                        {
                                            return Usability.NotUsable("Item is already loaded.");
                                        }

                                        return Usability.Usable;
                                    });
                                    StrikeModifiers strikeModifiers = clearAPathAction.StrikeModifiers;
                                    strikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                                    {
                                        await FirearmUtilities.AwaitReloadItem(attacker, item);
                                    };
                                    strikeModifiers.QEffectForStrike = new QEffect(ExpirationCondition.Immediately)
                                    {
                                        BonusToSkillChecks = (Skill skill, CombatAction action, Creature? target) =>
                                        {
                                            if (skill == Skill.Athletics && action.Item != null && action.Item.WeaponProperties != null && action.Item.WeaponProperties.ItemBonus > 0)
                                            {
                                                return new Bonus(action.Item.WeaponProperties.ItemBonus, BonusType.Item, "Clear a Path", true);
                                            }
                                            return null;
                                        }
                                    };

                                    return new ActionPossibility(clearAPathAction);
                                },

                                // Determines what the last action and sets the MAP to one less if it was a ranged strike with this item
                                BeforeYourActiveRoll = async (QEffect beforeRoll, CombatAction action, Creature target) =>
                                {
                                    List<CombatAction> actionsUsed = beforeRoll.Owner.Actions.ActionHistoryThisTurn.ToList();
                                    if (actionsUsed.Count > 0)
                                    {
                                        CombatAction lastAction = actionsUsed.Last();
                                        if (action.Name == "Clear a Path" && beforeRoll.Owner.Actions.AttackedThisManyTimesThisTurn > 0 && lastAction.HasTrait(Trait.Ranged) && lastAction.Name.ToLower().Contains("strike") && lastAction.Item != null && action.Item != null && action.Item == lastAction.Item)
                                        {
                                            beforeRoll.Owner.Actions.AttackedThisManyTimesThisTurn--;
                                            beforeRoll.Owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn)
                                            {
                                                Id = GunslingerQEIDs.ClearAPath,
                                                Tag = lastAction.Item,
                                            });
                                        }
                                    }
                                },

                                // Resets MAP and clears the effect
                                AfterYouTakeAction = async (QEffect afterRoll, CombatAction action) =>
                                {
                                    if (action.Name == "Clear a Path" && afterRoll.Owner.HasEffect(GunslingerQEIDs.ClearAPath))
                                    {
                                        afterRoll.Owner.Actions.AttackedThisManyTimesThisTurn++;
                                        afterRoll.Owner.RemoveAllQEffects(qe => qe.Id == GunslingerQEIDs.ClearAPath);
                                    }
                                }
                            });
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds Living Fortification logic
        /// </summary>
        /// <param name="vanguardWay">The vanguard way</param>
        public static void WithVanguardLivingFortificationLogic(this GunslingerWay vanguardWay)
        {
            Feat vanguardFeat = vanguardWay.Feat;
            // Adds a permanent Start of combat effect for living fortification
            vanguardFeat.WithPermanentQEffect("+1/+2 Circumstance AC on Initiative", delegate (QEffect self)
            {
                self.StartOfCombat = async (startOfCombat) =>
                {
                    int bonus = startOfCombat.Owner.HeldItems.Any(item => item.HasTrait(FirearmTraits.Parry)) ? 2 : 1;
                    startOfCombat.Owner.Battle.Log(startOfCombat.Owner.Name + " raises their weapon defensive. (Living Fortification)");
                    startOfCombat.Owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtStartOfYourTurn)
                    {
                        BonusToDefenses = (QEffect bonusToDefenses, CombatAction? action, Defense defense) =>
                        {
                            if (defense == Defense.AC)
                            {
                                return new Bonus(bonus, BonusType.Circumstance, "Living Fortification", true);
                            }

                            return null;
                        }
                    });

                };
                self.ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn;
            });
        }

        public static void AddVanguardLivingFortificationLogic(Feat vanguardFeat, bool asDedication = false)
        {
            // Adds a permanent Start of combat effect for living fortification
            vanguardFeat.WithOnCreature((CalculatedCharacterSheetValues sheet, Creature self) =>
            {
                if (!asDedication || sheet.HasFeat(GunslingerFeatNames.WayOfTheVanguardDedication))
                {
                    self.AddQEffect(new QEffect(vanguardFeat.BaseName, "+1/+2 Circumstance AC on Initiative")
                    {
                        StartOfCombat = async (startOfCombat) =>
                        {
                            if (startOfCombat.Owner.HeldItems.Any(item => FirearmUtilities.IsItemFirearmOrCrossbow(item)))
                            {
                                int bonus = startOfCombat.Owner.HeldItems.Any(item => item.HasTrait(FirearmTraits.Parry)) ? 2 : 1;
                                startOfCombat.Owner.Battle.Log(startOfCombat.Owner.Name + " raises their weapon defensive. (Living Fortification)");
                                startOfCombat.Owner.AddQEffect(new QEffect(ExpirationCondition.ExpiresAtStartOfYourTurn)
                                {
                                    Name = vanguardFeat.BaseName,
                                    Description = $"+{bonus} to AC till the start of your next turn.",
                                    Illustration = IllustrationName.Shield,
                                    BonusToDefenses = (QEffect bonusToDefenses, CombatAction? action, Defense defense) =>
                                    {
                                        if (defense == Defense.AC)
                                        {
                                            return new Bonus(bonus, BonusType.Circumstance, "Living Fortification", true);
                                        }

                                        return null;
                                    }
                                });
                            }

                        },
                        ExpiresAt = ExpirationCondition.ExpiresAtStartOfYourTurn
                    });
                }
            });
        }

        /// <summary>
        /// Adds Living Fortification logic
        /// </summary>
        /// <param name="vanguardWay">The vanguard way</param>
        public static void WithVanguardSpinningCrushLogic(this GunslingerWay vanguardWay)
        {
            Feat vanguardWayFeat = vanguardWay.Feat;
            vanguardWayFeat.WithOnCreature((Creature creature) =>
            {
                if (creature.Level >= 9)
                {
                    creature.AddQEffect(new QEffect("Spinning Crush", "Deal bludgeoning damage to all adjacent creatures.")
                    {
                        ProvideMainAction = (QEffect mainAction) =>
                        {
                            string spinningCrushRulesText = "All creatures adjacent to you take {0}+{1} bludgeoning damage. (This ability does not apply other effects that increase damage with your firearm Strikes such as weapon specialization.)\n\nCreatures affected by this attack must attempt a basic Reflex save. A creature that fails its save is also pushed 10 feet directly away from you.";
                            CombatAction spinningCrushAction = new CombatAction(creature, IllustrationName.GenericCombatManeuver, "Spinning Crush", [], spinningCrushRulesText.Replace("{0}", string.Empty).Replace("+{1} ", string.Empty), Target.SelfExcludingEmanation(1)
                                .WithAdditionalRequirementOnCaster((Creature attacker) =>
                                {
                                    if (!attacker.HeldItems.Any(item => FirearmUtilities.IsItemFirearmOrCrossbow(item, true)))
                                    {
                                        return Usability.NotUsable("No loaded firearm or crossbow");
                                    }

                                    return Usability.Usable;
                                }))
                                .WithActionCost(3)
                                .WithSavingThrow(new SavingThrow(Defense.Reflex, creature.ClassDC(GunslingerTraits.Gunslinger)));

                            int runeLevel = 3;
                            Item? bestItem = creature.HeldItems.FirstOrDefault(item => FirearmUtilities.IsItemFirearmOrCrossbow(item, true) && item.Runes.Any(rune => rune.ItemName == ItemName.MajorStrikingRunestone));
                            if (bestItem == null)
                            {
                                runeLevel--;
                                bestItem = creature.HeldItems.FirstOrDefault(item => FirearmUtilities.IsItemFirearmOrCrossbow(item, true) && item.Runes.Any(rune => rune.ItemName == ItemName.GreaterStrikingRunestone));
                            }
                            if (bestItem == null)
                            {
                                runeLevel--;
                                bestItem = creature.HeldItems.FirstOrDefault(item => FirearmUtilities.IsItemFirearmOrCrossbow(item, true) && item.Runes.Any(rune => rune.ItemName == ItemName.StrikingRunestone));
                            }
                            if (bestItem == null)
                            {
                                runeLevel--;
                                bestItem = creature.HeldItems.FirstOrDefault(item => FirearmUtilities.IsItemFirearmOrCrossbow(item, true));
                            }

                            if (bestItem != null)
                            {
                                spinningCrushAction.Illustration = bestItem.Illustration;
                                string spinningCrushDamage = "4d6";
                                switch (runeLevel)
                                {
                                    case 3:
                                        spinningCrushDamage = "10d6";
                                        break;
                                    case 2:
                                        spinningCrushDamage = "8d6";
                                        break;
                                    case 1:
                                        spinningCrushDamage = "6d6";
                                        break;
                                    default:
                                        break;
                                }

                                spinningCrushAction.Description = spinningCrushRulesText.Replace("{0}", $"{spinningCrushDamage}").Replace("{1}", $"{creature.Abilities.Strength} ");
                                spinningCrushAction.WithEffectOnEachTarget(async (CombatAction action, Creature attacker, Creature defender, CheckResult result) =>
                                {
                                    await CommonSpellEffects.DealBasicDamage(action, attacker, defender, result, DiceFormula.FromText($"{spinningCrushDamage}+{attacker.Abilities.Strength}"), DamageKind.Bludgeoning);
                                    if (result <= CheckResult.Failure)
                                    {
                                        await attacker.PushCreature(defender, 2);
                                    }
                                });

                            }

                            return new ActionPossibility(spinningCrushAction);
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Adds Siegebreaker logic
        /// </summary>
        /// <param name="vanguardWay">The Vanguard way</param>
        public static void WithVanguardSiegebreakerLogic(this GunslingerWay vanguardWay)
        {
            Feat vanguardFeat = vanguardWay.Feat;
            vanguardFeat.WithOnCreature((Creature creature) =>
            {
                if (creature.Level >= 15)
                {
                    bool isItemAllowedForSiedgebreaker(Item item)
                    {
                        return (item.HasTrait(Trait.Firearm) && (item.HasTrait(FirearmTraits.Kickback) || item.HasTrait(FirearmTraits.Scatter5) || item.HasTrait(FirearmTraits.Scatter10))) || (item.HasTrait(Trait.Crossbow) && item.HasTrait(Trait.TwoHanded));
                    }

                    creature.AddQEffect(new QEffect("Siegebreaker", "Leap or Stide, then make a powerful strike against an adjacent target.")
                    {
                        ProvideMainAction = (QEffect mainAction) =>
                        {
                            Creature owner = mainAction.Owner;
                            CombatAction siegebreakerAction = new CombatAction(owner, IllustrationName.TwoActions, "Siegebreaker", [], vanguardWay.GreaterDeedRulesText, Target.Self()
                                .WithAdditionalRestriction((Creature attacker) =>
                                {
                                    if (!attacker.Weapons.Any(item => isItemAllowedForSiedgebreaker(item)))
                                    {
                                        return "No Kickback/Scatter firearm or a Two-handed crossbow";
                                    }

                                    return null;
                                }))
                            .WithActionCost(2)
                            .WithEffectOnSelf(async (CombatAction action, Creature self) =>
                            {
                                ChoiceButtonOption chosenOption = await self.AskForChoiceAmongButtons(IllustrationName.TwoActions, "Would you like to Leap or Stide for Siegebreaker?", "Leap", "Stide", "Cancel");
                                if (chosenOption.Index == 2)
                                {
                                    action.RevertRequested = true;
                                    return;
                                }
                                else
                                {
                                    if (chosenOption.Index == 0)
                                    {
                                        CombatAction leap = CommonCombatActions.Leap(self).WithActionCost(0);
                                        await self.Battle.GameLoop.FullCast(leap);
                                    }
                                    else
                                    {
                                        await self.StrideAsync("Siedgebreaker's Stride");
                                    }
                                }

                                await self.Battle.GameLoop.StateCheck();
                                var possibilities = new List<Option>();
                                IEnumerable<Item> allowedWeapons = self.Weapons.Where(weapon => isItemAllowedForSiedgebreaker(weapon));
                                foreach (var weapon in allowedWeapons)
                                {
                                    var strike = self.CreateStrike(weapon);
                                    strike.WithActionCost(0);
                                    strike.StrikeModifiers.OnEachTarget = async (Creature attacker, Creature defender, CheckResult result) =>
                                    {
                                        attacker.AddQEffect(QEffect.Immobilized().WithExpirationAtStartOfOwnerTurn());
                                        attacker.AddQEffect(Firearms.CreateParryQEffect(weapon, weapon.HasTrait(FirearmTraits.Parry) ? 2 : 1));
                                    };
                                    strike.StrikeModifiers.QEffectForStrike = new QEffect(ExpirationCondition.Ephemeral)
                                     {
                                         AddExtraStrikeDamage = (CombatAction action, Creature defender) =>
                                         {
                                             return (DiceFormula.FromText("3d8", "Siedgebreaker"), DamageKind.Bludgeoning);
                                         }
                                     };

                                    ((CreatureTarget)strike.Target).WithAdditionalConditionOnTargetCreature((Creature attacker, Creature defender) =>
                                    {
                                        if (attacker.IsAdjacentTo(defender))
                                        {
                                            return Usability.Usable;
                                        }

                                        return Usability.NotUsableOnThisCreature("Not adjacent");
                                    });

                                    GameLoop.AddDirectUsageOnCreatureOptions(strike, possibilities, true);
                                }

                                if (possibilities.Count > 0)
                                {
                                    Option chosenStrike;
                                    if (possibilities.Count >= 2)
                                    {
                                        possibilities.Add(new CancelOption(true));
                                        var result = await self.Battle.SendRequest(new AdvancedRequest(self, "Choose a creature to Strike.", possibilities)
                                        {
                                            TopBarText = "Choose a creature to Strike or right-click to skip Striking.",
                                            TopBarIcon = IllustrationName.TwoActions
                                        });
                                        chosenStrike = result.ChosenOption;
                                    }
                                    else
                                    {
                                        chosenStrike = possibilities[0];
                                    }

                                    if (chosenStrike is CancelOption)
                                    {
                                        return;
                                    }

                                    int? originalHardness = null;
                                    Creature? creatureTarget = null;
                                    int? originalShieldHardness = null;
                                    Item? shield = null;
                                    if (chosenStrike is CreatureOption creatureOption)
                                    {
                                        creatureTarget = creatureOption.Creature;
                                        originalHardness = creatureTarget.WeaknessAndResistance.Hardness;
                                        creatureTarget.WeaknessAndResistance.Hardness = (creatureTarget.WeaknessAndResistance.Hardness <= 10) ? 0 : creatureTarget.WeaknessAndResistance.Hardness - 10;

                                        if (creatureTarget.HasEffect(QEffectId.RaisingAShield))
                                        {
                                            QEffect? raiseAShieldEffect = creatureTarget.QEffects.FirstOrDefault(qEffect => qEffect.Id == QEffectId.RaisingAShield);
                                            if (raiseAShieldEffect != null)
                                            {
                                                object? taggedViaEffect = raiseAShieldEffect.Tag;
                                                if (taggedViaEffect != null && taggedViaEffect is Item attachedShield)
                                                {
                                                    shield = attachedShield;
                                                    originalShieldHardness = shield.Hardness;
                                                    shield.Hardness = (shield.Hardness <= 10) ? 0 : shield.Hardness - 10;

                                                }
                                            }
                                        }
                                    }

                                    await chosenStrike.Action();

                                    if (originalHardness != null && originalHardness is int && creatureTarget != null)
                                    {
                                        creatureTarget.WeaknessAndResistance.Hardness = (int)originalHardness;
                                    }

                                    if (originalShieldHardness != null && originalShieldHardness is int && shield != null)
                                    {
                                        shield.Hardness = (int)originalShieldHardness;
                                    }
                                }
                            });

                            return new ActionPossibility(siegebreakerAction);
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Asyncronisly gets a user selected tile that is closer to an enemy
        /// </summary>
        /// <param name="self">The creature being used to compare distance</param>
        /// <param name="messageString">The user prompt message</param>
        /// <returns>The selected tile or null</returns>
        public static async Task<Tile?> GetTileCloserToEnemy(Creature self, string messageString, bool isCrawling)
        {
            // Determines the starting tile, all enemy tiles and initatlizes the options list
            Tile startingTile = self.Occupies;
            List<Tile> enemyTiles = self.Battle.AllCreatures.Where(creature => self != creature && !self.FriendOf(creature)).Select(creature => creature.Occupies).ToList();
            List<Option> options = new List<Option>();

            // Cycles through all map tiles and determines if the tile is closer to an enemy and if the user can actually reach the tile
            foreach (Tile tile in self.Battle.Map.AllTiles)
            {
                if (tile.IsFree && IsTileCloserToAnyOfTheseTiles(startingTile, tile, enemyTiles))
                {
                    MovementStyle movementStyle = new MovementStyle()
                    {
                        MaximumSquares = isCrawling ? 1 : self.Speed
                    };
                    PathfindingDescription pathfindingDescription = new PathfindingDescription()
                    {
                        Squares = movementStyle.MaximumSquares,
                        Style = movementStyle
                    };
                    IList<Tile>? pathToTiles = Pathfinding.GetPath(self, tile, tile.Battle, pathfindingDescription);
                    if (pathToTiles != null)
                    {
                        options.Add(new TileOption(tile, "Tile (" + tile.X + "," + tile.Y + ")", null, (AIUsefulness)int.MinValue, true));
                    }
                }
            }

            if (options.Count == 0)
            {
                await self.Battle.AskForConfirmation(self, IllustrationName.WarpStep, "There are no enemies visible, so you can not stride.", "Understood", "Lame, but ok");
                return null;
            }

            // Adds a Cancel Option
            options.Add(new CancelOption(true));

            // Prompts the user for their desired tile and returns it or null
            Option selectedOption = (await self.Battle.SendRequest(new AdvancedRequest(self, messageString, options)
            {
                IsMainTurn = false,
                IsStandardMovementRequest = false,
                TopBarIcon = IllustrationName.WarpStep,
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
        /// Asyncronisly gets a stepable tile within in given range
        /// </summary>
        /// <param name="self">The creature used to get the starting tile</param>
        /// <param name="messageString">The user prompt displayed</param>
        /// <param name="range">The range in tiles the user is allowed to step</param>
        /// <returns>The selected tile or null</returns>
        public static async Task<Tile?> GetStepableTileWithinRange(Creature self, string messageString, int range)
        {
            // Gets the starting tile, initatlizes the options and collects the possible tiles within range that the user can reach and adds the cancel
            Dictionary<Tile, List<Tile>> tilePathing;
            CombatAction combatAction = new CombatAction(self, IllustrationName.Unknown, "Unknown", [], "Unknown", Target.Self());
            List<Option> options = GetTilesWithRange(self, range, combatAction, out tilePathing);
            options.Add(new CancelOption(true));

            // Prompts the user to select a valid tile and returns it or null
            Option selectedOption = (await self.Battle.SendRequest(new AdvancedRequest(self, messageString, options)
            {
                IsMainTurn = false,
                IsStandardMovementRequest = false,
                TopBarIcon = IllustrationName.WarpStep,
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

        private static List<Option> GetTilesWithRange(Creature self, int range, CombatAction combatAction, out Dictionary<Tile, List<Tile>> tilePathing)
        {
            List<Option> options = new List<Option>();
            tilePathing = new Dictionary<Tile, List<Tile>>();
            MovementStyle movementStyle = new MovementStyle()
            {
                MaximumSquares = range
            };
            PathfindingDescription pathfindingDescription = new PathfindingDescription()
            {
                Squares = movementStyle.MaximumSquares,
                Style = movementStyle
            };
            foreach (Tile tile in self.Battle.Map.AllTiles)
            {
                if (tile.IsFree && self.Occupies.DistanceTo(tile) <= range)
                {
                    List<Tile> pathToTiles = (List<Tile>)(Pathfinding.GetPath(self, tile, tile.Battle, pathfindingDescription) ?? new List<Tile>());
                    tilePathing.Add(tile, pathToTiles);
                    if (pathToTiles.Count > 0)
                    {

                        options.Add(new TileOption(tile, "Tile (" + tile.X + "," + tile.Y + ")", () =>
                        {
                            return self.MoveToUsingStepByStepPath(pathToTiles ?? [], new CombatAction(self, IllustrationName.Unknown, "Unknown", [], "Unknown", Target.Self()), movementStyle);
                        }, (AIUsefulness)int.MinValue, true));
                    }
                }
            }

            return options;
        }

        /// <summary>
        /// Determines if the potentially closer tile is infact closer to the any of the tiles to check than the original tile
        /// </summary>
        /// <param name="originalTile">The original Tile</param>
        /// <param name="potentialCloserTile">The potentially closer tile</param>
        /// <param name="tilesToCheck">The list of possible tiles to check</param>
        /// <returns>True if the potential closer tiles if closer to any of the tiles to check and False otherwise</returns>
        private static bool IsTileCloserToAnyOfTheseTiles(Tile originalTile, Tile potentialCloserTile, List<Tile> tilesToCheck)
        {
            // Determines if the potentially closer tile is infact closer to the any of the tiles to check than the original tile
            foreach (Tile tileToCheck in tilesToCheck)
            {
                if (potentialCloserTile.DistanceTo(tileToCheck) < originalTile.DistanceTo(tileToCheck))
                {
                    return true;
                }
            }
            return false;
        }

        private static QEffect CreateOneShotOneKillDamageQEffect(Creature owner, string sourceName = "One Shot, One Kill")
        {
            return new QEffect(ExpirationCondition.ExpiresAtEndOfYourTurn)
            {
                Id = GunslingerQEIDs.OneShotOneKill,
                AddExtraWeaponDamage = (item) =>
                {
                    if (FirearmUtilities.IsItemFirearmOrCrossbow(item) && item.WeaponProperties != null)
                    {
                        QEffect? oneShotOneKillEffect = owner.QEffects.FirstOrDefault(qe => qe.Id == GunslingerQEIDs.OneShotOneKill);
                        if (oneShotOneKillEffect != null)
                        {
                            oneShotOneKillEffect.ExpiresAt = ExpirationCondition.Immediately;
                        }

                        int numberOfDie = (owner.Level >= 9) ? ((owner.Level >= 15) ? 3 : 2) : 1;

                        return (DiceFormula.FromText($"{numberOfDie}d6", sourceName), item.WeaponProperties.DamageKind);
                    }

                    return null;
                },
                AfterYouTakeAction = async (QEffect afterAction, CombatAction action) =>
                {
                    QEffect? oneShotOneKillEffect = owner.QEffects.FirstOrDefault(qe => qe.Id == GunslingerQEIDs.OneShotOneKill);
                    if (oneShotOneKillEffect != null && oneShotOneKillEffect.ExpiresAt == ExpirationCondition.Immediately)
                    {
                        afterAction.Owner.RemoveAllQEffects(qe => qe.Id == GunslingerQEIDs.OneShotOneKill);
                    }
                }
            };
        }
    }
}