using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        const float superRelicScale = 0.82f;
        const float superRelicHeight = 2.58f;

        Transform superRelic;
        Transform superOrbit;
        MeshFilter superRelicFilter;
        MeshFilter superOrbitFilter;

        public bool carriesSuperRelic { get; private set; }

        void DressSuperRelic(ItemDefinition item)
        {
            carriesSuperRelic = item != null && item.isSuperRelic && relicAnchor != null;
            if (!carriesSuperRelic) return;
            if (superRelic == null)
            {
                superRelic = AddSuperPart("SuperReliquia", out superRelicFilter);
                superOrbit = AddSuperPart("SuperReliquiaOrbita", out superOrbitFilter);
            }
            superRelicFilter.sharedMesh = item.mesh;
            superOrbitFilter.sharedMesh = item.wornMesh;
            if (item.material == null) return;
            superRelicFilter.GetComponent<MeshRenderer>().sharedMaterial = item.material;
            superOrbitFilter.GetComponent<MeshRenderer>().sharedMaterial = item.material;
        }

        Transform AddSuperPart(string partName, out MeshFilter filter)
        {
            var part = new GameObject(partName) { layer = relicAnchor.gameObject.layer };
            part.transform.SetParent(relicAnchor.parent, false);
            filter = part.AddComponent<MeshFilter>();
            var renderer = part.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode = firstPerson ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly : UnityEngine.Rendering.ShadowCastingMode.On;
            renderer.enabled = false;
            System.Array.Resize(ref parts, parts.Length + 1);
            parts[parts.Length - 1] = new CharacterPart { renderer = renderer, group = CharacterPartGroup.Relic, variant = 1, look = false };
            return part.transform;
        }

        void FloatSuperRelic()
        {
            var center = new Vector3(0f, superRelicHeight + Mathf.Sin(clock * 1.7f) * 0.05f, 0f);
            Quaternion spin = Quaternion.Euler(0f, clock * 38f, 0f);
            superRelic.localRotation = spin;
            superRelic.localScale = Vector3.one * superRelicScale;
            superRelic.localPosition = center - spin * superRelicFilter.sharedMesh.bounds.center * superRelicScale;
            superOrbit.localPosition = center + Vector3.up * Mathf.Sin(clock * 1.7f + 1.4f) * 0.03f;
            superOrbit.localRotation = Quaternion.Euler(9f, clock * -70f, 0f);
        }
    }
}
