using TMPro;
using UnityEngine;

namespace Prac1.ItemList
{
    public class ItemListNode : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private TextMeshProUGUI possessionNumText;
        private ItemMaster itemMaster;

        public void Initialize(ItemMaster itemMaster, int possessionNum = 0)
        {
            if (itemMaster == null) return;
            this.itemMaster = itemMaster;
            nameText.SetText(itemMaster.ItemName);
            descriptionText.SetText(itemMaster.Description);
            possessionNumText.SetText($"x {possessionNum}");
        }
    }
}