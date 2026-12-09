using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SubMenuManager : MonoBehaviour
{
    public enum SubMenuStates
    {
        PauseMenu_SMS = 0,
        Settings_SMS,
        Controls_SMS,
        Clear_SMS,
        GameEnd_SMS,
    }
    [SerializeField] SubMenuStates submenuState;
    [SerializeField]
    List<GameObject> submenu = new List<GameObject>(3);
    [SerializeField]
    GameObject backgroundBuffer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        submenuState = SubMenuStates.Clear_SMS;
    }

    public void SetSubMenuState(int state)
    {
        if((SubMenuStates)state < SubMenuStates.Clear_SMS)
        {
            if(submenuState != SubMenuStates.Clear_SMS)
                submenu[(int)submenuState].SetActive(false);
            submenu[state].SetActive(true);
            backgroundBuffer.SetActive(true);
        }
        else
        {
            submenu[(int)submenuState].SetActive(false);
            backgroundBuffer.SetActive(false);
        }
        submenuState = (SubMenuStates)state;
    }
    public void ExitMainMenu()
    {
        if(GameStateManager.Instance)
            GameStateManager.Instance.SetGameState((int)GameStateManager.GameState.MainMenu_GS);
    }
    public void OnOpenPauseMenu(InputValue value)
    {
        if (value.isPressed)
        {
            if (GameStateManager.Instance && GameStateManager.Instance.GetGameState() == GameStateManager.GameState.Game_GS)
            {
                if (submenuState == SubMenuStates.Clear_SMS)
                {
                    SetSubMenuState((int)SubMenuStates.PauseMenu_SMS);
                }
                else
                {
                    SetSubMenuState((int)SubMenuStates.Clear_SMS);
                }
            }
            else if (GameStateManager.Instance && GameStateManager.Instance.GetGameState() == GameStateManager.GameState.MainMenu_GS)
            {
                SetSubMenuState((int)SubMenuStates.Clear_SMS);
            }
        }
    }
}
