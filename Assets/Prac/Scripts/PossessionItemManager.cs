using System.Collections.Generic;

namespace Prac
{
    public class PossessionItemManager
    {
        public static PossessionItemManager Instance { get; } = new PossessionItemManager();
        private PossessionItemManager() { }

        public IReadOnlyDictionary<uint, int> PossessionItems => possessionItems;
        private Dictionary<uint, int> possessionItems = new Dictionary<uint, int>();

        public void AddItem(uint id)
        {
            if (possessionItems.TryAdd(id, 1)) return;
            possessionItems[id]++;
        }

        public void Clear()
        {
            possessionItems.Clear();
        }
    }
}