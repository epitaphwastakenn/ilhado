using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class AnimalBehaviour
    {
        const float perchBeatLow = 45f;
        const float perchBeatHigh = 100f;
        const float perchAlarm = 30f;
        const float speechRange = 16f;

        AnimalRope rope;
        GameObject saddleShown;
        bool ghost;
        Transform shell;
        bool partsKnown;
        bool partSaddled;
        bool partShorn;
        byte partCoat = 255;
        Renderer saddlePart;
        Renderer bridlePart;
        Renderer woolPart;
        Renderer[] skins;
        float joyClock;
        float speakAt;
        float alarmAt;
        Vector3 perchOffset = new Vector3(0.31f, 1.31f, 0f);

        public PlayerAgent perchNow => isPerched ? Game.FindPlayer(perchShown.Value - 1) : null;
        public float joyPulse => joyClock;

        void TendLook(float dt)
        {
            if (kind == null || !kind.farmed) return;
            TickHold();
            joyClock = Mathf.Max(0f, joyClock - dt);
            ShowRope(dt);
            ShowParts();
            ShowSaddle();
            ShowPerch();
        }

        void DropLook()
        {
            if (rope != null) Destroy(rope.gameObject);
            rope = null;
            pressedAt = -1f;
        }

        void ShowJoy(byte strength)
        {
            joyClock = 1.6f;
            if (strength == 0) return;
            if (body != null) body.Kick(Vector3.up, strength == 2 ? 4.5f : 3f);
            if (strength == 2) Sfx.PlayAt(SfxId.LevelUp, transform.position, 0.5f, 1.2f, 18f);
            else if (strength == 3) Milk();
            else Sfx.PlayAt(strength == 4 ? SfxId.ShearsSnip : strength == 5 ? SfxId.SaddleOn : SfxId.GrazeChew, transform.position, 0.6f, strength == 1 && kind.height < 0.7f ? 1.25f : 1f, 16f);
        }

        void ShowRope(float dt)
        {
            PlayerAgent holder = leaderNow;
            if (holder == null || !enemy.isAlive)
            {
                if (rope != null) rope.Hide();
                return;
            }
            if (rope == null)
            {
                ItemDefinition item = Game.items != null ? Game.items.Find(lassoId) : null;
                if (item == null || item.material == null) return;
                rope = AnimalRope.Make(item.material);
            }
            Vector3 hand = holder.transform.position + Quaternion.Euler(0f, holder.motor != null ? holder.motor.yaw : 0f, 0f) * new Vector3(0.28f, 1.02f, 0.3f);
            Vector3 neck = NeckPoint();
            rope.Lay(hand, neck, ropeLength - Vector3.Distance(hand, neck), dt);
        }

        Vector3 NeckPoint()
        {
            Transform bone = body != null ? body.Bone("pescoco") ?? body.Bone("cabeca") : null;
            return bone != null ? bone.position : transform.TransformPoint(new Vector3(0f, kind.height * 0.85f, kind.length * 0.36f));
        }

        void FindParts()
        {
            if (partsKnown) return;
            partsKnown = true;
            skins = GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < skins.Length; i++)
            {
                if (skins[i].name == "Sela") saddlePart = skins[i];
                else if (skins[i].name == "Cabresto") bridlePart = skins[i];
                else if (skins[i].name == "La") woolPart = skins[i];
            }
            if (saddlePart != null) saddlePart.gameObject.SetActive(isSaddled);
            if (bridlePart != null) bridlePart.gameObject.SetActive(isSaddled);
            partSaddled = isSaddled;
        }

        void ShowParts()
        {
            FindParts();
            if (partSaddled != isSaddled)
            {
                partSaddled = isSaddled;
                if (saddlePart != null) saddlePart.gameObject.SetActive(partSaddled);
                if (bridlePart != null) bridlePart.gameObject.SetActive(partSaddled);
            }
            if (woolPart != null && partShorn != shornShown.Value)
            {
                partShorn = shornShown.Value;
                woolPart.gameObject.SetActive(!partShorn);
            }
            if (coats == null || coats.Length < 2 || partCoat == coatShown.Value) return;
            Material old = coats[partCoat < coats.Length ? partCoat : 0];
            partCoat = coatShown.Value;
            Material next = coats[Mathf.Min(partCoat, coats.Length - 1)];
            for (int i = 0; i < skins.Length; i++) if (skins[i] != null && skins[i].sharedMaterial == old) skins[i].sharedMaterial = next;
        }

        void ShowSaddle()
        {
            if (saddlePart != null) return;
            if (!isSaddled)
            {
                if (saddleShown != null) saddleShown.SetActive(false);
                return;
            }
            if (saddleShown == null)
            {
                    FindSaddle();
                ItemDefinition item = Game.items != null ? Game.items.Find(saddleId) : null;
                if (item == null || item.mesh == null) return;
                saddleShown = new GameObject("Sela");
                saddleShown.layer = gameObject.layer;
                Transform place = saddleShown.transform;
                place.SetParent(saddleBone != null ? saddleBone : transform, false);
                place.rotation = transform.rotation;
                place.position = saddleBone != null ? saddleBone.position : transform.TransformPoint(Vector3.up * saddleHeight);
                place.localScale = Vector3.one * (kind.id == "camelo" ? 1.15f : 1f);
                saddleShown.AddComponent<MeshFilter>().sharedMesh = item.mesh;
                saddleShown.AddComponent<MeshRenderer>().sharedMaterial = item.material;
            }
            if (!saddleShown.activeSelf) saddleShown.SetActive(true);
        }

        bool ServerPerch(PlayerAgent player)
        {
            if (!IsServer || player == null || !IsMine(player) || AnimalFarm.PerchedOn(player) != null) return false;
            perchShown.Value = player.OwnerClientId + 1;
            followShown.Value = true;
            speakAt = Time.time + 8f;
            TendLanded();
            enemy.SetSolid(false);
            Tell(player, shownName + " subiu no seu ombro. De mãos vazias, {Drop} manda descer.", false);
            return true;
        }

        public void ServerUnperch()
        {
            if (!IsServer || perchShown.Value == 0) return;
            PlayerAgent host = perchNow;
            perchShown.Value = 0;
            TendLanded();
            enemy.SetSolid(true);
            if (host != null) enemy.Relocate(host.transform.position + host.transform.right * 0.9f + Vector3.up * 0.2f);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void StepDownRpc(RpcParams rpcParams = default)
        {
            if (isPerched && perchShown.Value == rpcParams.Receive.SenderClientId + 1) ServerUnperch();
        }

        bool HoldPerch()
        {
            if (!isPerched) return false;
            PlayerAgent host = perchNow;
            if (host == null || !host.isAlive || host.seat != null && host.seat.isSeated)
            {
                ServerUnperch();
                return false;
            }
            Enter(AnimalState.Perch);
            SetHome(host.transform.position);
            if (Time.time >= alarmAt)
            {
                alarmAt = Time.time + 1f;
                if (SpotsDanger(host))
                {
                    alarmAt = Time.time + 22f;
                    speakAt = Time.time + perchBeatLow;
                    SpeakRpc((byte)Random.Range(0, AnimalWords.warningCount), true);
                }
            }
            if (Time.time < speakAt) return true;
            speakAt = Time.time + Random.Range(perchBeatLow, perchBeatHigh);
            SpeakRpc((byte)Random.Range(0, AnimalWords.parrotCount), false);
            return true;
        }

        static bool SpotsDanger(PlayerAgent host)
        {
            if (Game.enemies == null) return false;
            System.Collections.Generic.IReadOnlyList<Enemy> foes = Game.enemies.active;
            for (int i = 0; i < foes.Count; i++)
            {
                Enemy foe = foes[i];
                if (foe == null || !foe.isAlive || foe.isAnimal) continue;
                if ((foe.transform.position - host.transform.position).sqrMagnitude < perchAlarm * perchAlarm && !Physics.Linecast(foe.center, host.eyePosition, Layers.worldMask, QueryTriggerInteraction.Ignore)) return true;
            }
            for (int i = 0; i < AnimalSystem.all.Count; i++)
            {
                AnimalBehaviour other = AnimalSystem.all[i];
                if (other != null && other.isAlive && !other.isTamed && other.kind.temper == AnimalTemper.Hunter && (other.transform.position - host.transform.position).sqrMagnitude < perchAlarm * perchAlarm) return true;
            }
            return false;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SpeakRpc(byte line, bool warning)
        {
            SpeechBubbles.Say(transform, kind.height + 0.25f, AnimalWords.Parrot(line, warning), warning ? 2.6f : 3.6f, warning, speechRange);
            Sfx.PlayAt(warning ? SfxId.ParrotAlert : SfxId.ParrotCalm, transform.position, warning ? 0.8f : 0.45f, 1f, 20f);
        }

        void ShowPerch()
        {
            PlayerAgent host = perchNow;
            if (ghost != (host != null))
            {
                ghost = host != null;
                if (shell == null) shell = transform.Find("Hitbox");
                if (shell != null) shell.gameObject.SetActive(!ghost);
            }
            if (host == null) return;
            Transform frame = host.model != null ? host.model.transform : host.transform;
            float low = host.motor != null ? host.motor.currentEyeHeight - 1.6f : 0f;
            transform.SetPositionAndRotation(frame.TransformPoint(perchOffset + Vector3.up * Mathf.Min(0f, low)), frame.rotation);
        }
    }
}
