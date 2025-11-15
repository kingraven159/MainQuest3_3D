using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Speed")]
    [SerializeField] private float m_moveSpeed = 5f;
    [SerializeField] private float m_acceleration = 10f;
    [SerializeField] private float m_deceleration = 6f;

    [Header("Jump & Gravity")]
    [SerializeField] private float m_jumpForce = 5f;
    [SerializeField] private float m_gravity = -9.81f;
    [SerializeField] private float m_rotationSpeed = 2.5f;

    [Header("Rotate")]
    [SerializeField] private float m_motionScale = 90f;
    [SerializeField] private float m_maxAngle = 90f;

    private Vector3 m_velocity;
    private CharacterController m_characterController;

    private float m_speedMultiplier = 1.0f;
    private float m_initYPos;
    private float m_currentSpeed = 0f;

    private float m_rotationY;
    public CharacterController characterController
    {
        get { return m_characterController; }
    }
    public float speedMulitilpier
    {
        get { return m_speedMultiplier; }
        set { m_speedMultiplier = value; }
    }
    private void Awake()
    {
        m_characterController = GetComponent<CharacterController>();
        m_initYPos = transform.position.y;
    }
    public void Move(Vector3 inputVector)
    {
        //이독 속도 계산
        if (inputVector == Vector3.zero)
        {
            //현재속도가 0보다 크면
            if (m_currentSpeed > 0)
            {
                m_currentSpeed -= m_deceleration * Time.deltaTime;
                m_currentSpeed = Mathf.Max(m_currentSpeed, 0);
            }
        }
        else
        {
            m_currentSpeed = Mathf.Lerp(m_currentSpeed, m_moveSpeed,  Time.deltaTime * m_acceleration);
        }
        //이동할 거리를 계산
        Vector3 movement = m_currentSpeed * m_speedMultiplier * Time.deltaTime * inputVector.normalized;
        Debug.Log(movement);
        //최종 이동
        m_characterController.Move(movement);
    }
    public void Gravity()
    {
        if(characterController.isGrounded && m_velocity.y <0)
             m_velocity.y = 0;
    }
   // public void Gravity(Vector3 inputVector)
   // {
   //     if(inputVector.y == 0 && !m_characterController.isGrounded)
   //     {
   //         m_velocity.y += m_gravity  * Time.deltaTime;
   //     }
   // }
    public void Jump(Vector3 inputVector)
    {
        if (inputVector.y > 0 && m_characterController.isGrounded)
        {
            m_velocity.y = m_jumpForce;
        }
    }
    public void Rotate(Vector3 rotateVector)
    {
        transform.Rotate(transform.up, rotateVector.x * m_motionScale * Time.deltaTime, Space.World);
    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        
    }
}
