using UnityEngine;
using UnityEngine.SceneManagement;


public class EndGame : MonoBehaviour
{
    [SerializeField]
    public string NextScene;
    void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            AudioManager.Instance.Play(AudioManager.SoundType.TestSound);
            Application.Quit();
        }
    }

}
