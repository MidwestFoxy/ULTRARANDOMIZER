using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WeaponRandomizer
{
    public class Madness : Buff
    {
        public Dictionary<EnemyIdentifier, bool> ids;

        public override void ActivateBuff()
        {
            meter = PowerUpMeter.Instance;
            if (meter.juice < juice)
            {
                meter.latestMaxJuice = juice;
                meter.juice = juice;
            }

            juiced = true;

            ids = new();

            foreach (EnemyIdentifier id in FindObjectsByType<EnemyIdentifier>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                ids.Add(id, id.madness);
                id.madness = true;
            }

            Plugin.ObtainedMessage("Infighting");
        }

        private void Update()
        {
            if (juiced && meter.juice <= 0f)
            {
                foreach (EnemyIdentifier id in FindObjectsByType<EnemyIdentifier>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    Plugin.Logger.LogInfo($"{id.name} = {id.madness}");
                    if (ids.ContainsKey(id) && !ids[id])
                        id.madness = false;
                }

                EndBuff();
            }
        }
    }
}
