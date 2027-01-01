using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using PluginConfig;
using PluginConfig.API;
using PluginConfig.API.Decorators;
using PluginConfig.API.Fields;
using PluginConfig.API.Functionals;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using ULTRAKILL;
using Unity;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Experimental.Rendering;
using UnityEngine.SceneManagement;

namespace WeaponRandomizer;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.eternalUnion.pluginConfigurator")]
[HarmonyPatch]
public class Plugin : BaseUnityPlugin
{
    public static Plugin Instance { get; private set; }

    internal static new ManualLogSource Logger;
    public static PluginConfigurator config;

    public SceneHelper sceneHelper;
    public static int sceneNum;

    public static List<int> scenesWithWeapons = [1, 2, 3, 6, 9, 11, 19, 22, 27];
    public static List<string> weapons;

    public static List<string> canBreakGlass = ["rai0", "rai1", "rai2", "sho0", "sho1", "rev0", "rev1", "rev2", "rock0", "rock1", "rock2", "arm1"];
    public static List<string> canBreakBoulders = ["rai0", "rai1", "rai2", "sho0", "sho1", "rock0", "rock1", "rock2", "arm1", "nai1"];

    public static List<string> shopsToShuffle = ["rev0", "rev1", "rev2", "sho0", "sho1", "sho2", "nai0", "nai1", "nai2", "rai0", "rai1", "rai2", "rock0", "rock1", "rock2",];

    public static string replaceRev;
    public static string replaceSho;
    public static string replaceNai;
    public static string replaceRai;
    public static string replaceRock;
    public static string replaceAltRev;
    public static string replaceAltSho;
    public static string replaceAltNai;
    public static string replaceArm0;
    public static string replaceArm1;
    public static string replaceArm2;

    public static List<string> staticVariants;

    public static ConfigPanel weaponRandomizerPanel;
    public static ConfigPanel simpleRandomizerPanel;
    public static ConfigPanel secretEffectsPanel;

    public static ConfigHeader gearHeader;
    public static ConfigHeader shopHeader;
    public static ConfigHeader miscHeader;

    public static ConfigHeader secretHeader;
    public static ConfigHeader possibleHeader;
    public static ConfigHeader effectHeader;
    public static ConfigHeader posEffectHeader;
    public static ConfigHeader negEffectHeader;

    public static ConfigHeader seedHeader;
    public static ConfigHeader seedHeader2;

    public static ConfigHeader resetHeader;

    public static BoolField startWithFeedbacker;
    public static BoolField startWithPiercer;
    public static BoolField reduntantRandomization;

    public static IntField blueRevolverCost;
    public static IntField blueShotgunCost;
    public static IntField blueNailgunCost;
    public static IntField blueRailcannonCost;
    public static IntField blueRocketCost;

    public static BoolField shuffleArms;
    public static BoolField shuffleGuns;
    public static BoolField shuffleVariants;
    public static BoolField shuffleAlts;
    public static BoolField shuffleShop;
    public static BoolField defaultsBeforeAlts;
    public static BoolField allowPurchaseOfPickUps;

    public static BoolField secretsApplyRandomEffects;
    public static FloatField secretEffectDuration;
    public static FloatSliderField secretEffectChance;
    public static BoolField secretsApplyPositiveEffects;
    public static BoolField secretsApplyNegativeEffects;

    public static BoolField dualWieldEffect;
    public static BoolField overhealEffect;
    public static BoolField infightingEffect;
    public static BoolField bonusPayEffect;
    public static BoolField highStaminaEffect;
    public static BoolField quickCooldownEffect;
    public static BoolField radianceEffect;
    public static BoolField hardDamageEffect;
    public static BoolField sandifyEffect;
    public static BoolField payCutEffect;
    public static BoolField noStaminaEffect;
    public static BoolField noAltFireEffect;

    public static BoolField dualWieldsCanHaveEffects;
    public static BoolField overhealsCanHaveEffects;
    public static FloatSliderField secretRadianceTier;
    public static BoolField secretRadianceBuffDamage;
    public static FloatSliderField secretHardDamageAmount;
    public static FloatSliderField secretPercentToSand;
    public static BoolField secretSandWearsOff;
    public static FloatSliderField secretPointsAmount;

    public static BoolField weaponRandomizer;
    public static BoolField simpleRandomizer;
    public static IntField seed;
    public static ButtonField randomizeSeed;
    public static ButtonField randomize;
    public static ButtonField resetBtn;

    public static bool canActivateAltNaiEntrance = false;
    public static bool randomizedWhiplash = false;

    public static List<string> effectsToRandomize = [];
    public static List<string> positiveEffects = [];
    public static List<string> negativeEffects = [];

    public static List<string> gear = ["rev0", "rev1", "rev2", "sho0", "sho1", "sho2", "nai0", "nai1", "nai2", "rai0", "rai1", "rai2", "rock0", "rock1", "rock2"];
    public static List<string> gearInThisScene = [];

    public static ConfigHeader configHeader;
    public static FloatSliderField minWeapons;
    public static FloatSliderField maxWeapons;
    public static BoolField includeArms;
    public static BoolField includeAlts;
    public static BoolField noAltsWithoutDefaults;

    public static GameObject equipArm0;

    private void Awake()
    {
        Instance = this;
        this.gameObject.AddComponent<PlayerBuffsHandler>();

        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

        var harmony = new Harmony("weaponrandomizer");
        harmony.PatchAll();

        InitConfig();

        SceneManager.sceneLoaded += OnSceneLoaded;

        RandomizeGame();

        Logger.LogInfo($"startWithFeedbacker = {startWithFeedbacker.value}");
        Logger.LogInfo($"startWithPiercer = {startWithPiercer.value}");
        Logger.LogInfo($"reduntantRandomization = {reduntantRandomization.value}");
        Logger.LogInfo($"blueRevolverCost = {blueRevolverCost.value}");
        Logger.LogInfo($"blueShotgunCost = {blueShotgunCost.value}");
        Logger.LogInfo($"blueNailgunCost = {blueNailgunCost.value}");
        Logger.LogInfo($"blueRailcannonCost = {blueRailcannonCost.value}");
        Logger.LogInfo($"blueRocketCost = {blueRocketCost.value}");
        Logger.LogInfo($"shuffleArms = {shuffleArms.value}");
        Logger.LogInfo($"shuffleGuns = {shuffleGuns.value}");
        Logger.LogInfo($"shuffleVariants = {shuffleVariants.value}");
        Logger.LogInfo($"shuffleAlts = {shuffleAlts.value}");
        Logger.LogInfo($"shuffleShop = {shuffleShop.value}");
        Logger.LogInfo($"defaultsBeforeAlts = {defaultsBeforeAlts.value}");
        Logger.LogInfo($"secretsApplyRandomEffects = {secretsApplyRandomEffects.value}");
        Logger.LogInfo($"secretEffectDuration = {secretEffectDuration.value}");
        Logger.LogInfo($"secretsApplyPositiveEffects = {secretsApplyPositiveEffects.value}");
        Logger.LogInfo($"secretsApplyNegativeEffects = {secretsApplyNegativeEffects.value}");
    }

