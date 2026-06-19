using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeScreen : MonoBehaviour
{
    public Image fadePanel;
    public float fadeDuration = 1f;

    void Awake()
    {
        SetAlpha(0f);
    }

    public IEnumerator FadeOut()
    {
        yield return FadeTo(1f);
    }

    public IEnumerator FadeIn()
    {
        yield return FadeTo(0f);
    }

    private IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = fadePanel.color.a;
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float normalized = Mathf.Clamp01(timer / fadeDuration);
            float a = Mathf.Lerp(startAlpha, targetAlpha, normalized);
            SetAlpha(a);
            yield return null;
        }
        SetAlpha(targetAlpha);
    }

    void SetAlpha(float a)
    {
        if (fadePanel != null)
        {
            Color c = fadePanel.color;
            c.a = a;
            fadePanel.color = c;
        }
    }
}

// using UnityEngine;
// using UnityEngine.UI;
// using System.Collections;

// public class FadeScreen : MonoBehaviour
// {
//     public Image fadePanel;
//     public float fadeDuration =1f;

//     void Awake()
//     {
//         if (fadePanel != null)
//         {
//             Color c = fadePanel.color;
//             c.a = 0f;
//             fadePanel.color = c;
//         }
//     }

//     public IEnumerator FadeOut()
//     {
//         float t = 0;
//         while (t < 1f)
//         {
//             t += Time.deltaTime / fadeDuration;
//             SetAlpha(Mathf.Lerp(0, 1, t));
//             yield return null;
//         }
//         SetAlpha(1f);
//     }

//     public IEnumerator FadeIn()
//     {
//         float t = 0;
//         while (t < 1f)
//         {
//             t += Time.deltaTime / fadeDuration;
//             SetAlpha(Mathf.Lerp(1, 0, t));
//             yield return null;
//         }
//         SetAlpha(0f);
//     }

//     void SetAlpha(float a)
//     {
//         if (fadePanel != null)
//         {
//             Color c = fadePanel.color;
//             c.a = a;
//             fadePanel.color = c;
//         }
//     }
// }
