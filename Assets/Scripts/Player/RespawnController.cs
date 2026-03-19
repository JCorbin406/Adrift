using System.Collections;
using UnityEngine;


[RequireComponent(typeof(PlayerSceneSpawn))]
[DisallowMultipleComponent]
public class RespawnController : MonoBehaviour
{

    [Header("Prefabs & UI")]
    [SerializeField] private GameObject deathMenuPrefab;   // Respawn menu prefab
    [SerializeField] private CanvasGroup fade;             // BlackFade CanvasGroup
    [SerializeField] private CursorLocker cursor;         

    [Header("Settings")]
    [SerializeField] private float fallY = -50f;           // kill height
    [SerializeField] private float respawnFadeDuration = 4f;

  
    private PlayerManager pm;
    private bool isDead;


    private void Awake()   => pm = GetComponent<PlayerManager>();

    private void Update()
    {
   //die
        if (Input.GetKeyDown(KeyCode.K))
            pm.PlayerTakeDamage(pm.maxHealth);

       
        if (!isDead && transform.position.y < fallY)
            Die();
    }


    public void Die()
    {
        if (isDead) return;
        isDead = true;

        ShowMenu();
        pm.FreezeMovement(true);
    }

    private void ShowMenu()
    {
        Time.timeScale = 0f;           // pause game
        if (cursor)
        {
            cursor.UnlockCursor();     //  helper
            cursor.uiIsOpen = true;    
        }

        var menu = Instantiate(deathMenuPrefab)
                   .GetComponentInChildren<GameOverMenu>(true);

        if (menu != null) menu.Init(this);
        else Debug.LogError("DeathMenu prefab lacks GameOverMenu component");
    }


    public void Respawn()
    {
      
        if (fade) fade.alpha = 1f;
        Time.timeScale = 1f;           // resume game
        if (cursor) cursor.uiIsOpen = false;   

      
        var cp = GameObject.Find(PlayerSpawnManager.spawnPoint);
        if (cp)
            transform.SetPositionAndRotation(cp.transform.position,
                                             cp.transform.rotation);
        else
            transform.position = Vector3.zero;

        //restore health and stuff
        pm.RestoreFullHealth();
        pm.FreezeMovement(false);

       
        StartCoroutine(FadeBlack(0f, respawnFadeDuration));
        isDead = false;
    }

    private IEnumerator FadeBlack(float targetAlpha, float duration)
    {
        if (!fade) yield break;

        float start = fade.alpha;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            float k = t / duration;                // 0→1
            k = k * k * (3f - 2f * k);             // SmoothStep
            fade.alpha = Mathf.Lerp(start, targetAlpha, k);
            yield return null;
        }
        fade.alpha = targetAlpha;
    }
}