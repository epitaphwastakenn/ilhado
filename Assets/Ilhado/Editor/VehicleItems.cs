namespace Ilhado.EditorTools
{
    public static class VehicleItems
    {
        public static MeshKit Model(string id)
        {
            if (id != Vehicle.canItem && id != Vehicle.kitItem) return null;
            var kit = new MeshKit();
            BlenderModel.Load(id == Vehicle.canItem ? "VEIC/galao" : "VEIC/kit").AddTo(kit);
            return kit;
        }
    }
}