    public static void InitConfig()
    {
        config = PluginConfigurator.Create("ULTRARANDOMIZER", MyPluginInfo.PLUGIN_GUID);

        weaponRandomizerPanel = new ConfigPanel(config.rootPanel, "Weapon Randomizer Settings", "weaponRandomizerPanel");;

        simpleRandomizerPanel = new ConfigPanel(config.rootPanel, "Simple Randomizer Settings", "secretEffectsPanel");

        secretEffectsPanel = new ConfigPanel(config.rootPanel, "Secret Effects Settings", "secretEffectsPanel");

        gearHeader = new ConfigHeader(weaponRandomizerPanel, "Gear Settings");

        startWithFeedbacker = new BoolField(weaponRandomizerPanel, "Start With Feedbacker", "startWithFeedbacker", true);
        startWithPiercer = new BoolField(weaponRandomizerPanel, "Start With Piercer", "startWithPiercer", false);
        shuffleArms = new BoolField(weaponRandomizerPanel, "Shuffle Arms", "shuffleArms", true);
        shuffleGuns = new BoolField(weaponRandomizerPanel, "Shuffle Guns", "shuffleGuns", true);
        shuffleVariants = new BoolField(weaponRandomizerPanel, "Shuffle Variants", "shuffleVariants", true);
        shuffleAlts = new BoolField(weaponRandomizerPanel, "Shuffle Alts", "shuffleAlts", false);
        shuffleShop = new BoolField(weaponRandomizerPanel, "Shuffle Shop", "shuffleShop", false);

        shopHeader = new ConfigHeader(weaponRandomizerPanel, "Shop Settings");

        blueRevolverCost = new IntField(weaponRandomizerPanel, "Blue Revolver Cost", "blueRevolverCost", 2500);
        blueShotgunCost = new IntField(weaponRandomizerPanel, "Blue Shotgun Cost", "blueShotgunCost", 7500);
        blueNailgunCost = new IntField(weaponRandomizerPanel, "Blue Nailgun Cost", "blueNailgunCost", 15000);
        blueRailcannonCost = new IntField(weaponRandomizerPanel, "Blue Railcannon Cost", "blueRailcannonCost", 100000);
        blueRocketCost = new IntField(weaponRandomizerPanel, "Blue Rocket Cost", "blueRocketCost", 75000);
        allowPurchaseOfPickUps = new BoolField(weaponRandomizerPanel, "Allow Purchase of Pickups", "allowPurchaseOfPickUps", false);

        miscHeader = new ConfigHeader(weaponRandomizerPanel, "Misc Settings");

        defaultsBeforeAlts = new BoolField(weaponRandomizerPanel, "Defaults Before Alts", "defaultsBeforeAlts", false);
        reduntantRandomization = new BoolField(weaponRandomizerPanel, "Redundant Randomization", "reduntantRandomization", false);

        // Simple Randomizer

        configHeader = new ConfigHeader(simpleRandomizerPanel, "General Settings");
        minWeapons = new FloatSliderField(simpleRandomizerPanel, "Minimum Weapons", "min_weap", new System.Tuple<float, float>(0f, 20f), 5f, 0);
        maxWeapons = new FloatSliderField(simpleRandomizerPanel, "Maximum Weapons","max_weap", new System.Tuple<float, float>(0f, 20f), 20f, 0);
        includeArms = new BoolField(simpleRandomizerPanel, "Include Arms", "incl_arms", true);
        includeAlts = new BoolField(simpleRandomizerPanel, "Include Alts", "incl_alts", true);
        noAltsWithoutDefaults = new BoolField(simpleRandomizerPanel, "No Alts Without Defaults", "no_alts", true);

        //Simple Randomizer

        secretHeader = new ConfigHeader(secretEffectsPanel, "Secret Settings");

        secretsApplyRandomEffects = new BoolField(secretEffectsPanel, "Secrets Apply Random Effects", "secretsApplyRandomEffects", true);
        secretEffectDuration = new FloatField(secretEffectsPanel, "Secret Effect Duration", "secretEffectDuration", 15f);
        secretEffectChance = new FloatSliderField(secretEffectsPanel, "Secret Effect Chance", "secretEffectChance", new Tuple<float, float>(0f, 100f), 50f, 0);
        secretsApplyPositiveEffects = new BoolField(secretEffectsPanel, "Secrets Apply Positive Effects", "secretsApplyPositiveEffects", true);
        secretsApplyNegativeEffects = new BoolField(secretEffectsPanel, "Secrets Apply Negative Effects", "secretsApplyNegativeEffects", true);
        dualWieldsCanHaveEffects = new BoolField(secretEffectsPanel, "Dual Wields Can Have Effects", "dualWieldsCanHaveEffects", false);
        overhealsCanHaveEffects = new BoolField(secretEffectsPanel, "Overheals Can Have Effects", "overhealsCanHaveEffects", false);

        possibleHeader = new ConfigHeader(secretEffectsPanel, "Possible Effects");
        posEffectHeader = new ConfigHeader(secretEffectsPanel, "Positive Effects", 16);

        dualWieldEffect = new BoolField(secretEffectsPanel, "Dual Wield Effect", "dualWieldEffect", true);
        overhealEffect = new BoolField(secretEffectsPanel, "Overheal Effect", "overhealEffect", true);
        infightingEffect = new BoolField(secretEffectsPanel, "Infighting Effect", "infightingEffect", true);
        bonusPayEffect = new BoolField(secretEffectsPanel, "Bonus Pay Effect", "bonusPayEffect", true);
        highStaminaEffect = new BoolField(secretEffectsPanel, "High Stamina Effect", "highStaminaEffect", true);
        quickCooldownEffect = new BoolField(secretEffectsPanel, "Quick Cooldown Effect", "quickCooldownEffect", true);

        negEffectHeader = new ConfigHeader(secretEffectsPanel, "Negative Effects", 16);

        radianceEffect = new BoolField(secretEffectsPanel, "Radiance Effect", "radianceEffect", true);
        hardDamageEffect = new BoolField(secretEffectsPanel, "Hard Damage Effect", "hardDamageEffect", true);
        sandifyEffect = new BoolField(secretEffectsPanel, "Sandify Effect", "sandifyEffect", true);
        payCutEffect = new BoolField(secretEffectsPanel, "Pay Cut Effect", "payCutEffect", true);
        noStaminaEffect = new BoolField(secretEffectsPanel, "No Stamina Effect", "noStaminaEffect", true);
        noAltFireEffect = new BoolField(secretEffectsPanel, "No Alternate Fire Effect", "noAltFireEffect", true);

        effectHeader = new ConfigHeader(secretEffectsPanel, "Effect Settings");

        secretRadianceTier = new FloatSliderField(secretEffectsPanel, "Secret Radiance Tier", "secretRadianceTier", new Tuple<float, float>(0f, 10f), 2f, 0);
        secretRadianceBuffDamage = new BoolField(secretEffectsPanel, "Secret Radiance Buff Damage", "secretRadianceBuffDamage", false);
        secretHardDamageAmount = new FloatSliderField(secretEffectsPanel, "Secret Hard Damage Amount", "secretHardDamageAmount", new Tuple<float, float>(0f, 99f), 75f, 0);
        secretPercentToSand = new FloatSliderField(secretEffectsPanel, "Secret Percent To Sand", "secretPercentToSand", new Tuple<float, float>(0f, 100f), 20f, 0);
        secretSandWearsOff = new BoolField(secretEffectsPanel, "Secret Sand Wears Off", "secretSandWearsOff", false);
        secretPointsAmount = new FloatSliderField(secretEffectsPanel, "Secret Points Amount", "secretPointsAmount", new Tuple<float, float>(0f, 100000f), 10000f, 0);

        seedHeader = new ConfigHeader(config.rootPanel, "Game Settings");

        weaponRandomizer = new BoolField(config.rootPanel, "Use Weapon Randomizer", "weap_rand", true);
        simpleRandomizer = new BoolField(config.rootPanel, "Use Simple Randomizer", "simple_rand", false);

        seedHeader2 = new ConfigHeader(config.rootPanel, "(Seed only takes effect on Weapon Randomizer)", 16);

        seed = new IntField(config.rootPanel, "Set Seed", "seed", 0);
        randomizeSeed = new ButtonField(config.rootPanel, "Randomize Seed", "randomize_seed");
        randomize = new ButtonField(config.rootPanel, "Randomize Game", "randomize");

        resetHeader = new ConfigHeader(config.rootPanel, "Reset Config");
        resetBtn = new ButtonField(config.rootPanel, "Reset", "reset");

        randomizeSeed.onClick += () =>
        {
            seed.value = UnityEngine.Random.Range(0, 2147483647);
        };

        randomize.onClick += () =>
        {
            RandomizeGame();
        };

        weaponRandomizer.onValueChange += (e) =>
        {
            simpleRandomizer.value = !e.value;
        };

        simpleRandomizer.onValueChange += (e) =>
        {
            weaponRandomizer.value = !e.value;
        };

        minWeapons.onValueChange += (e) =>
        {
            if (e.newValue > maxWeapons.value)
                maxWeapons.value = e.newValue;
        };

        maxWeapons.onValueChange += (e) =>
        {
            if (e.newValue < minWeapons.value)
                minWeapons.value = e.newValue;
        };

        resetBtn.onClick += () =>
        {
            ResetConfig();
        };

    }

