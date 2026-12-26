using System;
using UnityEngine;

namespace Ilhado
{
    public enum WeaponClass : byte
    {
        Pistol,
        Smg,
        Rifle,
        Shotgun,
        Sniper,
        Lmg,
        Bow,
        Melee,
        Tool,
        Throwable,
        Cannon,
        Magic
    }

    public enum FireMode : byte
    {
        Semi,
        Auto,
        Burst,
        Pump,
        Bolt
    }

    public enum WeaponOrigin : byte
    {
        None,
        Civilian,
        Hunter,
        Police,
        Military
    }

    [CreateAssetMenu(menuName = "Ilhado/Weapon")]
    public class WeaponDefinition : ScriptableObject
    {
        public WeaponClass weaponClass;
        public FireMode fireMode;
        public WeaponOrigin origin;
        public bool hitscan;
        public ItemDefinition ammoItem;
        public int magazineSize = 30;
        public float reloadTime = 2f;
        public float fireRate = 8f;
        public int burstCount = 3;
        public int pellets = 1;
        public float damage = 20f;
        public float pvpScale = 1f;
        public float headshotMultiplier = 2f;
        public float structureDamage = 0.05f;
        public float projectileSpeed = 320f;
        public float projectileGravity = 1f;
        public float range = 400f;
        public float falloffStart = 60f;
        public float falloffEnd = 200f;
        public float falloffMinimum = 0.5f;

        public float hipSpread = 2f;
        public float adsSpread = 0.3f;
        public float moveSpread = 1f;
        public float airSpread = 3f;
        public float bloomPerShot = 0.2f;
        public float maxBloom = 1.5f;
        public float bloomRecovery = 6f;
        public Vector2[] recoilPattern = new Vector2[0];
        public float recoilJitter = 0.1f;
        public float adsRecoilMultiplier = 0.7f;
        public float crouchRecoilMultiplier = 0.8f;
        public float recoilRecovery = 0.5f;
        public float recoilRecoverySpeed = 9f;
        public float adsFov = 55f;
        public float adsTime = 0.15f;
        public float adsMoveMultiplier = 0.6f;
        public bool scoped;
        public float boltTime = 0.85f;
        public Mesh boltMesh;
        public Vector3 boltPivot;
        public Vector3 boltGrip;
        public float boltTravel;

        public Vector2 chargeTimes = new Vector2(0.55f, 1.3f);
        public Vector2 chargeDamage = new Vector2(2f, 4f);
        public Vector3 heatPerShot = new Vector3(0.11f, 0.2f, 0.34f);
        public float heatCooling = 0.55f;
        public float ventTime = 1.5f;

        public float meleeDamage = 25f;
        public float meleeRange = 2.2f;
        public float meleeRate = 1.6f;
        public float gatherWood;
        public float gatherStone;
        public float gatherMetal;
        public bool repairsStructures;

        public float throwForce = 18f;
        public float fuseTime = 3f;
        public float explosionRadius;
        public float explosionDamage;
        public float explosionStructureDamage;

        public Mesh viewMesh;
        public Vector3 hipPosition = new Vector3(0.17f, -0.17f, 0.36f);
        public Vector3 adsPosition = new Vector3(0f, -0.095f, 0.26f);
        public Vector3 muzzleLocal = new Vector3(0f, 0.03f, 0.6f);
        public SfxId fireSound = SfxId.ShootRifle;
        public GunVoice voice = GunVoice.Rifle;
        public float voicePitch = 1f;
        public float voiceVolume = 1f;
        public GunVoice layerVoice = GunVoice.Rifle;
        public float layerPitch = 1f;
        public float layerVolume;
        public Color tracerColor = new Color(1f, 0.9f, 0.55f, 1f);

        public WeaponAction action;
        public bool ignoresMods;
        public float spinTime;
        public Vector3 scopeLens;
        public float scopeZoom = 4f;
        public ReloadStyle reloadStyle;
        public WeaponPart[] parts = new WeaponPart[0];
        public Mesh worldMesh;
        public Vector3 supportPoint;
        public Vector3 supportUp;
        public Vector3 carryPoint;
        public float coneAngle;
        public float burnDps;

        public MagicKind magic;
        public Vector2 energyCost = new Vector2(0.1f, 0.1f);
        public float energyRate = 0.15f;
        public float energyRest = 0.6f;
        public byte rebounds;

        [NonSerialized] public uint fitted;
        [NonSerialized] public WeaponDefinition source;
        [NonSerialized] public float sightZoom;
        [NonSerialized] public float sightDepth;
        [NonSerialized] public float flashScale = 1f;
        [NonSerialized] public float noise = 1f;
        [NonSerialized] public float muzzleReach;
        [NonSerialized] public bool hasLauncher;
        [NonSerialized] public Vector3 launcherPoint;
        [NonSerialized] public bool hasBipod;
        [NonSerialized] public float bipodStart;
        [NonSerialized] public bool hasLaser;

        public WeaponDefinition original => source != null ? source : this;
        public Vector3 muzzleTip => muzzleLocal + Vector3.forward * muzzleReach;
        public bool isGun => weaponClass != WeaponClass.Melee && weaponClass != WeaponClass.Tool && weaponClass != WeaponClass.Throwable;
        public bool isEnergy => weaponClass == WeaponClass.Cannon;
        public bool isMagic => weaponClass == WeaponClass.Magic;
        public bool usesAmmo => isGun && !isEnergy && !isMagic;
        public bool isHeavy => action != WeaponAction.Normal;
        public bool isChannelled => action == WeaponAction.Beam || action == WeaponAction.Stream;
    }
}
