using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterCamp() => Mode("f5Camp", Camp);

        static StructurePiece Raise(string id, Vector3 position, float yaw)
        {
            BuildPiece piece = Game.data.buildCatalog.Find(id);
            return piece == null ? null : Game.building.ServerSpawnFor(piece, position, Quaternion.Euler(0f, yaw, 0f), player);
        }

        static List<StructurePiece> Cabin(Vector3 floor)
        {
            const float half = BuildingSystem.halfCell;
            const float top = BuildingSystem.storeyHeight;
            var list = new List<StructurePiece>
            {
                Raise("fundacao_madeira", floor, 0f),
                Raise("batente_madeira", floor + new Vector3(0f, 0f, -half), 0f),
                Raise("parede_madeira", floor + new Vector3(0f, 0f, half), 0f),
                Raise("janela_madeira", floor + new Vector3(-half, 0f, 0f), 90f),
                Raise("parede_madeira", floor + new Vector3(half, 0f, 0f), 90f),
                Raise("piso_madeira", floor + new Vector3(0f, top, 0f), 0f)
            };
            list.RemoveAll(piece => piece == null);
            return list;
        }

        static IEnumerator Camp()
        {
            player.model.gameObject.SetActive(true);
            if (FireView.current != null) FireView.current.leanest = 1f;
            Vector3 site = Clearing(int.Parse(Option("-f5Site", "1")));
            yield return MovePlayer(site + new Vector3(0f, 0f, -14f));
            StructurePiece hearth = Raise("fogueira", site, 0f);
            Vector3 yard = Grounded(site + new Vector3(10f, 0f, 2f)) + Vector3.up * 0.35f;
            List<StructurePiece> cabin = Cabin(yard);
            Check(hearth != null && cabin.Count == 6, $"fogueira e cabana montadas: {cabin.Count} peças");
            string[] periods = Option("-f5Periods", "dia,noite").Split(',');
            foreach (string period in periods)
            {
                bool night = period == "noite";
                SetClock(night, night ? 0.4f : period == "tarde" ? 0.93f : 0.4f);
                yield return new WaitForSeconds(night ? 5f : 2.5f);
                for (int i = 0; i < 4; i++)
                {
                    Snap($"{period}_fogueira_perto_{i}", site + new Vector3(0.9f, 1.05f, -1.9f), site + Vector3.up * 0.5f, 52f);
                    yield return new WaitForSeconds(0.13f);
                }
                Snap($"{period}_fogueira_longe", site + new Vector3(-1.5f, 1.7f, -7f), site + Vector3.up * 1.2f, 60f);
                Develop();
                yield return Torches(period);
                yield return BurnMe(period, site);
                Develop();
            }
            yield return Homes(periods, yard, cabin);
        }

        static IEnumerator Torches(string period)
        {
            var known = new HashSet<string>();
            foreach (PoiLamp lamp in Object.FindObjectsByType<PoiLamp>(FindObjectsInactive.Exclude))
            {
                if (lamp.flame == null || !known.Add(lamp.name)) continue;
                Vector3 at = lamp.transform.position;
                yield return MovePlayer(at + new Vector3(4f, 0f, -4f));
                yield return new WaitForSeconds(1.8f);
                for (int i = 0; i < 2; i++)
                {
                    Snap($"{period}_{lamp.name}_{i}", at + new Vector3(1.5f, 0.5f, -1.9f), at + Vector3.up * 0.3f, 52f);
                    yield return new WaitForSeconds(0.17f);
                }
            }
        }

        static IEnumerator BurnMe(string period, Vector3 site)
        {
            yield return MovePlayer(site + new Vector3(-5f, 0f, -4f));
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.6f);
            Fire.ServerIgniteTarget(player.vitals, 5f, 6f, DamageInfo.noClient);
            yield return new WaitForSeconds(0.8f);
            Vector3 feet = player.transform.position;
            for (int i = 0; i < 4; i++)
            {
                Snap($"{period}_corpo_{i}", feet + new Vector3(1.2f, 1.5f, 2.9f), feet + Vector3.up * 1f, 50f);
                yield return new WaitForSeconds(0.21f);
            }
            pilot.Shot(period + "_corpo_terceira_pessoa");
            yield return new WaitForSeconds(0.4f);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.5f);
            pilot.Shot(period + "_corpo_primeira_pessoa");
            yield return new WaitForSeconds(4.5f);
            Check(fires.bodies.Count == 0, "corpo apagou");
        }

        static IEnumerator Homes(string[] periods, Vector3 yard, List<StructurePiece> cabin)
        {
            yield return MovePlayer(yard + new Vector3(-4f, 0f, -13f));
            float before = 0f;
            foreach (StructurePiece piece in cabin) before += piece.health.Value;
            Vector3 front = Grounded(yard + new Vector3(0.6f, 0f, -2.2f)) + Vector3.up * 0.1f;
            fires.ServerIgniteArea(front, 2.4f, player.OwnerClientId);
            foreach (StructurePiece piece in cabin) Fire.ServerIgniteTarget(piece, 5f, 8f, player.OwnerClientId);
            float[] times = { 1f, 2.5f, 4.5f, 7f };
            float begin = Time.time;
            for (int i = 0; i < times.Length; i++)
            {
                while (Time.time - begin < times[i]) yield return null;
                yield return new WaitForEndOfFrame();
                Snap($"{periods[periods.Length - 1]}_cabana_{i}", yard + new Vector3(-5.5f, 2.1f, -7.5f), yard + Vector3.up * 1.4f, 56f);
            }
            while (Time.time - begin < 40f && (fires.bodies.Count > 0 || fires.FlamingGrounds(fires.clock) > 0)) yield return null;
            float after = 0f;
            int standing = 0;
            foreach (StructurePiece piece in cabin)
            {
                if (piece == null || !piece.isAlive) continue;
                after += piece.health.Value;
                standing++;
            }
            Check(before > after && standing >= 5, $"cabana de madeira: {before:0} -> {after:0} de vida, {standing} de {cabin.Count} peças em pé em {Time.time - begin:0} s");
        }
    }
}
