using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80CORPO
    {
        static readonly float[] toolMarks = { 0f, 0.05f, 0.1f, 0.15f, 0.19f, 0.22f, 0.245f, 0.265f, 0.28f, 0.31f, 0.35f, 0.4f, 0.47f, 0.56f, 0.72f };
        static bool firing;
        static Vector2 walking;
        static bool running;

        public static void Register()
        {
            AutoPilot.RegisterMode("corpoTiras", (pilot, player, t) => Drive(pilot, player, t, Strips));
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator> script)
        {
            if (t > 1.5f && pilot.Once("corpo")) pilot.StartCoroutine(Whole(pilot, player, script));
            GameInput.simulatedFire = firing;
            GameInput.simulatedMove = walking;
            GameInput.simulatedSprint = running;
        }

        static IEnumerator Whole(AutoPilot pilot, PlayerAgent player, System.Func<AutoPilot, PlayerAgent, IEnumerator> script)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            yield return script(pilot, player);
            Time.captureDeltaTime = 0f;
            pilot.Leave();
        }

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, flag);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static IEnumerator Take(PlayerAgent player, string id)
        {
            player.inventory.ServerClear();
            yield return null;
            if (id == "punhos")
            {
                yield return new WaitForSeconds(0.3f);
                yield break;
            }
            DebugCheats.Give(player, id, 1);
            yield return null;
            ushort index = Game.items.IndexOf(id);
            int slot = player.inventory.model.Equipped(EquipSlot.Primary).item == index ? 1 : player.inventory.model.Equipped(EquipSlot.Secondary).item == index ? 2 : 3;
            if (slot == 3) player.inventory.RequestBindHotbarRpc(3, index);
            player.inventory.RequestSelectRpc((byte)slot);
            float limit = Time.time + 2f;
            while (Time.time < limit && player.weapon.heldItem?.id != id) yield return null;
        }

        static bool Stand(PlayerAgent player, ResourceKind kind, float away)
        {
            ResourceNode best = null;
            float nearest = float.MaxValue;
            foreach (ResourceNode node in Game.terrain.resourceNodes)
            {
                if (node == null || node.kind != kind || !node.gameObject.activeInHierarchy) continue;
                Vector3 at = node.transform.position;
                if (at.y < Game.terrain.seaLevel + 2f) continue;
                float slope = Mathf.Abs(Game.terrain.GetHeight(at.x + 2f, at.z) - at.y) + Mathf.Abs(Game.terrain.GetHeight(at.x, at.z + 2f) - at.y);
                float cost = Vector3.Distance(at, player.transform.position) * 0.02f + slope * 6f;
                if (cost >= nearest) continue;
                nearest = cost;
                best = node;
            }
            if (best == null) return false;
            Vector3 center = best.transform.position;
            Vector3 feet = center + new Vector3(0f, 0f, -away);
            Collider hull = best.GetComponentInChildren<Collider>();
            if (hull != null) feet = new Vector3(center.x, 0f, hull.bounds.min.z - away);
            feet.y = Game.terrain.GetHeight(feet.x, feet.z) + 0.1f;
            player.motor.Teleport(feet, 0f);
            float height = Mathf.Min(1.25f, hull != null ? hull.bounds.size.y * 0.6f : 1.2f);
            Vector3 look = new Vector3(center.x, center.y + height, hull != null ? hull.bounds.min.z : center.z) - (feet + Vector3.up * 1.6f);
            player.motor.Face(0f, -Mathf.Asin(look.normalized.y) * Mathf.Rad2Deg);
            return true;
        }

        static IEnumerator Strips(AutoPilot pilot, PlayerAgent player)
        {
            string view = Option("-vista", "1");
            int jacket = int.Parse(Option("-casaco", "0"));
            if (Option("-mao", "d") == "e") GameSettings.sessionLeftHanded = true;
            CharacterProfile profile = GameSettings.profile;
            if (jacket > 0)
            {
                profile[Cosmetics.TraitOf(CosmeticSlot.Jacket)] = (byte)jacket;
                player.model.ApplyProfile(profile);
            }
            yield return new WaitForSeconds(0.8f);
            foreach (string target in Option("-alvo", "nada,arvore,pedra").Split(','))
            {
                if (target == "arvore") Stand(player, ResourceKind.Wood, 1.05f);
                else if (target == "pedra") Stand(player, ResourceKind.Stone, 1.0f);
                yield return new WaitForSeconds(0.5f);
                foreach (char eye in view)
                {
                    bool third = eye == '3';
                    player.cameraRig.SetThirdPerson(third);
                    foreach (string id in Option("-armas", "machado,picareta").Split(',')) yield return Strip(pilot, player, id, target, third);
                }
            }
        }

        static IEnumerator Strip(AutoPilot pilot, PlayerAgent player, string id, string target, bool third)
        {
            const int width = 640;
            const int height = 360;
            const int columns = 5;
            WeaponController weapon = player.weapon;
            yield return Take(player, id);
            yield return new WaitForSeconds(0.8f);
            int count = weapon.toolHeld != null ? weapon.toolHeld.blows.Length : 2;
            int rows = (toolMarks.Length + columns - 1) / columns;
            var sheet = new Texture2D(width * columns, height * rows * count, TextureFormat.RGB24, false);
            var tile = RenderTexture.GetTemporary(width, height, 0);
            var end = new WaitForEndOfFrame();
            Time.captureDeltaTime = 1f / 240f;
            int step = 0;
            while (step < count)
            {
                float last = weapon.swing.serial;
                firing = true;
                GameInput.simulatedFireFrame = Time.frameCount;
                while (weapon.swing.serial == last) yield return null;
                firing = step + 1 < count;
                float start = Time.time;
                int row = step * rows;
                for (int n = 0; n < toolMarks.Length;)
                {
                    yield return end;
                    if (Time.time - start < toolMarks[n]) continue;
                    if (third) Side(player, tile);
                    else Graphics.Blit(Game.pixels.screenCamera.targetTexture, tile);
                    RenderTexture previous = RenderTexture.active;
                    RenderTexture.active = tile;
                    sheet.ReadPixels(new Rect(0, 0, width, height), n % columns * width, sheet.height - height * (row + n / columns + 1), false);
                    RenderTexture.active = previous;
                    n++;
                }
                step++;
            }
            firing = false;
            Time.captureDeltaTime = 0f;
            RenderTexture.ReleaseTemporary(tile);
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, $"{id}_{target}_{(third ? 3 : 1)}.jpg"), sheet.EncodeToJPG(88));
            Object.Destroy(sheet);
            pilot.Note($"OK tira {id} {target} vista {(third ? 3 : 1)} golpes={count}");
            yield return new WaitForSeconds(0.9f);
        }

        static void Side(PlayerAgent player, RenderTexture tile)
        {
            Camera lens = player.cameraRig.worldCamera;
            Transform rig = lens.transform;
            rig.GetPositionAndRotation(out Vector3 origin, out Quaternion rotation);
            float fov = lens.fieldOfView;
            Vector3 middle = player.transform.position + Vector3.up * 1.05f + player.transform.forward * 0.25f;
            rig.position = middle + player.transform.right * 1.9f + player.transform.forward * 1.9f + Vector3.up * 0.35f;
            rig.LookAt(middle);
            lens.fieldOfView = 46f;
            lens.Render();
            Graphics.Blit(lens.targetTexture, tile);
            lens.fieldOfView = fov;
            rig.SetPositionAndRotation(origin, rotation);
        }
    }
}
