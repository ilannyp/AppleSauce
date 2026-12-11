using UnityEngine;

public class BallPositionToUV : MonoBehaviour
{
    private Camera camera;

    public void SetCamera()
    {
        if (camera != null) return;

        GameObject cameraObject = GameObject.FindGameObjectWithTag("ShockWaveCamera");

        if (cameraObject != null)
        {
            camera = cameraObject.GetComponent<Camera>();
        }
    }

    public Vector2 GetBallUVPosition()
    {
        
        Vector3 screenPosition = camera.WorldToViewportPoint(transform.position);

        return new Vector2(

            screenPosition.x,
            screenPosition.y
        );
    }

    private void Update()
    {
        
    }
}
