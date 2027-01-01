using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WeaponRandomizer
{
    public class StaminaBuff : Buff
    {
        public bool infinite;

        public override void ActivateBuff()
        {
            meter = PowerUpMeter.Instance;
            if (meter.juice < juice)
            {
                meter.latestMaxJuice = juice;
                meter.juice = juice;
            }

            juiced = true;
        }

        public void Update()
        {
            if (juiced)
            {
                if (infinite)
                    NewMovement.Instance.boostCharge += 100 * Time.deltaTime;
                else
                    NewMovement.Instance.boostCharge = 0;

                if (meter.juice <= 0f)
                    EndBuff();
            }
        }

        public override void EndBuff()
        {
            PlayerBuffsHandler.Instance.BuffEnded();
            Destroy(this.gameObject);
        }
    }
}
