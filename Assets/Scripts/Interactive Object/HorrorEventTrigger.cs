using UnityEngine;
using System.Collections;

public class HorrorEventTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    public bool onPlayerEnter = true;
    public bool onInteract = true;

    [Header("Related Components")]
    public Light[] flickerLights;           // Lights to flicker in this area
    public AudioClip[] creepySounds;        // Horror sounds to play randomly
    public float flickerDuration = 6f;      // Duration of the flicker effect
    public float flickerIntensityMin = 0.2f;
    public float flickerIntensityMax = 1.0f;

    private AudioSource audioSource;
    private bool hasTriggered = false;

    private float[] originalIntensities;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        // Save original intensities
        originalIntensities = new float[flickerLights.Length];
        for (int i = 0; i < flickerLights.Length; i++)
        {
            if (flickerLights[i] != null)
                originalIntensities[i] = flickerLights[i].intensity;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (!onPlayerEnter) return;
        if (other.CompareTag("Player"))
        {
            StartCoroutine(TriggerHorrorEvent());
        }
    }

    public void Interact()
    {
        if (hasTriggered) return;
        if (!onInteract) return;
        StartCoroutine(TriggerHorrorEvent());
    }

    private IEnumerator TriggerHorrorEvent()
    {
        hasTriggered = true;

        // Play one random creepy sound clip repeatedly
        if (creepySounds.Length > 0)
        {
            AudioClip clip = creepySounds[Random.Range(0, creepySounds.Length)];
            audioSource.clip = clip;
            audioSource.loop = true;
            audioSource.Play();
        }

        float timer = 0f;
        while (timer < flickerDuration)
        {
            timer += Time.deltaTime;

            for (int i = 0; i < flickerLights.Length; i++)
            {
                Light light = flickerLights[i];
                if (light != null)
                {
                    float noise = Mathf.PerlinNoise(Time.time * Random.Range(2f, 5f), i * 10f);
                    float intensity = Mathf.Lerp(flickerIntensityMin, flickerIntensityMax, noise);
                    light.intensity = intensity;
                }
            }
            yield return null;
        }

        // Stop audio looping after flickering finish
        if (audioSource.isPlaying)
        {
            audioSource.loop = false;
            audioSource.Stop();
        }

        // Restore original intensities
        for (int i = 0; i < flickerLights.Length; i++)
        {
            if (flickerLights[i] != null)
                flickerLights[i].intensity = originalIntensities[i];
        }

        // Destroy trigger object
        Destroy(gameObject);
    }
}


// using UnityEngine;
// using System.Collections;

// public class HorrorEventTrigger : MonoBehaviour
// {
//     [Header("Trigger Settings")]
//     public bool onPlayerEnter = true;
//     public bool onInteract = true;

//     [Header("Related Components")]
//     public Light[] flickerLights;           // Lights to flicker in this area
//     public AudioClip[] creepySounds;        // Horror sounds to play randomly
//     public float flickerDuration = 6f;      // Duration of the flicker effect
//     public float flickerIntensityMin = 0.2f;
//     public float flickerIntensityMax = 1.0f;

//     private AudioSource audioSource;
//     private bool hasTriggered = false;

//     void Start()
//     {
//         audioSource = gameObject.AddComponent<AudioSource>();
//         audioSource.playOnAwake = false;
//     }

//     private void OnTriggerEnter(Collider other)
//     {
//         if (hasTriggered) return;
//         if (!onPlayerEnter) return;
//         if (other.CompareTag("Player"))
//         {
//             StartCoroutine(TriggerHorrorEvent());
//         }
//     }

//     public void Interact()
//     {
//         if (hasTriggered) return;
//         if (!onInteract) return;
//         StartCoroutine(TriggerHorrorEvent());
//     }

//     private IEnumerator TriggerHorrorEvent()
//     {
//         hasTriggered = true;

//         // Play one random creepy sound
//         if (creepySounds.Length > 0)
//         {
//             AudioClip clip = creepySounds[Random.Range(0, creepySounds.Length)];
//             audioSource.clip = clip;
//             audioSource.Play();
//         }

//         float timer = 0f;
//         while (timer < flickerDuration)
//         {
//             timer += Time.deltaTime;

//             // Flicker all assigned lights
//             foreach (var light in flickerLights)
//             {
//                 if (light != null)
//                 {
//                     light.intensity = Random.Range(flickerIntensityMin, flickerIntensityMax);
//                 }
//             }

//             yield return null;
//         }

//         // Reset lights to full intensity or off as needed
//         foreach (var light in flickerLights)
//         {
//             if (light != null)
//             {
//                 light.intensity = flickerIntensityMax;
//             }
//         }

//         // End event by destroying this trigger object
//         Destroy(gameObject);
//     }
// }
