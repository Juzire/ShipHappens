using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class VignettePulse : MonoBehaviour
{
    [Header("Texture Settings")]
    [Range(64, 512)]
    [SerializeField] private int textureSize = 256;
    [SerializeField] private Color vignetteColor = Color.red;
    [SerializeField] private float vignetteSpread = 1.7f;

    [Header("Pulse Settings")]
    [SerializeField] private float minAlpha = 0.2f;
    [SerializeField] private float maxAlpha = 0.6f;
    [SerializeField] private float pulseDuration = 1f;

    private Image vignetteImage;
    private Tween pulseTween;

    void Start()
    {
        vignetteImage = GetComponent<Image>();
        vignetteImage.sprite = GenerateVignetteSprite();
        StartPulse();
    }

    Sprite GenerateVignetteSprite()
    {
        Texture2D tex = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        float center = textureSize * 0.5f;
        float maxDist = center * 1.414f;

        for (int x = 0; x < textureSize; x++)
        {
            for (int y = 0; y < textureSize; y++)
            {
                float dist = Mathf.Sqrt((x - center) * (x - center) + (y - center) * (y - center));
                float t = Mathf.Clamp01(dist / maxDist);

                float alpha = Mathf.Pow(t / vignetteSpread, 3f);
                alpha = Mathf.Clamp01(alpha);

                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, textureSize, textureSize), new Vector2(0.5f, 0.5f));
    }

    public void StartPulse()
    {
        pulseTween?.Kill();

        Color c = vignetteColor;
        c.a = minAlpha;
        vignetteImage.color = c;

        pulseTween = vignetteImage.DOFade(maxAlpha, pulseDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetLink(gameObject);
    }

    void OnDestroy()
    {
        pulseTween?.Kill();
    }
}