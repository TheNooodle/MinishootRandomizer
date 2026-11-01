using System;

namespace MinishootRandomizer;

/// <summary>
/// Shared logic about the SuperCrystal collection cap applied in Wallet shop mode.
/// The cap depends on the number of ProgressiveWallets owned by the player:
/// no wallet: 10 SuperCrystals max, one wallet: 50, two or more: unlimited.
/// </summary>
public static class SuperCrystalCap
{
    private const int MaxSuperCrystalsWithoutWallet = 10;
    private const int MaxSuperCrystalsWithOneWallet = 50;

    /// <summary>
    /// Returns true if the current game is randomized and the shop mode is Wallet.
    /// </summary>
    public static bool IsWalletMode()
    {
        IServiceContainer serviceContainer = Plugin.ServiceContainer;
        if (serviceContainer == null || !serviceContainer.Has<IRandomizerEngine>())
        {
            return false;
        }

        IRandomizerEngine randomizerEngine = serviceContainer.Get<IRandomizerEngine>();
        return randomizerEngine.IsRandomized() && randomizerEngine.GetSetting<ShopModeSetting>().Value == ShopMode.Wallet;
    }

    /// <summary>
    /// Returns the SuperCrystal collection cap of the current game.
    /// Throws if the cap is not applicable, i.e. the game is not randomized
    /// or the shop mode is not Wallet.
    /// </summary>
    public static int GetCap()
    {
        if (!IsWalletMode())
        {
            throw new SuperCrystalCapUnavailableException("The SuperCrystal cap is only available in randomized games with the Wallet shop mode.");
        }

        int walletCount = GetWalletCount();
        if (walletCount >= 2)
        {
            return int.MaxValue;
        }

        return walletCount == 0 ? MaxSuperCrystalsWithoutWallet : MaxSuperCrystalsWithOneWallet;
    }

    public static int GetWalletCount()
    {
        int walletCount = 0;
        for (int i = 0; i < 2; i++)
        {
            if (WorldState.Get("ProgressiveWallet" + i))
            {
                walletCount++;
            }
        }

        return walletCount;
    }
}

public class SuperCrystalCapUnavailableException : Exception
{
    public SuperCrystalCapUnavailableException(string message) : base(message) { }
}
