using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip menuBackgroundMusic;
    public AudioClip level1;
    public AudioClip level2;
    public AudioClip level3;
    public AudioClip buttonPress;
    public AudioClip shootSound;
    public AudioClip playerDeath;
    public AudioClip enemyDeath;
    //public AudioClip explosionSound;

    void Start()
    {
        musicSource.clip = menuBackgroundMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void clickButton()
    {
        sfxSource.PlayOneShot(buttonPress);
    }

    public void PlayShoot()
    {
        sfxSource.PlayOneShot(shootSound);
    }

    public void level1Music()
    {
        musicSource.clip = level1;
        musicSource.loop = true;
        musicSource.Play();
    }
    public void level2Music()
    {
        musicSource.clip = level2;
        musicSource.loop = true;
        musicSource.Play();
    }
    public void level3Music()
    {
        musicSource.clip = level3;
        musicSource.loop = true;
        musicSource.Play();
    }
    public void playerDies()
    {
        sfxSource.PlayOneShot(playerDeath);
    }
    public void enemyDies()
    {
        sfxSource.PlayOneShot(enemyDeath);
    }

    //public void PlayExplosion()
    //{
    //    sfxSource.PlayOneShot(explosionSound);
    //}
}
