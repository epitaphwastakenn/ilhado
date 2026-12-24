using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71REGRAS
    {
        static IEnumerator Review()
        {
            if (!Game.isHost)
            {
                yield return Witness();
                yield break;
            }
            Quiet();
            yield return Until(() => Guest() != null && Guest().motor.isPlaced | Guest().isAlive, 60f);
            yield return new WaitForSeconds(6f);
            yield return Magnet();
            PlayerAgent guest = Guest();
            Vector3 flat = Find(0f, 4f);
            for (int i = 0; i < 6 && (i == 0 || Flat(guest.transform.position - flat).magnitude > 4f); i++) yield return Ready(guest, flat, 0f, 0f);
            yield return Leaned(guest);
            for (int i = 0; i < 3; i++) yield return Leapt(guest, flat);
            yield return Aimed(guest, flat);
        }

        static IEnumerator Leaned(PlayerAgent guest)
        {
            Vector3 start = guest.transform.position;
            Vector3 mark = start;
            for (int push = 0; push < 14; push++)
            {
                if (push == 10) mark = guest.transform.position;
                guest.motor.ServerKnock(Vector3.back * 6f + Vector3.up * 1.5f);
                yield return new WaitForSeconds(0.5f);
            }
            float late = Flat(guest.transform.position - mark).magnitude;
            Check(late > 3f, $"chefe continua empurrando quem insiste em entrar nele: últimos 4 empurrões {late:0.0} m, total {Flat(guest.transform.position - start).magnitude:0.0} m");
        }

        static IEnumerator Leapt(PlayerAgent guest, Vector3 flat)
        {
            yield return Ready(guest, flat, 0f, 0f);
            guest.vitals.godMode = true;
            Enemy giant = Game.enemies.ServerSpawnChampion("mutante_brutal", Ground(flat + Vector3.forward * 12f), guest);
            yield return new WaitForSeconds(0.6f);
            Vector3 start = guest.transform.position;
            bool began = giant != null && (bool)typeof(Enemy).GetMethod("BeginLeap", hidden).Invoke(giant, new object[] { giant.transform.position, start });
            float farthest = 0f;
            float end = Time.time + 2.6f;
            while (Time.time < end)
            {
                yield return null;
                farthest = Mathf.Max(farthest, Flat(guest.transform.position - start).magnitude);
            }
            Check(began && farthest < 6f, $"gigante salta em cima do visitante: saltou {began}, visitante levado {farthest:0.0} m");
            Clear();
            guest.vitals.godMode = false;
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Aimed(PlayerAgent guest, Vector3 flat)
        {
            Noon();
            WeatherSystem.instance.ServerEnd();
            yield return Arm();
            guest.vitals.godMode = true;
            Vector3 here = Ground(flat + Vector3.back * 2.5f);
            Vector3 there = Ground(flat + Vector3.forward * 2.5f);
            here.y = there.y = Mathf.Max(here.y, there.y) + 40f;
            Pad(here);
            player.ServerTeleport(here + Vector3.up * 0.1f, 0f);
            guest.ServerTeleport(there + Vector3.up * 0.1f, 180f);
            yield return Until(() => (guest.transform.position - there).magnitude < 3f, 8f);
            float until = Time.time + 9f;
            while (Time.time < until)
            {
                AimAt(guest.eyePosition + (until - Time.time > 4.5f ? Vector3.down * 0.25f : new Vector3(1.6f, -0.9f, 0.6f)));
                yield return null;
            }
        }

        static IEnumerator Witness()
        {
            player.cameraRig.SetThirdPerson(false);
            bool passed = false;
            pilot.StartCoroutine(Watcher());
            while (true)
            {
                yield return null;
                bool now = false;
                foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) now |= enemy.isChampion && enemy.passesPlayers;
                if (now && !passed) pilot.Note("OK visitante: gigante no ar atravessa jogador");
                passed = now;
            }
        }
    }
}
