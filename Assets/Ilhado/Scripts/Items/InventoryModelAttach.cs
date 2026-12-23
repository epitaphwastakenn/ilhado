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
            int index = grid != null ? grid.IndexAt(location.x, location.y) : -1;
            if (index < 0) return false;
            GridItem item = grid.items[index];
            item.stack.extra = extra;
            grid.items[index] = item;
            grid.Touch(true);
            return true;
        }
    }
}