    public static void ResetConfig() 
    {
        startWithFeedbacker.value = startWithFeedbacker.defaultValue;
        startWithPiercer.value = startWithPiercer.defaultValue;
        shuffleArms.value = shuffleArms.defaultValue;
        shuffleGuns.value = shuffleGuns.defaultValue;
        shuffleVariants.value = shuffleVariants.defaultValue;
        shuffleAlts.value = shuffleAlts.defaultValue;
        shuffleShop.value = shuffleShop.defaultValue;
        blueRevolverCost.value = blueRevolverCost.defaultValue;
        blueShotgunCost.value = blueShotgunCost.defaultValue;
        blueNailgunCost.value = blueNailgunCost.defaultValue;
        blueRailcannonCost.value = blueRailcannonCost.defaultValue;
        blueRocketCost.value = blueRocketCost.defaultValue;
        allowPurchaseOfPickUps.value = allowPurchaseOfPickUps.defaultValue;
        defaultsBeforeAlts.value = defaultsBeforeAlts.defaultValue;
        reduntantRandomization.value = reduntantRandomization.defaultValue;

        // Simple Randomizer

        minWeapons.value = minWeapons.defaultValue;
        maxWeapons.value = maxWeapons.defaultValue;
        includeArms.value = includeArms.defaultValue;
        includeAlts.value = includeAlts.defaultValue;
        noAltsWithoutDefaults.value = noAltsWithoutDefaults.defaultValue;

        //Simple Randomizer

        secretsApplyRandomEffects.value = secretsApplyRandomEffects.defaultValue;
        secretEffectDuration.value = secretEffectDuration.defaultValue;
        secretEffectDuration.value = secretEffectDuration.defaultValue;
        secretsApplyPositiveEffects.value = secretsApplyPositiveEffects.defaultValue;
        secretsApplyNegativeEffects.value = secretsApplyNegativeEffects.defaultValue;
        dualWieldsCanHaveEffects.value = dualWieldsCanHaveEffects.defaultValue;
        overhealsCanHaveEffects.value = overhealsCanHaveEffects.defaultValue;
        dualWieldEffect.value = dualWieldEffect.defaultValue;
        overhealEffect.value = overhealEffect.defaultValue;
        bonusPayEffect.value = bonusPayEffect.defaultValue;
        highStaminaEffect.value = highStaminaEffect.defaultValue;
        quickCooldownEffect.value = quickCooldownEffect.defaultValue;
        radianceEffect.value = radianceEffect.defaultValue;
        hardDamageEffect.value = hardDamageEffect.defaultValue;
        sandifyEffect.value = sandifyEffect.defaultValue;
        payCutEffect.value = payCutEffect.defaultValue;
        noStaminaEffect.value = noStaminaEffect.defaultValue;
        noAltFireEffect.value = noAltFireEffect.defaultValue;
        secretRadianceTier.value = secretRadianceTier.defaultValue;
        secretRadianceBuffDamage.value = secretRadianceBuffDamage.defaultValue;
        secretHardDamageAmount.value = secretHardDamageAmount.defaultValue;
        secretPercentToSand.value = secretPercentToSand.defaultValue;
        secretSandWearsOff.value = secretSandWearsOff.defaultValue;
        secretPointsAmount.value = secretPointsAmount.defaultValue;
        seed.value = seed.defaultValue;
    }

