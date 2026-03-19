using UnityEngine;
using UnityEngine.Video;

public class VideoCameraFadeIn : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public float fadeDuration = 2f;

    private float fadeTimer = 0f;
    private bool fadingIn = false;

    void Start()
    {
        videoPlayer.targetCameraAlpha = 0f;
        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += OnVideoPrepared;
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        videoPlayer.Play();
        fadingIn = true;
    }

    void Update()
    {
        if (fadingIn && fadeTimer < fadeDuration)
        {
            fadeTimer += Time.deltaTime;
            float alpha = Mathf.Clamp01(fadeTimer / fadeDuration);
            videoPlayer.targetCameraAlpha = alpha;
        }
    }
}
