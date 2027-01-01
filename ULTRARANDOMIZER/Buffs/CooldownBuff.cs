using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ULTRAKILL.Portal;
using UnityEngine;

namespace WeaponRandomizer
{
    public class CooldownBuff : Buff
    {
        public bool cooldown;

        public Revolver rev0;
        public Shotgun sho0;
        public Shotgun sho1;
        public Nailgun nai1;
        public bool nailAlt;

        public override void ActivateBuff()
        {
            meter = PowerUpMeter.Instance;
            if (meter.juice < juice)
            {
                meter.latestMaxJuice = juice;
                meter.juice = juice;
            }

            juiced = true;

            FindWeapons();
        }

        public void FindWeapons()
        {
            foreach (GameObject w in GunControl.Instance.allWeapons)
            {
                Plugin.Logger.LogInfo($"w.name = {w.name}");

                switch (w.name)
                {
                    case "Revolver Pierce(Clone)":
                        rev0 = w.GetComponent<Revolver>();
                        break;
                    case "Alternative Revolver Pierce(Clone)":
                        rev0 = w.GetComponent<Revolver>();
                        break;
                    case "Shotgun Grenade(Clone)":
                        sho0 = w.GetComponent<Shotgun>();
                        break;
                    case "Hammer Grenade(Clone)":
                        sho0 = w.GetComponent<Shotgun>();
                        break;
                    case "Shotgun Pump(Clone)":
                        sho1 = w.GetComponent<Shotgun>();
                        break;
                    case "Hammer Pump(Clone)":
                        sho1 = w.GetComponent<Shotgun>();
                        break;
                    case "Nailgun Overheat(Clone)":
                        nai1 = w.GetComponent<Nailgun>();
                        break;
                    case "Sawblade Launcher Overheat(Clone)":
                        nai1 = w.GetComponent<Nailgun>();
                        nailAlt = true;
                        break;
                }
            }

        }

        public void Update()
        {
            if (juiced)
            {
                if (cooldown)
                    AltFires();
                else
                    NoAltFires();

                if (meter.juice <= 0f)
                    EndBuff();
            }
        }

        public override void EndBuff()
        {
            PlayerBuffsHandler.Instance.BuffEnded();
            Destroy(this.gameObject);
        }

        public void NoAltFires()
        {
            WeaponCharges.Instance.rev0charge = 0f;
            WeaponCharges.Instance.rev1charge = 0f;
            WeaponCharges.Instance.rev2charge = 0f;
            WeaponCharges.Instance.shoAltNadeCharge = 0f;
            WeaponCharges.Instance.shoSawCharge = 0f;
            WeaponCharges.Instance.shoSawResetTimer = 0f;
            WeaponCharges.Instance.naiHeatsinks = 0f; // Recharges while holding
            WeaponCharges.Instance.naiSawHeatsinks = 0f; // Recharges while holding
            WeaponCharges.Instance.naiheatUp = 0f; // No
            WeaponCharges.Instance.rocketcharge = 0f;
            WeaponCharges.Instance.naiMagnetCharge = 0f;
            WeaponCharges.Instance.naiZapperRecharge = 0f;
            WeaponCharges.Instance.rocketFreezeTime = 0f;
            WeaponCharges.Instance.rocketCannonballCharge = 0f;
            WeaponCharges.Instance.rocketNapalmFuel = 0f;
            WeaponCharges.Instance.raicharge = 0;

            // Default Core Eject
            // Default Pump Charge
            // Alt Pump Charge

            if (rev0 != null)
                rev0.pierceCharge = 0f;

            if (sho0 != null)
            {
                FieldInfo charging = AccessTools.Field(typeof(Shotgun), "charging");
                FieldInfo grenadeForce = AccessTools.Field(typeof(Shotgun), "grenadeForce");
                charging.SetValue(sho0, false);
                grenadeForce.SetValue(sho0, 0f);
            }

            if (sho1 != null)
                sho1.primaryCharge = 0;

            if (nai1 != null)
            {
                FieldInfo heatSink = AccessTools.Field(typeof(Nailgun), "heatSinkFill");
                FieldInfo heatSinkFill = AccessTools.Field(typeof(Nailgun), "heatSinks");
                heatSink.SetValue(nai1, 0f);
                heatSinkFill.SetValue(nai1, 0f);
            }
        }

