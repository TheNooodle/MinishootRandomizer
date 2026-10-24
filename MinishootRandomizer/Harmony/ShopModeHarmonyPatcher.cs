using System;
using HarmonyLib;

namespace MinishootRandomizer;

public class ShopModeHarmonyPatcher
{
    private const int MaxSuperCrystalsWithoutWallet = 10;
    private const int MaxSuperCrystalsWithOneWallet = 50;

    [HarmonyPatch(typeof(PlayerState))]
    [HarmonyPatch("SetCurrency", MethodType.Normal)]
    public static class PlayerState_SetCurrency_Patch
    {
        public static void Prefix(ref Currency type, ref int increment)
        {
            IRandomizerEngine randomizerEngine = Plugin.ServiceContainer.Get<IRandomizerEngine>();
            if (!randomizerEngine.IsRandomized() || randomizerEngine.GetSetting<ShopModeSetting>().Value != ShopMode.Wallet)
            {
                return;
            }

            // Only clamp SuperCrystal gains; currency spends (negative increments)
            // and other currencies are left untouched.
            if (type != Currency.SuperCrystal || increment <= 0)
            {
                return;
            }

            int walletCount = 0;
            for (int i = 0; i < 2; i++)
            {
                if (WorldState.Get("ProgressiveWallet" + i))
                {
                    walletCount++;
                }
            }

            // No wallet: 10 SuperCrystals max. One wallet: 50. Two or more: no limit.
            if (walletCount >= 2)
            {
                return;
            }

            int cap = walletCount == 0 ? MaxSuperCrystalsWithoutWallet : MaxSuperCrystalsWithOneWallet;
            int current = PlayerState.Currency[type];
            if (current >= cap)
            {
                increment = 0;
            }
            else
            {
                increment = Math.Min(increment, cap - current);
            }
        }
    }
}
