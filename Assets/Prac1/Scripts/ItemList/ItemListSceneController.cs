using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Prac1.ItemList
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
            ItemMaster[] itemMasters = itemMasterTable.GetAll();
            foreach (ItemMaster itemMaster in itemMasters)
            {
                ItemListNode node = Instantiate(nodePrefab, listParent);
                node.Initialize(itemMaster);
            }
        }

        private void MoveScene()
        {
            SceneManager.LoadScene("ItemShop");
        }
    }
}