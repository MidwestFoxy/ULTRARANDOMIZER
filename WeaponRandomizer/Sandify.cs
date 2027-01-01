using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WeaponRandomizer
{
    public class Sandify : Buff
    {
        public int percentToSand;
        public EnemyIdentifier[] ids = [];

        public override void ActivateBuff()
        {
            if (timer)
            {
                meter = PowerUpMeter.Instance;
                if (meter.juice < juice)
                {
                    meter.latestMaxJuice = juice;
                    meter.juice = juice;
                }

                juiced = true;
            }

            ids = FindObjectsByType<EnemyIdentifier>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            int enemiesToSand = 0;

            if (percentToSand == 100)
                enemiesToSand = ids.Length;
            else
                enemiesToSand = Mathf.RoundToInt(ids.Length / (100 / percentToSand));

            for (int i = 0; i < enemiesToSand; i++)
            {
                EnemyIdentifier enemy = ids[Random.Range(0, ids.Length)];

                if (enemy.sandified)
                    i--;
                else
                    enemy.Sandify();

            }

            Plugin.ObtainedMessage("Sandify");
        }

        private void Update()
        {
            if (juiced && meter.juice <= 0f)
            {
                foreach (EnemyIdentifier id in ids)
                {
                    id.Desandify(false);
                }

                EndBuff();
            }
        }
    }
}
