using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Prac.ItemList
{
    public class ItemListSceneController : MonoBehaviour
    {
        [SerializeField] private ItemListNode nodePrefab;
        [SerializeField] private Transform listParent;
        [SerializeField] private ItemMasterTable itemMasterTable;
        [SerializeField] private Button moveSceneButton;

        private void Start()
        {
            if (itemMasterTable != null && nodePrefab != null)
            {
                GenerateItemNodes();
            }
            if (moveSceneButton != null)
            {
                moveSceneButton.onClick.AddListener(MoveScene);
            }
        }

        private void GenerateItemNodes()
        {
            foreach (KeyValuePair<uint, int> kvp in PossessionItemManager.Instance.PossessionItems)
            {
                ItemMaster itemMaster = itemMasterTable.GetById(kvp.Key);
                if (itemMaster == null) continue;
                ItemListNode node = Instantiate(nodePrefab, listParent);
                node.Initialize(itemMaster, kvp.Value);
            }
        }

        private void MoveScene()
        {
            SceneManager.LoadScene("ItemShop");
        }
    }
}