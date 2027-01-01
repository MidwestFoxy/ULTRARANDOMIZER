using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WeaponRandomizer
{
    public class BuffTemplate : Buff
    {
        public override void ActivateBuff()
        {
            
        }

        public override void EndBuff()
        {
            PlayerBuffsHandler.Instance.BuffEnded();
            Destroy(this.gameObject);
        }
    }
}
