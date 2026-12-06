using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelUpSystem : MonoBehaviour
{
    [SerializeField]
    public EnemyBase Player;
    [SerializeField]
    public Enemy Counters;

    [SerializeField]
    int angerCounter = 0;
    int joyCounter = 0;
    int loveCounter = 0;
    int sadnessCounter = 0;
    int fearCounter = 0;
    int surpriseCounter = 0;

    [SerializeField]
    public TextMeshProUGUI myTextElement;


    void Start()
    {
        angerCounter = Enemy.AngerCounter;
        joyCounter = Enemy.JoyCounter;
        loveCounter = Enemy.LoveCounter;
        sadnessCounter = Enemy.SadnessCounter;
        fearCounter = Enemy.FearCounter;
        surpriseCounter = Enemy.SurpriseCounter;
    }



    void OnTriggerEnter(Collider collision)
    {
        angerCounter = Enemy.AngerCounter;
        joyCounter = Enemy.JoyCounter;
        loveCounter = Enemy.LoveCounter;
        sadnessCounter = Enemy.SadnessCounter;
        fearCounter = Enemy.FearCounter;
        surpriseCounter = Enemy.SurpriseCounter;

        if (collision.CompareTag("Player"))
        {

            if (angerCounter > joyCounter && angerCounter > loveCounter && angerCounter > fearCounter && angerCounter > sadnessCounter && angerCounter > surpriseCounter)
            {
                Player.anger += 1;
                Debug.Log("Anger increased");
                myTextElement.text = "Anger increased!";
            }
            else if (joyCounter > angerCounter && joyCounter > loveCounter && joyCounter > sadnessCounter && joyCounter > fearCounter && joyCounter > surpriseCounter)
            {
                Player.joy += 1;
                myTextElement.text = "Joy increased!";
            }
            else if (sadnessCounter > angerCounter && sadnessCounter > loveCounter && sadnessCounter > joyCounter && sadnessCounter > fearCounter && sadnessCounter > surpriseCounter)
            {
                Player.sadness += 1;
                myTextElement.text = "Sadness increased!";
            }
            else if (loveCounter > angerCounter && loveCounter > sadnessCounter && loveCounter > joyCounter && loveCounter > fearCounter && loveCounter > surpriseCounter)
            {
                Player.love += 1;
                myTextElement.text = "Love increased!";
            }
            else if (fearCounter > angerCounter && fearCounter > loveCounter && fearCounter > joyCounter && fearCounter > sadnessCounter && fearCounter > surpriseCounter)
            {
                Player.fear += 1;
                myTextElement.text = "Fear increased!";
            }
            else if (surpriseCounter > angerCounter && surpriseCounter > loveCounter && surpriseCounter > joyCounter && surpriseCounter > fearCounter && surpriseCounter > sadnessCounter)
            {
                Player.surprise += 1;
                myTextElement.text = "Surprise increased!";
            }
            else
            {
                myTextElement.text = "No emotions stood out.";
                Debug.Log("No emotions stood out.");
            }
            Destroy(gameObject);
        }
    }

}
