using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Billboard : MonoBehaviour
{
    //[SerializeField] private string CameraTag = "MainCamera";
    private Camera MainCamera;

    private void Awake()
    {
        SetGlobalScale(transform.localScale);
    }

    // Start is called before the first frame update
    private void Start()
    {
        CameraInit();
    }
    

    private void CameraInit()
    {
        MainCamera = Camera.main;

        Canvas canvas = GetComponent<Canvas>();
        if (canvas != null)
            canvas.worldCamera = MainCamera;
    }

    private void SetGlobalScale(Vector3 globalScale)
    {
        if (transform.parent == null)
        {
            transform.localScale = globalScale;
        }
        else
        {
            Vector3 parentGlobalScale = transform.parent.localScale;

            transform.localScale = new Vector3(
                globalScale.x / parentGlobalScale.x,
                globalScale.y / parentGlobalScale.y,
                globalScale.z / parentGlobalScale.z
            );
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (MainCamera != null)
            transform.rotation = MainCamera.transform.rotation;
    }
}
