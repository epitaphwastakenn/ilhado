namespace Ilhado
{
    public abstract partial class BossBase
    {
        public void ServerRenameFighter(string old, string next)
        {
            if (!IsServer || !damageByName.TryGetValue(old, out float dealt)) return;
            damageByName.Remove(old);
            damageByName.TryGetValue(next, out float total);
            damageByName[next] = total + dealt;
            if (lastAttackerName == old) lastAttackerName = next;
        }
    }
}
