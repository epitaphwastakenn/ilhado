using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WorldItem
    {
        const float flingRest = 7f;

        float flungAt = -100f;
        Coroutine flying;

        public bool canFling => Time.time - flungAt > flingRest && !stack.Value.isEmpty;

        public void ServerFling(Vector3 target)
        {
            if (!IsServer || !IsSpawned) return;
            flungAt = Time.time;
            FlingRpc(transform.position, WaterRules.Rest(definition, ItemPrefabs.GroundPoint(target + Vector3.up * 6f)), Random.Range(2.2f, 3.4f), Random.Range(14f, 30f));
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void FlingRpc(Vector3 from, Vector3 to, float seconds, float peak)
        {
            transform.position = to;
            if (visual == null || IsHeadless()) return;
            if (flying != null) StopCoroutine(flying);
            flying = StartCoroutine(Fly(from, to, seconds, peak));
        }

        IEnumerator Fly(Vector3 from, Vector3 to, float seconds, float peak)
        {
            Quaternion rest = visual.localRotation;
            Vector3 axis = Vector3.Cross(Vector3.up, to - from).normalized + Vector3.up * 0.3f;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float share = t / seconds;
                float turn = share * share * (3f - 2f * share);
                Vector3 place = Vector3.Lerp(from, to, turn) + Vector3.up * (4f * peak * share * (1f - share));
                float swirl = (1f - share) * 9f * share;
                place += new Vector3(Mathf.Cos(t * 7f), 0f, Mathf.Sin(t * 7f)) * swirl;
                visual.position = place;
                visual.localRotation = Quaternion.AngleAxis(t * 520f, axis) * rest;
                yield return null;
            }
            visual.localPosition = Vector3.zero;
            visual.localRotation = rest;
            flying = null;
        }
    }
}
