using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WeaponRandomizer
{
    public class Buff : MonoBehaviour
    {
        public bool juiced;
        public PowerUpMeter meter;
        public float juice;
        public bool timer;

        public virtual void ActivateBuff()
        {
            
        }

        public virtual void EndBuff()
        {
            PlayerBuffsHandler.Instance.BuffEnded();
            Destroy(this.gameObject);
        }
    }
}
