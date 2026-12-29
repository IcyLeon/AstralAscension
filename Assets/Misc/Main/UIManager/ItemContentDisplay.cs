using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static AssetManager;

[RequireComponent(typeof(BaseItemContent))]
public class ItemContentDisplay : MonoBehaviour
{
    public event Action OnItemContentDisplayChanged;

    private BaseItemContent BaseItemContent;

    [Header("Upgradable Item Information")]
    [SerializeField] private GameObject UpgradableContent;
    [SerializeField] private LockItem LockItem;
    [SerializeField] private TextMeshProUGUI LevelTxt;
    public UpgradableItems upgradableItem { get; private set; }

    private ItemContentInformation[] ItemContentInformations;

    private void Awake()
    {
        BaseItemContent = GetComponent<BaseItemContent>();
    }

    private void OnEnable()
    {
        BaseItemContent.OnIDataChanged += BaseItemContent_OnIDataChanged;
        UpdateIDataChanged();
    }

    private void OnDisable()
    {
        BaseItemContent.OnIDataChanged -= BaseItemContent_OnIDataChanged;
    }

    private void UpdateIDataChanged()
    {
        BaseItemContent_OnIDataChanged();
    }

    private void BaseItemContent_OnIDataChanged()
    {
        if (upgradableItem == BaseItemContent.iData)
            return;

        Init();
        UnsubscribeItemEvent();
        upgradableItem = BaseItemContent.iData as UpgradableItems;
        UpdateIItemVisual();
        UpdateSubInformationVisuals();

        SubscribeItemEvent();
    }

    private void Start()
    {
        Init();
    }

    private void Init()
    {
        if (ItemContentInformations != null)
            return;

        ItemContentInformations = GetComponentsInChildren<ItemContentInformation>(true);
    }

    // Update is called once per frame
    private void UpdateSubInformationVisuals()
    {
        if (upgradableItem == null)
            return;

        foreach (var ItemContentInformation in ItemContentInformations)
        {
            ItemContentInformation.UpdateItemContentInformation(upgradableItem);
        }
    }


    private void UpdateIItemVisual()
    {
        UpgradableContent.SetActive(upgradableItem != null);

        if (upgradableItem == null)
            return;

        LockItem.SetIItem(upgradableItem);

        OnItemContentDisplayChanged?.Invoke();
    }

    private void UpdateUpgradableItemsVisual()
    {
        LevelTxt.text = "+" + upgradableItem.level;
    }

    private void UnsubscribeItemEvent()
    {
        if (upgradableItem == null)
            return;

        upgradableItem.OnIEntityChanged -= IEntity_OnIEntityChanged;
        upgradableItem.OnIEntityChanged -= UpgradableItem_OnIEntityChanged;
    }

    private void SubscribeItemEvent()
    {
        if (upgradableItem == null)
            return;

        upgradableItem.OnIEntityChanged += IEntity_OnIEntityChanged;
        upgradableItem.OnIEntityChanged += UpgradableItem_OnIEntityChanged;

        UpdateUpgradableItemsVisual();
    }

    private void UpgradableItem_OnIEntityChanged(IEntity e)
    {
        UpdateUpgradableItemsVisual();
    }

    private void IEntity_OnIEntityChanged(IEntity e)
    {
        UpdateSubInformationVisuals();
    }

    private void OnDestroy()
    {
        UnsubscribeItemEvent();
    }
}
