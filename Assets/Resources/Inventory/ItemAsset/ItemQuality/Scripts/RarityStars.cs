using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class RarityStars : MonoBehaviour
{
    private ObjectPool<MonoBehaviour> starPool;
    private ItemQuality itemQuality;

    private void Awake()
    {
        itemQuality = GetComponentInParent<ItemQuality>();
    }

    private void Start()
    {
        SpawnStars();
    }

    private void SpawnStars()
    {
        if (starPool != null)
            return;

        starPool = new ObjectPool<MonoBehaviour>(AssetManager.instance.ItemAssetManagerSO.StarPrefab, transform, (int)itemQuality.itemQualityDisplayData.iData.GetRaritySO().Rarity, true);
    }

}
