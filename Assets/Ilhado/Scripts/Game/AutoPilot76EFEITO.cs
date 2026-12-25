using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot76EFEITO
    {
        const int count = 6;
        const float gap = 1.7f;

        sealed class Doll
        {
            public Transform body;
            public CharacterModel model;
            public readonly GameObject[] effects = new GameObject[3];
        }

        sealed class Sheet
        {
            readonly Texture2D image;
            readonly RenderTexture target;
            readonly int columns;
            readonly int rows;
            int next;

            public Sheet(int columns, int rows, int width, int height)
            {
                this.columns = columns;
                this.rows = rows;
                image = new Texture2D(columns * width, rows * height, TextureFormat.RGB24, false);
                target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            }

            public void Snap(Vector3 from, Vector3 look, float view)
            {
                lens.targetTexture = target;
                lens.aspect = target.width / (float)target.height;
                lens.fieldOfView = view;
                lens.transform.SetPositionAndRotation(from, Quaternion.LookRotation(look - from));
                lens.Render();
                lens.targetTexture = null;
                RenderTexture active = RenderTexture.active;
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, target.width, target.height), next % columns * target.width, (rows - 1 - next / columns) * target.height);
                RenderTexture.active = active;
                next++;
            }

            public void Save(AutoPilot pilot, string name)
            {
                File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + ".png"), image.EncodeToPNG());
                target.Release();
                Object.Destroy(target);
                Object.Destroy(image);
            }
        }

        static readonly Vector3[] rest = { new Vector3(0f, 1.87f, 0f), new Vector3(0f, 1.14f, -0.27f), new Vector3(0.21f, 0.84f, -0.06f) };
        static readonly float[] sizes = { 1.45f, 1.2f, 0.8f };
        static readonly List<Doll> dolls = new List<Doll>();
        static readonly WaitForEndOfFrame shown = new WaitForEndOfFrame();
        static Camera lens;
        static Vector3 pace;

        public static void Register() => AutoPilot.RegisterMode("efeito76", (pilot, player, t) => { if (t > 1f && pilot.Once("efeito76")) pilot.StartCoroutine(Whole(pilot, player)); });

        static bool Has(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static GameObject Source(int variant) => Resources.Load<GameObject>("EfeitosTeste/Efeito" + variant);

        static IEnumerator Whole(AutoPilot pilot, PlayerAgent player)
        {
            dolls.Clear();
            pace = Vector3.zero;
            player.vitals.godMode = true;
            Noon();
            Vector3 spot = Clearing();
            player.ServerTeleport(spot + new Vector3(-9f, 0.3f, -14f), 0f);
            yield return new WaitForSeconds(2f);
            MakeLens();
            UiRoot ui = Object.FindAnyObjectByType<UiRoot>();
            for (int i = 0; i < count; i++) dolls.Add(MakeDoll(ui.previewPrefab, spot + Vector3.right * (i - 2.5f) * gap, i));
            pilot.StartCoroutine(Live());
            yield return new WaitForSeconds(1.5f);
            yield return shown;
            Dress(0);
            var first = new Sheet(count, 1, 440, 440);
            foreach (Doll doll in dolls) Head(first, doll);
            first.Save(pilot, "0_mesmo_quadro");
            yield return new WaitForSeconds(1.2f);
            yield return Series(pilot, "1_dia_chapeu", 3, Head);
            yield return Far(pilot, "2_dia_longe");
            pace = Vector3.forward * 6.2f;
            yield return new WaitForSeconds(1.1f);
            yield return Series(pilot, "3_correndo", 2, Side);
            pace = Vector3.zero;
            Count(pilot);
            for (int i = 0; i < count; i++) dolls[i].body.position = spot + Vector3.right * (i - 2.5f) * gap;
            Dress(1);
            yield return new WaitForSeconds(1.4f);
            yield return Series(pilot, "4_dia_costas", 2, Rear);
            Dress(2);
            yield return new WaitForSeconds(1.4f);
            yield return Series(pilot, "5_dia_cintura", 1, Hip);
            yield return Shoulder(pilot, player, "9_ombro");
            if (!Has("-soDia")) yield return Night(pilot);
            pilot.Note(Source(1) != null ? "OK efeitos fotografados" : "FALHA sem efeitos na build: rode CosmeticEffectLab.Run antes de montar");
            pilot.Leave();
        }

        static IEnumerator Night(AutoPilot pilot)
        {
            Game.world.SkipToNight();
            Game.world.cycleAnchor.Value -= 40f;
            Dress(0);
            yield return new WaitForSeconds(2.5f);
            yield return Series(pilot, "6_noite_chapeu", 2, Head);
            yield return Far(pilot, "7_noite_longe");
            Dress(1);
            yield return new WaitForSeconds(1.4f);
            yield return Series(pilot, "8_noite_costas", 1, Rear);
        }

        static IEnumerator Shoulder(AutoPilot pilot, PlayerAgent player, string name)
        {
            bool before = GameSettings.thirdPerson;
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(1f);
            Camera view = player.cameraRig.worldCamera;
            var sheet = new Sheet(3, 2, 640, 360);
            Transform bone = player.model.head;
            for (int variant = 1; variant <= count; variant++)
            {
                GameObject source = Source(variant);
                if (source == null) continue;
                GameObject effect = Object.Instantiate(source, player.model.transform.TransformPoint(rest[0]), Quaternion.identity);
                effect.SetActive(true);
                effect.transform.SetParent(bone, true);
                effect.transform.localScale = Vector3.one * (sizes[0] / bone.lossyScale.y);
                yield return new WaitForSeconds(0.4f);
                yield return shown;
                sheet.Snap(view.transform.position, view.transform.position + view.transform.forward, view.fieldOfView);
                Object.Destroy(effect);
            }
            sheet.Save(pilot, name);
            player.cameraRig.SetThirdPerson(before);
        }

        static void Noon()
        {
            Game.world.SkipToDay();
            Game.world.cycleAnchor.Value -= Game.world.dayLength.Value * 0.36f;
        }

        static Vector3 Clearing()
        {
            Vector3 best = Vector3.zero;
            float score = float.MaxValue;
            for (int i = 0; i < 260; i++)
            {
                if (!Game.terrain.TrySpawnPoint(Vector3.zero, 40f, 420f, out Vector3 point)) continue;
                float rough = Physics.CheckSphere(point + Vector3.up * 11f, 10f, Layers.cameraBlockMask, QueryTriggerInteraction.Ignore) ? 9f : 0f;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 around = point + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 8f;
                    rough += Mathf.Abs(Game.terrain.GetHeight(around.x, around.z) - point.y);
                }
                if (rough >= score) continue;
                score = rough;
                best = point;
            }
            return best;
        }

        static void MakeLens()
        {
            var holder = new GameObject("Lente76");
            lens = holder.AddComponent<Camera>();
            Camera source = Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : Camera.main;
            if (source != null) lens.CopyFrom(source);
            lens.enabled = false;
            lens.nearClipPlane = 0.1f;
            lens.farClipPlane = 500f;
            holder.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
        }

        static Doll MakeDoll(GameObject prefab, Vector3 at, int index)
        {
            at.y = Game.terrain.GetHeight(at.x, at.z);
            GameObject body = Object.Instantiate(prefab, at, Quaternion.identity);
            var doll = new Doll { body = body.transform, model = body.GetComponentInChildren<CharacterModel>(true) };
            doll.model.autoAnimate = false;
            CharacterProfile profile = CharacterProfile.Default();
            profile[Trait.Skin] = (byte)(index % 5);
            doll.model.ApplyProfile(profile);
            string[] hats = { "chapeu_cowboy", "bone", "gorro", "capacete", "ushanka", "chapeu_cowboy" };
            Wear(doll, EquipSlot.Hat, hats[index]);
            Wear(doll, EquipSlot.Shirt, index % 2 == 0 ? "camiseta" : "moletom");
            Wear(doll, EquipSlot.Pants, "calca_cargo");
            return doll;
        }

        static void Wear(Doll doll, EquipSlot slot, string id)
        {
            ItemDefinition item = id.Length > 0 ? Game.items.Find(id) : null;
            doll.model.SetClothing(slot, item);
        }

        static void Dress(int slot)
        {
            for (int i = 0; i < dolls.Count; i++)
            {
                Doll doll = dolls[i];
                for (int k = 0; k < 3; k++) if (doll.effects[k] != null) Object.Destroy(doll.effects[k]);
                Wear(doll, EquipSlot.Backpack, slot == 1 ? "mochila_pequena" : "");
                GameObject source = Source(i + 1);
                if (source == null) continue;
                Transform bone = slot == 0 ? doll.model.head : slot == 1 ? doll.model.torso : doll.model.hips;
                GameObject effect = Object.Instantiate(source, doll.body.TransformPoint(rest[slot]), doll.body.rotation);
                effect.SetActive(true);
                effect.transform.SetParent(bone, true);
                effect.transform.localScale = Vector3.one * (sizes[slot] / bone.lossyScale.y);
                doll.effects[slot] = effect;
            }
        }

        static IEnumerator Live()
        {
            while (true)
            {
                foreach (Doll doll in dolls)
                {
                    if (doll.body == null) yield break;
                    Vector3 at = doll.body.position + pace * Time.deltaTime;
                    at.y = Game.terrain.GetHeight(at.x, at.z);
                    doll.body.position = at;
                    doll.model.Animate(pace, true, false, pace.sqrMagnitude > 9f, false, 0f, Time.deltaTime);
                }
                yield return null;
            }
        }

        delegate void View(Sheet sheet, Doll doll);

        static void Shoot(Sheet sheet, Doll doll, Vector3 from, Vector3 look, float view) => sheet.Snap(doll.body.TransformPoint(from), doll.body.TransformPoint(look), view);

        static void Head(Sheet sheet, Doll doll) => Shoot(sheet, doll, new Vector3(0.55f, 1.85f, 2.1f), new Vector3(0f, 1.8f, 0f), 25f);

        static void Side(Sheet sheet, Doll doll) => Shoot(sheet, doll, new Vector3(1.55f, 1.75f, 2f), new Vector3(0f, 1.5f, -0.25f), 34f);

        static void Rear(Sheet sheet, Doll doll) => Shoot(sheet, doll, new Vector3(-1.2f, 1.6f, -2.3f), new Vector3(0f, 1.2f, -0.15f), 32f);

        static void Hip(Sheet sheet, Doll doll) => Shoot(sheet, doll, new Vector3(1.6f, 1.2f, -1.5f), new Vector3(0.12f, 0.9f, 0f), 30f);

        static IEnumerator Series(AutoPilot pilot, string name, int frames, View view)
        {
            var sheet = new Sheet(count, frames, 440, 440);
            for (int i = 0; i < frames; i++)
            {
                yield return shown;
                foreach (Doll doll in dolls) view(sheet, doll);
                yield return new WaitForSeconds(0.27f);
            }
            sheet.Save(pilot, name);
        }

        static IEnumerator Far(AutoPilot pilot, string name)
        {
            var sheet = new Sheet(1, 1, 1600, 520);
            yield return shown;
            Vector3 middle = (dolls[0].body.position + dolls[count - 1].body.position) * 0.5f;
            sheet.Snap(middle + new Vector3(0f, 1.7f, 15f), middle + Vector3.up * 1.2f, 16f);
            sheet.Save(pilot, name);
        }

        static void Count(AutoPilot pilot)
        {
            foreach (Doll doll in dolls)
            {
                if (doll.effects[0] == null) continue;
                var text = new System.Text.StringBuilder(doll.effects[0].name);
                foreach (ParticleSystem system in doll.effects[0].GetComponentsInChildren<ParticleSystem>()) text.Append($" {system.name}={system.particleCount}");
                pilot.Note(text.ToString());
            }
        }
    }
}
