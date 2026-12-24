using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71FINAL
    {
        static int doorRounds => int.TryParse(SaveFolders.Argument("-portaVezes"), out int wanted) ? wanted : 40;
        static bool approaching;
        static Vector2 approach;

        static IEnumerator Doors()
        {
            if (Game.isServer) yield return DoorHost();
            else yield return DoorGuest();
        }

        static bool Standable(Vector3 feet) => !Physics.CheckCapsule(feet + Vector3.up * 0.45f, feet + Vector3.up * 1.5f, 0.32f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore) && Physics.Raycast(feet + Vector3.up * 0.5f, Vector3.down, 1f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);

        static IEnumerator DoorHost()
        {
            yield return Until(() => SecretVault.instance != null && SecretVault.instance.isRunning && GroundLoot.instance != null && GroundLoot.instance.isPopulated, 60f);
            yield return Until(() => Friend() != null, 120f);
            PlayerAgent guest = Friend();
            Check(guest != null, "convidado entrou");
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            me.vitals.godMode = true;
            AutoPilot5ST.FreezeEnemies();
            foreach (DeadzoneHorde horde in Object.FindObjectsByType<DeadzoneHorde>()) horde.enabled = false;
            Calm();
            yield return Wait(12f);
            SecretVault vault = SecretVault.instance;
            Bring(me, vault.doorList[0].transform.position + vault.doorList[0].transform.forward * 1.5f, 0f);
            float openedFrom = -1f;
            float centerFrom = -1f;
            SecretDoor door = null;
            vault.states.OnListChanged += change =>
            {
                if (door == null || change.Index != door.index || change.Value == 0) return;
                openedFrom = door.Distance(guest.eyePosition);
                centerFrom = (guest.eyePosition - door.center).magnitude;
            };
            int opened = 0;
            int oldRefused = 0;
            int lost = 0;
            int late = 0;
            float slowest = 0f;
            for (int round = 0; round < doorRounds; round++)
            {
                door = vault.doorList[round % vault.doorList.Count];
                ushort card = Game.items.IndexOf(SecretVault.CardId(door.place.tone));
                vault.states[door.index] = 0;
                guest.inventory.ServerClear();
                Vector3 start = door.transform.position;
                Vector3 best = start + door.transform.forward * 1.6f;
                for (float far = 6f; far > 1.7f; far -= 0.3f)
                {
                    Vector3 point = start + door.transform.forward * far + door.transform.right * Random.Range(-0.9f, 0.9f);
                    if (!Standable(point) || Physics.Linecast(point + Vector3.up * 1.2f, door.center + door.transform.forward * 0.6f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                    best = point;
                    break;
                }
                Bring(guest, best, door.transform.eulerAngles.y + 180f);
                yield return Wait(4.2f);
                int cards = round % 5 == 4 ? 2 : 1;
                for (int i = 0; i < cards; i++) DebugCheats.Give(guest, SecretVault.CardId(door.place.tone), 1);
                openedFrom = -1f;
                float began = Time.time;
                yield return Until(() => vault.states[door.index] != 0, 9f);
                float took = Time.time - began;
                yield return Wait(0.8f);
                int left = guest.inventory.ServerCount(card);
                bool open = vault.states[door.index] != 0;
                if (open) opened++;
                if (open && centerFrom > 4.5f) oldRefused++;
                if (left != cards - (open ? 1 : 0)) lost++;
                if (took > 5f) late++;
                slowest = Mathf.Max(slowest, took);
                Tell($"{round:00} {door.place.tone}: abriu {open} em {took:0.0} s, partiu de {Vector3.Distance(best, start):0.0} m, cópia do servidor a {openedFrom:0.0} m da porta e {centerFrom:0.0} m do meio, cartões {cards} para {left}");
            }
            Check(opened == doorRounds, $"convidado abriu {opened} de {doorRounds}, mais lento {slowest:0.0} s, acima de 5 s {late}");
            Check(lost == 0, $"cartão gasto sem abrir, ou aberto sem gastar: {lost}");
            Tell($"a regra antiga teria recusado {oldRefused} desses apertos");
            ushort first = Game.items.IndexOf(SecretVault.CardId(vault.doorList[0].place.tone));
            door = vault.doorList[0];
            vault.states[door.index] = 0;
            guest.inventory.ServerClear();
            Bring(guest, door.transform.position + door.transform.forward * 25f + Vector3.up * 2f, 0f);
            DebugCheats.Give(guest, SecretVault.CardId(door.place.tone), 1);
            yield return Wait(4f);
            Check(vault.states[door.index] == 0 && guest.inventory.ServerCount(first) == 1, "longe demais: porta fechada e cartão guardado");
            int held = 0;
            int second = 0;
            for (int round = 0; round < 6; round++)
            {
                door = vault.doorList[round % vault.doorList.Count];
                ushort card = Game.items.IndexOf(SecretVault.CardId(door.place.tone));
                vault.states[door.index] = 0;
                guest.inventory.ServerClear();
                Bring(guest, Deadzone.World(Vector3.back * 80f) + Vector3.up * 3f, 0f);
                yield return Wait(4.2f);
                DebugCheats.Give(guest, SecretVault.CardId(door.place.tone), 1);
                yield return Wait(0.6f);
                Bring(guest, door.transform.position + door.transform.forward * 1.6f, door.transform.eulerAngles.y + 180f);
                float widest = 0f;
                bool kept = true;
                for (float until = Time.time + 6f; Time.time < until && vault.states[door.index] == 0;)
                {
                    widest = Mathf.Max(widest, vault.lastGap);
                    kept &= vault.states[door.index] != 0 || guest.inventory.ServerCount(card) == 1;
                    yield return null;
                }
                if (kept) held++;
                if (vault.states[door.index] != 0) second++;
                Tell($"salto {round}: abriu {vault.states[door.index] != 0}, servidor via o convidado até {widest:0} m do lugar dele, cartão guardado enquanto recusava {kept}");
            }
            Check(held == 6 && second == 6, $"aperto no instante de um teleporte: abriu depois {second} de 6, cartão a salvo {held} de 6");
            End();
        }

        static IEnumerator DoorGuest()
        {
            yield return Until(() => SecretVault.instance != null && SecretVault.instance.doorList.Count > 0, 60f);
            float limit = 0f;
            int round = 0;
            while (Game.session.state == SessionState.InGame && me != null)
            {
                yield return null;
                SecretDoor door = null;
                foreach (SecretDoor one in SecretVault.instance.doorList) if (!one.isOpen && !one.isMoving && me.inventory.model.Count(Game.items.IndexOf(SecretVault.CardId(one.place.tone))) > 0) door = one;
                if (door == null) continue;
                if (door.Distance(me.eyePosition) > 15f)
                {
                    SecretVault.instance.RequestOpenRpc((byte)door.index, me.eyePosition);
                    yield return Until(() => door.Distance(me.eyePosition) < 4f, 1f);
                    if (door.Distance(me.eyePosition) < 4f) door.GetComponentInChildren<SecretDoorUse>().Interact(me);
                    continue;
                }
                me.cameraRig.SetThirdPerson(round % 2 == 1);
                float press = Random.Range(1.3f, 3.5f);
                limit = Time.time + 2.2f;
                approaching = true;
                int presses = 0;
                float pressedAt = 0f;
                float pressedFrom = 0f;
                Vector2 stray = new Vector2(Random.Range(-0.5f, 0.5f), 1f);
                SecretDoorUse use = door.GetComponentInChildren<SecretDoorUse>();
                while (!door.isOpen && me != null && Game.session.state == SessionState.InGame && Time.time < limit + 6f)
                {
                    Vector3 target = door.transform.TransformPoint(new Vector3(round % 3 == 0 ? 0f : 1.25f, 1.33f, 0.3f));
                    Vector3 way = target - me.eyePosition;
                    me.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Asin(way.normalized.y) * Mathf.Rad2Deg);
                    approach = door.Distance(me.eyePosition) > 0.9f ? stray : new Vector2(Mathf.Sin(Time.time * 6f), 0f);
                    bool aimed = ReferenceEquals(me.interactor.current, use) && me.interactor.canInteract;
                    if (Time.time - pressedAt > 1.2f && (aimed && door.Distance(me.eyePosition) < press || Time.time > limit))
                    {
                        pressedAt = Time.time;
                        pressedFrom = door.Distance(me.eyePosition);
                        presses++;
                        if (aimed) GameInput.SimulatePress(GameButton.Interact);
                        else use.Interact(me);
                        Tell($"{round:00} {door.place.tone}: aperto {presses} a {pressedFrom:0.0} m, {(aimed ? "tecla" : "direto")}, pessoa {(round % 2 == 1 ? 3 : 1)}");
                    }
                    yield return null;
                }
                approaching = false;
                approach = Vector2.zero;
                if (door.isOpen) Tell($"{round:00} aberta {Time.time - pressedAt:0.00} s depois do aperto {presses}");
                round++;
            }
            pilot.Leave();
        }
    }
}
