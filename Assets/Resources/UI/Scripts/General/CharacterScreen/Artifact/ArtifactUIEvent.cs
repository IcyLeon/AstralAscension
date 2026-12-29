using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ArtifactUIEvent
{
    public static event Action<Artifact> OnArtifactSelect;
    public static void Select(Artifact Artifact)
    {
        OnArtifactSelect?.Invoke(Artifact);
    }
}
