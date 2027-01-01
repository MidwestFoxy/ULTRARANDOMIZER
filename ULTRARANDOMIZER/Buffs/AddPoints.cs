using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WeaponRandomizer
{
    public class AddPoints : BuffTemplate
    {
        public int points;
        public bool subtract;

        public override void ActivateBuff()
        {
            if (subtract)
                points = -points;

            GameProgressSaver.AddMoney(points);

            if (subtract)
                Plugin.ObtainedMessage($"Pay cut ({points})");
            else
                Plugin.ObtainedMessage($"Bonus pay ({points})");

            EndBuff();
        }
    }
}
