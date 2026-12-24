using UnityEngine;

namespace Ilhado
{
    public partial class BuildingSystem
    {
        int missingMetal;
        string missingMetalText;

        public static int LevelFor(BuildPiece piece, int saved) => piece != null && StructurePiece.HasLevels(piece.kind, piece.tier) ? Mathf.Clamp(saved, 0, StructurePiece.maxLevel) : 0;

        public static float StartHealth(BuildPiece piece, StructureSave state, bool fresh)
        {
            float full = piece.maxHealth * StructurePiece.LevelScale(LevelFor(piece, state.level));
            if (state.health <= 0f) return full;
            if (fresh) return Mathf.Min(state.health, full);
            float before = state.healthMax > 0f ? state.healthMax : LegacyMaxHealth(piece);
            return Mathf.Max(1f, full * Mathf.Clamp01(state.health / before));
        }

        public static float LegacyMaxHealth(BuildPiece piece)
        {
            switch (piece.id)
            {
                case "caixa_madeira": return 300f;
                case "caixa_metal": return 1200f;
                case "armario_madeira": return 200f;
                case "armario_metal": return 600f;
                case "cofre_metal": return 3200f;
                case "cofre_reforcado": return 7800f;
                case "cama": return 200f;
                case "bandeira": return 600f;
                case "fogueira": return 150f;
                case "bancada": return 300f;
                case "bancada_armas": return 400f;
                case "bigorna": return 800f;
            }
            if (piece.kind == PieceKind.Door) return piece.tier == BuildTier.Metal ? 1600f : piece.tier == BuildTier.Stone ? 700f : 300f;
            if (piece.kind == PieceKind.Placeable) return Mathf.Max(1f, piece.maxHealth);
            return piece.tier == BuildTier.Metal ? 2500f : piece.tier == BuildTier.Stone ? 900f : 400f;
        }

        public bool CanUpgrade(StructurePiece piece, PlayerAgent player, out string reason)
        {
            reason = null;
            if (piece == null || !piece.isAlive || player == null || !player.isAlive) reason = "Nada para melhorar";
            else if (!piece.hasLevels) reason = "Só construções de metal sobem de nível";
            else if (piece.level.Value >= StructurePiece.maxLevel) reason = "Já está no nível máximo";
            else if (!IsAlly(piece, player)) reason = "Essa construção não é sua";
            else if (DistanceToBox(player.eyePosition, piece.transform.position, piece.transform.rotation, piece.boundsCenter, piece.boundsSize) > buildRange + (Game.isServer ? serverRangeTolerance : 0f)) reason = "Muito longe";
            else if ((Game.isServer ? piece.secondsSinceDamage : piece.secondsSinceHit) < piece.repairDelay) reason = "Sob ataque! Espere alguns segundos";
            else
            {
                int price = BuildText.UpgradeCost(piece.kind, piece.level.Value, piece.slanted);
                int have = CountMaterial(player, piece.tier);
                if (have < price) reason = MissingMetal(price - have);
            }
            return reason == null;
        }

        public bool ServerUpgrade(StructurePiece piece, PlayerAgent player, out string reason)
        {
            reason = null;
            if (!Game.isServer) return false;
            WeaponDefinition held = player != null && player.weapon != null ? player.weapon.heldWeapon : null;
            if (held == null || !held.repairsStructures)
            {
                reason = "Segure o martelo para melhorar";
                return false;
            }
            if (!CanUpgrade(piece, player, out reason)) return false;
            ushort material = Game.items.IndexOf(BuildText.MaterialId(piece.tier));
            if (!player.inventory.ServerConsume(material, BuildText.UpgradeCost(piece.kind, piece.level.Value, piece.slanted)))
            {
                reason = "Sem metal suficiente";
                return false;
            }
            piece.ServerSetLevel(piece.level.Value + 1);
            piece.ServerPlayUpgraded();
            return true;
        }

        string MissingMetal(int amount)
        {
            if (amount == missingMetal && missingMetalText != null) return missingMetalText;
            missingMetal = amount;
            missingMetalText = "Faltam " + amount + " de metal";
            return missingMetalText;
        }

        public static int CountMaterial(PlayerAgent player, BuildTier tier)
        {
            InventoryModel model = player != null && player.inventory != null ? player.inventory.model : null;
            ushort material = Game.items != null ? Game.items.IndexOf(BuildText.MaterialId(tier)) : (ushort)0;
            return model != null && material != 0 ? model.Count(material) : 0;
        }

        static void RefundLevels(StructurePiece piece, PlayerAgent player, float fraction)
        {
            int spent = 0;
            for (int i = 0; i < piece.level.Value; i++) spent += BuildText.UpgradeCost(piece.kind, i, piece.slanted);
            int amount = Mathf.FloorToInt(spent * Mathf.Clamp01(fraction));
            if (amount > 0) ResourceSystem.Give(player, BuildText.MaterialId(piece.tier), amount);
        }
    }
}
