using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Settings")]
    private float _globalVolume = 1f;
    public float difficulty = 0.5f; // 0 = Easy, 1 = Hard
    public float vertSens = 0.5f;
    public float horizSens = 0.5f;
    public bool godMode = false;

    [Header("Game Progress")]
    public bool zone1Complete = false;
    public bool zone2Complete = false;
    public bool zone3Complete = false;
    public bool zone4Complete = false;
    public bool zone5Complete = false;
    public bool zone6Complete = false;
    public bool gameComplete = false;

    public float GlobalVolume
    {
        get => _globalVolume;
        set
        {
            _globalVolume = value;
            AudioListener.volume = _globalVolume;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Apply volume on scene load
        AudioListener.volume = _globalVolume;

        //Debug.Log("GameManager difficult is: " + difficulty);

        QualitySettings.vSyncCount = 0;               // Disable VSync
        Application.targetFrameRate = 60;             // Cap FPS to 60
        

    }

    public void LateUpdate()
    {
        CheckGameCompletion();
    }
    public void CheckGameCompletion()
    {
        if (zone1Complete && zone2Complete && zone3Complete &&
            zone4Complete && zone5Complete && zone6Complete)
        {
            gameComplete = true;
            Debug.Log("All zones complete! Game is complete.");
        }
    }

    public void assignCompletion(bool[] saveProg)
    {
        zone1Complete = saveProg[0];
        zone2Complete = saveProg[1];
        zone3Complete = saveProg[2];
        zone4Complete = saveProg[3];
        zone5Complete = saveProg[4];
        zone6Complete = saveProg[5];
    }
    public bool[] reportCompletion()
    {
        bool[] temp = { zone1Complete, zone2Complete, zone3Complete, zone4Complete, zone5Complete, zone6Complete };
        return temp;
    }

}