    public static void RandomizeGame()
    {
        Logger.LogInfo($"Seed: {seed.value}");

        UnityEngine.Random.State savedState = UnityEngine.Random.state;

        UnityEngine.Random.InitState(seed.value);

        if (!startWithFeedbacker.value)
        { 
            PlayerPrefs.SetInt("weapon.arm0", 0);
            PlayerPrefs.SetInt("hasArm0", 0);
            Logger.LogInfo($"hasFeedbacker: {PlayerPrefs.GetInt("weapon.arm0")}");
        }

        BuildLists();
        BuildRandomPlaythrough();

        UnityEngine.Random.state = savedState;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayerBuffsHandler.Instance.buffsToAdd = [];

        sceneHelper = FindFirstObjectByType<SceneHelper>();

        if (sceneHelper != null)
        {
            sceneHelper = FindFirstObjectByType<SceneHelper>();
            PropertyInfo sceneProp = AccessTools.Property(typeof(SceneHelper), "CurrentLevelNumber");
            try { sceneNum = (int)sceneProp.GetValue(sceneHelper); }
            catch { Logger.LogInfo($"Unable to load scene."); return; }
            Logger.LogInfo($"Scene number: {sceneNum}");

            if (weaponRandomizer.value)
            {
                if (sceneNum == 1 && !startWithFeedbacker.value)
                {

                    SetWeapons(replaceArm0, 1);
                    PlayerPrefs.SetInt("weapon.arm0", 0);
                    PlayerPrefs.SetInt("hasArm0", 0);
                    Logger.LogInfo($"hasFeedbacker: {PlayerPrefs.GetInt("weapon.arm0")}");
                }


                if (scenesWithWeapons.Contains(sceneNum) || sceneNum == 7)
                {
                    Logger.LogInfo($"Scene number: {sceneNum} contains a weapon pickup.");

                    WeaponPickUp[] w = FindObjectsByType<WeaponPickUp>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                    AltPickUp[] a = FindObjectsByType<AltPickUp>(FindObjectsInactive.Include, FindObjectsSortMode.None);

                    if (sceneNum == 1 && !startWithFeedbacker.value)
                    {
                        PrefsManager.Instance.SetInt("weapon.arm0", 0);
                        PlayerPrefs.SetInt("hasArm0", 0);
                        FistControl.Instance.ArmChange(0);
                        FistControl.Instance.ForceArm(0, false);
                        FistControl.Instance.ResetFists();
                        FistControl.Instance.NoFist();
                        Logger.LogInfo($"hasFeedbacker: {PlayerPrefs.GetInt("weapon.arm0")}");

                        WeaponPickUp fistReplacement = w[0].gameObject.AddComponent<WeaponPickUp>();

                        Logger.LogInfo($"WeaponPickUp {fistReplacement} found.");

                        string str = replaceArm0;
                        bool arm = false;

                        if (str.StartsWith("arm"))
                            arm = true;

                        fistReplacement.arm = arm;
                        fistReplacement.pPref = str;

                        w.AddItem<WeaponPickUp>(fistReplacement);

                        Logger.LogInfo($"WeaponPickUp.pPref was randomized to {GetWeaponName(str)}");
                    }

                    if (sceneNum == 7)
                    {
                        w[0].gameObject.SetActive(false);
                    }
                    else
                    {
                        if (sceneNum > 0)
                            SetRandomizedWeaponPickUps(w, a);
                    }
                }
                else
                {
                    Logger.LogInfo("Unable to gather scene data.");
                }
            }
        }
        else
        {
            Logger.LogInfo("Unable to gather scene data.");
        }

        if (weaponRandomizer.value)
        {
            if (FindFirstObjectByType<VariationInfo>(FindObjectsInactive.Include) != null)
            {
                VariationInfo[] vI = FindObjectsByType<VariationInfo>(FindObjectsInactive.Include, FindObjectsSortMode.None);

                foreach (VariationInfo v in vI)
                {
                    switch (v.weaponName)
                    {
                        case "rev0":
                            v.cost = blueRevolverCost.value;
                            break;
                        case "sho0":
                            v.cost = blueShotgunCost.value;
                            break;
                        case "nai0":
                            v.cost = blueNailgunCost.value;
                            break;
                        case "rai0":
                            v.cost = blueRailcannonCost.value;
                            break;
                        case "rock0":
                            v.cost = blueRocketCost.value;
                            break;
                        case "arm0":
                            equipArm0 = v.transform.GetChild(v.transform.childCount - 1).gameObject;
                            v.alreadyOwned = false;
                            v.cost = -100;
                            if (!startWithFeedbacker.value && PlayerPrefs.GetInt("hasArm0") == 0)
                                equipArm0.SetActive(false);
                            Logger.LogInfo($"equipArm0 = {equipArm0}");
                            break;
                    }

                    if (shuffleVariants.value)
                    {
                        foreach (string s in staticVariants)
                        {
                            if (s == v.weaponName)
                            {
                                v.cost = -100;
                            }
                        }
                    }
                }
            }

            if (shuffleShop.value)
            {
                ShopGearChecker[] shopGearCheckers = FindObjectsByType<ShopGearChecker>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                List<GameObject> shops = new List<GameObject>();

                foreach (ShopGearChecker s in shopGearCheckers)
                {
                    shops.Add(s.gameObject);
                }

                foreach (GameObject shop in shops)
                {
                    Logger.LogInfo($"Shop: {shop}");

                    foreach (string s in shopsToShuffle)
                    {
                        GameObject varPanel = GetVariationPanelByName(s, shop);
                        GameObject varInfo = GetVariationInfoByName(s, shop);

                        SetVariationPanelByIndex(varPanel, shop, shopsToShuffle.IndexOf(s));
                        SetVariationInfoByIndex(varInfo, shop, shopsToShuffle.IndexOf(s));
                    }

                    Transform info = null;
                    info = FindDeepChild(shop.transform.Find("Revolver Window"), "Info and Color Panel");
                    info.transform.SetAsLastSibling();
                    info = FindDeepChild(shop.transform.Find("Shotgun Window"), "Info and Color Panel");
                    info.transform.SetAsLastSibling();
                    info = FindDeepChild(shop.transform.Find("Nailgun Window"), "Info and Color Panel");
                    info.transform.SetAsLastSibling();
                    info = FindDeepChild(shop.transform.Find("Railcannon Window"), "Info and Color Panel");
                    info.transform.SetAsLastSibling();
                    info = FindDeepChild(shop.transform.Find("Rocket Launcher Window"), "Info and Color Panel");
                    info.transform.SetAsLastSibling();
                }
            }
        }

        if (secretsApplyRandomEffects.value)
        {
            Bonus[] b = FindObjectsByType<Bonus>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            positiveEffects.Clear();
            negativeEffects.Clear();
            effectsToRandomize.Clear();

            if (dualWieldEffect.value)
                positiveEffects.Add("dual wield");

            if (overhealEffect.value)
                positiveEffects.Add("overheal");

            if (infightingEffect.value)
                positiveEffects.Add("infighting");

            if (bonusPayEffect.value)
                positiveEffects.Add("bonus pay");

            if (highStaminaEffect.value)
                positiveEffects.Add("high stamina");

            if (quickCooldownEffect.value)
                positiveEffects.Add("quick cooldown");

            if (radianceEffect.value)
                negativeEffects.Add("radiance");

            if (hardDamageEffect.value)
                negativeEffects.Add("hard damage");

            if (sandifyEffect.value)
                negativeEffects.Add("sandify");

            if (payCutEffect.value)
                negativeEffects.Add("pay cut");

            if (noStaminaEffect.value)
                negativeEffects.Add("no stamina");

            if (noAltFireEffect.value)
                negativeEffects.Add("no alternate fire");

            if (secretsApplyPositiveEffects.value)
                foreach (string s in positiveEffects)
                {
                    effectsToRandomize.Add(s);
                }

            if (secretsApplyNegativeEffects.value)
                foreach (string s in negativeEffects)
                {
                    effectsToRandomize.Add(s);
                }

            foreach(string s in effectsToRandomize)
            {
                Logger.LogInfo($"effectsToRandomize = {s}");
            }
        }

        gearInThisScene.Clear();

        if (simpleRandomizer.value)
            SetupScene();
    }

    private void SetupScene()
    {
        gear = ["rev0", "rev1", "rev2", "sho0", "sho1", "sho2", "nai0", "nai1", "nai2", "rai0", "rai1", "rai2", "rock0", "rock1", "rock2"];

        if (includeArms.value)
        {
            gear.Add("arm0");
            gear.Add("arm1");
            gear.Add("arm2");
        }

        if (includeAlts.value && !noAltsWithoutDefaults.value)
        {
            gear.Add("revalt");
            gear.Add("shoalt");
            gear.Add("naialt");
        }

        RandomizeWeapons();
        SetWeaponCost();

        foreach (string s in gearInThisScene)
        {
            Logger.LogInfo($"gearInThisScene = {s}");
        }
    }

    private void SetWeaponCost()
    {
        if (FindFirstObjectByType<VariationInfo>(FindObjectsInactive.Include) != null)
        {
            VariationInfo[] vI = FindObjectsByType<VariationInfo>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (VariationInfo v in vI)
            {
                Logger.LogInfo($"{v.weaponName}");
                v.alreadyOwned = false;
                v.cost = -100;
            }
        }
    }

