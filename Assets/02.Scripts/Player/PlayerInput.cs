using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [Header("Key Setting")]
    [SerializeField] private KeyCode m_forwardKey = KeyCode.W;
    [SerializeField] private KeyCode m_backwardKey = KeyCode.S;
    [SerializeField] private KeyCode m_leftKey = KeyCode.A;
    [SerializeField] private KeyCode m_rightKey = KeyCode.D;
    [SerializeField] private KeyCode m_jumpKey = KeyCode.Space;

    private Vector3 m_inputVector;
    private Vector3 m_inputMouseVec;
    private float m_inputX;
    private float m_inputY;
    private float m_inputZ;

    private float m_mouseX;
    private float m_mouseY;

    public Vector3 InputVector
    {
        get { return m_inputVector; }
    }
    public Vector3 InputMouseVec
    {
        get { return m_inputMouseVec;}
    }
    public float MouseX
    { get { return m_mouseX; } }
    public float MouseY
    {  get { return m_mouseY; } }
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {
        HandleInput();
    }
    private void HandleInput()
    {
        m_inputX = 0;
        m_inputZ = 0;

        if (Input.GetKey(m_forwardKey)) { m_inputZ++; Debug.Log("Àü¹æ"); }
        if (Input.GetKey(m_backwardKey)) m_inputZ--;
        if (Input.GetKey(m_leftKey)) m_inputX--;
        if (Input.GetKey(m_rightKey)) m_inputX++;
        if (Input.GetKey(m_jumpKey)) m_inputY = 1;
        else m_inputY = 0;

        m_inputVector = new Vector3(m_inputX, m_inputY, m_inputZ);

        m_mouseX = Input.GetAxis("Mouse X");
        m_mouseY = Input.GetAxis("Mouse Y");

        m_inputMouseVec = new Vector3(m_mouseX, m_mouseY, 0f);
    }
}
