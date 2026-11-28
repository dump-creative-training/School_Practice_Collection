using UnityEngine;


namespace Prac1
{
    [CreateAssetMenu(fileName = "ItemMasterTable", menuName = "Prac1/ItemMasterTable")]
    public class ItemMasterTable : ScriptableObject
    {
        [SerializeField] private ItemMaster[] masters;

        public ItemMaster[] GetAll() => masters;

        public ItemMaster GetById(uint id)
        {
            foreach (ItemMaster master in masters)
            {
                if (master.ItemId == id) return master;
            }
            return null;
        }
    }
}