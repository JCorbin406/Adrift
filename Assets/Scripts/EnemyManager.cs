using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static EnemyManager Instance { get; private set; }
    public DoorTrigger doorToLock;
    public List<GameObject> enemies = new List<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); //not sure if needed
    }

    public void UnregisterEnemy(GameObject enemy)
    {
        if (enemies.Contains(enemy))
        {
            enemies.Remove(enemy);
            checkIfAllEnemiesKilled();
        }
    }

    void checkIfAllEnemiesKilled()
    {
        if (enemies.Count == 0)
        {
            Debug.Log("All enemies have been cleared");
            //need to implement the door being active
            //doorCollider.isTrigger = true;
            doorToLock.setLock(true);
            doorToLock.remoteOpen();
        }
    }

}
