using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static AssetManager;

public class BaseItemContent : MonoBehaviour
{
    private ObjectPool<MonoBehaviour> starPool;
    public event Action OnItemContentDisplayChanged;

    [Header("Base Item Information")]
    [SerializeField] private TextMeshProUGUI ItemNameTxt;
    [SerializeField] private TextMeshProUGUI ItemTypeTxt;
    [SerializeField] private TextMeshProUGUI ItemDescTxt;
    [SerializeField] private Image ItemImage;
    [SerializeField] private Transform StarContainerTransform;

    public IData iData { get; private set; }
    public event Action OnIDataChanged;


    private void Start()
    {
        InitStarPool();
    }


    private void UpdateIItemVisual()
    {
        if (iData == null)
            return;

        UpdateStars();

        ItemNameTxt.text = iData.GetName();
        ItemTypeTxt.text = iData.GetTypeSO().ItemType;
        ItemDescTxt.text = iData.GetDescription();

        if (ItemImage)
            ItemImage.sprite = iData.GetIcon();

        OnItemContentDisplayChanged?.Invoke();
    }

    private void InitStarPool()
    {
        if (starPool != null || StarContainerTransform == null)
            return;

        starPool = new ObjectPool<MonoBehaviour>(AssetManager.instance.ItemAssetManagerSO.StarPrefab, StarContainerTransform, 5);
    }

    private void UpdateStars()
    {
        if (StarContainerTransform == null)
            return;

        InitStarPool();
        starPool.ResetAll();

        for (int i = 0; i < (int)iData.GetRaritySO().Rarity; i++)
        {
            starPool.GetPooledObject();
        }
    }
    public void SetIItem(IData IData)
    {
        if (iData == IData)
            return;

        iData = IData;
        UpdateIItemVisual();
        OnIDataChanged?.Invoke();
    }
}
