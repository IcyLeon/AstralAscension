using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelUI : MonoBehaviour
{
    public event Action OnClose;
    public event Action OnOpen;
    public void Close()
    {
        ClosePanel();
        OnClose?.Invoke();
    }

    public void Open()
    {
        OpenPanel();
        OnOpen?.Invoke();
    }

    protected internal virtual void OpenPanel()
    {

    }
    protected internal virtual void ClosePanel()
    {

    }
}
