using UnityEngine;

public class PressButtonToJoinUI : MonoBehaviour
{
    [ContextMenu("Show Text")]
    public void ShowText()
    {
        gameObject.SetActive(true);
    }
    [ContextMenu("Hide Text")]
    public void HideText()
    {
        gameObject.SetActive(false);
    }
}
