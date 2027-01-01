using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WeaponRandomizer
{
    public class HardDamage : Buff
    {
        public int hardDamage;

        public override void ActivateBuff()
        {
            hardDamage = (int)Plugin.secretHardDamageAmount.value;
            NewMovement instance = NewMovement.Instance;
            instance.hp = 100 - hardDamage;
            instance.ForceAntiHP(hardDamage, false, false, true, false);

            Plugin.ObtainedMessage("Hard damage");

            EndBuff();
        }
    }
}
