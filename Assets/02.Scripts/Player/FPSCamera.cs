using UnityEngine;

public class FPSCamera : MonoBehaviour
{
    [SerializeField] private Camera m_Camera;

    private float xRotation;
    private float yRotation;

    private float rotateAngle = 90f;
    float xRotate = 0f;
    
    public void CameraRotate(float mouseVec)
    {
        xRotation = mouseVec * rotateAngle * Time.deltaTime;
        yRotation = mouseVec * rotateAngle * Time.deltaTime;


    }
}
