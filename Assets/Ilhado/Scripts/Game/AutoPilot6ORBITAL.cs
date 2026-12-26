using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        static OrbitalSystem orbit => OrbitalSystem.instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterOrbital()
        {
            RegisterMole();
            Mode("o6Look", OrbitalLook);
            Mode("o6Siege", OrbitalSiege);
            Mode("o6Base", OrbitalBase);
            Mode("o6Item", OrbitalItem);
            Mode("o6Late", OrbitalLate);
            AutoPilot.ShareMode("o6Late");
            Mode("o6Rock", OrbitalRock);
            Mode("o6Scenes", OrbitalScenes);
        }

        static void Tune()
        {
            OrbitalLibrary library = OrbitalLibrary.instance;
            string changes = Option("-o6Set", string.Empty);
            if (library == null || library.rig == null || changes.Length == 0) return;
            var rig = library.rig.GetComponent<OrbitalRig>();
            foreach (string change in changes.Split(';'))
            {
                int equals = change.IndexOf('=');
                int dot = change.IndexOf('.');
                if (equals < 0 || dot < 0) continue;
                string owner = change.Substring(0, dot);
                string name = change.Substring(dot + 1, equals - dot - 1);
                string[] parts = change.Substring(equals + 1).Split(',');
                var value = new Vector4();
                for (int i = 0; i < parts.Length && i < 4; i++) value[i] = float.Parse(parts[i], CultureInfo.InvariantCulture);
                if (owner == "fx")
                {
                    TuneParticles(rig, name, value, parts.Length);
                    continue;
                }
                object holder = owner == "rig" ? rig : owner == "sky" && name[0] != '_' ? rig.sky : null;
                if (holder != null)
                {
                    FieldInfo field = holder.GetType().GetField(name);
                    if (field == null) continue;
                    if (field.FieldType == typeof(float)) field.SetValue(holder, value.x);
                    else if (field.FieldType == typeof(Color)) field.SetValue(holder, new Color(value.x, value.y, value.z, value.w));
                    else if (field.FieldType == typeof(Vector4)) field.SetValue(holder, value);
                    continue;
                }
                Renderer target = owner == "beam" ? rig.beam : owner == "guide" ? rig.guides[0] : owner == "pilot" ? rig.pilot : owner == "ground" ? rig.ground : owner == "sky" ? rig.sky.dome : owner == "bubble" ? rig.bubble : owner == "ember" ? Emitter(rig, "Brilho") : rig.hoops[0];
                Material material = target.sharedMaterial;
                int id = Shader.PropertyToID(name);
                if (!material.HasProperty(id)) pilot.Note("sem propriedade " + change);
                else if (parts.Length == 1) material.SetFloat(id, value.x);
                else if (name.Contains("Color") || name == "_Tone" || name == "_Char") material.SetColor(id, new Color(value.x, value.y, value.z, value.w));
                else material.SetVector(id, value);
            }
        }

        static Renderer Emitter(OrbitalRig rig, string title)
        {
            foreach (ParticleSystem system in rig.GetComponentsInChildren<ParticleSystem>(true))
            {
                if (system.name == title) return system.GetComponent<ParticleSystemRenderer>();
            }
            return rig.hoops[0];
        }

        static void TuneParticles(OrbitalRig rig, string path, Vector4 value, int parts)
        {
            int dot = path.IndexOf('.');
            if (dot < 0) return;
            string title = path.Substring(0, dot);
            string what = path.Substring(dot + 1);
            float high = parts > 1 ? value.y : value.x;
            foreach (ParticleSystem system in rig.GetComponentsInChildren<ParticleSystem>(true))
            {
                if (system.name != title) continue;
                ParticleSystem.MainModule main = system.main;
                ParticleSystem.EmissionModule emission = system.emission;
                if (what == "size") main.startSize = new ParticleSystem.MinMaxCurve(value.x, high);
                else if (what == "life") main.startLifetime = new ParticleSystem.MinMaxCurve(value.x, high);
                else if (what == "speed") main.startSpeed = new ParticleSystem.MinMaxCurve(value.x, high);
                else if (what == "rate") emission.rateOverTimeMultiplier = value.x;
                else if (what == "limit") main.maxParticles = Mathf.RoundToInt(value.x);
                else if (what == "off") system.gameObject.SetActive(false);
                else if (what == "alpha")
                {
                    ParticleSystem.MinMaxGradient tone = main.startColor;
                    Color from = tone.colorMin;
                    Color to = tone.colorMax;
                    from.a *= value.x;
                    to.a *= value.x;
                    main.startColor = new ParticleSystem.MinMaxGradient(from, to);
                }
                else if (what == "count" && emission.burstCount > 0)
                {
                    ParticleSystem.Burst burst = emission.GetBurst(0);
                    burst.count = value.x;
                    emission.SetBurst(0, burst);
                }
                else if (what == "radius")
                {
                    ParticleSystem.ShapeModule shape = system.shape;
                    shape.radius = value.x;
                }
            }
        }

        static Vector3 Vantage(Vector3 site, float distance, float lift)
        {
            TerrainGenerator terrain = Game.terrain;
            float best = float.MinValue;
            Vector3 chosen = site + new Vector3(distance, lift, 0f);
            float half = terrain.mapWorldSize * 0.5f - 12f;
            for (int i = 0; i < 48; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 7.5f, 0f) * Vector3.forward;
                Vector3 spot = site + way * distance;
                if (Mathf.Abs(spot.x) > half || Mathf.Abs(spot.z) > half) continue;
                float ground = Mathf.Max(terrain.SurfaceHeight(spot.x, spot.z), terrain.seaLevel);
                spot.y = ground + lift;
                float clear = 0f;
                for (int k = 1; k < 24; k++)
                {
                    float share = k / 24f;
                    Vector3 mid = Vector3.Lerp(spot, site + Vector3.up * 3f, share);
                    float over = mid.y - terrain.GetHeight(mid.x, mid.z) - 1.5f;
                    clear += Mathf.Min(0f, over);
                }
                if (Physics.Linecast(spot, site + Vector3.up * Mathf.Min(30f, distance * 0.4f), Layers.groundMask, QueryTriggerInteraction.Ignore)) clear -= 30f;
                if (ground <= terrain.seaLevel + 0.05f) clear -= 8f;
                if (clear <= best) continue;
                best = clear;
                chosen = spot;
            }
            return chosen;
        }

        static IEnumerator OrbitalLook()
        {
            Tune();
            Vector3 site = Clearing(int.Parse(Option("-o6Site", "0")));
            string[] periods = Option("-o6Periods", "dia,noite").Split(',');
            string[] ranges = Option("-o6Ranges", "20,60,200,1000").Split(',');
            string[] stamps = Option("-o6Times", "1.2,3.5,5.4,6.15,6.42,6.5,6.65,6.9,7.4,8.6,10.5,12.8,13.75,14.2,15.5,18,24,40").Split(',');
            player.model.gameObject.SetActive(false);
            var spots = new List<Vector3>();
            foreach (string range in ranges)
            {
                float distance = float.Parse(range, CultureInfo.InvariantCulture);
                spots.Add(Vantage(site, distance, distance < 60f ? 1.7f : distance < 400f ? 2.2f : 3.5f));
            }
            foreach (string period in periods)
            {
                bool night = period == "noite";
                SetClock(night, night ? 0.4f : period == "tarde" ? 0.93f : 0.4f);
                yield return MovePlayer(site + new Vector3(0f, 0f, -34f));
                yield return new WaitForSeconds(night ? 5f : 1.5f);
                for (int k = 0; k < spots.Count; k++)
                {
                    OrbitalSky.watch = spots[k];
                    yield return null;
                    Snap($"{period}_{ranges[k]}_0000", spots[k], Focus(site, spots[k]), 70f);
                }
                OrbitalData strike = orbit.ServerLaunch(player.OwnerClientId, site);
                for (int i = 0; i < stamps.Length; i++)
                {
                    float time = float.Parse(stamps[i], CultureInfo.InvariantCulture);
                    while (orbit.clock - strike.time < time) yield return null;
                    for (int k = 0; k < spots.Count; k++)
                    {
                        OrbitalSky.watch = spots[k];
                        yield return null;
                        yield return new WaitForEndOfFrame();
                        Snap($"{period}_{ranges[k]}_{Mathf.RoundToInt(time * 100f):0000}", spots[k], Focus(site, spots[k]), 70f);
                    }
                }
                OrbitalSky.watch = null;
                Develop();
                orbit.strikes.Clear();
                fires.ServerExtinguishAll();
                yield return new WaitForSeconds(1.5f);
            }
            player.model.gameObject.SetActive(true);
        }

        static Vector3 Focus(Vector3 site, Vector3 spot)
        {
            Vector3 flat = site - spot;
            flat.y = 0f;
            float distance = flat.magnitude;
            return site + Vector3.up * (distance < 60f ? distance * 0.42f : distance * 0.3f);
        }

        static List<StructurePiece> Bunker(Vector3 site, BuildTier tier, int storeys, float strength)
        {
            var pieces = new List<StructurePiece>();
            void Raise(PieceKind kind, Vector3 position, float yaw)
            {
                BuildPiece piece = PieceOf(kind, tier);
                StructurePiece built = piece == null ? null : Game.building.ServerSpawnFor(piece, position, Quaternion.Euler(0f, yaw, 0f), player);
                if (built == null) return;
                if (strength > 3600f) built.ServerSetLevel(strength > 6000f ? 2 : 1);
                built.health.Value = strength;
                pieces.Add(built);
            }
            float top = float.MinValue;
            for (int x = -1; x <= 1; x++)
            {
                for (int z = -1; z <= 1; z++) top = Mathf.Max(top, Game.terrain.SurfaceHeight(site.x + x * 3f, site.z + z * 3f));
            }
            Vector3 origin = new Vector3(site.x, top + 0.2f, site.z);
            for (int x = -1; x <= 1; x++)
            {
                for (int z = -1; z <= 1; z++) Raise(PieceKind.Foundation, origin + new Vector3(x * 3f, 0f, z * 3f), 0f);
            }
            for (int s = 0; s < storeys; s++)
            {
                Vector3 level = origin + Vector3.up * (s * BuildingSystem.storeyHeight);
                for (int k = -1; k <= 1; k++)
                {
                    Raise(PieceKind.Wall, level + new Vector3(k * 3f, 0f, 4.5f), 0f);
                    Raise(k == 0 && s == 0 ? PieceKind.Doorway : PieceKind.Wall, level + new Vector3(k * 3f, 0f, -4.5f), 180f);
                    Raise(PieceKind.Wall, level + new Vector3(4.5f, 0f, k * 3f), 90f);
                    Raise(PieceKind.Wall, level + new Vector3(-4.5f, 0f, k * 3f), 270f);
                }
                for (int x = -1; x <= 1; x++)
                {
                    for (int z = -1; z <= 1; z++) Raise(PieceKind.Floor, level + new Vector3(x * 3f, BuildingSystem.storeyHeight, z * 3f), 0f);
                }
            }
            return pieces;
        }

        static StructurePiece Furnish(string id, Vector3 position)
        {
            BuildPiece piece = Game.data.buildCatalog.Find(id);
            return piece == null ? null : Game.building.ServerSpawnFor(piece, position, Quaternion.identity, player);
        }

        static void Tally(string title, List<StructurePiece> pieces, float full, out int alive, out float least, out float most)
        {
            alive = 0;
            least = float.MaxValue;
            most = 0f;
            foreach (StructurePiece piece in pieces)
            {
                if (piece == null || !piece.isAlive) continue;
                alive++;
                least = Mathf.Min(least, piece.health.Value / full);
                most = Mathf.Max(most, piece.health.Value / full);
            }
            pilot.Note($"{title}: {alive} de {pieces.Count} de pé" + (alive > 0 ? $", vida entre {least * 100f:0}% e {most * 100f:0}%" : string.Empty));
        }

        static void Clean(List<StructurePiece> pieces)
        {
            foreach (StructurePiece piece in pieces)
            {
                if (piece != null && piece.IsSpawned) piece.NetworkObject.Despawn(true);
            }
        }

        static IEnumerator OrbitalBase()
        {
            Tune();
            Vector3 site = Clearing(int.Parse(Option("-o6Site", "0")));
            player.model.gameObject.SetActive(false);
            foreach (string period in Option("-o6Periods", "dia,noite").Split(','))
            {
                bool night = period == "noite";
                SetClock(night, night ? 0.4f : 0.4f);
                yield return MovePlayer(site + new Vector3(0f, 0f, -38f));
                yield return new WaitForSeconds(night ? 5f : 1.5f);
                List<StructurePiece> pieces = Bunker(site, BuildTier.Metal, 2, 7000f);
                StructurePiece chest = Furnish("caixa_metal", pieces[4].transform.position + new Vector3(0.8f, 0f, 0.6f));
                yield return new WaitForSeconds(0.6f);
                Vector3 low = Vantage(site, 34f, 1.8f);
                Vector3 up = Vantage(site, 30f, 1.8f) + Vector3.up * 13f;
                OrbitalData strike = orbit.ServerLaunch(player.OwnerClientId, site);
                foreach (string stamp in Option("-o6Times", "3,5.6,6.45,6.9,7.6,8.6,9.8,11,12.4,13.8,15,18,26").Split(','))
                {
                    float time = float.Parse(stamp, CultureInfo.InvariantCulture);
                    while (orbit.clock - strike.time < time) yield return null;
                    foreach ((string name, Vector3 spot) view in new[] { ("chao", low), ("alto", up) })
                    {
                        OrbitalSky.watch = view.spot;
                        yield return null;
                        yield return new WaitForEndOfFrame();
                        Snap($"{period}_{view.name}_{Mathf.RoundToInt(time * 100f):0000}", view.spot, site + Vector3.up * (view.name == "chao" ? 8f : 3f), 70f);
                    }
                }
                OrbitalSky.watch = null;
                Develop();
                Clean(pieces);
                if (chest != null && chest.IsSpawned) chest.NetworkObject.Despawn(true);
                orbit.strikes.Clear();
                fires.ServerExtinguishAll();
                yield return new WaitForSeconds(1.5f);
            }
        }

        static IEnumerator OrbitalSiege()
        {
            Check(orbit != null, "OrbitalSystem pronto");
            if (orbit == null) yield break;
            SetClock(false, 0.4f);
            Vector3 site = Clearing(0);
            yield return MovePlayer(site + new Vector3(0f, 0f, -45f));
            foreach (float strength in new[] { 1600f, 3500f })
            {
                bool metal = strength > 2000f;
                List<StructurePiece> pieces = Bunker(site, metal ? BuildTier.Metal : BuildTier.Stone, 2, strength);
                Vector3 inside = pieces[4].transform.position;
                StructurePiece chest = Furnish("caixa_madeira", inside + new Vector3(0.8f, 0f, 0.6f));
                StructurePiece bed = Furnish("cama", inside + new Vector3(-0.8f, 0f, 0f));
                yield return new WaitForSeconds(0.5f);
                float begin = Time.time;
                StrikeData strike = air.ServerLaunch(player.OwnerClientId, player.transform.position, site);
                bool early = false;
                while (Time.time - begin < StrikePlan.lastImpact + 1.2f)
                {
                    bool roof = false;
                    foreach (StructurePiece piece in pieces) roof |= piece != null && piece.isAlive && piece.kind == PieceKind.Floor && Mathf.Abs(piece.transform.position.x - inside.x) < 1f && Mathf.Abs(piece.transform.position.z - inside.z) < 1f;
                    if (roof && (chest == null || !chest.isAlive || bed == null || !bed.isAlive)) early = true;
                    yield return null;
                }
                Tally(metal ? "ataque aéreo em base de metal" : "ataque aéreo em base de pedra", pieces, strength, out int alive, out float least, out float most);
                if (metal) Check(alive == pieces.Count && most < 0.12f && least > 0.01f, "metal fica com um fiapo de vida em todas as peças");
                else Check(alive == 0, "pedra cai inteira");
                Check(!early, "baú e cama não quebram antes do telhado");
                Check(metal ? chest != null && chest.isAlive && bed != null && bed.isAlive : (chest == null || !chest.isAlive) && (bed == null || !bed.isAlive), metal ? "o que está dentro do metal sobrevive" : "o que estava dentro caiu junto");
                Clean(pieces);
                if (chest != null && chest.IsSpawned) chest.NetworkObject.Despawn(true);
                if (bed != null && bed.IsSpawned) bed.NetworkObject.Despawn(true);
                while (air.strikes.Count > 0) yield return null;
            }
            foreach (float strength in new[] { 3500f, 7000f })
            {
                List<StructurePiece> pieces = Bunker(site, BuildTier.Metal, 2, strength);
                yield return new WaitForSeconds(0.5f);
                float begin = Time.time;
                orbit.ServerLaunch(player.OwnerClientId, site);
                float worst = 1000f;
                int most = 0;
                int last = pieces.Count;
                float half = 0f;
                while (Time.time - begin < OrbitalPlan.stop + 1f)
                {
                    int alive = 0;
                    foreach (StructurePiece piece in pieces) alive += piece != null && piece.isAlive ? 1 : 0;
                    most = Mathf.Max(most, last - alive);
                    last = alive;
                    if (half <= 0f && alive * 2 < pieces.Count) half = Time.time - begin - OrbitalPlan.ignite;
                    worst = Mathf.Min(worst, 1f / Mathf.Max(0.0001f, Time.unscaledDeltaTime));
                    yield return null;
                }
                Tally($"canhão orbital em metal de {strength:0}", pieces, strength, out int left, out float least, out float most01);
                pilot.Note($"metade caiu {half:0.0} s depois do disparo, no máximo {most} peças num quadro, pior quadro {worst:0} fps");
                if (strength < 6000f) Check(left == 0, $"canhão orbital derruba metal de {strength:0}");
                else
                {
                    Check(left == pieces.Count && least * strength > 650f && most01 * strength < 1231f, $"metal nível 3 fica todo de pé com {least * strength:0} a {most01 * strength:0} de vida");
                    Demolish(pieces, site);
                }
                Clean(pieces);
                orbit.strikes.Clear();
                yield return new WaitForSeconds(1f);
            }
            List<StructurePiece> fresh = Bunker(site, BuildTier.Metal, 2, 7000f);
            yield return new WaitForSeconds(0.5f);
            StructurePiece solid = fresh.First(piece => piece.kind == PieceKind.Wall);
            Charge(solid, site);
            Charge(solid, site);
            Check(solid.isAlive && solid.health.Value > 5600f, $"dois C4 sem orbital mal arranham o nível 3: sobrou {solid.health.Value:0}");
            Clean(fresh);
            Check(!orbit.isBusy, "satélite livre de novo");
        }

        static void Charge(StructurePiece wall, Vector3 site)
        {
            Vector3 normal = wall.transform.forward;
            if (Vector3.Dot(normal, wall.transform.position - site) < 0f) normal = -normal;
            Vector3 point = wall.transform.position + Vector3.up * 1.2f + normal * 0.15f;
            var template = new DamageInfo(0f, point, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.World, DamageInfo.noClient, 0);
            DamageSystem.Explode(point + normal * 0.185f, 3.5f, 150f, 650f, template);
        }

        static void Demolish(List<StructurePiece> pieces, Vector3 site)
        {
            StructurePiece wall = pieces.First(piece => piece.kind == PieceKind.Wall);
            float before = wall.health.Value;
            Charge(wall, site);
            Check(wall.isAlive, $"orbital mais 1 C4 não abre a parede: {before:0} para {wall.health.Value:0}");
            Charge(wall, site);
            Check(!wall.isAlive, "orbital mais 2 C4 abre a parede");
        }

        static IEnumerator OrbitalItem()
        {
            Check(orbit != null, "OrbitalSystem pronto");
            if (orbit == null) yield break;
            SetClock(false, 0.4f);
            Vector3 site = Clearing(int.Parse(Option("-o6Site", "0")));
            ushort item = Game.items.IndexOf(OrbitalSystem.itemId);
            Check(item != 0, "item canhao_orbital existe");
            yield return MovePlayer(site + new Vector3(0f, 0f, -34f));
            Check(orbit.ServerCall(player, site) != null, "sem o controle na mão: recusado");
            DebugCheats.Give(player, OrbitalSystem.itemId, 2);
            yield return new WaitForSeconds(0.3f);
            if (!AirstrikeRadio.HoldsOrbital(player.weapon.heldItem))
            {
                player.inventory.RequestBindHotbarRpc(4, item);
                yield return new WaitForSeconds(0.2f);
                player.inventory.RequestSelectRpc(4);
                yield return new WaitForSeconds(1f);
            }
            Check(AirstrikeRadio.HoldsOrbital(player.weapon.heldItem), "controle orbital na mão");
            yield return Face(site);
            yield return new WaitForSeconds(0.3f);
            pilot.Shot("mao_primeira_pessoa");
            float off = Vector3.Distance(AirstrikeRadio.target, site);
            Check(AirstrikeRadio.isValid && off < 6f, $"círculo segue a mira: {off:0.0} m do ponto");
            Check(!string.IsNullOrEmpty(AirstrikeRadio.prompt) && AirstrikeRadio.prompt.Contains("orbital"), "aviso na tela: " + AirstrikeRadio.prompt);
            Check(orbit.ServerCall(player, player.transform.position + Vector3.forward * 200f) != null, "servidor recusa alvo a 200 m");
            if (Game.pois.TryFind(PoiKind.Trader, out PoiInfo trader))
            {
                string reason = OrbitalPlan.Blocked(trader.position);
                Check(reason != null && OrbitalPlan.Blocked(trader.position + new Vector3(Game.pois.safeZoneRadius + 20f, 0f, 0f)) == null, "zona segura bloqueada: " + reason);
            }
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("mao_terceira_pessoa");
            yield return new WaitForSeconds(0.2f);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.4f);
            Enemy inside = Game.enemies.ServerSpawn("gosma", site + new Vector3(1f, 0.4f, 1f), 1f);
            Enemy outside = Game.enemies.ServerSpawn("gosma", site + new Vector3(24f, 0.4f, 0f), 1f);
            BossBase boss = Game.bosses != null ? Game.bosses.ServerSpawnDebug(string.Empty, site + new Vector3(-4f, 0.5f, -3f)) : null;
            yield return new WaitForSeconds(1.2f);
            float bossBefore = boss != null ? boss.health.Value : 0f;
            float outsideBefore = outside != null ? outside.health.Value : 0f;
            int before = player.inventory.ServerCount(item);
            yield return Face(site);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(0.25f);
            Check(player.weapon.useProgress01 > 0f && orbit.isBusy, "chamando o satélite");
            pilot.Shot("chamando");
            float begin = Time.time;
            while (orbit.strikes.Count == 0 && Time.time - begin < 4f) yield return null;
            Check(orbit.strikes.Count == 1 && player.inventory.ServerCount(item) == before - 1, "disparo marcado e um controle gasto");
            if (orbit.strikes.Count == 0) yield break;
            OrbitalData strike = orbit.strikes[0];
            float[] stamps = { 2f, 4.6f, 6.46f, 7.2f, 9f, 12f, 14.6f, 20f };
            foreach (float stamp in stamps)
            {
                while (orbit.clock - strike.time < stamp) yield return null;
                pilot.Shot("tela_" + Mathf.RoundToInt(stamp * 10f).ToString("000"));
                if (stamp > 4f && stamp < 5f) Check(orbit.ServerCall(player, site) != null, "segundo disparo recusado enquanto o satélite atira");
            }
            Check(inside == null || !inside.isAlive, "criatura no centro morreu");
            Check(outside == null || !outside.isAlive || outside.health.Value > outsideBefore * 0.5f, "criatura a 24 m não foi atingida pelo feixe");
            if (boss != null)
            {
                float lost = bossBefore - boss.health.Value;
                float cap = boss.maxHealthValue.Value * orbit.bossShare;
                Check(lost > 0f && lost <= cap + orbit.blastDamage + 60f, $"chefe perdeu {lost:0} (limite {cap:0} de {boss.maxHealthValue.Value:0})");
                boss.NetworkObject.Despawn(true);
            }
            int chars = 0;
            for (int i = 0; i < fires.grounds.Count; i++) chars += fires.grounds[i].kind == BurnKind.Scorch && fires.grounds[i].radius > 9f ? 1 : 0;
            Check(chars == 1, "chão do círculo fica queimado");
            foreach (ShopCatalog shop in Game.data.shops)
            {
                bool sold = false;
                foreach (ShopEntry entry in shop.entries) sold |= entry.item != null && entry.item.id == OrbitalSystem.itemId && entry.price == 9000;
                Check(sold, shop.traderName + " vende o canhão orbital por 9000");
            }
            player.vitals.godMode = false;
            yield return new WaitForSeconds(1f);
            yield return MovePlayer(site);
            orbit.strikes.Clear();
            orbit.ServerLaunch(player.OwnerClientId, site);
            yield return new WaitForSeconds(OrbitalPlan.ignite + 1.2f);
            Check(!player.isAlive, "quem fica no círculo morre: " + player.vitals.health.Value.ToString("0"));
            yield return new WaitForSeconds(1.5f);
            pilot.Shot("morte");
        }

        static IEnumerator OrbitalLate()
        {
            Vector3 site = Clearing(0);
            if (Game.isServer) yield return LateCaller(site);
            else yield return LateVisitor(site);
        }

        static bool CalledBy(ulong client, bool plane)
        {
            if (plane)
            {
                for (int i = 0; i < air.strikes.Count; i++) if (air.strikes[i].caller == client) return true;
                return false;
            }
            for (int i = 0; i < orbit.strikes.Count; i++) if (orbit.strikes[i].caller == client) return true;
            return false;
        }

        static IEnumerator Film(string name, Vector3 site, float called, float[] ages)
        {
            foreach (float age in ages)
            {
                while (orbit.clock - called < age) yield return null;
                Snap(name + Mathf.RoundToInt(age * 10f).ToString("000"), site + new Vector3(26f, 48f, -88f), site + Vector3.up * 12f, 62f);
            }
        }

        static IEnumerator LateCaller(Vector3 site)
        {
            SetClock(false, 0.4f);
            float begin = Time.time;
            yield return MovePlayer(site + new Vector3(0f, 0f, -60f));
            while (Guest() == null && Time.time - begin < 200f)
            {
                if (!orbit.isBusy) orbit.ServerLaunch(player.OwnerClientId, site);
                yield return null;
            }
            PlayerAgent guest = Guest();
            Check(guest != null, "visitante entrou com o canhão em uso");
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            float wait = Time.time;
            while (Time.time - wait < 120f && guest != null && !guest.flashlight.Value)
            {
                if (!orbit.isBusy) orbit.ServerLaunch(player.OwnerClientId, site);
                yield return null;
            }
            while (orbit.isBusy) yield return null;
            orbit.ServerLaunch(player.OwnerClientId, site);
            yield return new WaitForSeconds(4f);
            while (orbit.isBusy) yield return null;
            air.ServerLaunch(player.OwnerClientId, player.transform.position, site);
            yield return new WaitForSeconds(StrikePlan.endTime + 2f);
            foreach (string id in new[] { AirstrikeSystem.itemId, OrbitalSystem.itemId })
            {
                bool plane = id == AirstrikeSystem.itemId;
                ushort index = Game.items.IndexOf(id);
                DebugCheats.Give(guest, id, 1);
                wait = Time.time;
                while (Time.time - wait < 60f && guest != null && !CalledBy(guest.OwnerClientId, plane)) yield return null;
                bool own = guest != null && CalledBy(guest.OwnerClientId, plane);
                Check(own && guest.inventory.ServerCount(index) == 0, id + ": pedido do visitante aceito pelo servidor e aparelho gasto");
                if (!own) continue;
                yield return Film(plane ? "anfitriao_aereo_" : "anfitriao_orbital_", site, orbit.clock, plane ? new[] { 3.5f, 6f, 7.5f } : new[] { 4f, 7f, 10f, 15f });
            }
            yield return new WaitForSeconds(6f);
        }

        static int LastSeed() => orbit.strikes.Count > 0 ? orbit.strikes[orbit.strikes.Count - 1].seed : 0;

        static IEnumerator LateVisitor(Vector3 site)
        {
            yield return new WaitForSeconds(1.5f);
            Check(orbit != null && orbit.strikes.Count > 0, "quem chega depois recebe o disparo em andamento");
            if (orbit == null || orbit.strikes.Count == 0) yield break;
            float age = orbit.clock - orbit.strikes[orbit.strikes.Count - 1].time;
            Check(age > -0.5f && age < OrbitalPlan.endTime, $"relógio igual: disparo com {age:0.0} s");
            yield return MovePlayer(site + new Vector3(0f, 0f, -45f));
            Snap("visitante_chegou", site + new Vector3(26f, 48f, -88f), site + Vector3.up * 12f, 62f);
            player.flashlight.Value = true;
            float start = Time.time;
            int last = LastSeed();
            while ((LastSeed() == 0 || LastSeed() == last) && Time.time - start < 60f) yield return null;
            bool fresh = LastSeed() != 0 && LastSeed() != last;
            Check(fresh, "visitante vê o disparo do anfitrião começar");
            if (!fresh) yield break;
            OrbitalData strike = orbit.strikes[orbit.strikes.Count - 1];
            yield return new WaitForSeconds(0.5f);
            if (CombatLibrary.canRender) Check(Object.FindAnyObjectByType<OrbitalRig>() != null, "efeito do canhão montado no visitante");
            yield return Film("visitante_orbital_", site, strike.time, new[] { 4f, 7f, 10f, 15f });
            start = Time.time;
            while (air.strikes.Count == 0 && Time.time - start < 40f) yield return null;
            Check(air.strikes.Count > 0, "visitante vê o ataque aéreo do anfitrião");
            if (air.strikes.Count > 0) yield return Film("visitante_aereo_", site, air.strikes[0].time, new[] { 4f, 6f, 7.5f });
            foreach (string id in new[] { AirstrikeSystem.itemId, OrbitalSystem.itemId })
            {
                bool plane = id == AirstrikeSystem.itemId;
                ushort index = Game.items.IndexOf(id);
                start = Time.time;
                while (Time.time - start < 80f && (player.weapon.heldItem == null || player.weapon.heldItem.id != id))
                {
                    if (player.inventory.model.Count(index) > 0 && pilot.Once(id + Mathf.FloorToInt((Time.time - start) / 2f)))
                    {
                        player.inventory.RequestBindHotbarRpc(4, index);
                        player.inventory.RequestSelectRpc(4);
                    }
                    yield return null;
                }
                Check(player.weapon.heldItem != null && player.weapon.heldItem.id == id, "visitante segura " + id);
                if (plane) air.RequestStrike(site);
                else orbit.RequestStrike(site);
                start = Time.time;
                while (Time.time - start < 8f && !CalledBy(player.OwnerClientId, plane)) yield return null;
                Check(CalledBy(player.OwnerClientId, plane), id + ": o pedido do visitante aparece na lista de todos");
            }
            yield return new WaitForSeconds(14f);
        }
    }
}
