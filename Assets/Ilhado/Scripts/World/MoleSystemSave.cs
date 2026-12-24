using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [Serializable]
    public class MoleSave
    {
        public string owner;
        public Vector3 target;
        public Vector3 breach;
        public Vector3 bend;
        public float scale;
        public float solid;
        public float age;
        public float stopped;
    }

    [Serializable]
    public class MoleSaveList
    {
        public List<MoleSave> moles = new List<MoleSave>();
        public List<string> refunds = new List<string>();
    }

    public partial class MoleSystem
    {
        readonly List<string> refunds = new List<string>();
        bool restored;
        float nextRepay;

        void OnCapturing(WorldSave save)
        {
            if (!restored) return;
            var list = new MoleSaveList();
            list.refunds.AddRange(refunds);
            float now = clock;
            for (int i = 0; i < moles.Count; i++)
            {
                MoleData mole = moles[i];
                Run run = RunOf(mole.seed);
                if (run != null && !run.finished && mole.stopped <= 0f)
                {
                    if (!run.opened && !string.IsNullOrEmpty(run.owner)) list.refunds.Add(run.owner);
                    continue;
                }
                list.moles.Add(new MoleSave { target = mole.target, breach = mole.breach, bend = mole.bend, scale = mole.scale, solid = mole.solid, age = now - mole.time, stopped = mole.stopped });
            }
            save.moleState = list.moles.Count + list.refunds.Count > 0 ? JsonUtility.ToJson(list) : string.Empty;
        }

        void Restore()
        {
            if (restored) return;
            if (Game.world == null || !Game.world.contentReady) return;
            restored = true;
            string json = Game.save != null && Game.save.current != null ? Game.save.current.moleState : null;
            ServerRestore(json);
        }

        public void ServerRestore(string json)
        {
            MoleSaveList list = string.IsNullOrEmpty(json) ? null : JsonUtility.FromJson<MoleSaveList>(json);
            if (list == null) return;
            refunds.AddRange(list.refunds);
            for (int i = 0; i < list.moles.Count; i++)
            {
                MoleSave saved = list.moles[i];
                if (saved.scale < 0.5f) continue;
                Enlist(new MoleData { caller = DamageInfo.noClient, seed = Random.Range(1, 1000000), time = clock - saved.age, target = saved.target, breach = saved.breach, bend = saved.bend, scale = saved.scale, solid = saved.solid, stopped = saved.stopped, hull = (byte)(saved.stopped > 0f ? 0 : 200) });
                runs[runs.Count - 1].finished = true;
            }
        }

        void OnRenamed(string old, string next)
        {
            Restore();
            for (int i = 0; i < refunds.Count; i++)
            {
                if (NetText.SameName(refunds[i], old)) refunds[i] = next;
            }
            for (int i = 0; i < runs.Count; i++)
            {
                if (NetText.SameName(runs[i].owner, old)) runs[i].owner = next;
            }
        }

        void Repay()
        {
            if (refunds.Count == 0 || Time.unscaledTime < nextRepay) return;
            nextRepay = Time.unscaledTime + 2f;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isIdentified || !player.isAlive || player.inventory == null) continue;
                while (refunds.Remove(player.displayName))
                {
                    player.inventory.ServerAddOrDrop(new ItemStack(Game.items.IndexOf(itemId), 1));
                    player.inventory.ServerNotify("O mundo fechou antes da Toupeira chegar. O marcador voltou para você", false);
                }
            }
        }
    }
}
