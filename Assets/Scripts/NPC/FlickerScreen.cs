using UnityEngine;

public class FlickerScreen : MonoBehaviour
{
    public AudioClip pickupSound;
    public Color flickerColor = Color.green;
    public float flickerSpeed = 5f;
    public bool isFlickering = true;

    private Renderer rend;
    private MaterialPropertyBlock propBlock;

    private void Start()
    {
        rend = GetComponent<Renderer>();
        propBlock = new MaterialPropertyBlock();
        rend.GetPropertyBlock(propBlock);
        propBlock.SetColor("_EmissionColor", Color.black); // start with no emission
        rend.SetPropertyBlock(propBlock);
    }

    private void Update()
    {
        if (isFlickering)
        {
            float emission = Mathf.PingPong(Time.time * flickerSpeed, 1f);
            Color finalColor = flickerColor * emission;

            rend.GetPropertyBlock(propBlock);
            propBlock.SetColor("_EmissionColor", finalColor);
            rend.SetPropertyBlock(propBlock);
        }
    }

    public void StabilizeScreen()
    {
        isFlickering = false;
        if (pickupSound)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        }
        rend.GetPropertyBlock(propBlock);
        propBlock.SetColor("_EmissionColor", Color.white * 2f);
        rend.SetPropertyBlock(propBlock);
    }
}