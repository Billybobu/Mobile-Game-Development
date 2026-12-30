using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class sceneManager : MonoBehaviour
{
    public audioManager audioManager;
    public hapticFeedback hapticFeedback;

    public void LoadStartScene()
    {
        StartCoroutine(StartScene());
    }

    IEnumerator StartScene() 
    {
        audioManager.PlaySFX(audioManager.card);
        hapticFeedback.ShortVibration();
        yield return new WaitForSeconds(0.1f);
        SceneManager.LoadScene("StartScene");
    }

    public void LoadPlayScene()
    {
        StartCoroutine(PlayScene());
    }

    IEnumerator PlayScene() 
    {
        audioManager.PlaySFX(audioManager.card);
        hapticFeedback.ShortVibration();
        yield return new WaitForSeconds(0.1f);
        SceneManager.LoadScene("PlayScene");
    }

    public void LoadGameOverScene()
    {
        SceneManager.LoadScene("GameOverScene");
    }
}
