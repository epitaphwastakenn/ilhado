namespace Ilhado
{
    public partial class InventoryModel
    {
        public bool TrySetExtra(ItemLocation location, uint extra)
        {
            if (location.kind == LocationKind.Equipment)
            {
                if (location.index >= equipmentCount || equipment[location.index].isEmpty) return false;
                equipment[location.index].extra = extra;
                ownVersion++;
                ownStructureVersion++;
                return true;
            }
            Grid grid = GridFor(location, null);
            return grid != null && grid.SetExtra(location.x, location.y, extra);
        }
    }
}
