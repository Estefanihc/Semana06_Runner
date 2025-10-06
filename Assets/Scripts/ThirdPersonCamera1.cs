using UnityEngine;

public class ThirdPersonCameraCollision : MonoBehaviour
{
    [Header("Configuración de rotación")]
    [Tooltip("Sensibilidad de rotación del ratón.")]
    [SerializeField] private float m_mouseSensitivity = 200f;

    [Tooltip("Límites de rotación vertical (pitch) para evitar que la cámara se voltee.")]
    [SerializeField] private Vector2 m_pitchLimits = new Vector2(-40f, 80f);

    [Header("Colisión")]
    [Tooltip("Las capas con las que la cámara colisionará.")]
    [SerializeField] private LayerMask m_collisionMask;

    [Tooltip("Distancia mínima entre la cámara y el objeto con el que colisiona.")]
    [SerializeField] private float m_collisionBuffer = 0.2f;

    [Tooltip("Velocidad con la que la cámara se mueve suavemente.")]
    [SerializeField] private float m_cameraPositionLerpSpeed = 5f;

    private Transform _cameraTransform;
    private float _targetDistance;

    private float m_yaw = 0f;   // Rotación horizontal
    private float m_pitch = 0f; // Rotación vertical

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 🔧 Tomamos el primer hijo como cámara
        _cameraTransform = transform.GetChild(0);
        _targetDistance = -_cameraTransform.localPosition.z;
    }

    private void LateUpdate()
    {
        HandleRotation();
        HandleCollisions();
    }

    // 🎯 Controla la rotación de la cámara y el jugador
    private void HandleRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * m_mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * m_mouseSensitivity * Time.deltaTime;

        m_yaw += mouseX;
        m_pitch -= mouseY;
        m_pitch = Mathf.Clamp(m_pitch, m_pitchLimits.x, m_pitchLimits.y);

        // Rota al jugador
        transform.parent.Rotate(Vector3.up * mouseX);

        // Rota la cámara verticalmente
        transform.localRotation = Quaternion.Euler(m_pitch, 0f, 0f);
    }

    // ⚙️ Controla la colisión de la cámara con objetos del entorno
    private void HandleCollisions()
    {
        Vector3 desiredPosition = transform.TransformPoint(new Vector3(0, 0, -_targetDistance));
        RaycastHit hit;

        if (Physics.Linecast(transform.position, desiredPosition, out hit, m_collisionMask))
        {
            desiredPosition = hit.point + hit.normal * m_collisionBuffer;
        }

        _cameraTransform.position = Vector3.Lerp(
            _cameraTransform.position,
            desiredPosition,
            Time.deltaTime * m_cameraPositionLerpSpeed
        );
    }
}
