using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BackgroundScript : MonoBehaviour
{
    [SerializeField] Renderer spiralBG;
    private static int spiralSpinSpeed = Shader.PropertyToID("_Swirl2Speed");
    private static int spiralTwist = Shader.PropertyToID("_Swirl2Strength");
    private static int galaxySpinSpeed = Shader.PropertyToID("_SpinSpeed");

    private MaterialPropertyBlock speedBlock;
    private MaterialPropertyBlock twirlBlock;
    private MaterialPropertyBlock galaxySpinBlock;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speedBlock = new MaterialPropertyBlock();
        twirlBlock = new MaterialPropertyBlock();
        galaxySpinBlock = new MaterialPropertyBlock();
    }

    public void ChangeShaderValues(float spiralSpeed,float spiralTwist,float galaxySpin)
    {
        ChangeSpinSpeed(spiralSpeed);
        ChangeTwist(spiralTwist);
        ChangeGalaxySpin(galaxySpin);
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
    public void ChangeGalaxySpin(float newVal)
    {
        spiralBG.GetPropertyBlock(galaxySpinBlock);
        galaxySpinBlock.SetFloat(galaxySpinSpeed, newVal);
        spiralBG.SetPropertyBlock(galaxySpinBlock);
    }
    
}
