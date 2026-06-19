using UnityEngine;

public class TeleportTrigger : MonoBehaviour, IInteractable
{
    public Transform targetSpawnPoint;
    public FadeScreen fadeScreen;
    public GameObject player;

    [Header("Power & Key Conditions")]
    public FuseBoxPower fuseBoxPower;
    public bool requirePower = false;

    public bool requireKey = false;
    public GameObject doorKeyModel;  // Assign key model GameObject in scene (set active when player has key)

    private bool playerHasKey = false;
    private bool busy = false;

    public void Interact()
    {
        if (requirePower && fuseBoxPower != null && !fuseBoxPower.powerOn)
        {
            PopupManager.Instance.ShowMessage("Cannot Use Elevator: Power is OFF!");
            return;
        }

        if (requireKey && !playerHasKey)
        {
            PopupManager.Instance.ShowMessage("Cannot Open: You required a Apartment key!");
            return;
        }

        if (busy) return;

        if (fadeScreen != null && targetSpawnPoint != null && player != null)
        {
            busy = true;
            Debug.Log("Teleport Interact called ONCE: " + gameObject.name);
            StartCoroutine(TeleportAndFade());
            TaskDirectHandlers.Instance.RegisterInteraction(this.gameObject);
        }
        else
        {
            Debug.LogWarning("TeleportTrigger setup not complete!");
        }
    }

    private System.Collections.IEnumerator TeleportAndFade()
    {
        yield return fadeScreen.FadeOut();
        player.transform.position = targetSpawnPoint.position;
        player.transform.rotation = targetSpawnPoint.rotation;
        yield return fadeScreen.FadeIn();
        busy = false;
    }

    public void SetPlayerHasKey(bool hasKey)
    {
        playerHasKey = hasKey;
        if (doorKeyModel != null)
            doorKeyModel.SetActive(hasKey);
    }
}

// using UnityEngine;

// public class TeleportTrigger : MonoBehaviour, IInteractable
// {
//     public Transform targetSpawnPoint;
//     public FadeScreen fadeScreen;
//     public GameObject player;

//     private bool busy = false; // Prevents double-triggering

//     public void Interact()
//     {
//         if (busy) return;
//         if (fadeScreen && targetSpawnPoint && player)
//         {
//             busy = true;
//             Debug.Log("Teleport Interact called ONCE: " + gameObject.name);
//             StartCoroutine(TeleportAndFade());
//         }
//         else
//         {
//             Debug.LogWarning("TeleportTrigger setup not complete!");
//         }
//     }

//     private System.Collections.IEnumerator TeleportAndFade()
//     {
//         yield return fadeScreen.FadeOut();
//         player.transform.position = targetSpawnPoint.position;
//         player.transform.rotation = targetSpawnPoint.rotation;
//         yield return fadeScreen.FadeIn();
//         busy = false;
//     }
// }

// // using UnityEngine;

// // public class TeleportTrigger : MonoBehaviour, IInteractable
// // {
// //     public Transform targetSpawnPoint;
// //     public FadeScreen fadeScreen;
// //     public GameObject player;
// //     public float fadeDuration = 1f;

// //     public void Interact()
// //     {
// //         // if (fadeScreen != null && targetSpawnPoint != null && player != null)
// //         // {
// //             // Must be started from a MonoBehaviour (usually this)
// //             StartCoroutine(TeleportAndFade());
// //         // }
// //     }

// //     private System.Collections.IEnumerator TeleportAndFade()
// //     {
// //         // Fade out
// //         yield return fadeScreen.FadeOut();

// //         // Teleport player
// //         player.transform.position = targetSpawnPoint.position;
// //         player.transform.rotation = targetSpawnPoint.rotation;

// //         // Optional: reorient camera if player prefab doesn't do it

// //         // Fade in
// //         yield return fadeScreen.FadeIn();
// //     }
// // }
