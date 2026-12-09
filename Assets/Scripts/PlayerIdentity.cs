using UnityEngine;

public class PlayerIdentity : MonoBehaviour
{
    public int PlayerNumber {  get; private set; }

    public void Initialize(int playerNumber)
    {
        PlayerNumber = playerNumber;
    }
}
