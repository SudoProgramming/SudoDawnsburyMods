using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Modding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dawnsbury.Mods.Feats.Classes.Barbarian.Remastered.RegisteredComponents
{
    public static class BarbarianRemasteredFeatNames
    {
        public static readonly FeatName AdamantineFeat = ModManager.RegisterFeatName("Adamantine dragon");
        public static readonly FeatName ConspiratorFeat = ModManager.RegisterFeatName("Conspirator dragon");
        public static readonly FeatName DiabolicFeat = ModManager.RegisterFeatName("Diabolic dragon");
        public static readonly FeatName FortuneFeat = ModManager.RegisterFeatName("Fortune dragon");
        public static readonly FeatName HornedFeat = ModManager.RegisterFeatName("Horned dragon");
        public static readonly FeatName MirageFeat = ModManager.RegisterFeatName("Mirage dragon");
        public static readonly FeatName OmenFeat = ModManager.RegisterFeatName("Omen dragon");

        /// <summary>
        /// The Registered Giant Instict Feat Name
        /// </summary>
        public static readonly FeatName GiantInstict = ModManager.RegisterFeatName("Giant Instict");

        /// <summary>
        /// The MightyRageRemastered Feat Name
        /// </summary>
        public static readonly FeatName MightyRageRemastered = ModManager.RegisterFeatName("Mighty Rage Remastered", "Mighty Rage");

        /// <summary>
        /// A list of the original Dragon Instincts in Dawnsbury
        /// </summary>
        public static readonly List<FeatName> OriginalDragonInstincts = new List<FeatName>() { FeatName.DragonInstinctFire, FeatName.DragonInstinctCold, FeatName.DragonInstinctElectricity, FeatName.DragonInstinctSonic, FeatName.DragonInstinctAcid };
    }
}
