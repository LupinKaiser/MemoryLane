using UnityEngine;
using UnityEngine.SceneManagement;


public class ToNextMap : MonoBehaviour
{
    [SerializeField]
    public string NextScene;
    void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            AudioManager.Instance.Play(AudioManager.SoundType.TestSound);
            SceneManager.LoadSceneAsync(NextScene);
        }
    }

}
