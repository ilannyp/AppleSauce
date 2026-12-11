using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BackgroundScript : MonoBehaviour
{
    [SerializeField] Renderer spiralBG;
    private static int spiralSpinSpeed = Shader.PropertyToID("_Swirl2Speed");
    private static int spiralTwist = Shader.PropertyToID("_Swirl2Strength");

    private MaterialPropertyBlock speedBlock;
    private MaterialPropertyBlock twirlBlock;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speedBlock = new MaterialPropertyBlock();
        twirlBlock = new MaterialPropertyBlock();

        Material mat = spiralBG.sharedMaterial;
        Debug.Log(
            $"Mat={(mat ? mat.name : "NULL")} | " +
            $"Shader={(mat ? mat.shader.name : "NULL")} | " +
            $"Has_SpinSpeed={(mat && mat.HasProperty(spiralSpinSpeed))}",
            this
        );
    }

    public void ChangeSpinSpeed(float newVal)
    {
        spiralBG.GetPropertyBlock(speedBlock);
        speedBlock.SetFloat(spiralSpinSpeed, newVal);
        spiralBG.SetPropertyBlock(speedBlock);
    }

    public void ChangeTwist(float newVal)
    {
        spiralBG.GetPropertyBlock(twirlBlock);
        twirlBlock.SetFloat(spiralTwist, newVal);
        spiralBG.SetPropertyBlock(twirlBlock);
    }
}