    private void RandomizeWeapons()
    {
        int weapons = (int)UnityEngine.Random.Range(minWeapons.value, maxWeapons.value);

        for (int i = weapons; i > 0; i--)
        {
            SetWeapons(gear[UnityEngine.Random.Range(0, gear.Count)], 1);
        }

        for (int i = gear.Count - 1; i >= 0; i--)
        {
            SetWeapons(gear[i], 0);

            if (i == 0)
                break;
        }

        Logger.LogInfo($"weapons = {weapons}");

        Logger.LogInfo($"minWeapons.value = {minWeapons.value}");
        Logger.LogInfo($"maxWeapons.value = {maxWeapons.value}");

        Logger.LogInfo($"gearInThisScene = {gearInThisScene.Count}");

        if (!includeAlts.value)
        {
            SetWeapons("revalt", 1);
            SetWeapons("shoalt", 1);
            SetWeapons("naialt", 1);
        }

        if (!includeArms.value)
        {
            SetWeapons("arm0", 1);
            SetWeapons("arm1", 1);
            SetWeapons("arm2", 1);
        }
    }

    private void SetWeapons(string pPref, int set)
    {
        PrefsManager.Instance.SetInt("weapon." + pPref, set);

        if (simpleRandomizer.value)
        { 
            if (includeAlts.value && noAltsWithoutDefaults.value && set == 1)
            {
                if (pPref.StartsWith("rev") && pPref != "revalt" && !gear.Contains("revalt") && !gearInThisScene.Contains("revalt"))
                    gear.Add("revalt");
                if (pPref.StartsWith("sho") && pPref != "shoalt" && !gear.Contains("shoalt") && !gearInThisScene.Contains("shoalt"))
                    gear.Add("shoalt");
                if (pPref.StartsWith("nai") && pPref != "naialt" && !gear.Contains("naialt") && !gearInThisScene.Contains("naialt"))
                    gear.Add("naialt");
            }

            if (set == 1)
                gearInThisScene.Add(pPref);

            gear.Remove(pPref);
        }
    }

    [HarmonyPatch(typeof(Bonus), "Start")]
    public static class BonusPatch
    {
        static void Postfix(Bonus __instance)
        {
            if (effectsToRandomize.Count == 0)
                return;

            if (__instance.superCharge && !overhealsCanHaveEffects.value)
            {
                Logger.LogInfo($"Failed to randomize (overhealsCanHaveEffects = false)");
                return;
            }

            if (__instance.gameObject.GetComponent<DualWieldPickup>() != null && !dualWieldsCanHaveEffects.value)
            {
                Logger.LogInfo($"Failed to randomize (dualWieldsCanHaveEffects = false)");
                return;
            }

            Logger.LogInfo($"Found secret to randomize: {__instance}");

            if (UnityEngine.Random.Range(0f, 100f) > secretEffectChance.value)
            {
                Logger.LogInfo($"Failed to randomize (chance)");
                return;
            }

            List<string> possibleEffects = effectsToRandomize.ToList<string>();
            if (!reduntantRandomization.value)
            {
                if (__instance.gameObject.GetComponent<DualWieldPickup>() != null)
                {
                    possibleEffects.Remove("dualWield");
                }

                if (__instance.superCharge)
                {
                    possibleEffects.Remove("overheal");
                }
            }

            string effect = effectsToRandomize[UnityEngine.Random.Range(0, effectsToRandomize.Count)];

            Logger.LogInfo($"{__instance} was randomized to {effect}");
            
            switch (effect)
            {
                case "dual wield":
                    DualWieldPickup pickup = __instance.gameObject.AddComponent<DualWieldPickup>();
                    pickup.pickUpEffect = new();
                    pickup.juiceAmount = secretEffectDuration.value;
                    break;
                case "overheal":
                    __instance.superCharge = true;
                    break;
            }

            AddBuff buff = __instance.gameObject.AddComponent<AddBuff>();
            buff.effect = effect;
        }
    }

    public static void SetVariationInfoByIndex(GameObject varPanel, GameObject shop, int toIndex)
    {
        switch (toIndex)
        {
            case 0:
                varPanel.transform.parent = shop.transform.Find("Revolver Window");
                break;
            case 1:
                varPanel.transform.parent = shop.transform.Find("Revolver Window");
                break;

            case 2:
                varPanel.transform.parent = shop.transform.Find("Shotgun Window");
                break;
            case 3:
                varPanel.transform.parent = shop.transform.Find("Shotgun Window");
                break;

            case 4:
                varPanel.transform.parent = shop.transform.Find("Nailgun Window");
                break;
            case 5:
                varPanel.transform.parent = shop.transform.Find("Nailgun Window");
                break;

            case 6:
                varPanel.transform.parent = shop.transform.Find("Railcannon Window");
                break;
            case 7:
                varPanel.transform.parent = shop.transform.Find("Railcannon Window");
                break;

            case 8:
                varPanel.transform.parent = shop.transform.Find("Rocket Launcher Window");
                break;
            case 9:
                varPanel.transform.parent = shop.transform.Find("Rocket Launcher Window");
                break;
        }

        varPanel.transform.SetAsLastSibling();
    }

    public static void SetVariationPanelByIndex(GameObject varPanel, GameObject shop, int toIndex)
    {
        switch (toIndex)
        {
            case 0:
                varPanel.transform.parent = FindDeepChild(shop.transform.Find("Revolver Window"), "Variations");
                break;
            case 1:
                varPanel.transform.parent = FindDeepChild(shop.transform.Find("Revolver Window"), "Variations");
                break;

            case 2:
                varPanel.transform.parent = FindDeepChild(shop.transform.Find("Shotgun Window"), "Variations");
                break;
            case 3:
                varPanel.transform.parent = FindDeepChild(shop.transform.Find("Shotgun Window"), "Variations");
                break;

            case 4:
                varPanel.transform.parent = FindDeepChild(shop.transform.Find("Nailgun Window"), "Variations");
                break;
            case 5:
                varPanel.transform.parent = FindDeepChild(shop.transform.Find("Nailgun Window"), "Variations");
                break;

            case 6:
                varPanel.transform.parent = FindDeepChild(shop.transform.Find("Railcannon Window"), "Variations");
                break;
            case 7:
                varPanel.transform.parent = FindDeepChild(shop.transform.Find("Railcannon Window"), "Variations");
                break;

            case 8:
                varPanel.transform.parent = FindDeepChild(shop.transform.Find("Rocket Launcher Window"), "Variations");
                break;
            case 9:
                varPanel.transform.parent = FindDeepChild(shop.transform.Find("Rocket Launcher Window"), "Variations");
                break;
        }
    }

    public static GameObject GetVariationInfoByName(string pPref, GameObject shop)
    {
        string s = pPref.Remove(pPref.Length - 1);
        int index = (int)char.GetNumericValue(pPref[pPref.Length - 1]);

        if (pPref == "rev1")
            index = 2;
        if (pPref == "rev2")
            index = 1;

        GameObject gunWindow = null;

        switch (s)
        {
            case "rev":
                gunWindow = shop.transform.Find("Revolver Window").gameObject;
                break;
            case "sho":
                gunWindow = shop.transform.Find("Shotgun Window").gameObject;
                break;
            case "nai":
                gunWindow = shop.transform.Find("Nailgun Window").gameObject;
                break;
            case "rai":
                gunWindow = shop.transform.Find("Railcannon Window").gameObject;
                break;
            case "rock":
                gunWindow = shop.transform.Find("Rocket Launcher Window").gameObject;
                break;
        }

        GameObject variationInfo = null;

        switch (index)
        {
            case 0:
                variationInfo = gunWindow.transform.Find("Variation Info (Blue)").gameObject;
                break;
            case 1:
                variationInfo = gunWindow.transform.Find("Variation Info (Green)").gameObject;
                break;
            case 2:
                variationInfo = gunWindow.transform.Find("Variation Info (Red)").gameObject;
                break;
        }

        return variationInfo;
    }

