using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class ArtifactPanelContent : MonoBehaviour
{
    [SerializeField] private ScrollRect ScrollRect;
    public ItemTypeTabGroup itemTypeTabGroup { get; private set; }
    private Dictionary<ItemTypeSO, Transform> tabPanelDic = new();
    public event Action<IData> OnItemQualitySelect;
    private Dictionary<IData, ItemQuality> itemQualityDictionary = new();
    private Inventory inventory;

    private void Awake()
    {
        InitItemTypeTabGroup();
        InventoryManager.OnInventoryChanged += InventoryManager_OnInventoryChanged;
    }

    private void InitItemTypeTabGroup()
    {
        if (itemTypeTabGroup != null)
            return;

        itemTypeTabGroup = GetComponentInChildren<ItemTypeTabGroup>();
        itemTypeTabGroup.OnItemTypeTabOptionSelect += ItemTypeTabGroup_OnItemTypeTabOptionSelect;
    }

    private void ItemTypeTabGroup_OnItemTypeTabOptionSelect(ItemTypeTabOption ItemTypeTabOption)
    {
        ScrollRect.content = ItemTypeTabOption.GetPanel();
    }

    private void Start()
    {
        InitTabPanelDic();
        Init();
    }

    private void InitTabPanelDic()
    {
        ItemTypeTabOption[] itemTypeTabOptions = GetComponentsInChildren<ItemTypeTabOption>(true);

        foreach(var itemTypeTabOption in itemTypeTabOptions)
        {
            ItemTypeSO ItemTypeSO = itemTypeTabOption.ItemTypeSO;

            if (GetPanel(ItemTypeSO) != null)
                continue;

            tabPanelDic.Add(ItemTypeSO, itemTypeTabOption.GetPanel());
        }
    }

    private Transform GetPanel(ItemTypeSO ItemTypeSO)
    {
        if (tabPanelDic.TryGetValue(ItemTypeSO, out Transform transform))
            return transform;

        return null;
    }

    private void Init()
    {
        if (InventoryManager.instance == null)
        {
            Debug.Log("Inventory Manager not Found!");
            return;
        }

        InventoryManager_OnInventoryChanged(InventoryManager.instance.inventory);
    }


    private void InventoryManager_OnInventoryChanged(Inventory Inventory)
    {
        if (inventory == Inventory)
            return;

        if (inventory != null)
        {
            Inventory.OnItemAdd -= Inventory_OnItemAdd;
            Inventory.OnItemRemove -= Inventory_OnItemRemove;
        }

        inventory = Inventory;

        inventory.OnItemAdd += Inventory_OnItemAdd;
        inventory.OnItemRemove += Inventory_OnItemRemove;
        UpdateVisual();
    }

    private void Inventory_OnItemRemove(Item Item)
    {
        if (itemQualityDictionary.TryGetValue(Item, out ItemQuality itemQuality))
        {
            Destroy(itemQuality.gameObject);
            itemQualityDictionary.Remove(Item);
        }
    }

    private void Inventory_OnItemAdd(Item Item)
    {
        Transform Panel = GetPanel(Item.GetTypeSO());

        if (Panel == null)
            return;

        ItemQuality itemQuality = AssetManager.instance.ItemAssetManagerSO.CreateItemQualityObject(Item, Panel.transform);
        itemQuality.OnItemQualitySelect += OnSelectedItemQuality;
        itemQualityDictionary.Add(Item, itemQuality);
    }

    private void OnSelectedItemQuality(IData IData)
    {
        OnItemQualitySelect?.Invoke(IData);
    }

    private void UpdateVisual()
    {
        if (itemQualityDictionary == null)
            return;

        for (int i = itemQualityDictionary.Count - 1; i >= 0; i--)
        {
            Inventory_OnItemRemove(itemQualityDictionary.ElementAt(i).Key as Item);
        }

        itemQualityDictionary.Clear();

        foreach (var item in inventory.itemList)
        {
            Inventory_OnItemAdd(item);
        }
    }

    private void OnDestroy()
    {
        if (itemTypeTabGroup != null)
        {
            itemTypeTabGroup.OnItemTypeTabOptionSelect -= ItemTypeTabGroup_OnItemTypeTabOptionSelect;
        }

        InventoryManager.OnInventoryChanged -= InventoryManager_OnInventoryChanged;

        if (inventory != null)
        {
            inventory.OnItemAdd -= Inventory_OnItemAdd;
            inventory.OnItemRemove -= Inventory_OnItemRemove;
        }
    }
}
