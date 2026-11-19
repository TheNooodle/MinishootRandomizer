using System;
using HarmonyLib;

namespace MinishootRandomizer;

public class ShopModeHarmonyPatcher
{
    private static SuperCrystalCapHelper GetSuperCrystalCapHelper()
    {
        IServiceContainer serviceContainer = Plugin.ServiceContainer;
        if (serviceContainer == null || !serviceContainer.Has<SuperCrystalCapHelper>())
        {
            return null;
        }

        return serviceContainer.Get<SuperCrystalCapHelper>();
    }

    [HarmonyPatch(typeof(PlayerState))]
    [HarmonyPatch("SetCurrency", MethodType.Normal)]
    public static class PlayerState_SetCurrency_Patch
    {
        public static void Prefix(ref Currency type, ref int increment)
        {
            SuperCrystalCapHelper superCrystalCap = GetSuperCrystalCapHelper();
            if (superCrystalCap == null || !superCrystalCap.IsWalletMode())
            {
                return;
            }

            // Only clamp SuperCrystal gains; currency spends (negative increments)
            // and other currencies are left untouched.
            if (type != Currency.SuperCrystal || increment <= 0)
            {
                return;
            }

            // No wallet: 10 SuperCrystals max. One wallet: 50. Two or more: no limit.
            int cap = superCrystalCap.GetCap();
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

    [HarmonyPatch(typeof(DropManager))]
    [HarmonyPatch("EnemyDrop", MethodType.Normal)]
    public static class DropManager_EnemyDrop_Patch
    {
        // Chance for a size 1 or 2 enemy to drop SuperCrystals when defeated.
        private const float DropChanceSize1 = 0.10f;
        private const float DropChanceSize2 = 0.25f;

        // Dropped quantity is Tier * (Tier * SizeFactor), rounded up.
        private const float SizeFactor1 = 0.3f;
        private const float SizeFactor2 = 0.6f;

        public static void Postfix(Enemy enemy)
        {
            SuperCrystalCapHelper superCrystalCap = GetSuperCrystalCapHelper();
            if (superCrystalCap == null || !superCrystalCap.IsWalletMode() || enemy.IsInArena || enemy is Boss)
            {
                return;
            }

            float dropChance = enemy.Size switch
            {
                1 => DropChanceSize1,
                2 => DropChanceSize2,
                _ => 0f,
            };
            if (dropChance <= 0f || UnityEngine.Random.value >= dropChance)
            {
                return;
            }

            float sizeFactor = enemy.Size switch
            {
                1 => SizeFactor1,
                2 => SizeFactor2,
                _ => 0f,
            };
            int quantity = (int)Math.Ceiling(enemy.Tier * (enemy.Tier * sizeFactor));
            if (quantity <= 0)
            {
                return;
            }

            DropManager.Pop(Drop.Type.CrystalSuper, enemy.transform.position, quantity);
        }
    }
}
