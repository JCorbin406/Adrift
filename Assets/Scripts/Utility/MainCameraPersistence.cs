using UnityEngine;

public class MainCameraPersistence : MonoBehaviour
{
    private static MainCameraPersistence instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // Ensure the camera has the "MainCamera" tag
            Camera cam = GetComponent<Camera>();
            if (cam != null && cam.tag != "MainCamera")
            {
                cam.tag = "MainCamera";
            }
        }
        else
        {
            Destroy(gameObject); // Prevent duplicates
        }
    }
}
