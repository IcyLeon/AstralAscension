using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CharacterDisplayScreen
{
    public class MainManager : MonoBehaviour
    {
        private void OnDestroy()
        {
            CharacterScreenMiscEvent.Unload();
        }
    }
}