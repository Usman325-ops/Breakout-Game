using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioClip brickSound;
    public AudioClip loseLifeSound;
    public AudioClip gameOverSound;
    public AudioClip winSound;
    public AudioClip paddleSound;

    private AudioSource audioSource;

    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayBrick()
    {
        if (brickSound) audioSource.PlayOneShot(brickSound);
    }

    public void PlayLoseLife()
    {
        if (loseLifeSound) audioSource.PlayOneShot(loseLifeSound);
    }

    public void PlayGameOver()
    {
        if (gameOverSound) audioSource.PlayOneShot(gameOverSound);
    }

    public void PlayWin()
    {
        if (winSound) audioSource.PlayOneShot(winSound);
    }

    public void PlayPaddle()
    {
        if (paddleSound) audioSource.PlayOneShot(paddleSound);
    }
}