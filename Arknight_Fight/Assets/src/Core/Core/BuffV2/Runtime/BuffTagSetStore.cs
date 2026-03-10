using System.Collections.Generic;

namespace Core.Core.BuffV2.Runtime
{
    public interface IBuffTagSetStore
    {
        int CreateTagSet();
        bool HasTag(int tagSetId, int tagId);
        void AddTag(int tagSetId, int tagId);
        void RemoveTag(int tagSetId, int tagId);
        void Clear(int tagSetId);
    }

    public sealed class BuffTagSetStore : IBuffTagSetStore
    {
        private readonly List<HashSet<int>> tagSets = new List<HashSet<int>>(64);

        public int CreateTagSet()
        {
            tagSets.Add(new HashSet<int>());
            return tagSets.Count;
        }

        public bool HasTag(int tagSetId, int tagId)
        {
            return TryGetTagSet(tagSetId, out HashSet<int> tagSet) && tagSet.Contains(tagId);
        }

        public void AddTag(int tagSetId, int tagId)
        {
            if (TryGetTagSet(tagSetId, out HashSet<int> tagSet))
            {
                tagSet.Add(tagId);
            }
        }

        public void RemoveTag(int tagSetId, int tagId)
        {
            if (TryGetTagSet(tagSetId, out HashSet<int> tagSet))
            {
                tagSet.Remove(tagId);
            }
        }

        public void Clear(int tagSetId)
        {
            if (TryGetTagSet(tagSetId, out HashSet<int> tagSet))
            {
                tagSet.Clear();
            }
        }

        private bool TryGetTagSet(int tagSetId, out HashSet<int> tagSet)
        {
            int index = tagSetId - 1;
            if (index >= 0 && index < tagSets.Count)
            {
                tagSet = tagSets[index];
                return true;
            }

            tagSet = null;
            return false;
        }
    }
}
