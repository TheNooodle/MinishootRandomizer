using UnityEngine;
using TMPro;

namespace MinishootRandomizer;

// Turns the SuperCrystal counters yellow when the player cannot collect
// any more SuperCrystals, i.e. when the wallet cap is reached in Wallet shop mode.
// Two counters are patched: the in-game HUD one and the pause menu one.
public class SuperCrystalCapColorPatcher
{
    // In-game HUD counter: "CurrencyCrystalSuper" has a unique name.
    private const string HudObjectName = "CurrencyCrystalSuper";

    // Pause menu counter: the "CrystalSuper" GameObject name is not unique in the
    // scene, so it is located through its "Currencies" parent, which has a unique name.
    private const string CurrenciesObjectName = "Currencies";
    private const string CrystalSuperChildName = "CrystalSuper";

    // Both counters display the amount in a "Value" child holding a TextMeshProUGUI.
    private const string ValueChildName = "Value";

    // Hex color #FFD800.
    private static readonly Color CapColor = new Color32(0xFF, 0xD8, 0x00, 0xFF);

    private readonly IRandomizerEngine _randomizerEngine;
    private readonly IObjectFinder _objectFinder;
    private readonly ILogger _logger;

    // The HUD objects are not recreated dynamically, so their references can be cached.
    private CurrencyValue _hudValue = null;
    private CurrencyValue _pauseMenuValue = null;

    public SuperCrystalCapColorPatcher(IRandomizerEngine randomizerEngine, IObjectFinder objectFinder, ILogger logger)
    {
        _randomizerEngine = randomizerEngine;
        _objectFinder = objectFinder;
        _logger = logger;
    }

    public void OnEnteringGameLocation(string gameLocationName)
    {
        UpdateColor();
    }

    public void OnPlayerCurrencyChanged(Currency currency)
    {
        if (currency != Currency.SuperCrystal)
        {
            return;
        }

        UpdateColor();
    }

    public void OnItemCollected(Item item)
    {
        // Collecting a wallet raises the cap, so the color must be re-evaluated
        // even if the SuperCrystal count did not change.
        if (item is ProgressiveWalletItem)
        {
            UpdateColor();
        }
    }

    public void OnExitingGame()
    {
        _hudValue = null;
        _pauseMenuValue = null;
    }

    private void UpdateColor()
    {
        if (!_randomizerEngine.IsRandomized())
        {
            return;
        }

        if (_randomizerEngine.GetSetting<ShopModeSetting>().Value != ShopMode.Wallet)
        {
            return;
        }

        int cap = SuperCrystalCap.GetCap();
        int current = PlayerState.Currency[Currency.SuperCrystal];

        _hudValue = GetCachedValue(ref _hudValue, ResolveHudValue);
        if (_hudValue != null)
        {
            _hudValue.Text.color = current >= cap ? CapColor : _hudValue.OriginalColor;
        }

        _pauseMenuValue = GetCachedValue(ref _pauseMenuValue, ResolvePauseMenuValue);
        if (_pauseMenuValue != null)
        {
            _pauseMenuValue.Text.color = current >= cap ? CapColor : _pauseMenuValue.OriginalColor;
        }
    }

    // Returns the cached value if still valid, otherwise resolves it again through the given factory.
    // Resolution can legitimately fail (the related screen is not loaded yet), in which case it
    // is retried on the next update.
    private CurrencyValue GetCachedValue(ref CurrencyValue cache, System.Func<CurrencyValue> factory)
    {
        if (cache != null && cache.Text != null)
        {
            return cache;
        }

        return factory();
    }

    private CurrencyValue ResolveHudValue()
    {
        try
        {
            GameObject hudObject = _objectFinder.FindObject(new ByName(HudObjectName));
            return ResolveValueChild(hudObject, HudObjectName);
        }
        catch (ObjectNotFoundException)
        {
            // The HUD is not loaded yet, the color will be updated later.
            return null;
        }
    }

    private CurrencyValue ResolvePauseMenuValue()
    {
        try
        {
            GameObject currenciesObject = _objectFinder.FindObject(new ByName(CurrenciesObjectName));

            Transform crystalSuperTransform = currenciesObject.transform.Find(CrystalSuperChildName);
            if (crystalSuperTransform == null)
            {
                _logger.LogWarning($"Could not find '{CrystalSuperChildName}' child on '{CurrenciesObjectName}' GameObject.");
                return null;
            }

            return ResolveValueChild(crystalSuperTransform.gameObject, CurrenciesObjectName + "/" + CrystalSuperChildName);
        }
        catch (ObjectNotFoundException)
        {
            // The pause menu is not loaded yet, the color will be updated later.
            return null;
        }
    }

    private CurrencyValue ResolveValueChild(GameObject parentObject, string parentPath)
    {
        Transform valueTransform = parentObject.transform.Find(ValueChildName);
        if (valueTransform == null)
        {
            _logger.LogWarning($"Could not find '{ValueChildName}' child on '{parentPath}' GameObject.");
            return null;
        }

        GameObject valueObject = valueTransform.gameObject;
        TextMeshProUGUI valueText = valueObject.GetComponent<TextMeshProUGUI>();
        if (valueText == null)
        {
            _logger.LogWarning($"Could not find a TextMeshProUGUI component on '{parentPath}/{ValueChildName}' GameObject.");
            return null;
        }

        return new CurrencyValue(valueObject, valueText, valueText.color);
    }

    // A SuperCrystal amount display: its GameObject and text component are fixed
    // and never recreated dynamically, so they can be cached along with the
    // original text color to restore when the cap is not reached.
    private class CurrencyValue
    {
        public readonly GameObject GameObject;
        public readonly TextMeshProUGUI Text;
        public readonly Color OriginalColor;

        public CurrencyValue(GameObject gameObject, TextMeshProUGUI text, Color originalColor)
        {
            GameObject = gameObject;
            Text = text;
            OriginalColor = originalColor;
        }
    }
}
