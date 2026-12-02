using UnityEngine;

public class MonsterAudioBehaviour : MonoBehaviour
{
    public AudioSource jawSnapSound;
    public AudioSource swipeSound;

    public void PlayJawSnap()
    {
        if (jawSnapSound != null)
        {
            jawSnapSound.Play();
        }
    }

    public void PlaySwipeSound()
    {
        if (swipeSound != null)
        {
            swipeSound.Play();
        }
    }

}
