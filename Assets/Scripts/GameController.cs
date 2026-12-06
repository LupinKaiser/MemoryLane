using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { FreeRoam, Battle }

public class GameController : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] BattleSystem battleSystem;
    [SerializeField] Camera worldCamera;
    [SerializeField] Camera battleCamera;
    [SerializeField] public GameObject PauseMenu;


    GameState state;

    private void Start()
    {
        playerController.OnEncountered += StartBattle;
        battleSystem.OnBattleOver += EndBattle;

    }

    void StartBattle()
    {
        
        state = GameState.Battle;
        battleSystem.gameObject.SetActive(true);
        worldCamera.gameObject.SetActive(false);
        battleCamera.gameObject.SetActive(true);


        battleSystem.StartBattle();
    }

    void EndBattle(bool won)
    {
        Debug.Log("Battle Ends");
        state = GameState.FreeRoam;
        battleSystem.gameObject.SetActive(false);
        worldCamera.gameObject.SetActive(true);
        battleCamera.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (state == GameState.FreeRoam)
        {
            playerController.HandleUpdate();

            if(Input.GetKeyUp(KeyCode.Escape))
            {
                PauseMenu.SetActive(true);
                AudioManager.Instance.Play(AudioManager.SoundType.TestSound);
                Time.timeScale = 0;
            }
        }
        else if (state == GameState.Battle)
        {
            battleSystem.HandleUpdate();
        }

    }

    public void ResumeButton()
    {
        PauseMenu.SetActive(false);
        AudioManager.Instance.Play(AudioManager.SoundType.TestSound);
        Time.timeScale = 1;
    }

    public void DebugHubButton()
    {
        SceneManager.LoadSceneAsync("DebugHub");
        Time.timeScale = 1;
    }

    public void MainMenuButton()
    {
        SceneManager.LoadSceneAsync("Main Menu");
        Time.timeScale = 1;
    }

    public void Quit()
    {
        Application.Quit();
    }

}
