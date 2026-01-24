using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target; 
    public float mouseSensitivity = 1.5f; 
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
    
    [Header("Aim Settings")]
    public Vector3 aimOffset = new Vector3(1.2f, 0.2f, -1.0f); 
    public float swayAmount = 0.05f; 
    public float swaySpeed = 2f;
    public float transitionSpeed = 10f; 

    private Vector3 _currentOffset; 
    private Vector3 _targetOffset;  

    private void Start()
    {
        _input = target.GetComponent<PlayerLocomotionInput>();
        _desiredZoom = zoomLimits.y;
        _currentZoom = _desiredZoom;
        Cursor.lockState = CursorLockMode.Locked;
        
        _targetOffset = Vector3.zero;
        _currentOffset = Vector3.zero;
    }

    private void LateUpdate()
    {
        if (_input == null) return;
        
        _desiredZoom -= _input.scrollInput * zoomSpeed * 0.01f;
        _desiredZoom = Mathf.Clamp(_desiredZoom, zoomLimits.x, zoomLimits.y);
        
        _yaw += _input.lookInput.x * mouseSensitivity;
        _pitch -= _input.lookInput.y * mouseSensitivity;
        _pitch = Mathf.Clamp(_pitch, -20f, 60f);

        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0);
        Vector3 targetPivot = target.position + Vector3.up * 1.5f;
        
        _currentOffset = Vector3.Lerp(_currentOffset, _targetOffset, Time.deltaTime * transitionSpeed);
        
        float swayX = (Mathf.PerlinNoise(Time.time * swaySpeed, 0) - 0.5f) * swayAmount;
        float swayY = (Mathf.PerlinNoise(0, Time.time * swaySpeed) - 0.5f) * swayAmount;
        Vector3 swayVector = new Vector3(swayX, swayY, 0);
        
        float adjustedZoom = CheckCameraCollision(targetPivot, rotation);
        _currentZoom = Mathf.Lerp(_currentZoom, adjustedZoom, Time.deltaTime * adjustmentSpeed);
        
        Vector3 combinedDirection = new Vector3(_currentOffset.x, _currentOffset.y, -_currentZoom + _currentOffset.z) + swayVector;
        
        transform.position = targetPivot + rotation * combinedDirection;
        transform.rotation = rotation; 
    }

    private float CheckCameraCollision(Vector3 pivot, Quaternion rotation)
    {
        Vector3 desiredDirection = rotation * new Vector3(_targetOffset.x, _targetOffset.y, -_desiredZoom);
        
        RaycastHit hit;
        if (Physics.SphereCast(pivot, cameraRadius, desiredDirection.normalized, out hit, _desiredZoom, collisionLayers))
        {
            return Mathf.Clamp(hit.distance, zoomLimits.x, zoomLimits.y);
        }
        
        return _desiredZoom;
    }
    
    public void SetAimView(bool isAiming)
    {
        _targetOffset = isAiming ? aimOffset : Vector3.zero;
    }
}