using System;
using System.IO;
using BepInEx;
using LethalLib.Modules;
using LethalSDK.ScriptableObjects;
using Unity.Netcode;
using UnityEngine;

namespace ScrapBridge
{
    // FrierenPlush pulls in the original loader. Retain the upstream fork GUID
    // so BepInEx selects one version instead of running two module loaders.
    [BepInPlugin("LethalExpansion", "Frieren Plush Bridge (LE fork)", "1.4.0")]
    [BepInDependency("evaisa.lethallib")]
    [BepInIncompatibility("com.github.lethalmods.lethalexpansioncore")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            string path = BundleLocator.Find(Paths.PluginPath, Path.GetDirectoryName(Info.Location));
            if (path == null)
            {
                Logger.LogWarning("Install or enable Nuts-FrierenPlush 1.0.4 in this profile, then restart.");
                return;
            }
            Logger.LogInfo("Loading FrierenPlush from " + path);
            Texture2D texture = new Texture2D(2, 2);
            using (var stream = typeof(Plugin).Assembly.GetManifestResourceStream("scrap.png"))
            using (var reader = new BinaryReader(stream))
                if (!texture.LoadImage(reader.ReadBytes((int)stream.Length)))
                    throw new InvalidDataException("Invalid scrap icon");
            Sprite icon = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f));

            AssetBundle bundle = AssetBundle.LoadFromFile(path);
            if (!bundle) throw new InvalidDataException("Could not load " + path);
            AudioClip[] clips = bundle.LoadAllAssets<AudioClip>();
            // Read scraps directly: the 1.1 manifest predates serializedVersion.
            Scrap[] scraps = bundle.LoadAllAssets<Scrap>();
            Array.Sort(scraps, (a, b) => string.CompareOrdinal(a.name, b.name));
            if (scraps.Length != 2)
                throw new InvalidDataException("Expected two scrap records in nuts.lem");
            foreach (Scrap scrap in scraps)
            {
                Register(scrap, icon, clips);
                Logger.LogInfo("Registered " + scrap.itemName + " (weight " + scrap.globalSpawnWeight + ")");
            }
            bundle.Unload(false);
        }

        private static void Register(Scrap scrap, Sprite icon, AudioClip[] clips)
        {
            GameObject prefab = scrap.prefab;
            if (!prefab || !prefab.GetComponent<NetworkObject>() || !prefab.transform.Find("ScanNode"))
                throw new InvalidDataException("Incomplete network prefab: " + scrap.name);

            Item item = ScriptableObject.CreateInstance<Item>();
            item.name = scrap.name;
            item.itemName = scrap.itemName;
            item.spawnPrefab = prefab;
            item.itemIcon = icon;
            item.isScrap = true;
            item.canBeGrabbedBeforeGameStart = true;
            item.minValue = scrap.minValue;
            item.maxValue = scrap.maxValue;
            item.weight = 1f + scrap.weight / 100f;
            item.verticalOffset = scrap.verticalOffset;
            item.restingRotation = scrap.restingRotation;
            item.positionOffset = scrap.positionOffset;
            item.rotationOffset = scrap.rotationOffset;
            item.grabAnim = string.Empty;
            item.meshVariants = scrap.meshVariants;
            item.materialVariants = scrap.materialVariants;
            item.grabSFX = Array.Find(clips, clip => clip.name == scrap.grabSFX);
            item.dropSFX = Array.Find(clips, clip => clip.name == scrap.dropSFX);

            AudioSource audio = prefab.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.spatialBlend = 1f;
            PhysicsProp prop = prefab.AddComponent<PhysicsProp>();
            prop.itemProperties = item;
            prop.grabbable = true;
            prop.mainObjectRenderer = prefab.GetComponent<MeshRenderer>();
            ScanNodeProperties node = prefab.transform.Find("ScanNode").gameObject.AddComponent<ScanNodeProperties>();
            node.minRange = 1;
            node.maxRange = 13;
            node.headerText = item.itemName;
            node.subText = "Value: ";
            node.nodeType = 2;

            Utilities.FixMixerGroups(prefab);
            LethalLib.Modules.NetworkPrefabs.RegisterNetworkPrefab(prefab);
            // The old bundle calls its global flag useGlobalSpawnRate, not useGlobalSpawnWeight.
            Items.RegisterScrap(item, scrap.globalSpawnWeight, Levels.LevelTypes.All);
        }
    }
}
