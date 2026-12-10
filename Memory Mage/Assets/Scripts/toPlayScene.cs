using UnityEngine;
using UnityEngine.SceneManagement;

public class toPlayScene : MonoBehaviour
{
    public void LoadPlayScene()
    {
        SceneManager.LoadScene("PlayScene");
    }
}
