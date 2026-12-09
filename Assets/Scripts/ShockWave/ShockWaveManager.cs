using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ShockWaveManager : MonoBehaviour
{
    [SerializeField] private float _shockWaveTime = 0.75f;

    private Coroutine _shockWaveCoroutine;

    //[SerializeField] private Material _material;
    [SerializeField] private RawImage _rawImage;


    private static int _waveDistanceFromCenter = Shader.PropertyToID("_waveDistanceFromCenter");

    private void Awake() 
    {
        if (_rawImage == null)
        {
            Debug.LogError($"ShockWaveManager on '{gameObject.name}' is missing its RawImage reference!", this);
        }
    }

    private void Update()
    {
        // REMOVE THIS IN FINAL BUILD JUST RUN CallShockWave()
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("I pressed Space");
            CallShockWave();
        }
    }
    

    // CALL THIS TO SHOCKWAVE
    public void CallShockWave()
    {
        _shockWaveCoroutine = StartCoroutine(ShockWaveAction(-0.1f, 1f));
    }
    
    private IEnumerator ShockWaveAction(float startPos, float endPos)
    {
        _rawImage.material.SetFloat(_waveDistanceFromCenter, startPos);

        float lerpedAmount = 0f;

        float elapsedTime = 0f;

        while (elapsedTime < _shockWaveTime)
        {
            elapsedTime += Time.deltaTime;

            lerpedAmount = Mathf.Lerp(startPos, endPos, (elapsedTime / _shockWaveTime));
            _rawImage.material.SetFloat(_waveDistanceFromCenter, lerpedAmount);

            yield return null;
        }

    }

}
