using UnityEngine;

public class audioManager : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip background;
    public AudioClip card;
    public AudioClip match;
    public AudioClip incorrect;
    public AudioClip fire;
    public AudioClip frost;
    public AudioClip poison;
    public AudioClip vamp;
    public AudioClip earth;
    public AudioClip psychic;
    public AudioClip acid;
    public AudioClip heal;
    public AudioClip shield;
    public AudioClip shieldBreak;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}
