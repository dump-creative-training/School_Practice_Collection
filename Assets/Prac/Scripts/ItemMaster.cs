using System;
using UnityEngine;

namespace Prac1
{
    [Serializable]
    public class ItemMaster
    {
        [SerializeField] private uint itemId;
        [SerializeField] private string itemName;
        [SerializeField] private string description;
        // NOTE: 実際にはアイテムに必要な情報はここに集約する

        public uint ItemId => itemId;
        public string ItemName => itemName;
        public string Description => description;
    }
}