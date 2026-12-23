using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public struct AttachmentModel
    {
        public string id;
        public Mesh mesh;
        public Mesh folded;
        public AttachmentGear view;
        public AttachmentGear world;
        public float sightHeight;
        public float eyepiece;
        public Vector3 tip;
        public Vector3 hold;
    }

    [Serializable]
    public struct BareGun
    {
        public string id;
        public Mesh body;
        public Mesh irons;
        public float ironHeight;
        public Mesh[] parts;
    }

    [NoAutoStaticsCleanup]
    public class AttachmentLibrary : ScriptableObject
    {
        public const string resourcePath = "Acessorios";
        public const string compactLauncher = "lanca_granadas_curto";

        static AttachmentLibrary cached;
        static bool searched;

        public AttachmentModel[] models = new AttachmentModel[0];
        public BareGun[] bare = new BareGun[0];
        public Mesh rail;
        public Mesh longRail;
        public Mesh bridge;
        public LaserDot laserDot;

        public static AttachmentLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<AttachmentLibrary>(resourcePath);
                }
                return cached;
            }
        }

        public bool TryModel(string id, out AttachmentModel model)
        {
            for (int i = 0; i < models.Length; i++)
            {
                if (models[i].id != id) continue;
                model = models[i];
                return true;
            }
            model = default;
            return false;
        }

        public bool TryBare(string id, out BareGun gun)
        {
            for (int i = 0; i < bare.Length; i++)
            {
                if (bare[i].id != id) continue;
                gun = bare[i];
                return true;
            }
            gun = default;
            return false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cached = null;
            searched = false;
        }
    }
}
