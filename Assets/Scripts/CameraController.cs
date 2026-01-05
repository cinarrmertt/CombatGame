using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target; 
    public float mouseSensitivity = 2f;
    public float zoomSpeed = 5f;
    public Vector2 zoomLimits = new Vector2(2f, 10f);
    
    [Header("Collision Settings")]
    public float cameraRadius = 0.2f; 
    public LayerMask collisionLayers;
    public float adjustmentSpeed = 20f;

    private float _currentZoom;
    private float _desiredZoom;
    private float _yaw = 0f;
    private float _pitch = 0f;
    private PlayerLocomotionInput _input;

    private void Start()
    {
        _input = target.GetComponent<PlayerLocomotionInput>();
        _desiredZoom = zoomLimits.y;
        _currentZoom = _desiredZoom;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void LateUpdate()
    {
        _desiredZoom -= _input.scrollInput * zoomSpeed * 0.01f;
        _desiredZoom = Mathf.Clamp(_desiredZoom, zoomLimits.x, zoomLimits.y);
        
        _yaw += _input.lookInput.x * mouseSensitivity;
        _pitch -= _input.lookInput.y * mouseSensitivity;
        _pitch = Mathf.Clamp(_pitch, -20f, 60f);

        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0);
        Vector3 targetPivot = target.position + Vector3.up * 1.5f;
        
        float adjustedZoom = CheckCameraCollision(targetPivot, rotation);
        
        _currentZoom = Mathf.Lerp(_currentZoom, adjustedZoom, Time.deltaTime * adjustmentSpeed);
        
        Vector3 direction = new Vector3(0, 0, -_currentZoom);
        transform.position = targetPivot + rotation * direction;
        transform.LookAt(targetPivot);
    }

    private float CheckCameraCollision(Vector3 pivot, Quaternion rotation)
    {
        Vector3 desiredDirection = rotation * new Vector3(0, 0, -_desiredZoom);
        
        RaycastHit hit;
        if (Physics.SphereCast(pivot, cameraRadius, desiredDirection, out hit, _desiredZoom, collisionLayers))
        {
            return hit.distance - 0.1f;
        }
        
        return _desiredZoom;
    }
}