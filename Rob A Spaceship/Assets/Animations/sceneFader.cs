using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class sceneFader : MonoBehaviour
{
    [SerializeField] private Animator transition;
    [SerializeField] private float transitionTime = 1f;

    private bool isLoading = false;

    public void LoadScene(string sceneName)
    {
        Debug.Log("LoadScene called: " + sceneName);
        if (isLoading) return;
        isLoading = true;
        StartCoroutine(LoadRoutine(sceneName));
    }

    IEnumerator LoadRoutine(string sceneName)
    {
        if (transition != null)
        {
            transition.SetTrigger("Start");
            yield return new WaitForSecondsRealtime(transitionTime);
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
