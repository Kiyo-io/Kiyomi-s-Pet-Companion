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
        internal class CheckActionPatch
        {
            // Postfix runs AFTER the original checkAction method
            // This preserves the original petting behavior (heart emote, friendship gain)
            // and adds our companion dialogue on top
            static void Postfix(Pet __instance, Farmer who, GameLocation l, bool __result)
            {
                // Only proceed if:
                // 1. The original method returned true (successful petting happened)
                // 2. The player doing the action is the local player
                if (!__result || who != Game1.player)
                    return;

                // Check if this pet is already following the player as a companion
                bool isFollowing = IsPetFollowing(__instance);

                if (isFollowing)
                {
                    // Pet is currently following - ask if they should stop
                    ShowStopFollowingDialogue(__instance, l);
                }
                else
                {
                    // Pet is not following - ask if they should start
                    ShowStartFollowingDialogue(__instance, l);
                }
            }

            // Check if the pet is currently the player's active companion
            static bool IsPetFollowing(Pet pet)
            {
                // Check if player has a companion and if it's a PetCompanion
                if (Game1.player.currentCompanion?.companion is PetCompanion petCompanion)
                {
                    // Compare the pet instances to see if it's this specific pet
                    return petCompanion.petInstance == pet;
                }
                return false;
            }

            // Show dialogue asking if pet should start following
            static void ShowStartFollowingDialogue(Pet pet, GameLocation location)
            {
                // Create a question dialogue with Yes/No options
                // Format: "Do you want [PetName] to follow you?"
                string question = $"Do you want {pet.displayName} to follow you?";

                location.createQuestionDialogue(
                    question,
                    location.createYesNoResponses(),
                    (who, responseKey) => HandleStartFollowingResponse(pet, who, responseKey)
                );
            }

            // Show dialogue asking if pet should stop following
            static void ShowStopFollowingDialogue(Pet pet, GameLocation location)
            {
                // Create a question dialogue with Yes/No options
                // Format: "Should [PetName] stop following you?"
                string question = $"Should {pet.displayName} stop following you?";

                location.createQuestionDialogue(
                    question,
                    location.createYesNoResponses(),
                    (who, responseKey) => HandleStopFollowingResponse(pet, who, responseKey)
                );
            }

            // Handle player's response to "start following" dialogue
            static void HandleStartFollowingResponse(Pet pet, Farmer who, string responseKey)
            {
                if (responseKey == "Yes")
                {
                    // Create and add the PetCompanion
                    PetCompanion petCompanion = new PetCompanion(pet);
                    Game1.player.addCompanion(petCompanion);

                    // Optional: Play a happy sound
                    Game1.playSound("dwop");
                }
                // If "No", do nothing
            }

            // Handle player's response to "stop following" dialogue
            static void HandleStopFollowingResponse(Pet pet, Farmer who, string responseKey)
            {
                if (responseKey == "Yes")
                {
                    // Remove the current companion
                    Game1.player.removeCompanion();

                    // Optional: Play a sound
                    Game1.playSound("fishEscape");
                }
                // If "No", do nothing
            }
        }
    }
}