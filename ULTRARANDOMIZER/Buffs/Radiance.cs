using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Unity;
using ULTRAKILL;

namespace WeaponRandomizer
{
    public class Radiance : Buff
    {
        public float radianceTier;

        public override void ActivateBuff()
        {
            meter = PowerUpMeter.Instance;
            if (meter.juice < juice)
            {
                meter.latestMaxJuice = juice;
                meter.juice = juice;
            }

            OptionsManager.forceRadiance = true;
            OptionsManager.radianceTier = radianceTier;
            juiced = true;
            foreach (EnemyIdentifier id in FindObjectsOfType<EnemyIdentifier>())
            {
                id.UpdateBuffs(false, true);
            }

            Plugin.ObtainedMessage($"Force Radiance ({radianceTier.ToString()})");
        }

        private void Update()
        {
            if (juiced && meter.juice <= 0f)
            {
                OptionsManager.forceRadiance = false;
                OptionsManager.radianceTier = 0f;
                foreach (EnemyIdentifier id in FindObjectsOfType<EnemyIdentifier>())
                {
                    id.UpdateBuffs(false);
                }

                EndBuff();
            }
        }
    }
}
