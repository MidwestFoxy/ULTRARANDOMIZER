using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WeaponRandomizer
{
    public class PlayerBuffsHandler : MonoBehaviour
    {
        public static PlayerBuffsHandler Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        public List<Buff> buffsToAdd = [];

        public bool dualWields;

        public void AddBuff(Buff template)
        {
            if (buffsToAdd.Count == 0)
            {
                buffsToAdd.Add(template);
                template.ActivateBuff();
                return;
            }

            if (template.timer || template.juice > 0)
                buffsToAdd.Add(template);
            else
                template.ActivateBuff();
        }

        public void BuffEnded()
        {
            if (buffsToAdd.Count > 0)
                buffsToAdd.Remove(buffsToAdd[0]);

            if (buffsToAdd.Count > 0)
                buffsToAdd[0].ActivateBuff();
        }
    }
}
