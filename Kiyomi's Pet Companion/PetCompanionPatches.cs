using HarmonyLib;
using System;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Characters;
using StardewValley.Companions;

namespace Kiyomi_s_Pet_Companion
{
    // This class contains Harmony patches for the Pet Companion mod.
    internal class PetCompanionPatches
    {
        //This patch modifies the behavior of the Pet's checkAction method to also prompt a diaolgue with the option to have the pet follow the player around to any location
        [HarmonyPatch(typeof(Pet), nameof(Pet.checkAction))]
        
        
    }
}