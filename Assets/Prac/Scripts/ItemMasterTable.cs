using System.Linq;
using UnityEngine;


namespace Prac
{
    [CreateAssetMenu(fileName = "ItemMasterTable", menuName = "Prac1/ItemMasterTable")]
    public class ItemMasterTable : ScriptableObject
    {
        [SerializeField] private ItemMaster[] masters;

        public ItemMaster[] GetAll() => masters;

        public ItemMaster GetById(uint id)
        {
            return masters.FirstOrDefault(master => master.ItemId == id);
        }
    }
}