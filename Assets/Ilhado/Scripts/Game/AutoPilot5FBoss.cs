using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterBoss() => Mode("f5Boss", BossFire);

        static readonly float[] bossTimes = { 0.05f, 0.2f, 0.45f, 0.9f, 1.6f, 3f };

        static IEnumerator BossFire()
        {
            Vector3 site = Clearing(0);
            yield return MovePlayer(site + new Vector3(0f, 0f, -44f));
            player.model.gameObject.SetActive(false);
            SetClock(false, 0.4f);
            string id = Game.terrain.biome == Biome.Desert ? "mecha_bandido" : "arvore_ancia";
            BossBase boss = Game.bosses.ServerSpawnDebug(id, site);
            Check(boss != null, "chefe criado: " + id);
            if (boss == null) yield break;
            yield return new WaitForSeconds(2f);
            foreach (string period in Option("-f5Periods", "dia,noite").Split(','))
            {
                bool night = period == "noite";
                SetClock(night, night ? 0.4f : 0.4f);
                yield return new WaitForSeconds(night ? 5f : 1.5f);
                if (boss is MechaBandido mecha) yield return Machine(period, mecha, site);
                else yield return Ancient(period, (ArvoreAncia)boss, site);
            }
            boss.NetworkObject.Despawn(true);
        }

        static IEnumerator Machine(string period, MechaBandido mecha, Vector3 site)
        {
            Vector3 yard = Grounded(site + new Vector3(-16f, 0f, -10f));
            yield return Exact(period + "_explosao", yard + new Vector3(0f, 2.4f, -17f), yard + Vector3.up * 2.6f, 60f, bossTimes, () => mecha.PlayFx(MechaBandido.fxExplosion, yard, 0.9f));
            yield return Exact(period + "_furia", site + new Vector3(0f, 3f, -30f), site + Vector3.up * 8f, 60f, bossTimes, () => mecha.PlayFx(MechaBandido.fxFury, mecha.transform.position + Vector3.up * 9f, 2.5f));
            yield return Exact(period + "_morte", site + new Vector3(0f, 3f, -34f), site + Vector3.up * 8f, 62f, bossTimes, () => mecha.PlayFx(MechaBandido.fxDeath, mecha.transform.position + Vector3.up * 3f, 1f));
            yield return Exact(period + "_vapor", site + new Vector3(0f, 3f, -20f), site + Vector3.up * 5f, 60f, new[] { 0.1f, 0.4f, 0.9f }, () => mecha.PlayFx(MechaBandido.fxSteam, mecha.transform.position + Vector3.up * 6f, 1.4f));
            Check(mecha.missilePrefab != null, "míssil com rastro novo");
            if (mecha.missilePrefab == null) yield break;
            GameObject missile = Pools.Spawn(mecha.missilePrefab, yard + Vector3.up * 2f, Quaternion.identity);
            float begin = Time.time;
            while (Time.time - begin < 1.1f)
            {
                float t = Time.time - begin;
                Vector3 way = new Vector3(14f, 9f - 14f * t, 0f);
                missile.transform.SetPositionAndRotation(yard + new Vector3(-8f + 14f * t, 2f + 9f * t - 7f * t * t, 0f), Quaternion.LookRotation(way));
                yield return null;
            }
            yield return new WaitForEndOfFrame();
            Snap(period + "_missil", yard + new Vector3(0f, 2f, -12f), yard + Vector3.up * 3f, 60f);
            Pools.Despawn(missile);
            Develop();
        }

        static IEnumerator Ancient(string period, ArvoreAncia tree, Vector3 site)
        {
            Vector3 crown = tree.transform.position + Vector3.up * 17f;
            yield return Exact(period + "_incendiar", site + new Vector3(0f, 3f, -30f), site + Vector3.up * 13f, 66f, bossTimes, () => tree.PlayFx(tree.fxFire, crown, 3f));
            Vector3 patch = Grounded(site + new Vector3(-14f, 0f, -12f));
            float before = fires.grounds.Count;
            yield return Film(period + "_poca", patch + new Vector3(0f, 2.2f, -11f), patch + Vector3.up * 1.2f, 60f, new[] { 0.3f, 1.2f, 3f, 6f, 9f }, () =>
            {
                tree.HazardZone(patch, 3.6f, 7f, 0f, 0f, new Color(1f, 0.45f, 0.1f, 1f));
                FireSystem.ServerBlaze(patch, 3.2f, 7f);
                tree.PlayFx(tree.fxFire, patch, 1.4f);
            });
            Check(fires.grounds.Count > before, "zona de fogo da árvore deixa o chão queimado");
        }
    }
}
