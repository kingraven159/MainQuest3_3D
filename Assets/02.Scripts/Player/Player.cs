using System.Runtime.CompilerServices;
using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private LayerMask m_ObstaclLayer;

    private PlayerInput m_playerInput;
    private PlayerMovement m_playerMovement;
    private FPSCamera m_camera;
    private void Awake()
    {
        Initalize();
    }
    private void Initalize()
    {
        m_playerInput = GetComponent<PlayerInput>();
        m_playerMovement = GetComponent<PlayerMovement>();
        m_camera =  GetComponent<FPSCamera>(); 
    }
    private void LateUpdate()
    {
        Vector3 inputVector3 = m_playerInput.InputVector;
        Vector3 inputMousVec = m_playerInput.InputMouseVec;

        m_playerMovement.Move(inputVector3);
        m_playerMovement.Jump(inputMousVec);
        
    }
    private void CameraInput(float mouseVec)
    {
        m_camera.CameraRotate(mouseVec);
    }
}
