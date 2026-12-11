using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class MainMenu : MonoBehaviour
{
    [SerializeField] SubMenuManager subMenuManager;
    
    public void button1()
    {
        GameStateManager.Instance.SetGameState((int)GameStateManager.GameState.Game_GS);
    }
    public void button2()
    {

    }
    public void button3()
    {
    }
    public void button4()
    {
        

    }

}
