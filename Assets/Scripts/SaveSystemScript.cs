using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;
using System.IO;

public class SaveSystemScript : MonoBehaviour
{
    //[System.Serializable]
    public GameObject player;
    private PlayerDataFile saveDat;
    public Button File1;
    public Button File2;
    public Button File3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        saveDat = new PlayerDataFile();
        saveDat.setPlayerRef(player);
        if (File.Exists(Application.persistentDataPath + "/PlayerData.json"))
        {
            File1.enabled = true;
            File1.interactable = true;
        }
        else { File1.interactable = false; }
        if (File.Exists(Application.persistentDataPath + "/PlayerData2.json"))
        {
            File2.enabled = true;
            File2.interactable = true;
        }
        else { File2.interactable = false; }
        if (File.Exists(Application.persistentDataPath + "/PlayerData3.json"))
        {
            File3.enabled = true;
            File3.interactable = true;
        }
        else { File3.interactable = false; }
        if (player == null)
        {
            player = GameObject.Find("Astra");
        }
    }
    void Update()
    {

        /*if (Input.GetKeyDown(KeyCode.E))
        {
            SaveToJson();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            LoadFromJson();
        }*/
    }

    // Update is called once per frame
    public void SaveToJson()
    {
        saveDat.getValues();
        string playerData = JsonUtility.ToJson(saveDat);
        string filePath = Application.persistentDataPath + "/PlayerData.json";
        Debug.Log(filePath);
        System.IO.File.WriteAllText(filePath, playerData);
        File1.enabled = true;
        File1.interactable = true;
        Debug.Log("Saved!/n");
    }

    public void LoadFromJson()
    {
        string filePath = Application.persistentDataPath + "/PlayerData.json";
        Debug.Log(filePath);
        string playerData = System.IO.File.ReadAllText(filePath);
        saveDat = JsonUtility.FromJson<PlayerDataFile>(playerData);
        saveDat.setValues();
        Debug.Log("Loaded!/n");
    }
    public void SaveToJson2()
    {
        saveDat.getValues();
        string playerData = JsonUtility.ToJson(saveDat);
        string filePath = Application.persistentDataPath + "/PlayerData2.json";
        Debug.Log(filePath);
        System.IO.File.WriteAllText(filePath, playerData);
        File2.enabled = true;
        File2.interactable = true;
        Debug.Log("Saved 2!/n");
    }

    public void LoadFromJson2()
    {
        string filePath = Application.persistentDataPath + "/PlayerData2.json";
        Debug.Log(filePath);
        string playerData = System.IO.File.ReadAllText(filePath);
        saveDat = JsonUtility.FromJson<PlayerDataFile>(playerData);
        saveDat.setValues();
        Debug.Log("Loaded 2!/n");
    }
    public void SaveToJson3()
    {
        saveDat.getValues();
        string playerData = JsonUtility.ToJson(saveDat);
        string filePath = Application.persistentDataPath + "/PlayerData3.json";
        Debug.Log(filePath);
        System.IO.File.WriteAllText(filePath, playerData);
        File3.enabled = true;
        File3.interactable = true;
        Debug.Log("Saved!/n");
    }

    public void LoadFromJson3()
    {
        string filePath = Application.persistentDataPath + "/PlayerData3.json";
        Debug.Log(filePath);
        string playerData = System.IO.File.ReadAllText(filePath);
        saveDat = JsonUtility.FromJson<PlayerDataFile>(playerData);
        saveDat.setValues();
        Debug.Log("Loaded 3!/n");
    }
    public class PlayerDataFile
    {
        public GameObject playerRef;
        public Vector3 playerPos;
        public Quaternion playerRot;
        public string sceneName;
        public bool zone1Complete = false;
        public bool zone2Complete = false;
        public bool zone3Complete = false;
        public bool zone4Complete = false;
        public bool zone5Complete = false;
        public bool zone6Complete = false;
        public GameObject GM;
        //add in any other variables
        public void setPlayerRef(GameObject player)
        {
            playerRef = player;
        }
        public void getValues()
        {
            playerPos = playerRef.transform.position;
            playerRot = playerRef.transform.rotation;
            sceneName = SceneManager.GetActiveScene().name;
            assignCompletion(GameManager.Instance.reportCompletion());
        }
        public void setValues()
        {
            if (SceneManager.GetActiveScene().name != sceneName)
            {
                SceneManager.LoadSceneAsync(sceneName);
            }

            playerRef = GameObject.Find("Astra");
            playerRef.transform.position = playerPos;
            playerRef.transform.rotation = playerRot;
            GameManager.Instance.assignCompletion(compileProg());

        }
        public bool[] compileProg()
        {
            bool[] temp = { zone1Complete, zone2Complete, zone3Complete, zone4Complete, zone5Complete, zone6Complete };
            return temp;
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
    }
    public void endGame()
    {
        Application.Quit();
    }
}