    public static GameObject GetVariationPanelByName(string pPref, GameObject shop)
    {
        string s = pPref.Remove(pPref.Length - 1);
        int index = (int)char.GetNumericValue(pPref[pPref.Length - 1]);

        if (pPref == "rev1")
            index = 2;
        if (pPref == "rev2")
            index = 1;

        GameObject gunWindow = null;

        switch (s)
        {
            case "rev":
                gunWindow = shop.transform.Find("Revolver Window").gameObject;
                break;
            case "sho":
                gunWindow = shop.transform.Find("Shotgun Window").gameObject;
                break;
            case "nai":
                gunWindow = shop.transform.Find("Nailgun Window").gameObject;
                break;
            case "rai":
                gunWindow = shop.transform.Find("Railcannon Window").gameObject;
                break;
            case "rock":
                gunWindow = shop.transform.Find("Rocket Launcher Window").gameObject;
                break;
        }

        GameObject variationPanel = null;

        switch (index)
        {
            case 0:
                variationPanel = FindDeepChild(gunWindow.transform, "Variation Panel (Blue)").gameObject;
                break;
            case 1:
                variationPanel = FindDeepChild(gunWindow.transform, "Variation Panel (Green)").gameObject;
                break;
            case 2:
                variationPanel = FindDeepChild(gunWindow.transform, "Variation Panel (Red)").gameObject;
                break;
        }

        variationPanel.name = pPref;

        return variationPanel;
    }

    public static Transform FindDeepChild(Transform parent, string targetName)
    {
        foreach (Transform child in parent)
        {
            if (child.gameObject.name == targetName)
                return child;

            Transform result = FindDeepChild(child, targetName);
            if (result != null)
                return result;
        }
        return null;
    }

    public static void BuildLists()
    {
        weapons = new List<string>();
        weapons.Clear();

        staticVariants = new List<string>();
        staticVariants.Clear();

        if (shuffleGuns.value)
        {
            if (!startWithPiercer.value)
                weapons.Add("rev0");
            weapons.Add("sho0");
            weapons.Add("nai0");
            weapons.Add("rai0");
            weapons.Add("rock0");
        }
        else
        {
            replaceRev = "rev0";
            replaceSho = "sho0";
            replaceNai = "nai0";
            replaceRai = "rai0";
            replaceRock = "rock0";
        }

        if (shuffleArms.value)
        {
            if (!startWithFeedbacker.value) 
            {
                weapons.Add("arm0");
            }
            else
            {
                canBreakBoulders.Add("sho2");
                canBreakGlass.Add("sho2");
            }
            weapons.Add("arm1");
            weapons.Add("arm2");
        }
        else
        {
            replaceArm0 = "arm0";
            replaceArm1 = "arm1";
            replaceArm2 = "arm2";
        }

        if (shuffleAlts.value && !defaultsBeforeAlts.value)
        {
            weapons.Add("revalt");
            weapons.Add("shoalt");
            weapons.Add("naialt");
        }
        else
        {
            replaceAltRev = "revalt";
            replaceAltSho = "shoalt";
            replaceAltNai = "naialt";
        }


        foreach (string w in weapons)
        {
            Logger.LogInfo(w);
        }
    }

    public static void BuildRandomPlaythrough()
    {
        if (shuffleArms.value)
        {
            if (!startWithFeedbacker.value)
                replaceArm0 = RandomizeSingleWeapon("arm0", "arm0");
            else
                replaceArm0 = "arm0";

        }


        if (shuffleGuns.value)
        {
            bool canAlreadyBreakGlass = !canBreakGlass.Contains(replaceArm0);

            if (!startWithPiercer.value)
                replaceRev = RandomizeSingleWeapon("rev0", "rev0", canAlreadyBreakGlass, false, true);
            else
            {
                replaceRev = "rev0";
                if (includeAlts.value && defaultsBeforeAlts.value)
                    weapons.Add("revalt");
            }
        }

        if (shuffleGuns.value)
        {
            bool w1 = !canBreakBoulders.Contains(replaceArm0);
            bool w2 = !canBreakBoulders.Contains(replaceRev);
            bool canAlreadyBreakBoulders = true;

            if (w1 || w2)
                canAlreadyBreakBoulders = false;

            replaceSho = RandomizeSingleWeapon("sho0", "sho0", false, canAlreadyBreakBoulders, true);
        }

        if (shuffleGuns.value)
            replaceNai = RandomizeSingleWeapon("nai0", "nai0", false, false, true);

        if (shuffleAlts.value)
            replaceAltRev = RandomizeSingleWeapon("revalt", "revalt");

        if (shuffleArms.value)
            replaceArm1 = RandomizeSingleWeapon("arm1", "arm1");

        bool mustBeWhiplash = false;

        if (!reduntantRandomization.value && !randomizedWhiplash && !canActivateAltNaiEntrance)
            mustBeWhiplash = true;

        if (shuffleGuns.value)
            replaceRai = RandomizeSingleWeapon("rai0", "rai0", false, false, true, mustBeWhiplash);
        mustBeWhiplash = false;

        if (!randomizedWhiplash && canActivateAltNaiEntrance)
            mustBeWhiplash = true;

        if (shuffleAlts.value)
            replaceAltNai = RandomizeSingleWeapon("naialt", "naialt", false, false, false, mustBeWhiplash);
        mustBeWhiplash = false;

        if (reduntantRandomization.value && !randomizedWhiplash)
            mustBeWhiplash = true;

        if (shuffleArms.value)
            replaceArm2 = RandomizeSingleWeapon("arm2", "arm2", false, false, false, mustBeWhiplash);

        if (shuffleGuns.value)
            replaceRock = RandomizeSingleWeapon("rock0", "rock0", false, false, true);

        if (shuffleAlts.value)
            replaceAltSho = RandomizeSingleWeapon("shoalt", "shoalt");

        Logger.LogInfo($"Feedbacker = {replaceArm0}");
        Logger.LogInfo($"Revolver = {replaceRev}");
        Logger.LogInfo($"Shotgun = {replaceSho}");
        Logger.LogInfo($"Nailgun = {replaceNai}");
        Logger.LogInfo($"Alt Revolver = {replaceAltRev}");
        Logger.LogInfo($"KnuckleBlaster = {replaceArm1}");
        Logger.LogInfo($"Railcannon = {replaceRai}");
        Logger.LogInfo($"Alt Nailgun = {replaceAltNai}");
        Logger.LogInfo($"Whiplash = {replaceArm2}");
        Logger.LogInfo($"Rocket Launcher = {replaceRock}");
        Logger.LogInfo($"Alt Shotgun = {replaceAltSho}");

        if (shuffleShop.value)
        {
            foreach (string s in staticVariants)
            {
                shopsToShuffle.Remove(s);
            }

            shopsToShuffle = RandomizeList(shopsToShuffle);
        }
    }

