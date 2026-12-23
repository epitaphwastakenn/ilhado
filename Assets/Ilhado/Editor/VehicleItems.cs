namespace Ilhado.EditorTools
{
    public static class VehicleItems
    {
        public static MeshKit Model(string id)
        {
            var kit = new MeshKit();
            string air = id == "municao_20mm" ? "AR/municao20" : id == "missil_guiado" ? "AR/item_missil" : id == "bomba_aerea" ? "AR/item_bomba" : null;
            if (air != null)
            {
                BlenderModel.Load(air).AddTo(kit);
                return kit;
            }
            if (id != Vehicle.canItem && id != Vehicle.kitItem) return null;
            BlenderModel.Load(id == Vehicle.canItem ? "VEIC/galao" : "VEIC/kit").AddTo(kit);
            return kit;
        }
    }
}
