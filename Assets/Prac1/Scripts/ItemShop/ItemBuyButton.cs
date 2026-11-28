using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Prac1.ItemShop
{
    public class ItemBuyButton : MonoBehaviour
    {
        [SerializeField] private Button buyButton;
        [SerializeField] private TextMeshProUGUI nameText;
        private ItemMaster itemMaster;

        public void Initialize(ItemMaster itemMaster)
        {
            this.itemMaster = itemMaster;
            nameText.SetText(itemMaster.ItemName);

            buyButton.onClick.AddListener(OnClickButton);
        }

        private void OnClickButton()
        {
            if (itemMaster == null) return;
            PossessionItemManager.Instance.AddItem(itemMaster.ItemId);
        }
    }
}