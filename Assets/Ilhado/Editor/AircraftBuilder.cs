using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class AircraftBuilder
    {
        const string slickPath = AssetPaths.materials + "/VeiculoLiso.physicMaterial";

        static readonly Swatch[] gunshipPaints = { Swatch.ClothOlive, Swatch.ClothWhite, Swatch.ClothKhaki };
        static readonly Swatch[] cranePaints = { Swatch.ClothOrange, Swatch.ClothRed, Swatch.ClothYellow };
        static readonly Swatch[] falconPaints = { Swatch.MetalPlate, Swatch.ClothWhite, Swatch.ClothKhaki };
        static readonly Swatch[] hornetPaints = { Swatch.RockLight, Swatch.ClothWhite, Swatch.ClothKhaki };
        static readonly Swatch[] ghostPaints = { Swatch.LeadGray };

        [MenuItem("Ilhado/Veículos/Montar aeronaves")]
        public static void Run()
        {
            if (FireMaterials.flame == null) FireMaterials.Run();
            Try("heli_militar", BuildGunship);
            Try("heli_carga", BuildCrane);
            Try("f16", BuildFalcon);
            Try("f18", BuildHornet);
            Try("b2", BuildGhost);
            AssetDatabase.SaveAssets();
        }

        static void Try(string kind, System.Action build)
        {
            try
            {
                build();
                Debug.Log("[Builder] Aeronave pronta: " + kind);
            }
            catch (System.Exception exception)
            {
                Debug.LogError("[Builder] Aeronave falhou: " + kind + ": " + exception);
            }
        }

        static Dictionary<Swatch, Swatch> Swap(params Swatch[] pairs)
        {
            var swap = new Dictionary<Swatch, Swatch>();
            for (int i = 0; i + 1 < pairs.Length; i += 2) swap[pairs[i]] = pairs[i + 1];
            return swap;
        }

        static Dictionary<Swatch, Swatch>[] GunshipSwaps() => new[] { Swap(), Swap(Swatch.ClothOlive, Swatch.ClothWhite), Swap(Swatch.ClothOlive, Swatch.ClothKhaki) };

        static Dictionary<Swatch, Swatch>[] CraneSwaps() => new[] { Swap(), Swap(Swatch.ClothOrange, Swatch.ClothRed), Swap(Swatch.ClothOrange, Swatch.ClothYellow) };

        static Dictionary<Swatch, Swatch>[] FalconSwaps() => new[] { Swap(), Swap(Swatch.MetalPlate, Swatch.Airliner, Swatch.RockLight, Swatch.SnowMid, Swatch.SlateRock, Swatch.BossReserved01, Swatch.ClothRed, Swatch.ClothBlue), Swap(Swatch.MetalPlate, Swatch.ClothKhaki, Swatch.RockLight, Swatch.DesertSand, Swatch.SlateRock, Swatch.ClothBrown) };

        static Dictionary<Swatch, Swatch>[] HornetSwaps() => new[] { Swap(), Swap(Swatch.RockLight, Swatch.Airliner, Swatch.StoneBlock, Swatch.SnowMid, Swatch.ClothNavy, Swatch.ClothRed, Swatch.ClothYellow, Swatch.White), Swap(Swatch.RockLight, Swatch.DesertSand, Swatch.StoneBlock, Swatch.Sand, Swatch.ClothNavy, Swatch.ClothBrown, Swatch.ClothYellow, Swatch.ClothOrange) };

        static Transform Holder(string name, Transform parent, Vector3 at)
        {
            Transform made = BuildKit.NewObject(name, parent, Layers.vehicle).transform;
            made.position = at;
            return made;
        }

        static Renderer Skin(Transform part) => part.GetComponent<MeshRenderer>();

        static void Rotors(VehicleForge forge, VehicleHeli heli, int count, float tailRadius, int tailCount, string label)
        {
            Vector3 center = forge.At("Rotor", Vector3.up * 3.5f);
            heli.mast = Holder("Mastro", forge.body, center);
            heli.hub = forge.Part("Rotor", heli.mast);
            Transform blade = forge.Part("Pa", heli.hub);
            var blades = new List<Transform> { blade };
            for (int i = 1; i < count; i++) blades.Add(VehicleHeliBuilder.Clone(blade, heli.hub, center));
            for (int i = 0; i < count; i++) blades[i].localRotation = Quaternion.Euler(0f, i * 360f / count, 0f) * Quaternion.Euler(3.4f, 0f, 0f);
            heli.blades = blades.ToArray();
            heli.shard = VehicleHeliBuilder.Shard(blade, forge.root.transform);
            heli.bladeSkins = System.Array.ConvertAll(heli.blades, Skin);
            heli.disc = VehicleHeliBuilder.Disc("Disco" + label, heli.mast, Vector3.up * 0.02f, heli.rotorRadius, count, 0.945f, Swatch.CharLens, Swatch.Hazard, 0.05f);
            heli.tailHub = forge.Part("RotorCauda");
            heli.tailSkins = new[] { Skin(heli.tailHub) };
            heli.tailDisc = VehicleHeliBuilder.Disc("DiscoCauda" + label, heli.tailHub.parent, Vector3.zero, tailRadius, tailCount, 0.8f, Swatch.CharLens, Swatch.Red, 0f);
            heli.tailDisc.transform.position = heli.tailHub.position + Vector3.left * 0.06f;
            heli.tailDisc.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }

        static void HeliLamps(VehicleForge forge, VehicleHeli heli, float tilt, float power)
        {
            heli.lampLit = forge.lit;
            heli.lampGlow = forge.glow;
            heli.navigation = new[] { VehicleHeliBuilder.Lamp(forge, "LuzEsquerda"), VehicleHeliBuilder.Lamp(forge, "LuzDireita") };
            heli.beacon = VehicleHeliBuilder.Lamp(forge, "LuzTopo");
            heli.strobe = VehicleHeliBuilder.Lamp(forge, "LuzCauda");
            heli.lens = VehicleHeliBuilder.Lamp(forge, "Lanternas");
            heli.screen = forge.Part("Tela", null, forge.glow, false).GetComponent<MeshRenderer>();
            Light spot = forge.Headlight("Farol", new Vector3(0f, 0.9f, 2.4f), 90f, power);
            spot.transform.localRotation = Quaternion.Euler(tilt, 0f, 0f);
            spot.spotAngle = 66f;
            spot.innerSpotAngle = 24f;
            var shade = spot.gameObject.AddComponent<LampShade>();
            shade.target = spot;
            heli.landingShade = shade;
            heli.landingPower = power;
            Light panel = forge.Cabin(forge.At("Banco0", Vector3.up * 2f) + new Vector3(0f, 0.75f, 0.35f));
            panel.range = 2.1f;
            panel.intensity = 0.3f;
            heli.headlights = new[] { spot, panel };
            Transform holder = Holder("Farolete", heli.beacon.transform, heli.beacon.transform.position + Vector3.up * 0.2f);
            var flash = holder.gameObject.AddComponent<Light>();
            flash.type = LightType.Point;
            flash.range = 8f;
            flash.intensity = 4f;
            flash.color = new Color(1f, 0.18f, 0.12f, 1f);
            flash.shadows = LightShadows.None;
            flash.enabled = false;
            heli.beaconLight = flash;
        }

        static void Wheel(VehicleForge forge, Vector3 at, float radius)
        {
            Transform holder = Holder("Roda", forge.root.transform, at);
            var ball = holder.gameObject.AddComponent<SphereCollider>();
            ball.radius = radius;
            ball.sharedMaterial = VehicleHeliBuilder.Grip();
            forge.Solid(ball);
        }

        static VehicleHeli BeginHeli<T>(out VehicleForge forge, string kind, string title, float mass, Swatch[] paints, Dictionary<Swatch, Swatch>[] swaps) where T : VehicleHeli
        {
            forge = VehicleForge.Begin<T>(kind, "AR/" + kind);
            var heli = (VehicleHeli)forge.vehicle;
            heli.displayName = title;
            Rigidbody rigid = forge.Mass(mass);
            rigid.linearDamping = 0f;
            rigid.angularDamping = 0.05f;
            heli.crashExplodes = true;
            heli.crashSpeed = 7.5f;
            heli.gentleSpeed = 2.6f;
            heli.freshHealth = new Vector2(0.65f, 1f);
            heli.freshFuel = new Vector2(0.3f, 0.65f);
            forge.Painted("Corpo", paints, swaps);
            Transform inside = forge.Part("Interior");
            heli.detailed = new[] { Skin(inside) };
            heli.panes = new[] { Skin(forge.Part("Vidro", null, forge.glass, false)) };
            return heli;
        }

        static void Guide(VehicleForge forge, VehicleHeli heli, float radius)
        {
            VehicleHeliBuilder.Effects(forge, heli);
            heli.guideRadius = radius;
        }

        static void BuildGunship()
        {
            VehicleHeli heli = BeginHeli<VehicleHeli>(out VehicleForge forge, "heli_militar", "Helicóptero Militar", 2600f, gunshipPaints, GunshipSwaps());
            heli.rotorRadius = 4.9f;
            heli.cruiseSpeed = 26f;
            heli.boostSpeed = 36f;
            heli.strafeSpeed = 15f;
            heli.climbSpeed = 9f;
            heli.turnLimit = 104f;
            heli.topSpeed = heli.boostSpeed;
            heli.maxHealth = 1100f;
            heli.armor = 0.3f;
            heli.tankLiters = 110f;
            heli.tankSeconds = 540f;
            heli.centerOfMass = new Vector3(0f, 1.35f, 0.05f);
            heli.inertia = new Vector3(6200f, 6800f, 2400f);
            heli.skids = new Vector3(1.12f, 1.35f, -5.32f);
            heli.shape = new Bounds(new Vector3(0f, 1.7f, 0.6f), new Vector3(1.9f, 2.5f, 6.2f));
            heli.chaseDistance = 11.5f;
            heli.chaseHeight = 3f;
            heli.chasePitch = 13f;
            Rotors(forge, heli, 5, 0.96f, 4, "Militar");
            HeliLamps(forge, heli, 24f, 70f);
            Transform stick = forge.Part("Manche");
            Transform lever = forge.Part("Coletivo");
            forge.Part("Mira");
            heli.sticks = new[] { stick };
            heli.levers = new[] { lever };
            forge.Chassis(null, new Vector3(0f, 1.55f, 1.4f), new Vector3(1.1f, 1.3f, 4.6f), 0.3f);
            forge.Chassis(null, new Vector3(0f, 2.05f, -0.6f), new Vector3(1.7f, 1.9f, 3.2f), 0.45f);
            forge.Chassis(null, new Vector3(0f, 2.1f, -3.9f), new Vector3(0.62f, 0.7f, 4.4f), 0.2f);
            forge.Chassis(null, new Vector3(0f, 2.75f, -6.15f), new Vector3(0.26f, 1.7f, 1f), 0.08f);
            forge.Chassis(null, new Vector3(0f, 1.5f, -0.4f), new Vector3(4.05f, 0.22f, 1.2f), 0.06f);
            Wheel(forge, new Vector3(-1.12f, 0.29f, 1.35f), 0.29f);
            Wheel(forge, new Vector3(1.12f, 0.29f, 1.35f), 0.29f);
            Wheel(forge, new Vector3(0f, 0.21f, -5.32f), 0.21f);
            heli.rotorShield = VehicleHeliBuilder.Shield(forge, heli);
            forge.Hull("Barriga", new Vector3(0f, 1.42f, 1.3f), new Vector3(1.16f, 1f, 5f));
            forge.Hull("Costas", new Vector3(0f, 1.9f, -1.1f), new Vector3(1.4f, 1.9f, 2.4f));
            forge.Hull("Motores", new Vector3(0f, 2.68f, -0.8f), new Vector3(2.05f, 0.7f, 2.8f));
            forge.Hull("Cauda", new Vector3(0f, 2.1f, -4.1f), new Vector3(0.6f, 0.62f, 4f));
            forge.Hull("Deriva", new Vector3(0f, 2.8f, -6.1f), new Vector3(0.2f, 1.6f, 0.9f));
            forge.Hull("Asas", new Vector3(0f, 1.4f, -0.4f), new Vector3(4f, 0.5f, 1.2f));
            Transform right = forge.Point("MaoDireita", new Vector3(0f, 2.16f, 0.96f), stick);
            Transform left = forge.Point("MaoEsquerda", new Vector3(-0.34f, 2.22f, 0.78f), lever);
            forge.Seat("Piloto", "Banco0", new Vector3(0f, 1.96f, 0.42f), 0f, 12f, false, left, right);
            forge.Seat("Artilheiro", "Banco1", new Vector3(0f, 1.52f, 1.98f), 0f, 12f, false);
            Transform top = forge.Part("Torre");
            Transform cradle = Holder("Berco", top, forge.At("Cano", new Vector3(0f, 0.7f, 3.05f)));
            Transform barrel = forge.Part("Cano", cradle);
            Transform muzzle = forge.Spot("Boca", new Vector3(0f, 0.7f, 4.4f), barrel);
            var turret = new VehicleTurret { seat = 1, yaw = top, pitch = cradle, sight = forge.Spot("Luneta", new Vector3(0f, 1.42f, 4.25f), forge.body), yawLimits = new Vector2(-115f, 115f), pitchLimits = new Vector2(-62f, 14f), yawSpeed = 170f, pitchSpeed = 120f, zoomFov = 22f };
            VehicleStation cannon = VehicleGroundBuilder.Autocannon(1, 0, muzzle, barrel);
            cannon.rock = 0f;
            cannon.capacity = 120;
            VehicleMissile guided = VehicleMissileBuilder.Guided();
            Transform[] rails = Rails(forge, 0, 2);
            GameObject[] stores = Stores(rails, guided, 0.8f);
            Transform podLeft = Holder("CasuloE", forge.root.transform, new Vector3(-1.25f, 1.15f, 0.4f));
            Transform podRight = Holder("CasuloD", forge.root.transform, new Vector3(1.25f, 1.15f, 0.4f));
            VehicleStation missiles = Guided(0, 4, new[] { podLeft, podRight, rails[1], rails[0] }, stores, guided);
            missiles.lockByView = true;
            missiles.lockAngle = 13f;
            forge.Arm(new[] { turret }, cannon, missiles);
            forge.Trunk("Compartimento militar", 5, 3, new Vector3(0f, 1.55f, -2.1f), new Vector3(1.5f, 0.7f, 0.7f));
            forge.Effects(new Vector3(0f, 3f, -1.6f), 1.4f, new Vector3(0f, 0.2f, 0f));
            Guide(forge, heli, 3.6f);
            VehicleHeliBuilder.Sounds(heli).depth = 0.9f;
            heli.chaseAnchor = forge.Point("MiraCamera", new Vector3(0f, 2.9f, -0.9f));
            heli.detailed = new[] { heli.detailed[0], heli.screen, heli.lens, Skin(stick), Skin(lever), Skin(forge.body.Find("Mira")) };
            forge.Save();
        }

        static void BuildCrane()
        {
            var heli = (VehicleHeliCarga)BeginHeli<VehicleHeliCarga>(out VehicleForge forge, "heli_carga", "Helicóptero de Carga", 6800f, cranePaints, CraneSwaps());
            heli.rotorRadius = 5.9f;
            heli.cruiseSpeed = 20f;
            heli.boostSpeed = 27f;
            heli.strafeSpeed = 11f;
            heli.climbSpeed = 7.5f;
            heli.turnLimit = 66f;
            heli.attitudeRate = 4.6f;
            heli.maxTilt = 25f;
            heli.spoolTime = 3.6f;
            heli.topSpeed = heli.boostSpeed;
            heli.maxHealth = 1500f;
            heli.armor = 0.15f;
            heli.tankLiters = 160f;
            heli.tankSeconds = 660f;
            heli.centerOfMass = new Vector3(0f, 2.3f, 0.2f);
            heli.inertia = new Vector3(21000f, 23000f, 9000f);
            heli.skids = new Vector3(2.5f, 3.64f, -0.42f);
            heli.shape = new Bounds(new Vector3(0f, 2.3f, 1.2f), new Vector3(2.6f, 3f, 7f));
            heli.chaseDistance = 15.5f;
            heli.chaseHeight = 4.2f;
            heli.chasePitch = 17f;
            heli.guideHeight = 30f;
            heli.washHeight = 15f;
            Rotors(forge, heli, 6, 1.13f, 4, "Carga");
            HeliLamps(forge, heli, 30f, 80f);
            Transform stick = forge.Part("Manche");
            Transform lever = forge.Part("Coletivo");
            forge.Part("Alavanca");
            Vector3 stickAt = stick.position;
            Transform second = VehicleHeliBuilder.Clone(stick, forge.body, new Vector3(-stickAt.x, stickAt.y, stickAt.z));
            Transform secondLever = VehicleHeliBuilder.Clone(lever, forge.body, new Vector3(lever.position.x - stickAt.x * 2f, lever.position.y, lever.position.z));
            heli.sticks = new[] { stick, second };
            heli.levers = new[] { lever, secondLever };
            forge.Chassis(null, new Vector3(0f, 2.45f, 3.05f), new Vector3(2f, 1.95f, 3.4f), 0.5f);
            forge.Chassis(null, new Vector3(0f, 3.5f, -0.3f), new Vector3(1.8f, 1.6f, 3.4f), 0.4f);
            forge.Chassis(null, new Vector3(0f, 3.3f, -4.8f), new Vector3(0.7f, 0.7f, 6.4f), 0.2f);
            forge.Chassis(null, new Vector3(0f, 4.3f, -8.2f), new Vector3(0.28f, 2f, 1.3f), 0.08f);
            Wheel(forge, new Vector3(-2.56f, 0.46f, -0.42f), 0.46f);
            Wheel(forge, new Vector3(2.56f, 0.46f, -0.42f), 0.46f);
            Wheel(forge, new Vector3(0f, 0.33f, 3.64f), 0.33f);
            for (int side = -1; side <= 1; side += 2)
            {
                Transform pole = Holder("Perna", forge.root.transform, new Vector3(side * 2.5f, 1.75f, -0.42f));
                var capsule = pole.gameObject.AddComponent<CapsuleCollider>();
                capsule.radius = 0.12f;
                capsule.height = 2f;
                forge.Solid(capsule);
                forge.Hull("Perna", new Vector3(side * 2.5f, 1.6f, -0.42f), new Vector3(0.3f, 2.4f, 0.4f));
                forge.Hull("Asa", new Vector3(side * 1.5f, 2.88f, -0.42f), new Vector3(2f, 0.4f, 0.9f));
                BoxCollider door = forge.Hull("Porta", new Vector3(side * 1f, 2.5f, 2.9f), new Vector3(0.22f, 1.1f, 2.4f));
                door.isTrigger = true;
            }
            heli.rotorShield = VehicleHeliBuilder.Shield(forge, heli);
            forge.Hull("Barriga", new Vector3(0f, 1.68f, 3f), new Vector3(1.96f, 0.5f, 3.4f));
            forge.Hull("Teto", new Vector3(0f, 3.3f, 2.7f), new Vector3(1.8f, 0.2f, 2.3f));
            forge.Hull("Trem", new Vector3(0f, 0.85f, 3.62f), new Vector3(0.6f, 1.5f, 0.5f));
            forge.Hull("Viga", new Vector3(0f, 3.1f, -3.2f), new Vector3(0.96f, 0.76f, 9f));
            forge.Hull("Motores", new Vector3(0f, 3.95f, 0f), new Vector3(1.85f, 0.9f, 2.9f));
            forge.Hull("Deriva", new Vector3(0f, 4.4f, -8.3f), new Vector3(0.24f, 1.9f, 1.1f));
            Transform right = forge.Point("MaoDireita", new Vector3(0.46f, 2.38f, 3.84f), stick);
            Transform left = forge.Point("MaoEsquerda", new Vector3(0.17f, 2.38f, 3.58f), lever);
            forge.Seat("Piloto", "Banco0", new Vector3(0.46f, 2.2f, 3.32f), 0f, 10f, false, left, right);
            forge.Seat("Copiloto", "Banco1", new Vector3(-0.46f, 2.2f, 3.32f), 0f, 10f, true);
            forge.Seat("Operador do gancho", "Banco2", new Vector3(0f, 2.02f, 2.14f), 180f, 10f, false);
            forge.Trunk("Compartimento de carga", 9, 6, new Vector3(0f, 1.95f, 1.52f), new Vector3(1.8f, 0.5f, 0.4f));
            heli.winch = forge.Point("Guincho", new Vector3(0f, 2.3f, -0.42f));
            Transform cable = Holder("Guinchada", forge.root.transform, Vector3.zero);
            var rope = cable.gameObject.AddComponent<TowRope>();
            rope.heli = heli;
            rope.hook = forge.Part("Gancho", cable);
            rope.rope = forge.Part("Cabo", cable, null, false);
            Transform strap = forge.Part("Cinta", cable, null, false);
            rope.straps = new[] { strap, VehicleHeliBuilder.Clone(strap, cable, Vector3.zero), VehicleHeliBuilder.Clone(strap, cable, Vector3.zero), VehicleHeliBuilder.Clone(strap, cable, Vector3.zero) };
            heli.cable = rope;
            forge.Effects(new Vector3(0f, 4.2f, -1f), 1.8f, new Vector3(0f, 0.3f, 0f));
            Guide(forge, heli, 5f);
            VehicleHeliBuilder.Sounds(heli).depth = 0.76f;
            heli.chaseAnchor = forge.Point("MiraCamera", new Vector3(0f, 3.2f, -1.4f));
            heli.detailed = new[] { heli.detailed[0], heli.screen, heli.lens, Skin(stick), Skin(lever), Skin(second), Skin(secondLever), Skin(forge.body.Find("Alavanca")) };
            forge.Save();
        }

        static Transform[] Rails(VehicleForge forge, int first, int count)
        {
            var rails = new Transform[count];
            for (int i = 0; i < count; i++) rails[i] = forge.Point("Carga" + (first + i), Vector3.up);
            return rails;
        }

        static GameObject[] Stores(Transform[] rails, VehicleMissile model, float scale)
        {
            Transform source = model.transform.Find("Corpo");
            var stores = new GameObject[rails.Length];
            for (int i = 0; i < rails.Length; i++)
            {
                GameObject store = BuildKit.NewObject("Arma", rails[i], Layers.vehicle);
                store.transform.localScale = source.localScale * scale;
                BuildKit.AddMesh(store, source.GetComponent<MeshFilter>().sharedMesh, source.GetComponent<MeshRenderer>().sharedMaterial);
                stores[i] = store;
            }
            return stores;
        }

        static Transform[] Reversed(Transform[] rails)
        {
            var back = (Transform[])rails.Clone();
            System.Array.Reverse(back);
            return back;
        }

        static VehicleStation Cannon(Transform muzzle, int capacity) => new VehicleStation { title = "Canhão 20 mm", kind = VehicleWeaponKind.Gun, seat = 0, turret = -1, muzzles = new[] { muzzle }, ammo = "municao_20mm", capacity = capacity, interval = 0.075f, damage = 36f, structureDamage = 15f, blastRadius = 1.3f, blastDamage = 12f, speed = 430f, gravity = 0.15f, range = 760f, spread = 0.22f, voice = GunVoice.Minigun, voicePitch = 0.72f, voiceVolume = 1.15f, flash = 1.7f, kick = 0f, shake = 0.035f };

        static VehicleStation Guided(int seat, int capacity, Transform[] muzzles, GameObject[] stores, VehicleMissile missile) => new VehicleStation { title = "Mísseis guiados", kind = VehicleWeaponKind.GuidedMissile, seat = seat, turret = -1, muzzles = muzzles, stores = stores, ammo = "missil_guiado", capacity = capacity, interval = 0.9f, damage = 0f, structureDamage = 460f, blastRadius = 5.5f, blastDamage = 340f, speed = 175f, gravity = 0f, range = 950f, spread = 0f, lockAngle = 15f, turnRate = 110f, missile = missile, voice = GunVoice.Rocket, voicePitch = 1.05f, voiceVolume = 1.1f, flash = 0f, kick = 0f, shake = 0.1f };

        static VehicleStation Bombs(int capacity, float interval, Transform[] muzzles, GameObject[] stores, VehicleMissile bomb) => new VehicleStation { title = "Bombas", kind = VehicleWeaponKind.DumbBomb, seat = 0, turret = -1, muzzles = muzzles, stores = stores, ammo = "bomba_aerea", capacity = capacity, interval = interval, damage = 0f, structureDamage = 950f, blastRadius = 9f, blastDamage = 440f, speed = 20f, gravity = 1.35f, range = 1600f, spread = 0f, missile = bomb, voice = GunVoice.Suppressed, voicePitch = 0.5f, voiceVolume = 0.8f, flash = 0f, kick = 0f, shake = 0.06f };

        static VehicleJet BeginJet(out VehicleForge forge, string kind, string title, float mass, Swatch[] paints, Dictionary<Swatch, Swatch>[] swaps)
        {
            forge = VehicleForge.Begin<VehicleJet>(kind, "AR/" + kind);
            var jet = (VehicleJet)forge.vehicle;
            jet.displayName = title;
            Rigidbody rigid = forge.Mass(mass);
            rigid.linearDamping = 0f;
            rigid.angularDamping = 0.05f;
            jet.crashExplodes = true;
            jet.crashSpeed = 22f;
            jet.gentleSpeed = 5f;
            jet.crashWear = 0.5f;
            jet.blastRadius = 8f;
            jet.blastDamage = 170f;
            jet.blastStructure = 260f;
            jet.freshHealth = new Vector2(0.7f, 1f);
            jet.freshFuel = new Vector2(0.3f, 0.6f);
            forge.Painted("Corpo", paints, swaps);
            Transform inside = forge.Part("Interior");
            Transform stick = forge.Part("Manche");
            Transform lever = forge.Part("Manete");
            jet.stick = stick;
            jet.lever = lever;
            jet.screen = forge.Part("Tela", null, forge.glow, false).GetComponent<MeshRenderer>();
            jet.detailed = new[] { Skin(inside), jet.screen, Skin(stick), Skin(lever) };
            Transform glass;
            if (forge.Has("CanopiArco"))
            {
                Transform axis = Holder("Canopi", forge.body, forge.At("CanopiArco", Vector3.up * 2.3f));
                forge.Part("CanopiArco", axis);
                glass = forge.Part("Vidro", axis, forge.glass, false);
                jet.canopy = axis;
            }
            else glass = forge.Part("Vidro", null, forge.glass, false);
            jet.panes = new[] { Skin(glass) };
            jet.legs = new[] { forge.Painted("TremF", paints, swaps), forge.Painted("TremE", paints, swaps), forge.Painted("TremD", paints, swaps) };
            jet.wheels = new[] { forge.At("Trem0", Vector3.forward), forge.At("Trem1", Vector3.left), forge.At("Trem2", Vector3.right) };
            jet.lampLit = forge.lit;
            jet.lampGlow = forge.glow;
            jet.navigation = new[] { VehicleHeliBuilder.Lamp(forge, "LuzEsquerda"), VehicleHeliBuilder.Lamp(forge, "LuzDireita") };
            jet.beacon = VehicleHeliBuilder.Lamp(forge, "LuzTopo");
            jet.strobe = VehicleHeliBuilder.Lamp(forge, "LuzCauda");
            Light spot = forge.Headlight("Farol", new Vector3(0f, 0.8f, 1.6f), 90f, 90f);
            spot.transform.localRotation = Quaternion.Euler(8f, 0f, 0f);
            Light panel = forge.Cabin(forge.At("Banco0", Vector3.up * 2f) + new Vector3(0f, 0.72f, 0.55f));
            panel.range = 1.8f;
            panel.intensity = 0.25f;
            jet.headlights = new[] { spot, panel };
            return jet;
        }

        static Transform[] Moving(VehicleForge forge, Swatch[] paints, Dictionary<Swatch, Swatch>[] swaps, params string[] parts)
        {
            var made = new List<Transform>();
            foreach (string part in parts)
            {
                if (forge.Has(part)) made.Add(forge.Painted(part, paints, swaps));
            }
            return made.ToArray();
        }

        static void Burners(VehicleForge forge, VehicleJet jet, int count)
        {
            jet.flames = new Transform[count];
            Vector3 middle = Vector3.zero;
            jet.burners = new ParticleSystem[count];
            for (int i = 0; i < count; i++)
            {
                jet.flames[i] = forge.Part("Fogo" + i, null, forge.glow, false);
                middle += jet.flames[i].position / count;
                float wide = count > 1 ? 0.78f : 1f;
                jet.burners[i] = FxParticles.Add(forge.root.transform, new FxSpec { name = "Turbo" + i, kind = FxKind.Glow, material = FireMaterials.ember, loop = true, world = false, rate = 170f, life = new Vector2(0.09f, 0.17f), speed = new Vector2(15f, 25f), size = new Vector2(0.42f, 0.72f) * wide, turn = new Vector2(0f, 360f), shape = ParticleSystemShapeType.Cone, angle = 1.6f, radius = 0.2f * wide, shapeTurn = new Vector3(0f, 180f, 0f), position = jet.flames[i].position, colorA = new Color(1f, 0.42f, 0.1f, 0.85f), colorB = new Color(1f, 0.78f, 0.36f, 0.85f), grow = FxParticles.Curve((0f, 1f), (0.4f, 0.8f), (1f, 0.12f)), fade = FxParticles.Alpha((0f, 1f), (0.6f, 0.7f), (1f, 0f)) });
                jet.flames[i].gameObject.SetActive(false);
            }
            Transform holder = Holder("LuzTurbina", forge.body, middle + Vector3.back * 0.9f);
            var lamp = holder.gameObject.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.range = 13f;
            lamp.color = new Color(1f, 0.56f, 0.2f, 1f);
            lamp.shadows = LightShadows.None;
            lamp.enabled = false;
            jet.flameLight = lamp;
        }

        static TrailRenderer Vapor(VehicleForge forge, Vector3 at, float width)
        {
            Transform holder = Holder("Rastro", forge.body, at);
            var trail = holder.gameObject.AddComponent<TrailRenderer>();
            trail.time = 1.3f;
            trail.minVertexDistance = 1.5f;
            trail.widthMultiplier = width;
            trail.widthCurve = FxParticles.Curve((0f, 0.35f), (0.3f, 0.7f), (1f, 1f));
            trail.colorGradient = FxParticles.Fade((0f, Color.white, 0.5f), (0.4f, Color.white, 0.24f), (1f, Color.white, 0f));
            trail.sharedMaterial = FireMaterials.vapor;
            trail.shadowCastingMode = ShadowCastingMode.Off;
            trail.receiveShadows = false;
            trail.alignment = LineAlignment.View;
            trail.textureMode = LineTextureMode.Stretch;
            trail.emitting = false;
            return trail;
        }

        static void Finish(VehicleForge forge, VehicleJet jet, Vector3 engine, float depth, params Vector3[] tips)
        {
            jet.vapors = System.Array.ConvertAll(tips, tip => Vapor(forge, tip, 0.34f));
            Material puff = FireMaterials.dust != null ? FireMaterials.dust : BuildKit.Load<Material>(AssetPaths.materials + "/Fx/FxDustLit.mat");
            jet.touchDust = FxParticles.Add(forge.root.transform, new FxSpec { name = "Toque", kind = FxKind.Volume, material = puff, count = 16, life = new Vector2(0.5f, 1.2f), speed = new Vector2(1f, 3.5f), size = new Vector2(0.7f, 1.5f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-30f, 30f), shape = ParticleSystemShapeType.Box, shapeScale = new Vector3(Mathf.Abs(jet.wheels[2].x) * 2.2f, 0.1f, 0.5f), position = new Vector3(0f, 0.15f, jet.wheels[1].z), rise = new Vector2(0.3f, 1.1f), drag = 0.12f, dragSpeed = 0.8f, framePower = 0.7f, fade = FxParticles.Alpha((0f, 0f), (0.1f, 0.5f), (0.5f, 0.25f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.5f), (1f, 1.8f)), fudge = 2f });
            Transform holder = Holder("Som", forge.root.transform, engine);
            var sound = holder.gameObject.AddComponent<JetSound>();
            sound.roar = VehicleHeliBuilder.Speaker(holder, "Ronco", SfxId.EngineIdle, 460f);
            sound.whine = VehicleHeliBuilder.Speaker(holder, "Turbina", SfxId.EngineIdle, 170f);
            sound.burner = VehicleHeliBuilder.Speaker(holder, "PosCombustor", SfxId.EngineIdle, 380f);
            sound.wind = VehicleHeliBuilder.Speaker(holder, "VentoVoo", SfxId.EngineIdle, 30f);
            sound.wind.flat = true;
            sound.depth = depth;
            jet.sound = sound;
            forge.Effects(forge.At("Fumaca", engine), 1.4f, new Vector3(0f, 0.2f, jet.wheels[1].z));
            forge.Save();
        }

        static void Solid(VehicleForge forge, string name, params Vector3[] points)
        {
            var triangles = new List<int>();
            for (int i = 0; i + 2 < points.Length; i++) triangles.AddRange(new[] { i, i + 1, i + 2 });
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.SetUVs(0, new Vector2[points.Length]);
            mesh.RecalculateBounds();
            Transform holder = Holder(name, forge.root.transform, Vector3.zero);
            var shape = holder.gameObject.AddComponent<MeshCollider>();
            shape.convex = true;
            shape.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(slickPath);
            shape.sharedMesh = BuildKit.SaveMesh(mesh, VehicleForge.meshFolder + "/" + forge.vehicle.kind + "_" + name + ".asset");
            forge.Solid(shape);
        }

        static void Pilot(VehicleForge forge, VehicleJet jet)
        {
            Transform right = forge.Point("MaoDireita", Vector3.up * 2f, jet.stick);
            Transform left = forge.Point("MaoEsquerda", Vector3.up * 2f, jet.lever);
            forge.Seat("Piloto", "Banco0", new Vector3(0f, 1.74f, 1.55f), 0f, 13f, false, left, right);
        }

        static void BuildFalcon()
        {
            VehicleJet jet = BeginJet(out VehicleForge forge, "f16", "Caça F-16", 4200f, falconPaints, FalconSwaps());
            jet.maxHealth = 700f;
            jet.tankLiters = 90f;
            jet.tankSeconds = 420f;
            jet.topSpeed = jet.boostSpeed;
            jet.centerOfMass = new Vector3(0f, 1.6f, 0f);
            jet.shape = new Bounds(new Vector3(0f, 1.65f, 0.7f), new Vector3(1.9f, 2.1f, 7.6f));
            jet.chaseDistance = 12.5f;
            jet.chaseHeight = 3f;
            jet.chasePitch = 6f;
            jet.legFolds = new[] { new Vector3(88f, 0f, 0f), new Vector3(-86f, 0f, 34f), new Vector3(-86f, 0f, -34f) };
            jet.stabs = Moving(forge, falconPaints, FalconSwaps(), "EstabE", "EstabD");
            jet.flaps = Moving(forge, falconPaints, FalconSwaps(), "FlapE", "FlapD");
            jet.rudders = Moving(forge, falconPaints, FalconSwaps(), "Leme");
            Burners(forge, jet, 1);
            forge.Chassis(null, new Vector3(0f, 1.7f, 2.84f), new Vector3(0.96f, 0.86f, 4.36f), 0.3f);
            forge.Chassis(null, new Vector3(0f, 1.7f, -1.31f), new Vector3(1.32f, 1.1f, 4.7f), 0.35f);
            forge.Chassis(null, new Vector3(0f, 1.02f, 0.7f), new Vector3(0.96f, 0.6f, 2.94f), 0.16f);
            forge.Chassis(null, new Vector3(0f, 2.77f, -2.8f), new Vector3(0.16f, 1.34f, 1.24f), 0.06f);
            forge.Chassis(null, new Vector3(0f, 2.45f, 1.51f), new Vector3(0.72f, 0.8f, 2.44f), 0.24f);
            for (int side = -1; side <= 1; side += 2) Solid(forge, side < 0 ? "AsaE" : "AsaD", new Vector3(side * 0.48f, 1.64f, 0.7f), new Vector3(side * 0.48f, 1.84f, 0.7f), new Vector3(side * 0.48f, 1.64f, -1.86f), new Vector3(side * 0.48f, 1.84f, -1.86f), new Vector3(side * 3.2f, 1.66f, -1.14f), new Vector3(side * 3.2f, 1.76f, -1.14f), new Vector3(side * 3.2f, 1.66f, -1.86f), new Vector3(side * 3.2f, 1.76f, -1.86f));
            forge.Hull("Nariz", new Vector3(0f, 1.7f, 3.4f), new Vector3(0.82f, 0.8f, 3.4f));
            forge.Hull("Corpo", new Vector3(0f, 1.72f, -0.94f), new Vector3(1.36f, 1.1f, 5.45f));
            forge.Hull("Entrada", new Vector3(0f, 0.96f, 0.7f), new Vector3(0.96f, 0.5f, 3.1f));
            forge.Hull("Asas", new Vector3(0f, 1.72f, -1.05f), new Vector3(6.1f, 0.16f, 1.5f));
            forge.Hull("Leme", new Vector3(0f, 2.78f, -2.8f), new Vector3(0.16f, 1.26f, 1.1f));
            Pilot(forge, jet);
            VehicleMissile guided = VehicleMissileBuilder.Guided();
            VehicleMissile bomb = VehicleMissileBuilder.Bomb();
            Transform[] rails = Rails(forge, 0, 4);
            Transform[] racks = Rails(forge, 4, 2);
            forge.Arm(new VehicleTurret[0], Cannon(forge.Point("Canhao", new Vector3(-0.6f, 2f, 2f)), 240), Guided(0, 4, Reversed(rails), Stores(rails, guided, 0.85f), guided), Bombs(2, 0.4f, Reversed(racks), Stores(racks, bomb, 0.85f), bomb));
            jet.chaseAnchor = forge.Point("MiraCamera", new Vector3(0f, 2.7f, -0.6f));
            Finish(forge, jet, new Vector3(0f, 1.7f, -3.1f), 1f, new Vector3(-3.2f, 1.7f, -1.93f), new Vector3(3.2f, 1.7f, -1.93f));
        }

        static void BuildHornet()
        {
            VehicleJet jet = BeginJet(out VehicleForge forge, "f18", "Caça F-18", 5600f, hornetPaints, HornetSwaps());
            jet.maxHealth = 850f;
            jet.tankLiters = 110f;
            jet.tankSeconds = 420f;
            jet.cruiseSpeed = 48f;
            jet.fastSpeed = 61f;
            jet.boostSpeed = 80f;
            jet.turnRate = 57f;
            jet.climbRate = 45f;
            jet.agility = 2.2f;
            jet.topSpeed = jet.boostSpeed;
            jet.inertia = new Vector3(13000f, 15000f, 5600f);
            jet.centerOfMass = new Vector3(0f, 1.6f, 0f);
            jet.shape = new Bounds(new Vector3(0f, 1.65f, 0.95f), new Vector3(2.3f, 2.1f, 8.5f));
            jet.chaseDistance = 13.5f;
            jet.chaseHeight = 3f;
            jet.chasePitch = 6f;
            jet.legFolds = new[] { new Vector3(-88f, 0f, 0f), new Vector3(86f, 0f, 26f), new Vector3(86f, 0f, -26f) };
            jet.stabs = Moving(forge, hornetPaints, HornetSwaps(), "EstabE", "EstabD");
            jet.flaps = Moving(forge, hornetPaints, HornetSwaps(), "FlapE", "FlapD");
            jet.rudders = Moving(forge, hornetPaints, HornetSwaps(), "LemeE", "LemeD");
            Burners(forge, jet, 2);
            forge.Chassis(null, new Vector3(0f, 1.7f, 3.45f), new Vector3(0.96f, 0.86f, 4.9f), 0.3f);
            forge.Chassis(null, new Vector3(0f, 1.7f, -1.71f), new Vector3(1.98f, 1.1f, 5.03f), 0.35f);
            forge.Chassis(null, new Vector3(0f, 2.5f, 2.6f), new Vector3(0.72f, 0.8f, 3.42f), 0.24f);
            for (int side = -1; side <= 1; side += 2)
            {
                Solid(forge, side < 0 ? "AsaE" : "AsaD", new Vector3(side * 0.48f, 1.8f, 1.46f), new Vector3(side * 0.48f, 1.98f, 1.46f), new Vector3(side * 0.48f, 1.8f, -1.64f), new Vector3(side * 0.48f, 1.98f, -1.64f), new Vector3(side * 3.62f, 1.72f, -0.72f), new Vector3(side * 3.62f, 1.82f, -0.72f), new Vector3(side * 3.62f, 1.72f, -1.48f), new Vector3(side * 3.62f, 1.82f, -1.48f));
                Solid(forge, side < 0 ? "DerivaE" : "DerivaD", new Vector3(side * 0.59f, 2.1f, -1.26f), new Vector3(side * 0.74f, 2.1f, -1.26f), new Vector3(side * 0.59f, 2.1f, -2.93f), new Vector3(side * 0.74f, 2.1f, -2.93f), new Vector3(side * 1.12f, 3.34f, -2.48f), new Vector3(side * 1.22f, 3.34f, -2.48f), new Vector3(side * 1.12f, 3.34f, -3.24f), new Vector3(side * 1.22f, 3.34f, -3.24f));
                forge.Hull("Deriva", new Vector3(side * 0.93f, 2.7f, -2.44f), new Vector3(0.16f, 1.34f, 1.22f), Quaternion.Euler(0f, 0f, -side * 22f));
            }
            forge.Hull("Nariz", new Vector3(0f, 1.7f, 4f), new Vector3(0.82f, 0.8f, 3.94f));
            forge.Hull("Corpo", new Vector3(0f, 1.72f, -1.16f), new Vector3(2.06f, 1.1f, 6f));
            forge.Hull("Asas", new Vector3(0f, 1.82f, -0.8f), new Vector3(7f, 0.16f, 1.52f));
            Pilot(forge, jet);
            VehicleSeat mate = forge.Seat("Copiloto", "Banco1", new Vector3(0f, 1.8f, 2.06f), 0f, 13f, false);
            mate.viewLimit = 120f;
            VehicleMissile guided = VehicleMissileBuilder.Guided();
            VehicleMissile bomb = VehicleMissileBuilder.Bomb();
            Transform[] tips = Rails(forge, 0, 2);
            Transform[] rails = Rails(forge, 2, 2);
            Transform[] racks = Rails(forge, 4, 4);
            Transform eye = Holder("Sensor", forge.body, new Vector3(0f, 1.3f, 2.79f));
            Transform tilt = Holder("SensorAltura", eye, eye.position);
            var sensor = new VehicleTurret { seat = 1, yaw = eye, pitch = tilt, sight = Holder("SensorMira", forge.body, new Vector3(0f, 2.56f, 2.03f)), yawLimits = new Vector2(-180f, 180f), pitchLimits = new Vector2(-80f, 70f), yawSpeed = 300f, pitchSpeed = 240f, zoomFov = 20f };
            VehicleStation own = Guided(0, 2, Reversed(tips), Stores(tips, guided, 0.85f), guided);
            VehicleStation his = Guided(1, 2, Reversed(rails), Stores(rails, guided, 0.85f), guided);
            his.turret = 0;
            his.lockAngle = 9f;
            his.turnRate = 150f;
            forge.Arm(new[] { sensor }, Cannon(forge.Point("Canhao", new Vector3(0f, 2f, 6.4f)), 300), own, Bombs(4, 0.35f, Reversed(racks), Stores(racks, bomb, 0.85f), bomb), his);
            jet.chaseAnchor = forge.Point("MiraCamera", new Vector3(0f, 2.7f, -0.4f));
            Finish(forge, jet, new Vector3(0f, 1.7f, -3.55f), 0.93f, new Vector3(-3.62f, 1.77f, -1.64f), new Vector3(3.62f, 1.77f, -1.64f));
        }

        static void BuildGhost()
        {
            Dictionary<Swatch, Swatch>[] plain = { Swap() };
            VehicleJet jet = BeginJet(out VehicleForge forge, "b2", "Bombardeiro B-2", 14000f, ghostPaints, plain);
            jet.maxHealth = 1600f;
            jet.tankLiters = 180f;
            jet.tankSeconds = 600f;
            jet.cruiseSpeed = 42f;
            jet.fastSpeed = 50f;
            jet.boostSpeed = 60f;
            jet.slowSpeed = 21f;
            jet.thrust = 12f;
            jet.turnRate = 33f;
            jet.climbRate = 27f;
            jet.bankLimit = 46f;
            jet.climbLimit = 38f;
            jet.diveLimit = 40f;
            jet.agility = 1.6f;
            jet.topSpeed = jet.boostSpeed;
            jet.inertia = new Vector3(60000f, 120000f, 90000f);
            jet.centerOfMass = new Vector3(0f, 1.6f, 0f);
            jet.shape = new Bounds(new Vector3(0f, 1.7f, 0f), new Vector3(4.6f, 1.7f, 5.4f));
            jet.chaseDistance = 16f;
            jet.chaseHeight = 3.4f;
            jet.chasePitch = 9f;
            jet.legFolds = new[] { new Vector3(88f, 0f, 0f), new Vector3(-88f, 0f, 0f), new Vector3(-88f, 0f, 0f) };
            jet.bayDoors = Moving(forge, ghostPaints, plain, "PortaBombaE", "PortaBombaD");
            jet.bayStation = 0;
            Solid(forge, "Centro", new Vector3(0f, 1.42f, 2.7f), new Vector3(-1.2f, 1.4f, 1.9f), new Vector3(1.2f, 1.4f, 1.9f), new Vector3(0f, 1.02f, 1.1f), new Vector3(-2.1f, 1.22f, 0f), new Vector3(2.1f, 1.22f, 0f), new Vector3(0f, 0.98f, -0.9f), new Vector3(-2.2f, 1.4f, -2.6f), new Vector3(2.2f, 1.4f, -2.6f), new Vector3(-2.2f, 1.75f, 0.7f), new Vector3(2.2f, 1.75f, 0.7f), new Vector3(0f, 2.1f, 1.95f), new Vector3(-0.7f, 2.6f, 0.7f), new Vector3(0.7f, 2.6f, 0.7f), new Vector3(-0.7f, 2.52f, -0.3f), new Vector3(0.7f, 2.52f, -0.3f), new Vector3(0f, 1.9f, -1.7f));
            for (int side = -1; side <= 1; side += 2)
            {
                Solid(forge, side < 0 ? "AsaE" : "AsaD", new Vector3(side * 1.9f, 1.22f, 1.43f), new Vector3(side * 1.9f, 1.72f, 1f), new Vector3(side * 1.9f, 1.32f, -2.2f), new Vector3(side * 1.9f, 1.54f, -2.2f), new Vector3(side * 6.7f, 1.36f, -1.74f), new Vector3(side * 6.7f, 1.49f, -1.74f), new Vector3(side * 6.33f, 1.36f, -3.1f), new Vector3(side * 6.33f, 1.49f, -3.1f));
                forge.Hull("Asa", new Vector3(side * 4.15f, 1.44f, -1.08f), new Vector3(5.6f, 0.3f, 1.8f), Quaternion.Euler(0f, side * 33f, 0f));
            }
            forge.Hull("Corpo", new Vector3(0f, 1.5f, -0.25f), new Vector3(4.2f, 0.85f, 3.5f));
            forge.Hull("Nariz", new Vector3(0f, 1.42f, 1.85f), new Vector3(1.6f, 0.55f, 1.1f));
            forge.Hull("Cabine", new Vector3(0f, 2.2f, 0.3f), new Vector3(1.9f, 0.86f, 2f));
            Pilot(forge, jet);
            forge.Seat("Copiloto", "Banco1", new Vector3(0.42f, 1.55f, 0.56f), 0f, 13f, false);
            VehicleMissile bomb = VehicleMissileBuilder.Bomb();
            forge.Arm(new VehicleTurret[0], Bombs(16, 0.16f, Rails(forge, 0, 4), new GameObject[0], bomb));
            forge.Trunk("Carga do bombardeiro", 6, 4, new Vector3(0f, 1.2f, -1.7f), new Vector3(1.4f, 0.4f, 0.7f));
            jet.chaseAnchor = forge.Point("MiraCamera", new Vector3(0f, 2.9f, -1.1f));
            Finish(forge, jet, new Vector3(0f, 1.6f, -1.5f), 0.72f, new Vector3(-6.63f, 1.42f, -2.85f), new Vector3(6.63f, 1.42f, -2.85f));
        }
    }
}
