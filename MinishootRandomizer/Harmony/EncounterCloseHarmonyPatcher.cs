using HarmonyLib;

namespace MinishootRandomizer;

public class EncounterCloseHarmonyPatcher
{
    [HarmonyPatch(typeof(EncounterClose))]
    [HarmonyPatch("End", MethodType.Normal)]
    public static class EncounterClose_End_Patch
    {
        public static void Postfix(EncounterClose __instance)
        {
            IServiceContainer serviceContainer = Plugin.ServiceContainer;
            if (!serviceContainer.Has<GameEventDispatcher>())
            {
                return;
            }
            GameEventDispatcher eventDispatcher = serviceContainer.Get<GameEventDispatcher>();

            eventDispatcher.DispatchExitingEncounter(__instance.gameObject.name);
        }
    }
}
