using System.Collections.Generic;
using UnityEngine;

namespace MinishootRandomizer;

public class AcademicianPatcher
{
    private readonly IRandomizerEngine _randomizerEngine;
    private readonly IObjectFinder _objectFinder;
    private readonly ILogger _logger = new NullLogger();

    private IPatchAction _patchAction = null;

    public AcademicianPatcher(IRandomizerEngine randomizerEngine, IObjectFinder objectFinder, ILogger logger = null)
    {
        _randomizerEngine = randomizerEngine;
        _objectFinder = objectFinder;
        _logger = logger ?? new NullLogger();
    }

    public void OnEnteringGameLocation(string locationName)
    {
        if (!_randomizerEngine.IsRandomized())
        {
            return;
        }

        ShopMode shopMode = _randomizerEngine.GetSetting<ShopModeSetting>().Value;
        if (shopMode == ShopMode.Legacy || _patchAction != null)
        {
            return;
        }

        Patch();
    }

    public void OnExitingGame()
    {
        if (_patchAction != null)
        {
            _patchAction.Dispose();
            _patchAction = null;
        }
    }

    private void Patch()
    {
        GameObject npcObject = _objectFinder.FindObject(new ByName("Academician", typeof(Npc)));

        NpcInteraction npcInteraction = npcObject.GetComponent<NpcInteraction>();
        if (npcInteraction != null)
        {
            ReplaceComponentAction<NpcInteraction, RandomizerAcademicianTradingInteraction> replaceComponentAction = new ReplaceComponentAction<NpcInteraction, RandomizerAcademicianTradingInteraction>(npcObject);
            replaceComponentAction.OnComponentAdded += (RandomizerAcademicianTradingInteraction interaction) =>
            {
                interaction.ItemType = ItemType.NextPickup;
            };
            _patchAction = new LoggableAction(replaceComponentAction, _logger);
            _patchAction.Patch();
        }
    }
}
