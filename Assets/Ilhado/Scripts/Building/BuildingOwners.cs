namespace Ilhado
{
    public partial class BuildingSystem
    {
        public void ServerRenameOwner(string old, string next)
        {
            if (!Game.isServer || string.IsNullOrEmpty(old) || string.IsNullOrEmpty(next) || old == next) return;
            bool hasBed = !SameName(old, next) && FindBed(next).HasValue;
            for (int i = 0; i < pieces.Count; i++)
            {
                StructurePiece piece = pieces[i];
                if (piece == null || !piece.IsSpawned) continue;
                if (SameName(piece.ownerDisplayName, old)) piece.ownerName.Value = ToFixed32(next);
                if (piece.bed != null && SameName(piece.bed.assignedName, old)) piece.bed.ServerSetAssigned(hasBed ? string.Empty : next);
                if (piece.door != null) piece.door.ServerRenameUser(old, next);
            }
        }
    }

    public partial class Door
    {
        public void ServerRenameUser(string old, string next)
        {
            if (!IsServer) return;
            if (BuildingSystem.SameName(lockOwnerText, old))
            {
                lockOwner.Value = BuildingSystem.ToFixed32(next);
                lockOwnerText = next;
            }
            for (int i = 0; i < lockUsers.Count; i++)
            {
                if (BuildingSystem.SameName(lockUsers[i].ToString(), old)) lockUsers[i] = BuildingSystem.ToFixed32(next);
            }
        }
    }
}
