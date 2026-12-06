using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public void NewGameButton()
    {
        StartCoroutine(PlaySoundAndLoad());
    }

    private IEnumerator PlaySoundAndLoad()
    {
        AudioManager.Instance.Play(AudioManager.SoundType.TestSound);

        // Wait for 0.5 seconds (adjust this to match the length of your sound)
        yield return new WaitForSeconds(2.0f);

        SceneManager.LoadSceneAsync("Level 1");
    }
    
    public void DebugHubButton()
    {
        SceneManager.LoadSceneAsync("DebugHub");
    }

    public void Quit()
    {
        Application.Quit();
    }

}
