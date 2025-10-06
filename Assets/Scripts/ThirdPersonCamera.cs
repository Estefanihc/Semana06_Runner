using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Sensibilidad de rotación del ratón.")]

    [SerializeField] private float m_mouseSensitivity = 200f;
    [Tooltip("Límites de rotación vertical (pitch) para evitar que la cámara se voltee.")]

    [SerializeField] private Vector2 m_pitchLimits = new Vector2(-40f, 80f);

    protected float m_yaw = 0f; // horizontal rotation
    protected float m_pitch = 0f; // vertical rotation

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        HandleRotation();
    }

    private void HandleRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * m_mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * m_mouseSensitivity * Time.deltaTime;

        m_yaw += mouseX;
        m_pitch -= mouseY;
        m_pitch = Mathf.Clamp(m_pitch, m_pitchLimits.x, m_pitchLimits.y);

        transform.parent.Rotate(Vector3.up * mouseX); // rota al jugador junto con la camara
        transform.localRotation = Quaternion.Euler(m_pitch, 0f, 0f);
    }
    
}
  