using UnityEngine;

public class CanvasPersistence : MonoBehaviour
{
    private static CanvasPersistence instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate canvas
        }
    }
}
