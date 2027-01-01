using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace WeaponRandomizer
{
    public static class RadiancePatch
    {
        [HarmonyPatch(typeof(EnemyIdentifier), "UpdateModifiers")]
        [HarmonyPrefix]
        static bool UpdateModifiersPatch(ref EnemyIdentifier __instance)
        {
            __instance.damageBuffModifier = 1f;
            __instance.totalDamageModifier = 1f;

            return false;
        }
    }
}
