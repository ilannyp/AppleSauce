using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class SubMenuManager : MonoBehaviour
{
    public enum SubMenuStates
    {
        PauseMenu_SMS = 0,
        CreditMenu_SMS,
        Controls_SMS,
        Clear_SMS,
        GameEnd_SMS,
    }
    [SerializeField] SubMenuStates submenuState;
    [SerializeField] List<GameObject> submenu = new List<GameObject>(4);
    [SerializeField] GameObject backgroundBuffer;
    [SerializeField] TMP_Text resultText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        submenuState = SubMenuStates.Clear_SMS;
    }

    public void SetSubMenuState(int state)
    {
        Time.timeScale = 1;

        if ((SubMenuStates)state < SubMenuStates.Clear_SMS)
        {
            if(submenuState != SubMenuStates.Clear_SMS)
                submenu[(int)submenuState].SetActive(false);
            submenu[state].SetActive(true);
            backgroundBuffer.SetActive(true);
        }
        else if ((SubMenuStates)state == SubMenuStates.Clear_SMS)
        {
            submenu[(int)submenuState].SetActive(false);
            backgroundBuffer.SetActive(false);
        }
        else
        {
            switch (GameStateManager.Instance.GetMatchStatus())
            {
                case GameStateManager.MatchStatus.Player1Win:
                    resultText.text =  "Player 1 Wins";
                    break;
                case GameStateManager.MatchStatus.Player2Win:
                    resultText.text = "Player 2 Wins";
                    break;
                case GameStateManager.MatchStatus.Tie:
                    resultText.text = "Its a Tie";
                    break;
                default:
                    resultText.text = string.Empty; 
                    break;
            }
            submenu[state].SetActive(true);
            backgroundBuffer.SetActive(true);
        }
        submenuState = (SubMenuStates)state;
    }
    public void ExitMainMenu()
    {
        Time.timeScale = 1;

        if (GameStateManager.Instance)
            GameStateManager.Instance.SetGameState((int)GameStateManager.GameState.MainMenu_GS);
    }
    public void OnOpenPauseMenu(InputValue value)
    {
        //Debug.Log(value.ToString());
        if (value.isPressed && submenuState != SubMenuStates.GameEnd_SMS)
        {
            if (GameStateManager.Instance && GameStateManager.Instance.GetGameState() == GameStateManager.GameState.Game_GS)
            {
                if (submenuState == SubMenuStates.Clear_SMS)
                {
                    SetSubMenuState((int)SubMenuStates.PauseMenu_SMS);
                    Time.timeScale = 0;
                }
                else
                {
                    Time.timeScale = 1;
                    SetSubMenuState((int)SubMenuStates.Clear_SMS);
                }
            }
            else if (GameStateManager.Instance && GameStateManager.Instance.GetGameState() == GameStateManager.GameState.MainMenu_GS)
            {
                Time.timeScale = 1;
                SetSubMenuState((int)SubMenuStates.Clear_SMS);
            }
        }
    }
}
