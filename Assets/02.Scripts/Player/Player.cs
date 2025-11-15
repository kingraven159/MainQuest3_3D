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
    private void Update()
    {
        Vector3 moveInput = m_playerInput.InputVector;

        float mouseX = m_playerInput.MouseX;
        float mouseY = m_playerInput.MouseY;

        m_playerMovement.Move(moveInput);
        m_playerMovement.Jump(moveInput);
        m_playerMovement.Gravity();
        CameraInput(mouseX, mouseY);
    }
    private void CameraInput(float mouseX, float mouseY)
    {
        m_camera.CameraRotate(mouseX, mouseY);
    }
}
