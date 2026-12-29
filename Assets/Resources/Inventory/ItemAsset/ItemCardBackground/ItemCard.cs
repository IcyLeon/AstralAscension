using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static AssetManager;

public class ItemCard : MonoBehaviour
{
    [SerializeField] private BaseItemContent BaseItemContent;
    [SerializeField] private Image CardImage;

    public void SetIItem(IData iData)
    {
        gameObject.SetActive(iData != null);

        if (iData == null)
            return;

        ItemRaritySO itemRaritySO = iData.GetRaritySO();

        CardImage.sprite = itemRaritySO.ItemCardBackground;
        BaseItemContent.SetIItem(iData);
    }
}
