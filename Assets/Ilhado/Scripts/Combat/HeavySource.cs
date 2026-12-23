using UnityEngine;

namespace Ilhado
{
    public interface IHeavySource
    {
        bool beaming { get; }
        bool streaming { get; }
        bool inView { get; }
        bool owned { get; }
        BeamPath TraceBeam();
        Collider BeamCollider(int index);
        Vector3 BeamBody(int index);
        void AimStream(Transform mouth);
    }

    public partial class WeaponController : IHeavySource
    {
        bool IHeavySource.beaming => isBeaming;
        bool IHeavySource.streaming => isStreaming;
        bool IHeavySource.inView => beamInView;
        bool IHeavySource.owned => IsOwner;

        BeamPath IHeavySource.TraceBeam() => TraceBeam();

        Collider IHeavySource.BeamCollider(int index) => BeamCollider(index);

        Vector3 IHeavySource.BeamBody(int index) => BeamBody(index);

        void IHeavySource.AimStream(Transform mouth) => AimStream(mouth);
    }
}