    public static List<string> RandomizeList(List<string> list)
    {
        List<string> temp = new List<string>();
        List<string> temp2 = new List<string>();

        temp = list;

        while (temp.Count > 0)
        {
            int i = UnityEngine.Random.Range(0, temp.Count);
            temp2.Add(temp[i]);
            temp.Remove(temp[i]);
        }

        return temp2;
    }

    public static string RandomizeSingleWeapon(string pPref, string redundantPull, bool mustDestroyGlass = false, bool mustDestroyBoulder = false, bool isGun = false, bool mustBeWhiplash = false)
    {
        bool redundancy = false;
        string returnWeapon = "";

        /*

        Logger.LogInfo($"pPref = {pPref}");

        foreach (string s in weapons)
            Logger.LogInfo($"weapons = {s}");

        Logger.LogInfo($"weapons.Count = {weapons.Count}");

        */

        if (mustBeWhiplash)
        {
            returnWeapon = "arm2";
            weapons.Remove(returnWeapon);
            randomizedWhiplash = true;
            return returnWeapon;
        }

        if (pPref == "rock0" && weapons.Contains("shoalt"))
        {
            returnWeapon = "shoalt";
            weapons.Remove(returnWeapon);
            return returnWeapon;
        }

        if (pPref == "shoalt" && weapons.Contains("shoalt"))
        {
            returnWeapon = "shoalt";
            weapons.Remove(returnWeapon);
            return returnWeapon;
        }

        List<string> breakAndRandom = new();

        if (mustDestroyGlass)
        {
            foreach (string s in weapons)
            {
                if (canBreakGlass.Contains(s))
                {
                    breakAndRandom.Add(s);
                }
            }
        }

        if (mustDestroyBoulder)
        {
            foreach (string s in weapons)
            {
                if (canBreakBoulders.Contains(s))
                {
                    breakAndRandom.Add(s);
                }
            }
        }

        if (!reduntantRandomization.value && weapons.Contains(redundantPull))
        {
            redundancy = true;
            weapons.Remove(redundantPull);
        }

        if (mustDestroyGlass || mustDestroyBoulder)
        {
            returnWeapon = breakAndRandom[UnityEngine.Random.Range(0, breakAndRandom.Count)];

            if (!returnWeapon.StartsWith("arm"))
            {
                string s = returnWeapon.Remove(returnWeapon.Length - 1);
                weapons.Remove(s + "0");
            }
        }
        else
        {
            returnWeapon = weapons[UnityEngine.Random.Range(0, weapons.Count)];
        }

        if (shuffleAlts.value && defaultsBeforeAlts.value)
        {
            switch (returnWeapon.Remove(returnWeapon.Length - 1) + "0")
            {
                case "rev0":
                    weapons.Add("revalt");
                    break;
                case "sho0":
                    weapons.Add("shoalt");
                    break;
                case "nai0":
                    weapons.Add("naialt");
                    break;
            }
        }

        weapons.Remove(returnWeapon);

        string startsWith = "";

        if (isGun)
        {
            switch (returnWeapon)
            {
                case "rev0":
                    if (shuffleVariants.value)
                        returnWeapon = "rev" + UnityEngine.Random.Range(0, 3).ToString();
                    startsWith = "rev";
                    break;
                case "sho0":
                    if (shuffleVariants.value)
                        returnWeapon = "sho" + UnityEngine.Random.Range(0, 3).ToString();
                    startsWith = "sho";
                    break;
                case "nai0":
                    if (shuffleVariants.value)
                        returnWeapon = "nai" + UnityEngine.Random.Range(0, 3).ToString();
                    startsWith = "nai";
                    break;
                case "rai0":
                    if (shuffleVariants.value)
                        returnWeapon = "rai" + UnityEngine.Random.Range(0, 3).ToString();
                    startsWith = "rai";
                    break;
                case "rock0":
                    if (shuffleVariants.value)
                        returnWeapon = "rock" + UnityEngine.Random.Range(0, 3).ToString();
                    startsWith = "rock";
                    break;
            }
        }

        if (shuffleShop.value)
        {
            string s = returnWeapon.Remove(returnWeapon.Length - 1);

            switch(s)
            {
                case "rev":
                    staticVariants.Add(returnWeapon);
                    break;
                case "sho":
                    staticVariants.Add(returnWeapon);
                    break;
                case "nai":
                    staticVariants.Add(returnWeapon);
                    break;
                case "rai":
                    staticVariants.Add(returnWeapon);
                    break;
                case "rock":
                    staticVariants.Add(returnWeapon);
                    break;
            }
        }


        if (!reduntantRandomization.value && redundancy)
        {
            string s = redundantPull.Remove(redundantPull.Length - 1);

            if (isGun && startsWith != s)
                weapons.Add(redundantPull);
            else if (!isGun)
                weapons.Add(redundantPull);
        }

        if (returnWeapon == "arm2")
            randomizedWhiplash = true;

        if (returnWeapon == "rai0")
            canActivateAltNaiEntrance = true;

        return returnWeapon;
    }

    public static string FindRandomizedItem(string pPref)
    {
        string name = "arm0";

        switch (pPref)
        {
            case "arm0":
                name = replaceArm0;
                break;
            case "arm1":
                name = replaceArm1;
                break;
            case "arm2":
                name = replaceArm2;
                break;

            case "rev":
                name = replaceAltRev;
                break;
            case "sho":
                name = replaceAltSho;
                break;
            case "nai":
                name = replaceAltNai;
                break;

            case "rev0":
                name = replaceRev;
                break;
            case "sho0":
                name = replaceSho;
                break;
            case "nai0":
                name = replaceNai;
                break;
            case "rai0":
                name = replaceRai;
                break;
            case "rock0":
                name = replaceRock;
                break;
        }

        return name;
    }

    public static void SetRandomizedWeaponPickUps(WeaponPickUp[] w, AltPickUp[] a)
    {
        foreach (WeaponPickUp weapon in w)
        {
            Logger.LogInfo($"WeaponPickUp {weapon} found.");

            string str = FindRandomizedItem(weapon.pPref);
            bool arm = false;

            if (str.StartsWith("arm"))
                arm = true;

            weapon.arm = arm;
            weapon.pPref = str;

            Logger.LogInfo($"WeaponPickUp.pPref was randomized to {GetWeaponName(str)}");
        }

        foreach (AltPickUp alt in a)
        {
            Logger.LogInfo($"WeaponPickUp {alt} found.");

            WeaponPickUp weapon = alt.gameObject.AddComponent<WeaponPickUp>();

            string str = FindRandomizedItem(alt.pPref);
            bool arm = false;

            if (str.StartsWith("arm"))
                arm = true;

            weapon.arm = arm;
            weapon.pPref = str;

            Logger.LogInfo($"WeaponPickUp.pPref was randomized to {GetWeaponName(str)}");

            Destroy(alt);
        }
    }

