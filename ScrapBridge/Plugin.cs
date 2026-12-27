using System;
using System.IO;
using BepInEx;
using LethalLib.Modules;
using Unity.Netcode;
using UnityEngine;

namespace ScrapBridge
{
    // This is the fork's identity, not a dependency. If the manager also installs
    // Nuts' legacy dependency, BepInEx chooses this version instead of running both.
    [BepInPlugin("LethalExpansion", "Frieren Expansion", "1.5.0")]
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
            try
            {
                // Only the old .asset metadata needs LethalSDK. Load the Unity
                // prefabs and audio by path, using the original 1.0.4 item values.
                const string root = "assets/mods/nuts/items/scraps/";
                var astolfo = LoadPrefab(bundle, root + "astolfo/astolfo.prefab");
                var frieren = LoadPrefab(bundle, root + "fplush/frieren.prefab");
                var squeak = bundle.LoadAsset<AudioClip>(root + "fplush/plushsqueak.mp3");
                if (!squeak) throw new InvalidDataException("Missing PlushSqueak in nuts.lem");

                // Keep the 1.4 registration order for existing saves.
                Register(astolfo, icon, squeak, rarity: 1, min: 300, max: 500, weight: 1.4f,
                    height: 0.115f, resting: new Vector3(0, -90, 0), held: new Vector3(0.1f, 0.05f, -0.01f));
                Register(frieren, icon, squeak, rarity: 15, min: 100, max: 190, weight: 1.05f,
                    height: 0f, resting: Vector3.zero, held: new Vector3(-0.2f, 0.05f, -0.01f));
            }
            finally { bundle.Unload(false); }
        }

        private static GameObject LoadPrefab(AssetBundle bundle, string path)
        {
            var prefab = bundle.LoadAsset<GameObject>(path);
            if (!prefab || !prefab.GetComponent<NetworkObject>() || !prefab.transform.Find("ScanNode"))
                throw new InvalidDataException("Incomplete network prefab: " + path);
            return prefab;
        }

        private void Register(GameObject prefab, Sprite icon, AudioClip squeak, int rarity,
            int min, int max, float weight, float height, Vector3 resting, Vector3 held)
        {
            Item item = ScriptableObject.CreateInstance<Item>();
            item.name = prefab.name;
            item.itemName = prefab.name;
            item.spawnPrefab = prefab;
            item.itemIcon = icon;
            item.isScrap = true;
            item.canBeGrabbedBeforeGameStart = true;
            item.minValue = min;
            item.maxValue = max;
            item.weight = weight;
            item.verticalOffset = height;
            item.restingRotation = resting;
            item.positionOffset = held;
            item.rotationOffset = new Vector3(90, 90, 0);
            item.grabAnim = string.Empty;
            item.meshVariants = new Mesh[0];
            item.materialVariants = new Material[0];
            item.grabSFX = squeak;
            item.dropSFX = squeak;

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
            Items.RegisterScrap(item, rarity, Levels.LevelTypes.All);
            Logger.LogInfo("Registered " + item.itemName + " (weight " + rarity + ")");
        }
    }
}
