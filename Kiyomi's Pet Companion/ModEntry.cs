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
    public class ModEntry : Mod
    {
        public override void Entry(IModHelper helper)
        {
            // Apply Harmony patches
            var harmony = new Harmony(this.ModManifest.UniqueID);

            // This will automatically find and apply all [HarmonyPatch] attributes
            // in the PetCompanionPatches class
            harmony.PatchAll(typeof(PetCompanionPatches).Assembly);

            this.Monitor.Log("Pet Companion mod loaded successfully!", LogLevel.Info);
        }
    }

}