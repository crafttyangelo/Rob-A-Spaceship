using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    [SerializeField] private string gameScene = "Rob A Spaceship";
    [SerializeField] private sceneFader fader;

    public void PlayGame()
    {
        fader.LoadScene(gameScene);
    }
}
