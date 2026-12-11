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

    private Camera _camera;
    private static int _waveDistanceFromCenter = Shader.PropertyToID("_waveDistanceFromCenter");
    private GameObject gameBall;

    public void SetGameBall(GameObject getGameBall)
    {
        gameBall = getGameBall;
    }

    private void Awake() 
    {
        if (_rawImage == null)
        {
            Debug.LogError($"ShockWaveManager on '{gameObject.name}' is missing its RawImage reference!", this);
        }

        if (_camera != null) return;
        {

            GameObject cameraObject = GameObject.FindGameObjectWithTag("ShockWaveCamera");

            if (cameraObject != null)
            {
                _camera = cameraObject.GetComponent<Camera>();
            }
            else
            {
                Debug.Log("no camera");
            }
        }
    }

    private void Update()
    {
       
    }


    // CALL THIS TO SHOCKWAVE
    [ContextMenu("ShockWave")]
    public void CallShockWave()
    {
        _rawImage.material.SetVector("_RingSpawnPosition", gameBall.GetComponent<BallPositionToUV>().GetBallUVPosition());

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
