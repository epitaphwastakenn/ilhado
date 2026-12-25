using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot76LODGRAN
    {
        const float floorHeight = 300f;
        const int rounds = 4;

        public static void Register()
        {
            Mode("bonecoLonge", Shapes);
            Mode("granadas76", Throws);
            Mode("granadas76Rede", Watched);
            AutoPilot.ShareMode("bonecoLonge");
            AutoPilot.ShareMode("granadas76Rede");
        }

        static void Mode(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> run) => AutoPilot.RegisterMode(flag, (pilot, player, t) => { if (t > 1f && pilot.Once(flag)) pilot.StartCoroutine(run(pilot, player)); });

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK " : "FALHA ") + text);

        static GameObject Block(Vector3 center, Vector3 size, Quaternion turn)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.layer = Layers.world;
            box.transform.SetPositionAndRotation(center, turn);
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = Game.localPlayer.GetComponentInChildren<CharacterModel>(true).heldMaterial;
            Mesh mesh = box.GetComponent<MeshFilter>().mesh;
            var paint = new Vector2[mesh.vertexCount];
            System.Array.Fill(paint, Palette.Uv(Swatch.ClothGray));
            mesh.uv = paint;
            Physics.SyncTransforms();
            return box;
        }

        static void Floor() => Block(new Vector3(0f, floorHeight - 0.5f, 0f), new Vector3(400f, 1f, 400f), Quaternion.identity);

        static PlayerAgent Other(PlayerAgent player)
        {
            foreach (PlayerAgent agent in Game.players) if (agent != null && agent != player) return agent;
            return null;
        }

        static IEnumerator Bring(PlayerAgent guest, Vector3 spot, float yaw)
        {
            float calm = 0f;
            for (float wait = 0f; wait < 40f && calm < 2.5f; wait += 0.5f)
            {
                bool there = Vector3.Distance(guest.transform.position, spot) < 0.6f;
                calm = there ? calm + 0.5f : 0f;
                if (!there) guest.ServerTeleport(spot, yaw);
                yield return new WaitForSeconds(0.5f);
            }
        }

        static void Dress(CharacterModel model)
        {
            foreach ((EquipSlot slot, string id) in new[] { (EquipSlot.Shirt, "camiseta"), (EquipSlot.Pants, "calca_cargo"), (EquipSlot.Vest, "colete_tatico"), (EquipSlot.Backpack, "mochila_militar"), (EquipSlot.Hat, "capacete") }) model.SetClothing(slot, Game.items.Get(Game.items.IndexOf(id)));
            model.SetHeldItem(Game.items.Get(Game.items.IndexOf("fuzil_ak")));
        }

        static void Strip(CharacterModel model) => model.SetClothing(EquipSlot.Hat, null);

        static IEnumerator Shapes(AutoPilot pilot, PlayerAgent player)
        {
            Floor();
            player.vitals.godMode = true;
            if (!player.IsServer)
            {
                yield return Guest(pilot, player);
                yield break;
            }
            while (Other(player) == null) yield return null;
            PlayerAgent guest = Other(player);
            yield return new WaitForSeconds(4f);
            guest.vitals.godMode = true;
            Place(player, 90f);
            yield return Bring(guest, new Vector3(0f, floorHeight + 0.1f, 0f), 180f);
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(3f);
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                foreach (float distance in new[] { 90f, 90f, 3f, 90f, 12f, 90f, 25f })
                {
                    Place(player, distance);
                    yield return new WaitForSeconds(2f);
                }
                pilot.Leave();
                yield break;
            }
            CharacterModel model = guest.GetComponentInChildren<CharacterModel>(true);
            Mesh before = model.skin.sharedMesh;
            Dress(model);
            for (float wait = 0f; wait < 6f && (model.lookBusy || model.skin.sharedMesh == before); wait += Time.deltaTime) yield return null;
            yield return new WaitForSeconds(0.5f);
            Mesh mesh = model.skin.sharedMesh;
            var sizes = new List<string>();
            for (int level = 0; level < mesh.lodCount; level++) sizes.Add((mesh.GetLod(0, level).indexCount / 3).ToString());
            pilot.Note($"malha {mesh.vertexCount} vertices, triangulos por nivel {string.Join(" ", sizes)}, imagem {Game.pixels.renderHeight}, campo {player.cameraRig.worldCamera.fieldOfView:0}");
            pilot.Note($"vestido a 90 m: nivel {model.skin.forceMeshLod}");
            pilot.Shot("perto_0antes");
            foreach (float distance in new[] { 3f, 90f, 12f, 90f, 25f })
            {
                Place(player, distance);
                int frames = 0;
                bool arrived = false;
                for (float wait = 0f; wait < 2f; wait += Time.deltaTime)
                {
                    yield return new WaitForEndOfFrame();
                    if (!arrived) arrived = Mathf.Abs(Vector3.Distance(player.cameraRig.worldCamera.transform.position, guest.transform.position) - distance) < 2f;
                    if (!arrived) continue;
                    if (distance < 50f && model.skin.forceMeshLod == 0) break;
                    frames++;
                }
                if (distance > 50f) pilot.Note($"a {distance:0} m: nivel {model.skin.forceMeshLod}");
                else Check(pilot, model.skin.forceMeshLod == 0 && frames <= 1, $"aproximou de uma vez para {distance:0} m: nivel {model.skin.forceMeshLod}, {frames} quadros simplificado");
                if (distance < 5f) pilot.Shot("perto_1depois");
            }
            foreach (float distance in new[] { 4f, 10f, 20f, 30f, 45f, 60f, 90f })
            {
                Place(player, distance);
                yield return new WaitForSeconds(0.7f);
                pilot.Note($"parado a {distance:0} m: nivel {model.skin.forceMeshLod}");
                pilot.Shot($"dist_{distance:00}");
            }
            Vector3 face = guest.transform.position + Vector3.up * 1.2f;
            pilot.DroneShot("segunda_camera", face + new Vector3(0.8f, 0.5f, -2f), face, 40f, 300f);
            pilot.DroneShot("segunda_camera_costas", face + new Vector3(-0.8f, 0.7f, 2f), face, 40f, 300f);
            guest.ServerTeleport(new Vector3(0f, floorHeight + 0.1f, 0f), 180f);
            CharacterModel body = null;
            foreach (string id in new[] { "cacador", "policial", "pirata", "zumbi" })
            {
                Enemy enemy = Game.enemies.ServerSpawn(id, new Vector3(3f, floorHeight + 0.1f, 0f), 1f, true);
                body = enemy != null ? enemy.GetComponentInChildren<CharacterModel>(true) : null;
                if (body == null) continue;
                pilot.Note("inimigo de teste: " + id);
                break;
            }
            if (body != null)
            {
                for (float wait = 0f; wait < 5f && (body.lookBusy || !body.lookReady); wait += Time.deltaTime) yield return null;
                yield return new WaitForSeconds(0.5f);
                int distant = body.skin.forceMeshLod;
                int late = 0;
                Place(player, 6f);
                while (Vector3.Distance(player.cameraRig.worldCamera.transform.position, body.transform.position) > 12f) yield return new WaitForEndOfFrame();
                for (; late < 60 && body.skin.forceMeshLod != 0; late++) yield return new WaitForEndOfFrame();
                Check(pilot, distant == 2 && late <= 1, $"inimigo: nivel {distant} a 90 m e {body.skin.forceMeshLod} de perto em {late} quadros");
                Place(player, 60f);
                yield return new WaitForSeconds(0.7f);
            }
            Place(player, 60f);
            yield return new WaitForSeconds(0.7f);
            Camera view = player.cameraRig.worldCamera;
            CharacterModel aimed = body != null ? body : model;
            int unzoomed = aimed.skin.forceMeshLod;
            System.Action<UnityEngine.Rendering.ScriptableRenderContext, List<Camera>> zoom = (context, cameras) => view.fieldOfView = 12f;
            UnityEngine.Rendering.RenderPipelineManager.beginContextRendering += zoom;
            int slow = 0;
            yield return new WaitForEndOfFrame();
            for (; slow < 60 && aimed.skin.forceMeshLod != 0; slow++) yield return new WaitForEndOfFrame();
            Check(pilot, slow <= 1, $"mira com zoom a 60 m: nivel {unzoomed} para {aimed.skin.forceMeshLod} em {slow} quadros");
            pilot.Shot("zoom_60");
            UnityEngine.Rendering.RenderPipelineManager.beginContextRendering -= zoom;
            pilot.Leave();
        }

        static IEnumerator Guest(AutoPilot pilot, PlayerAgent player)
        {
            while (Other(player) == null) yield return null;
            PlayerAgent host = Other(player);
            CharacterModel model = host.GetComponentInChildren<CharacterModel>(true);
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            int near = 0;
            int wrong = 0;
            int far = 0;
            int arrivals = 0;
            bool dressed = false;
            bool away = false;
            bool shown = false;
            var frame = new WaitForEndOfFrame();
            while (host != null && Game.localPlayer != null)
            {
                yield return frame;
                if (host == null || player == null || player.cameraRig == null) break;
                float distance = Vector3.Distance(player.cameraRig.worldCamera.transform.position, host.transform.position);
                if (distance > 80f && !dressed && player.transform.position.y > floorHeight - 1f)
                {
                    dressed = true;
                    Dress(model);
                }
                if (!dressed || model.lookBusy) continue;
                if (distance > 80f)
                {
                    far++;
                    away = true;
                }
                if (distance > 35f) continue;
                near++;
                if (model.skin.forceMeshLod != 0) wrong++;
                if (away) arrivals++;
                away = false;
                if (shown || distance > 5f) continue;
                shown = true;
                pilot.Shot("anfitriao_perto");
                Check(pilot, true, "foto do anfitriao a " + distance.ToString("0.0") + " m");
            }
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) yield break;
            Check(pilot, wrong == 0 && near > 0 && arrivals > 0, $"convidado viu o anfitriao: {far} quadros longe, {arrivals} aproximacoes, {near} quadros perto, {wrong} deles deformado");
        }

        static void Place(PlayerAgent player, float distance) => player.ServerTeleport(new Vector3(0f, floorHeight + 0.05f, -distance), 0f);

        static Explosive Launch(string id, Vector3 origin, Vector3 velocity, float fuse)
        {
            ItemDefinition item = Game.items.Get(Game.items.IndexOf(id));
            Explosive explosive = Object.Instantiate(item.spawnPrefab, origin, Quaternion.LookRotation(velocity)).GetComponent<Explosive>();
            explosive.Arm(null, 0, 0, velocity);
            if (fuse > 0f) explosive.fuseTime = fuse;
            explosive.NetworkObject.Spawn(true);
            return explosive;
        }

        static IEnumerator Track(AutoPilot pilot, string label, Vector3 origin, Vector3 velocity, System.Func<Vector3, float> height, float limit = 0f)
        {
            Explosive explosive = Launch("granada", origin, velocity, 25f);
            var wait = new WaitForFixedUpdate();
            float still = 0f;
            float last = 0f;
            float before = 0f;
            float top = 0f;
            int hops = 0;
            bool landed = false;
            float landing = 0f;
            Vector3 touch = origin;
            float farthest = 0f;
            float fuseSpot = -1f;
            float rest = explosive.GetComponent<SphereCollider>().radius;
            float falling = velocity.y;
            for (float t = 0f; t < 20f && explosive != null; t += Time.fixedDeltaTime)
            {
                yield return wait;
                Vector3 at = explosive.body.position;
                float up = height(at);
                float drop = explosive.body.linearVelocity.y;
                bool bumped = drop > falling + 1f;
                falling = drop;
                if (!landed && bumped)
                {
                    landed = true;
                    landing = t;
                    touch = at;
                }
                if (landed && last > before && last >= up && last > rest + 0.04f)
                {
                    hops++;
                    top = Mathf.Max(top, last - rest);
                    last = up;
                }
                before = last;
                last = up;
                farthest = Mathf.Max(farthest, at.z);
                if (fuseSpot < 0f && t >= 3f) fuseSpot = explosive.body.linearVelocity.magnitude;
                still = explosive.body.linearVelocity.magnitude < 0.08f ? still + Time.fixedDeltaTime : 0f;
                if (still < 0.3f && t < 19.9f) continue;
                Vector3 flat = at - origin;
                flat.y = 0f;
                Vector3 roll = at - touch;
                pilot.Note($"{label}: {hops} quiques, o maior de {top:0.00} m, distancia {flat.magnitude:0.0} m, {roll.magnitude:0.0} m depois de tocar, toca em {landing:0.0} s, para em {(still < 0.3f ? "nunca" : (t - still).ToString("0.0") + " s")}, velocidade aos 3 s {fuseSpot:0.0} m/s");
                if (limit > 0f) Check(pilot, farthest < limit, $"{label}: nao atravessou, chegou a {farthest:0.00} de {limit:0.00}");
                break;
            }
            if (explosive != null) explosive.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.2f);
        }

        static IEnumerator Throws(AutoPilot pilot, PlayerAgent player)
        {
            Floor();
            player.vitals.godMode = true;
            Block(new Vector3(-40f, floorHeight + 2f, 8f), new Vector3(10f, 4f, 0.1f), Quaternion.identity);
            Quaternion slope = Quaternion.Euler(20f, 0f, 0f);
            Vector3 top = new Vector3(60f, floorHeight + 30f, -40f);
            Block(top, new Vector3(30f, 1f, 160f), slope);
            player.ServerTeleport(new Vector3(0f, floorHeight + 0.1f, -4f), 0f);
            yield return new WaitForSeconds(1.5f);
            Vector3 throwing = new Vector3(0f, 0.1f, 1f).normalized * 18f;
            float Level(Vector3 at) => at.y - floorHeight;
            float Tilted(Vector3 at) => Vector3.Dot(at - top, slope * Vector3.up) - 0.5f;
            yield return Track(pilot, "plano, arremesso reto", new Vector3(10f, floorHeight + 1.6f, 0f), throwing, Level);
            yield return Track(pilot, "plano, arremesso alto", new Vector3(10f, floorHeight + 1.6f, 0f), new Vector3(0f, 1f, 1f).normalized * 18f, Level);
            yield return Track(pilot, "plano, jogada no pe", new Vector3(10f, floorHeight + 1.6f, 0f), new Vector3(0f, -1f, 1f).normalized * 18f, Level);
            yield return Track(pilot, "ladeira de 20 graus descendo", top + slope * new Vector3(0f, 2.1f, -60f), slope * throwing, Tilted);
            yield return Track(pilot, "ladeira de 20 graus subindo", top + slope * new Vector3(0f, 2.1f, 0f), slope * new Vector3(0f, 1.8f, -17.9f), Tilted);
            yield return Track(pilot, "parede fina a 8 m", new Vector3(-40f, floorHeight + 1.6f, 0f), throwing, Level, 8f);
            yield return Track(pilot, "parede fina, forca maxima", new Vector3(-40f, floorHeight + 1.6f, 5f), throwing.normalized * 38f, Level, 8f);
            yield return Track(pilot, "chao, forca maxima", new Vector3(10f, floorHeight + 1.6f, 0f), Vector3.down * 38f, Level);
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            foreach (string id in new[] { "granada", "c4", "molotov" })
            {
                Vector3 origin = player.eyePosition + new Vector3(0.15f, -0.05f, 0.45f);
                Explosive shown = Launch(id, origin, id == "c4" ? throwing * 0.5f : throwing * 0.7f, 0f);
                yield return new WaitForSeconds(0.35f);
                pilot.Shot("voo_" + id);
                yield return new WaitForSeconds(1.55f);
                pilot.Shot("chao_" + id);
                for (int i = 0; i < 40 && shown != null && shown.flare != null && shown.flare.particleCount == 0; i++) yield return null;
                pilot.Shot("led_" + id);
                if (shown != null) shown.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.3f);
            }
            Explosive side = Launch("granada", player.eyePosition + new Vector3(3f, 0f, -2f), Vector3.right, 0f);
            yield return new WaitForSeconds(1.2f);
            pilot.Shot("aviso_lado");
            yield return new WaitForSeconds(2.4f);
            Check(pilot, side == null, "granada explodiu no tempo");
            pilot.Shot("aviso_sumiu");
            pilot.Leave();
        }

        static IEnumerator Watched(AutoPilot pilot, PlayerAgent player)
        {
            Floor();
            player.vitals.godMode = true;
            if (player.IsServer)
            {
                while (Other(player) == null) yield return null;
                PlayerAgent guest = Other(player);
                yield return new WaitForSeconds(4f);
                guest.vitals.godMode = true;
                player.ServerTeleport(new Vector3(-3f, floorHeight + 0.1f, -4f), 0f);
                yield return Bring(guest, new Vector3(0f, floorHeight + 0.1f, -4f), 0f);
                yield return new WaitForSeconds(3f);
                for (int i = 0; i < rounds; i++)
                {
                    Launch("granada", new Vector3(0.5f, floorHeight + 1.6f, -3f), new Vector3(0f, 0.1f, 1f).normalized * 13f, 0f);
                    yield return new WaitForSeconds(4f);
                }
                yield return new WaitForSeconds(2f);
                pilot.Leave();
                yield break;
            }
            for (int i = 0; i < rounds; i++)
            {
                Explosive seen = null;
                while (seen == null)
                {
                    seen = Object.FindAnyObjectByType<Explosive>();
                    yield return new WaitForEndOfFrame();
                }
                var sync = seen.GetComponent<Unity.Netcode.Components.NetworkTransform>();
                sync.PositionInterpolationType = Unity.Netcode.Components.NetworkTransform.InterpolationTypes.LegacyLerp;
                sync.RotationInterpolationType = Unity.Netcode.Components.NetworkTransform.InterpolationTypes.LegacyLerp;
                Vector3 last = seen.transform.position;
                float speed = -1f;
                float jerk = 0f;
                float worst = 0f;
                int frames = 0;
                int frozen = 0;
                float moved = 0f;
                float age = 0f;
                bool shot = false;
                while (seen != null)
                {
                    yield return new WaitForEndOfFrame();
                    if (seen == null) break;
                    age += Time.deltaTime;
                    Vector3 at = seen.transform.position;
                    float now = Vector3.Distance(at, last) / Mathf.Max(0.0001f, Time.deltaTime);
                    if (age > 0.15f && age < 1.2f && speed >= 0f)
                    {
                        frames++;
                        if (now < 0.01f) frozen++;
                        jerk += Mathf.Abs(now - speed);
                        worst = Mathf.Max(worst, Mathf.Abs(now - speed));
                    }
                    moved += Vector3.Distance(at, last);
                    speed = now;
                    last = at;
                    if (i == 0 && !shot && age > 0.45f)
                    {
                        shot = true;
                        pilot.Shot("granada_voo");
                    }
                    if (i == 1 && !shot && age > 2f)
                    {
                        shot = true;
                        pilot.Shot("granada_chao");
                    }
                }
                pilot.Note($"granada {i} vista pelo convidado: {frames} quadros em movimento, {frozen} parados, variacao media de velocidade {jerk / Mathf.Max(1, frames):0.00} m/s, maior {worst:0.0} m/s, percorreu {moved:0.0} m");
            }
        }
    }
}
