using System.Runtime.CompilerServices;
using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private LayerMask m_ObstaclLayer;

    private PlayerInput m_playerInput;
    private PlayerMovement m_playerMovement;
    private void Awake()
    {
        Initalize();
    }
    private void Initalize()
    {
        m_playerInput = GetComponent<PlayerInput>();
        m_playerMovement = GetComponent<PlayerMovement>();
    }
    private void LateUpdate()
    {
        Vector3 inputVector3 = m_playerInput.InputVector;

        m_playerMovement.Move(inputVector3);
        m_playerMovement.Jump(inputVector3);
    }
}
