namespace Ilhado
{
    public class FarmSilo : StorageBox
    {
        public override string refusal => "O silo só guarda colheita, semente e comida de bicho.";

        public override bool Accepts(ItemDefinition item) => item != null && (item.category == ItemCategory.Food || FarmTrough.IsFodder(item) || CropBook.hay == item.id || item.id.StartsWith("semente") || item.id.EndsWith("semente") || CropBook.Find(item.id) != null);
    }
}
