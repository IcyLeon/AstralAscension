using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PartySetupManager;

[DisallowMultipleComponent]
public class PartyMembersUIManager : MonoBehaviour
{
    private ObjectPool<PartyMemberContent> objectPool;
    [SerializeField] private GameObject PartyInfoPrefab;
    private PartySetup currentPartySetup;
    private Dictionary<PartyMember, PartyMemberContent> partyMemberContentDictionary = new();

    //Start is called before the first frame update
    private void Awake()
    {
        objectPool = new ObjectPool<PartyMemberContent>(PartyInfoPrefab, transform, 5);
        objectPool.CallbackPoolObject((p, i) => p.SetIndexKeyText(i + 1));
    }

    private void OnEnable()
    {
        PartySystem.OnActivePartyChanged += PartySystem_OnActivePartyChanged;
    }

    private void OnDisable()
    {
        PartySystem.OnActivePartyChanged -= PartySystem_OnActivePartyChanged;
    }

    private void PartySystem_OnActivePartyChanged()
    {
        currentPartySetup = PartySystem.instance.activePartySetup;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (currentPartySetup == null)
            return;

        partyMemberContentDictionary.Clear();
        objectPool.ResetAll();

        foreach (var partySlot in currentPartySetup.GetKnownPartySlots())
        {
            PartyMemberContent partyMemberPoolObject = objectPool.GetPooledObject();

            if (partyMemberPoolObject == null)
                continue;

            partyMemberPoolObject.SetCharacterDataStat(partySlot.partyMember.characterDataStat);

            if (!partyMemberContentDictionary.TryGetValue(partySlot.partyMember, out PartyMemberContent partyMemberContent))
            {
                partyMemberContentDictionary.Add(partySlot.partyMember, partyMemberPoolObject);
            }
        }
    }
}