    [HarmonyPatch(typeof(ShopCategory), "CheckGear")]
    [HarmonyPrefix]
    static bool CheckGearPatch(ref ShopCategory __instance)
    {
        switch(__instance.weaponName)
        {
            case "rev0":
                if (GameProgressSaver.CheckGear("rev0") == 0 && GameProgressSaver.CheckGear("rev1") == 0 && GameProgressSaver.CheckGear("rev2") == 0)
                {
                    __instance.gameObject.SetActive(false);
                }
                else
                {
                    __instance.gameObject.SetActive(true);
                }
                break;
            case "sho0":
                if (GameProgressSaver.CheckGear("sho0") == 0 && GameProgressSaver.CheckGear("sho1") == 0 && GameProgressSaver.CheckGear("sho2") == 0)
                {
                    __instance.gameObject.SetActive(false);
                }
                else
                {
                    __instance.gameObject.SetActive(true);
                }
                break;
            case "nai0":
                if (GameProgressSaver.CheckGear("nai0") == 0 && GameProgressSaver.CheckGear("nai1") == 0 && GameProgressSaver.CheckGear("nai2") == 0)
                {
                    __instance.gameObject.SetActive(false);
                }
                else
                {
                    __instance.gameObject.SetActive(true);
                }
                break;
            case "rai0":
                if (GameProgressSaver.CheckGear("rai0") == 0 && GameProgressSaver.CheckGear("rai1") == 0 && GameProgressSaver.CheckGear("rai2") == 0)
                {
                    __instance.gameObject.SetActive(false);
                }
                else
                {
                    __instance.gameObject.SetActive(true);
                }
                break;
            case "rock0":
                if (GameProgressSaver.CheckGear("rock0") == 0 && GameProgressSaver.CheckGear("rock1") == 0 && GameProgressSaver.CheckGear("rock2") == 0)
                {
                    __instance.gameObject.SetActive(false);
                }
                else
                {
                    __instance.gameObject.SetActive(true);
                }
                break;
        }

        return false;
    }

    [HarmonyPatch(typeof(WeaponPickUp), "GotActivated")]
    [HarmonyPrefix]
    static bool GunPickupPatch(ref WeaponPickUp __instance)
    {
        GunHelper(__instance);

        return true;
    }

    public static void GunHelper(WeaponPickUp __instance)
    {
        ObtainedMessage(GetWeaponName(__instance.pPref));

        if (__instance.pPref == "arm0")
        {
            PlayerPrefs.SetInt("hasArm0", 1);
            Logger.LogInfo($"hasFeedbacker: {PlayerPrefs.GetInt("weapon.arm0")}");
            equipArm0.SetActive(true);
        }

        bool alt = false;

        if (__instance.pPref.Contains("alt"))
        {
            alt = true;
        }

        GameProgressSaver.AddGear(__instance.pPref);
        PrefsManager.Instance.SetInt("weapon." + __instance.pPref, 1);

        if (alt)
        {
            return;
        }

        if (__instance.arm)
        {
            FistControl.Instance.YesFist();
            FistControl.Instance.ResetFists();
        }
        else
        {
            GunSetter.Instance.ForceWeapon(__instance.pPref);
            GunSetter.Instance.ResetWeapons(true);

            GunControl.Instance.UpdateWeaponList(false);
            GunControl.Instance.YesWeapon();

            int gun = 1;

            if (__instance.pPref.StartsWith("rev")) gun = 1;
            if (__instance.pPref.StartsWith("sho")) gun = 2;
            if (__instance.pPref.StartsWith("nai")) gun = 3;
            if (__instance.pPref.StartsWith("rai")) gun = 4;
            if (__instance.pPref.StartsWith("rock")) gun = 5;

            GunControl.Instance.SwitchWeapon(gun, 0);

            int lastDigit = __instance.pPref[__instance.pPref.Length - 1] - '0';

            switch (gun)
            {
                case 1:
                    switch (lastDigit)
                    {
                        case 0:
                            __instance.weapon = GunSetter.Instance.revolverPierce[0].ToAsset();
                            break;
                        case 1:
                            __instance.weapon = GunSetter.Instance.revolverTwirl[0].ToAsset();
                            break;
                        case 2:
                            __instance.weapon = GunSetter.Instance.revolverRicochet[0].ToAsset();
                            break;
                    }
                    break;
                case 2:
                    switch (lastDigit)
                    {
                        case 0:
                            __instance.weapon = GunSetter.Instance.shotgunGrenade[0].ToAsset();
                            break;
                        case 1:
                            __instance.weapon = GunSetter.Instance.shotgunPump[0].ToAsset();
                            break;
                        case 2:
                            __instance.weapon = GunSetter.Instance.shotgunRed[0].ToAsset();
                            break;
                    }
                    break;
                case 3:
                    switch (lastDigit)
                    {
                        case 0:
                            __instance.weapon = GunSetter.Instance.nailMagnet[0].ToAsset();
                            break;
                        case 1:
                            __instance.weapon = GunSetter.Instance.nailOverheat[0].ToAsset();
                            break;
                        case 2:
                            __instance.weapon = GunSetter.Instance.nailRed[0].ToAsset();
                            break;
                    }
                    break;
                case 4:
                    switch (lastDigit)
                    {
                        case 0:
                            __instance.weapon = GunSetter.Instance.railCannon[0].ToAsset();
                            break;
                        case 1:
                            __instance.weapon = GunSetter.Instance.railHarpoon[0].ToAsset();
                            break;
                        case 2:
                            __instance.weapon = GunSetter.Instance.railMalicious[0].ToAsset();
                            break;
                    }
                    break;
                case 5:
                    switch (lastDigit)
                    {
                        case 0:
                            __instance.weapon = GunSetter.Instance.rocketBlue[0].ToAsset();
                            break;
                        case 1:
                            __instance.weapon = GunSetter.Instance.rocketGreen[0].ToAsset();
                            break;
                        case 2:
                            __instance.weapon = GunSetter.Instance.rocketRed[0].ToAsset();
                            break;
                    }
                    break;
            }
        }

        if (__instance.activateOnPickup != null)
            __instance.activateOnPickup.SetActive(true);

        __instance.gameObject.SetActive(false);
    }


    public static string GetWeaponName(string pPref)
    {
        string name = "weapon.pPref";

        switch (pPref)
        {
            case "arm0":
                name = "Feedbacker";
                break;
            case "arm1":
                name = "Knuckleblaster";
                break;
            case "arm2":
                name = "Whiplash";
                break;

            case "revalt":
                name = "Alternate Revolver";
                break;
            case "shoalt":
                name = "Alternate Shotgun";
                break;
            case "naialt":
                name = "Alternate Nailgun";
                break;

            case "rev0":
                name = "Piercer Revolver";
                break;
            case "rev1":
                name = "Sharpshooter Revolver";
                break;
            case "rev2":
                name = "Marksman Revolver";
                break;

            case "sho0":
                name = "Core Eject Shotgun";
                break;
            case "sho1":
                name = "Pump Charge Shotgun";
                break;
            case "sho2":
                name = "Sawed-On Shotgun";
                break;

            case "nai0":
                name = "Attractor Nailgun";
                break;
            case "nai1":
                name = "Overheat Nailgun";
                break;
            case "nai2":
                name = "Jumpstart Nailgun";
                break;

            case "rai0":
                name = "Electric Railcannon";
                break;
            case "rai1":
                name = "Screwdriver Railcannon";
                break;
            case "rai2":
                name = "Malicious Railcannon";
                break;

            case "rock0":
                name = "Freeze-Frame Rocket Launcher";
                break;
            case "rock1":
                name = "S.R.S Cannon Rocket Launcher";
                break;
            case "rock2":
                name = "Firestarter Rocket Launcher";
                break;
        }

        return name;
    }

    public static void ObtainedMessage(string obtained)
    {
        string message = $"OBTAINED: <color=#FFA500FF>{obtained}</color>";
        HudMessageReceiver.Instance.SendHudMessage(message.ToUpper());
    }
}
