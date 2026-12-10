using UnityEngine;

public class Grave : MonoBehaviour
{
    public AudioClip audioHit;
    public int numShotsToShowDragon = 10;

    private AudioSource mAudioSource;
    private void Awake()
    {
        mAudioSource = this.GetComponent<AudioSource>();
    }

    public void HitByPlayerShot()
    {

    }
}