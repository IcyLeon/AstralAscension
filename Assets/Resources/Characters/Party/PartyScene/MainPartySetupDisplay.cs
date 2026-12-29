using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainPartySetupDisplay : MonoBehaviour
{
    private PartySetupManager mainPartySetupManagerData;
    private int currentPartyIdx;

    private void Awake()
    {
        currentPartyIdx = 0;
    }

    // Start is called before the first frame update
    private void Start()
    {
        SubscribeEvents();
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }
    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void PartySystem_OnMainDataChanged()
    {
        UpdateMainData();
    }

    private void SubscribeEvents()
    {
        PartySystem.OnMainDataChanged += PartySystem_OnMainDataChanged;
        UpdateMainData();
    }
    private void UnsubscribeEvents()
    {
        PartySystem.OnMainDataChanged -= PartySystem_OnMainDataChanged;
    }

    private void UpdateMainData()
    {
        mainPartySetupManagerData = PartySystem.instance.mainPartySetupManagerData;
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }
}
