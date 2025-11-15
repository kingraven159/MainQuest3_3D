using UnityEngine;

public class FPSCamera : MonoBehaviour
{
    [SerializeField] private Transform player;

    private float xRotation;
    private float yRotation;

    private float rotateAngle = 90f;
    float xRotate = 0f;
    
    public void CameraRotate(float mouseX, float mouseY)
    {
        mouseX = rotateAngle * Time.deltaTime;
        mouseY = rotateAngle * Time.deltaTime;

        //상하회전(카메라)
        xRotate -= mouseY;
        xRotate = Mathf.Lerp(xRotate, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0, 0);

        //좌우 회전
        player.Rotate(Vector3.up * mouseX);
    }
}
