using UnityEngine;

public class MonsterAudioBehaviour : MonoBehaviour
{
    public AudioSource jawSnapSound;

    public void PlayJawSnap()
    {
        if (jawSnapSound != null)
        {
            jawSnapSound.Play();
        }
    }
}
