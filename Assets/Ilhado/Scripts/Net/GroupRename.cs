namespace Ilhado
{
    public partial class GroupManager
    {
        public void ServerRenameMember(string old, string next)
        {
            if (!IsServer || string.IsNullOrEmpty(old) || string.IsNullOrEmpty(next) || old == next) return;
            int oldGroup = FindGroupOf(old);
            int nextGroup = NetText.SameName(old, next) ? 0 : FindGroupOf(next);
            foreach (GroupRecord record in groups.Values)
            {
                bool leads = NetText.SameName(record.leader, old);
                bool created = NetText.SameName(record.creator, old);
                if (leads && (nextGroup == 0 || nextGroup == record.id)) record.leader = next;
                if (created) record.creator = next;
                if (leads || created) Publish(record);
            }
            for (int i = 0; i < invites.Count; i++)
            {
                GroupInvite invite = invites[i];
                if (NetText.SameName(invite.target, old)) invite.target = next;
                if (NetText.SameName(invite.inviter, old)) invite.inviter = next;
                invites[i] = invite;
            }
            if (oldGroup != 0)
            {
                if (nextGroup != 0) Detach(old, oldGroup);
                else ReplaceMember(groups[oldGroup], old, next);
            }
            if (nextGroup != 0 && nextGroup != oldGroup) memberGroupChanged?.Invoke(next, nextGroup);
            changed?.Invoke();
        }

        void ReplaceMember(GroupRecord record, string old, string next)
        {
            int index = IndexOfMember(record, old);
            if (index >= 0) record.members[index] = next;
            for (int i = 0; i < roster.Count; i++)
            {
                GroupMember member = roster[i];
                if (member.groupId == record.id && NetText.SameName(member.name.ToString(), old)) roster[i] = new GroupMember { groupId = record.id, name = NetText.ToFixed32(next) };
            }
        }
    }
}
