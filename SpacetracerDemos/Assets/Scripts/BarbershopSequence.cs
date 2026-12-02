using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BarbershopSequence : MonoBehaviour
{
    [SerializeField] private AudioSource scissors;
    [SerializeField] private AudioClip scissorsClip;
    [SerializeField] private AudioClip buzzcutClip;
    [SerializeField] private float radius = 0.4f;
    [SerializeField] private float patternDuration = 6f;
    [SerializeField] private float fadeDuration = 1.5f;

    private Canvas fadeCanvas;
    private Image fader;
    private bool isPlaying;

    private void Awake()
    {
        GameObject canvasObject = new GameObject("BarbershopFadeCanvas", typeof(Canvas));
        canvasObject.transform.SetParent(transform, false);
        fadeCanvas = canvasObject.GetComponent<Canvas>();
        fadeCanvas.renderMode = XRPlatform.IsVR ? RenderMode.WorldSpace : RenderMode.ScreenSpaceOverlay;
        fadeCanvas.sortingOrder = -100;

        GameObject faderObject = new GameObject("Fader", typeof(RectTransform));
        faderObject.transform.SetParent(canvasObject.transform, false);
        fader = faderObject.AddComponent<Image>();
        fader.color = Color.clear;
        fader.raycastTarget = false;

        RectTransform rect = fader.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public void Play()
    {
        if(isPlaying) return;
        if(XRPlatform.IsVR)
        {
            Camera headCamera = Camera.main;
            RectTransform canvasRect = (RectTransform)fadeCanvas.transform;
            canvasRect.SetParent(headCamera.transform, false);
            canvasRect.localPosition = new Vector3(0f, 0f, headCamera.nearClipPlane + 0.05f);
            canvasRect.localRotation = Quaternion.identity;
            canvasRect.localScale = Vector3.one;
            canvasRect.sizeDelta = new Vector2(10f, 10f);
        }
        StartCoroutine(RunSequence());
    }

    private IEnumerator RunSequence()
    {
        isPlaying = true;
        Transform head = SpacetracerListener.Instance.transform;
        Quaternion facing = Quaternion.Euler(0f, head.eulerAngles.y, 0f);

        yield return Fade(0f, 1f);

        SetClip(scissorsClip);
        yield return MoveAround(head, facing, Circle);
        yield return MoveAround(head, facing, FrontToBack);

        SetClip(buzzcutClip);
        yield return MoveAround(head, facing, Circle);
        yield return MoveAround(head, facing, FrontToBack);

        scissors.Stop();
        yield return Fade(1f, 0f);
        isPlaying = false;
    }

    private void SetClip(AudioClip clip)
    {
        scissors.Stop();
        scissors.clip = clip;
        scissors.loop = true;
        scissors.Play();
    }

    private IEnumerator MoveAround(Transform head, Quaternion facing, Func<float, Vector3> pattern)
    {
        for(float elapsed = 0f; elapsed < patternDuration; elapsed += Time.deltaTime)
        {
            scissors.transform.position = head.position + facing * pattern(elapsed / patternDuration) * radius;
            yield return null;
        }
    }

    private static Vector3 Circle(float t)
    {
        float angle = t * 2f * Mathf.PI;
        return new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
    }

    private static Vector3 FrontToBack(float t)
    {
        float angle = t * Mathf.PI;
        return new Vector3(0f, Mathf.Sin(angle), Mathf.Cos(angle));
    }

    private IEnumerator Fade(float from, float to)
    {
        for(float elapsed = 0f; elapsed < fadeDuration; elapsed += Time.deltaTime)
        {
            fader.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, elapsed / fadeDuration));
            yield return null;
        }
        fader.color = new Color(0f, 0f, 0f, to);
    }
}
