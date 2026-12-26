using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class GeodePlants : MonoBehaviour
    {
        struct Spike
        {
            public Transform transform;
            public Transform anchor;
            public Vector3 local;
            public Quaternion turn;
            public ulong target;
            public float born;
            public float until;
            public float size;
            public float swell;
        }

        const float life = 7f;
        const float reach = 3.2f;
        const int limit = 90;

        static readonly List<Collider> found = new List<Collider>(32);
        static GeodePlants runner;

        readonly List<Spike> spikes = new List<Spike>(limit);

        static GeodePlants Runner()
        {
            if (runner == null)
            {
                runner = new GameObject("GeodePlants").AddComponent<GeodePlants>();
                DontDestroyOnLoad(runner.gameObject);
            }
            return runner;
        }

        public static int CountOn(ulong target)
        {
            int count = 0;
            for (int i = 0; runner != null && i < runner.spikes.Count; i++)
            {
                if (runner.spikes[i].target == target) count++;
            }
            return count;
        }

        public static void Plant(NetworkObject body, Vector3 local, Vector3 way, int count)
        {
            GeodeFx library = GeodeFx.instance;
            if (body == null || library == null || library.spikes.Length == 0) return;
            Runner().Add(body, body.transform.TransformPoint(local), body.transform.TransformDirection(way), count, library);
        }

        public static void Burst(NetworkObject body, Vector3 point)
        {
            GeodeFx library = GeodeFx.instance;
            if (library == null) return;
            if (body != null) Runner().Clear(body.NetworkObjectId, library);
            if (BossFx.canRender && library.burst != null) Vfx.Spawn(library.burst, point, Quaternion.identity, 1f);
            Sfx.PlayAt(SfxId.CrystalBreak, point, 0.9f, Random.Range(1.05f, 1.2f), 70f);
            Sfx.PlayAt(SfxId.DragonCrystal, point, 0.55f, 1.5f, 60f);
            PlayerAgent local = Game.localPlayer;
            if (local != null && local.cameraRig != null && Vector3.Distance(local.transform.position, point) < 9f) local.cameraRig.AddShake(0.12f);
        }

        static Transform Closest(NetworkObject body, Vector3 point, out Vector3 place)
        {
            place = point;
            Transform best = body.transform;
            float nearest = float.MaxValue;
            body.GetComponentsInChildren(false, found);
            for (int i = 0; i < found.Count; i++)
            {
                Collider collider = found[i];
                if (!collider.enabled || collider.isTrigger || collider is MeshCollider mesh && !mesh.convex) continue;
                Vector3 near = collider.ClosestPoint(point);
                float away = (near - point).sqrMagnitude;
                if (away >= nearest) continue;
                nearest = away;
                best = collider.transform;
                place = near;
            }
            found.Clear();
            if ((place - point).sqrMagnitude > reach * reach) place = point;
            return best;
        }

        void Add(NetworkObject body, Vector3 point, Vector3 way, int count, GeodeFx library)
        {
            Transform anchor = Closest(body, point, out Vector3 place);
            if (way.sqrMagnitude < 0.01f) way = Vector3.up;
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, (way.normalized + Random.insideUnitSphere * 0.45f).normalized) * Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            ulong target = body.NetworkObjectId;
            for (int i = 0; i < spikes.Count; i++)
            {
                if (spikes[i].target != target) continue;
                Spike other = spikes[i];
                other.swell = 1f;
                other.until = Time.time + life;
                other.size *= 1.1f;
                spikes[i] = other;
            }
            if (spikes.Count >= limit) Drop(0);
            float size = Mathf.Clamp(body.GetComponent<BossBase>() != null ? 2.1f : 0.85f, 0.4f, 2.4f) * (0.85f + 0.12f * count);
            GameObject made = BossFx.canRender ? Pools.Spawn(library.spikes[Random.Range(0, library.spikes.Length)], place, turn) : null;
            if (made != null)
            {
                made.transform.localScale = Vector3.one * 0.05f;
                spikes.Add(new Spike { transform = made.transform, anchor = anchor, local = anchor.InverseTransformPoint(place), turn = Quaternion.Inverse(anchor.rotation) * turn, target = target, born = Time.time, until = Time.time + life, size = size, swell = 1f });
                Vfx.Spawn(library.plant, place, turn, Mathf.Sqrt(size));
            }
            Sfx.PlayAt(SfxId.GeodeHit, place, 0.35f + 0.08f * count, 0.9f + 0.16f * count, 34f);
        }

        void Drop(int index)
        {
            if (spikes[index].transform != null) Pools.Despawn(spikes[index].transform.gameObject);
            spikes.RemoveAt(index);
        }

        void Clear(ulong target, GeodeFx library)
        {
            for (int i = spikes.Count - 1; i >= 0; i--)
            {
                if (spikes[i].target != target) continue;
                if (spikes[i].transform != null && BossFx.canRender) Vfx.Spawn(library.plant, spikes[i].transform.position, Quaternion.identity, 1.3f);
                Drop(i);
            }
        }

        void LateUpdate()
        {
            float now = Time.time;
            for (int i = spikes.Count - 1; i >= 0; i--)
            {
                Spike spike = spikes[i];
                if (spike.anchor == null || !spike.anchor.gameObject.activeInHierarchy || now > spike.until || spike.transform == null)
                {
                    Drop(i);
                    continue;
                }
                spike.swell = Mathf.MoveTowards(spike.swell, 0f, Time.deltaTime * 4f);
                float grown = Mathf.Clamp01((now - spike.born) / 0.16f);
                float fading = Mathf.Clamp01((spike.until - now) / 0.5f);
                spike.transform.SetPositionAndRotation(spike.anchor.TransformPoint(spike.local), spike.anchor.rotation * spike.turn);
                spike.transform.localScale = Vector3.one * (spike.size * grown * fading * (1f + 0.28f * spike.swell));
                spikes[i] = spike;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            runner = null;
            found.Clear();
        }
    }
}
