using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WeaponRandomizer
{
    public class AddBuff : MonoBehaviour
    {
        public string effect;

        public void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                ActivateBuff();
            }
        }

        public void ActivateBuff()
        {
            GameObject obj = Instantiate(new GameObject());

            switch (effect)
            {
                case "dual wield":
                    Plugin.ObtainedMessage(effect);
                    break;
                case "overheal":
                    Plugin.ObtainedMessage(effect);
                    break;
                case "infighting":
                    Madness mad = obj.AddComponent<Madness>();
                    mad.juice = Plugin.secretEffectDuration.value;
                    mad.meter = PowerUpMeter.Instance;
                    mad.timer = true;
                    PlayerBuffsHandler.Instance.AddBuff(mad);
                    break;
                case "bonus pay":
                    AddPoints bonus = obj.AddComponent<AddPoints>();
                    bonus.points = (int)Plugin.secretPointsAmount.value;
                    bonus.subtract = false;
                    PlayerBuffsHandler.Instance.AddBuff(bonus);
                    break;
                case "high stamina":
                    Plugin.ObtainedMessage(effect);
                    StaminaBuff high = obj.AddComponent<StaminaBuff>();
                    high.infinite = true;
                    high.juice = Plugin.secretEffectDuration.value;
                    high.meter = PowerUpMeter.Instance;
                    high.timer = true;
                    PlayerBuffsHandler.Instance.AddBuff(high);
                    break;
                case "quick cooldown":
                    Plugin.ObtainedMessage(effect);
                    CooldownBuff quick = obj.AddComponent<CooldownBuff>();
                    quick.cooldown = true;
                    quick.juice = Plugin.secretEffectDuration.value;
                    quick.meter = PowerUpMeter.Instance;
                    quick.timer = true;
                    PlayerBuffsHandler.Instance.AddBuff(quick);
                    break;
                case "radiance":
                    Radiance rad = obj.AddComponent<Radiance>();
                    rad.timer = true;
                    rad.juice = Plugin.secretEffectDuration.value;
                    rad.meter = PowerUpMeter.Instance;
                    rad.radianceTier = Plugin.secretRadianceTier.value;
                    PlayerBuffsHandler.Instance.AddBuff(rad);
                    break;
                case "hard damage":
                    HardDamage hard = obj.AddComponent<HardDamage>();
                    PlayerBuffsHandler.Instance.AddBuff(hard);
                    break;
                case "sandify":
                    Sandify sand = obj.AddComponent<Sandify>();
                    sand.percentToSand = (int)Plugin.secretPercentToSand.value;
                    sand.juice = Plugin.secretEffectDuration.value;
                    sand.meter = PowerUpMeter.Instance;
                    sand.timer = Plugin.secretSandWearsOff.value;
                    PlayerBuffsHandler.Instance.AddBuff(sand);
                    break;
                case "pay cut":
                    AddPoints cut = obj.AddComponent<AddPoints>();
                    cut.points = (int)Plugin.secretPointsAmount.value;
                    cut.subtract = true;
                    PlayerBuffsHandler.Instance.AddBuff(cut);
                    break;
                case "no stamina":
                    Plugin.ObtainedMessage(effect);
                    StaminaBuff low = obj.AddComponent<StaminaBuff>();
                    low.infinite = false;
                    low.juice = Plugin.secretEffectDuration.value;
                    low.meter = PowerUpMeter.Instance;
                    low.timer = true;
                    PlayerBuffsHandler.Instance.AddBuff(low);
                    break;
                case "no alternate fire":
                    Plugin.ObtainedMessage(effect);
                    CooldownBuff noAlt = obj.AddComponent<CooldownBuff>();
                    noAlt.cooldown = false;
                    noAlt.juice = Plugin.secretEffectDuration.value;
                    noAlt.meter = PowerUpMeter.Instance;
                    noAlt.timer = true;
                    PlayerBuffsHandler.Instance.AddBuff(noAlt);
                    break;
            }

            Destroy(this);
        }
    }
}
