using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80CORPO
    {
        static readonly float[] toolMarks = { 0f, 0.05f, 0.1f, 0.15f, 0.19f, 0.22f, 0.245f, 0.265f, 0.28f, 0.31f, 0.35f, 0.4f, 0.47f, 0.56f, 0.72f };
        static readonly HashSet<int> used = new HashSet<int>();
        static bool firing;
        static Vector2 walking;
        static bool running;

        public static void Register()
        {
            AutoPilot.RegisterMode("corpoTiras", (pilot, player, t) => Drive(pilot, player, t, Strips));
            AutoPilot.RegisterMode("corpoFilme", (pilot, player, t) => Drive(pilot, player, t, Film));
            AutoPilot.RegisterMode("corpoTudo", (pilot, player, t) => Drive(pilot, player, t, Everything));
            AutoPilot.RegisterMode("corpoCombo", (pilot, player, t) => Drive(pilot, player, t, Combos));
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
            int jacket = int.Parse(Option("-casaco", "0"));
            if (Option("-mao", "d") == "e") GameSettings.sessionLeftHanded = true;
            if (jacket > 0)
            {
                CharacterProfile profile = GameSettings.profile;
                profile[Cosmetics.TraitOf(CosmeticSlot.Jacket)] = (byte)jacket;
                player.model.ApplyProfile(profile);
            }
            MendPaint(pilot);
            yield return script(pilot, player);
            Time.captureDeltaTime = 0f;
            pilot.Leave();
        }

        static void MendPaint(AutoPilot pilot)
        {
            ItemDefinition sample = Game.items.Find("machado");
            Material lit = sample != null ? sample.material : null;
            if (lit == null) return;
            int mended = 0;
            foreach (Material material in Resources.FindObjectsOfTypeAll<Material>())
            {
                if (material == null || material.shader == null || material.shader.name != "Hidden/InternalErrorShader") continue;
                material.shader = lit.shader;
                material.CopyPropertiesFromMaterial(lit);
                mended++;
            }
            if (mended > 0) pilot.Note($"materiais sem shader nesta build: {mended}");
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
                Collider trunk = node.GetComponentInChildren<Collider>();
                if (trunk == null || !trunk.enabled || kind == ResourceKind.Wood && trunk.bounds.size.y < 3f || kind == ResourceKind.Stone && trunk.bounds.size.y < 1.1f) continue;
                if (Game.resources.IsDepleted(node.nodeId) || used.Contains(node.nodeId)) continue;
                Vector3 at = node.transform.position;
                if (at.y < Game.terrain.seaLevel + 2f) continue;
                float slope = Mathf.Abs(Game.terrain.GetHeight(at.x + 2f, at.z) - at.y) + Mathf.Abs(Game.terrain.GetHeight(at.x, at.z + 2f) - at.y);
                float cost = Vector3.Distance(at, player.transform.position) * 0.02f + slope * 6f;
                if (cost >= nearest) continue;
                nearest = cost;
                best = node;
            }
            if (best == null) return false;
            used.Add(best.nodeId);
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

        static IEnumerator Everything(AutoPilot pilot, PlayerAgent player)
        {
            string part = Option("-parte", "abc");
            if (part.Contains("a")) yield return Grips(pilot, player);
            if (part.Contains("b"))
            {
                yield return Series(pilot, player, "pe_de_cabra", "combo,forte,guarda", "13", "pe");
                yield return Series(pilot, player, "alabarda", "combo", "13", "pe");
                yield return Series(pilot, player, "machado", "combo", "3", "andando");
                yield return Series(pilot, player, "facao", "combo", "13", "correndo");
            }
            if (!part.Contains("c")) yield break;
            yield return Series(pilot, player, "machado", "combo", "13", "deitado");
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1f);
            yield return Series(pilot, player, "machado", "combo", "13", "nado");
            Stand(player, ResourceKind.Wood, 1.05f);
            yield return new WaitForSeconds(1.5f);
            GameSettings.sessionLeftHanded = true;
            yield return new WaitForSeconds(0.8f);
            yield return Series(pilot, player, "machado,pe_de_cabra", "combo", "13", "canhoto");
            GameSettings.sessionLeftHanded = false;
        }

        static IEnumerator Series(AutoPilot pilot, PlayerAgent player, string weapons, string actions, string view, string stance)
        {
            if (stance == "deitado") GameInput.SimulatePress(GameButton.Prone);
            if (stance == "nado") player.motor.Teleport(new Vector3(Game.terrain.islandRadius * 1.04f, Game.terrain.seaLevel - 1.7f, 0f), -90f);
            if (stance == "deitado" || stance == "nado") yield return new WaitForSeconds(1.2f);
            foreach (char eye in view)
            {
                bool third = eye == '3';
                player.cameraRig.SetThirdPerson(third);
                foreach (string id in weapons.Split(','))
                {
                    foreach (string action in actions.Split(','))
                    {
                        walking = stance == "andando" || stance == "correndo" ? Vector2.up : Vector2.zero;
                        running = stance == "correndo";
                        yield return Combo(pilot, player, id, stance, action, third);
                        walking = Vector2.zero;
                        running = false;
                    }
                }
            }
        }

        static IEnumerator Grips(AutoPilot pilot, PlayerAgent player)
        {
            ViewModel view = player.cameraRig.GetComponentInChildren<ViewModel>(true);
            CharacterModel model = player.model;
            WeaponController weapon = player.weapon;
            foreach (bool third in new[] { false, true })
            {
                player.cameraRig.SetThirdPerson(third);
                foreach (string id in new[] { "faca", "facao", "machado", "picareta", "taco", "martelo", "pe_de_cabra", "espada_curta", "espada_longa", "montante", "alabarda", "martelo_guerra", "lamina_azul", "presa_venenosa", "espada_do_heroi" })
                {
                    yield return Take(player, id);
                    yield return new WaitForSeconds(0.5f);
                    float pull = 0f;
                    float left = 0f;
                    float near = float.MaxValue;
                    int samples = 0;
                    int paired = 0;
                    int seen = 0;
                    Camera lens = player.cameraRig.viewModelCamera;
                    float jump = 0f;
                    Quaternion last = Quaternion.identity;
                    bool known = false;
                    Time.captureDeltaTime = 1f / 60f;
                    float start = Time.time;
                    while (Time.time - start < 1.7f)
                    {
                        float t = Time.time - start;
                        firing = Mathf.Repeat(t, 0.12f) < 0.05f;
                        if (Mathf.Repeat(t, 0.12f) < 0.01f) GameInput.simulatedFireFrame = Time.frameCount;
                        yield return new WaitForEndOfFrame();
                        MeleeMoves.Frame frame = third ? model.meleeFrame : view.meleeFrame;
                        Transform handle = third ? model.heldItemTransform : view.weaponPivot;
                        Vector3 leftSpot = handle.TransformPoint(Vector3.up * (frame.support - frame.slide));
                        Vector3 leftHand = third ? model.handLeft.position + (model.handLeft.position - model.forearmLeft.position).normalized * model.handLength : view.leftArm.position;
                        samples++;
                        if (third) pull = Mathf.Max(pull, model.meleePull);
                        if (frame.both)
                        {
                            paired++;
                            left = Mathf.Max(left, Vector3.Distance(leftHand, leftSpot));
                        }
                        if (known) jump = Mathf.Max(jump, Quaternion.Angle(last, handle.localRotation * (third ? model.holdPoint.localRotation : view.transform.localRotation)));
                        last = handle.localRotation * (third ? model.holdPoint.localRotation : view.transform.localRotation);
                        known = true;
                        if (!third)
                        {
                            Vector3 spot = lens.WorldToViewportPoint(view.rightArm.position);
                            if (spot.x > 0f && spot.x < 1f && spot.y > 0f && spot.y < 1f)
                            {
                                seen++;
                                near = Mathf.Min(near, spot.z);
                            }
                        }
                    }
                    firing = false;
                    Time.captureDeltaTime = 0f;
                    bool ok = samples > 60 && left < 0.012f && (third ? pull < 0.09f : seen > 20 && near > lens.nearClipPlane + 0.08f);
                    pilot.Note($"{(ok ? "OK" : "FALHA")} empunhadura {id} vista {(third ? 3 : 1)} amostras={samples} duasMaos={paired} esquerda={(paired > 0 ? (left * 1000f).ToString("0.0") + "mm" : "nao se aplica")} {(third ? $"puxao={pull * 1000f:0}mm" : $"naTela={seen} maisPerto={near:0.00}m corte={lens.nearClipPlane:0.00}m")} maiorGiro={jump:0}");
                    yield return new WaitForSeconds(0.5f);
                }
            }
        }

        static IEnumerator Combos(AutoPilot pilot, PlayerAgent player)
        {
            string view = Option("-vista", "13");
            string stance = Option("-postura", "pe");
            string target = Option("-alvo", "nada");
            if (target == "arvore") Stand(player, ResourceKind.Wood, 1.05f);
            else if (target == "pedra") Stand(player, ResourceKind.Stone, 1f);
            yield return new WaitForSeconds(0.8f);
            if (stance == "deitado") GameInput.SimulatePress(GameButton.Prone);
            if (stance == "nado") player.motor.Teleport(new Vector3(Game.terrain.islandRadius * 1.04f, Game.terrain.seaLevel - 1.7f, 0f), -90f);
            if (stance == "andando" || stance == "correndo") walking = Vector2.up;
            running = stance == "correndo";
            yield return new WaitForSeconds(1.2f);
            string[] actions = Option("-acao", "combo").Split(',');
            foreach (char eye in view)
            {
                bool third = eye == '3';
                player.cameraRig.SetThirdPerson(third);
                foreach (string id in Option("-armas", "espada_curta,pe_de_cabra").Split(',')) foreach (string action in actions) yield return Combo(pilot, player, id, target + "_" + stance, action, third);
            }
            walking = Vector2.zero;
            running = false;
        }

        static IEnumerator Combo(AutoPilot pilot, PlayerAgent player, string id, string label, string action, bool third)
        {
            const int width = 480;
            const int height = 270;
            const int columns = 9;
            const int rows = 6;
            float pace = float.Parse(Option("-passo", "0.0333"), System.Globalization.CultureInfo.InvariantCulture);
            yield return Take(player, id);
            yield return new WaitForSeconds(0.8f);
            var sheet = new Texture2D(width * columns, height * rows, TextureFormat.RGB24, false);
            var tile = RenderTexture.GetTemporary(width, height, 0);
            var end = new WaitForEndOfFrame();
            Time.captureDeltaTime = 1f / 60f;
            float start = Time.time;
            for (int n = 0; n < columns * rows;)
            {
                float t = Time.time - start;
                firing = action == "combo" ? Mathf.Repeat(t, 0.12f) < 0.05f : action == "forte" && t < 0.9f;
                if (firing && Mathf.Repeat(t, 0.12f) < 0.005f) GameInput.simulatedFireFrame = Time.frameCount;
                GameInput.simulatedAim = action == "guarda" && t > 0.15f && t < 1.1f;
                yield return end;
                if (Time.time - start < n * pace) continue;
                if (third) Side(player, tile);
                else Graphics.Blit(Game.pixels.screenCamera.targetTexture, tile);
                RenderTexture previous = RenderTexture.active;
                RenderTexture.active = tile;
                sheet.ReadPixels(new Rect(0, 0, width, height), n % columns * width, sheet.height - height * (n / columns + 1), false);
                RenderTexture.active = previous;
                n++;
            }
            firing = false;
            GameInput.simulatedAim = false;
            Time.captureDeltaTime = 0f;
            RenderTexture.ReleaseTemporary(tile);
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, $"{id}_{label}_{action}_{(third ? 3 : 1)}.jpg"), sheet.EncodeToJPG(88));
            Object.Destroy(sheet);
            pilot.Note($"OK combo {id} {label} vista {(third ? 3 : 1)}");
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