        public void AltFires()
        {
            WeaponCharges.Instance.rev0charge = Mathf.Min(WeaponCharges.Instance.rev0charge + 40 * Time.deltaTime, 100f);
            WeaponCharges.Instance.rev1charge = Mathf.Min(WeaponCharges.Instance.rev1charge + 75 * Time.deltaTime, 400f);
            WeaponCharges.Instance.rev2charge = Mathf.Min(WeaponCharges.Instance.rev2charge + 50 * Time.deltaTime, 300f);
            WeaponCharges.Instance.shoAltNadeCharge = Mathf.Min(WeaponCharges.Instance.shoAltNadeCharge + 0.5f * Time.deltaTime, 1f);
            WeaponCharges.Instance.shoSawCharge = Mathf.Min(WeaponCharges.Instance.shoSawCharge + 0.5f * Time.deltaTime, 1f);
            //WeaponCharges.Instance.shoSawResetTimer += 40 * Time.deltaTime;
            WeaponCharges.Instance.naiHeatsinks = Mathf.Min(WeaponCharges.Instance.naiHeatsinks + 1f * Time.deltaTime, 2f);
            WeaponCharges.Instance.naiSawHeatsinks = Mathf.Min(WeaponCharges.Instance.naiSawHeatsinks + 0.5f * Time.deltaTime, 1f);
            WeaponCharges.Instance.naiMagnetCharge = Mathf.Min(WeaponCharges.Instance.naiMagnetCharge + 0.33f * Time.deltaTime, 3f);
            WeaponCharges.Instance.naiZapperRecharge = Mathf.Min(WeaponCharges.Instance.raicharge + 1.5f * Time.deltaTime, 5f);
            WeaponCharges.Instance.raicharge = Mathf.Min(WeaponCharges.Instance.raicharge + 1f * Time.deltaTime, 5f);
            WeaponCharges.Instance.rocketFreezeTime = Mathf.Min(WeaponCharges.Instance.rocketFreezeTime + 0.75f * Time.deltaTime, 5f);
            WeaponCharges.Instance.rocketCannonballCharge = Mathf.Min(WeaponCharges.Instance.rocketCannonballCharge + 0.5f * Time.deltaTime, 1f);
            WeaponCharges.Instance.rocketNapalmFuel = Mathf.Min(WeaponCharges.Instance.rocketNapalmFuel + 0.2f * Time.deltaTime, 1f);
            WeaponCharges.Instance.naiAmmo = Mathf.Min(WeaponCharges.Instance.naiAmmo + 10 * Time.deltaTime, 100f);
            WeaponCharges.Instance.naiSaws = Mathf.Min(WeaponCharges.Instance.naiSaws + 1f * Time.deltaTime, 10f);

            if (rev0 != null)
                rev0.pierceCharge = Mathf.Min(rev0.pierceCharge + 50f * Time.deltaTime, 100f);

            if (nai1 != null)
            { 
                FieldInfo heatSink = AccessTools.Field(typeof(Nailgun), "heatSinkFill");
                FieldInfo heatSinkFill = AccessTools.Field(typeof(Nailgun), "heatSinks");
                if (nailAlt)
                {
                    heatSink.SetValue(nai1, Mathf.Min((float)heatSink.GetValue(nai1) + 0.5f * Time.deltaTime, 1f));
                    heatSinkFill.SetValue(nai1, Mathf.Min((float)heatSinkFill.GetValue(nai1) + 0.5f * Time.deltaTime, 1f));
                }
                else
                {
                    heatSink.SetValue(nai1, Mathf.Min((float)heatSink.GetValue(nai1) + 0.5f * Time.deltaTime, 2f));
                    heatSinkFill.SetValue(nai1, Mathf.Min((float)heatSinkFill.GetValue(nai1) + 0.5f * Time.deltaTime, 2f));
                }
            }
        }
    }
}
