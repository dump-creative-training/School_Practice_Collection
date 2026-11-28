using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Prac1.ItemShop
{
    public class ItemShopSceneController : MonoBehaviour
    {
        [SerializeField] private ItemBuyButton buyButtonPrefab;
        [SerializeField] private Transform listParent;
        [SerializeField] private ItemMasterTable itemMasterTable;
        [SerializeField] private Button moveSceneButton;
        [SerializeField] private Button clearButton;

        private void Start()
        {
            if (itemMasterTable != null && buyButtonPrefab != null)
            {
                GenerateButtons();
            }
            if (moveSceneButton != null)
            {
                moveSceneButton.onClick.AddListener(MoveScene);
            }
            if (clearButton != null)
            {
                clearButton.onClick.AddListener(ClearItems);
            }
        }

        private void GenerateButtons()
        {
            ItemMaster[] itemMasters = itemMasterTable.GetAll();
            foreach (ItemMaster itemMaster in itemMasters)
            {
                ItemBuyButton buyButton = Instantiate(buyButtonPrefab, listParent);
                buyButton.Initialize(itemMaster);
            }
        }

        private void MoveScene()
        {
            SceneManager.LoadScene("ItemList");
        }

        private void ClearItems()
        {
            PossessionItemManager.Instance.Clear();
        }
    }
}