using UnityEngine;

public class TouchDrag : MonoBehaviour
{
    [Header("Drag Settings")]
    [SerializeField] private float dragSpeed = 1f;
    [SerializeField] private bool dragOnXZPlane = true;
    [SerializeField] private bool dragOnXYPlane = false;
    [SerializeField] private bool dragOnYZPlane = false;
    [SerializeField] private LayerMask dragLayer = ~0;
    
    [Header("Offset Settings")]
    [SerializeField] private bool maintainOffset = true;
    [SerializeField] private float offsetDistance = 1f;
    
    private Camera _mainCamera;
    private bool _isDragging;
    private Vector3 _offset;
    private Plane _dragPlane;
    
    private void Awake()
    {
        _mainCamera = Camera.main;
        if (_mainCamera == null)
        {
            Debug.LogError("TouchDrag: No main camera found!");
        }
    }
    
    private void Update()
    {
        if (Input.touchCount > 0)
        {
            HandleTouch();
        }
        else
        {
            _isDragging = false;
        }
    }
    
    private void HandleTouch()
    {
        Touch touch = Input.GetTouch(0);
        
        switch (touch.phase)
        {
            case TouchPhase.Began:
                if (IsTouchOnObject(touch.position))
                {
                    StartDrag(touch.position);
                }
                break;
                
            case TouchPhase.Moved:
                if (_isDragging)
                {
                    Drag(touch.position);
                }
                break;
                
            case TouchPhase.Ended:
            case TouchPhase.Canceled:
                _isDragging = false;
                break;
        }
    }
    
    private bool IsTouchOnObject(Vector2 touchPosition)
    {
        if (_mainCamera == null) return false;
        
        Ray ray = _mainCamera.ScreenPointToRay(touchPosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, dragLayer))
        {
            return hit.transform == transform || hit.transform.IsChildOf(transform);
        }
        
        return false;
    }
    
    private void StartDrag(Vector2 touchPosition)
    {
        _isDragging = true;
        
        // Create drag plane based on settings
        Vector3 planeNormal = Vector3.up;
        
        if (dragOnXZPlane)
            planeNormal = Vector3.up;
        else if (dragOnXYPlane)
            planeNormal = Vector3.forward;
        else if (dragOnYZPlane)
            planeNormal = Vector3.right;
        
        _dragPlane = new Plane(planeNormal, transform.position);
        
        // Calculate offset
        if (maintainOffset)
        {
            Ray ray = _mainCamera.ScreenPointToRay(touchPosition);
            
            if (_dragPlane.Raycast(ray, out float distance))
            {
                Vector3 hitPoint = ray.GetPoint(distance);
                _offset = transform.position - hitPoint;
            }
            else
            {
                _offset = Vector3.zero;
            }
        }
        else
        {
            Ray ray = _mainCamera.ScreenPointToRay(touchPosition);
            
            if (_dragPlane.Raycast(ray, out float distance))
            {
                Vector3 hitPoint = ray.GetPoint(distance);
                _offset = transform.position - hitPoint;
                _offset = _offset.normalized * offsetDistance;
            }
            else
            {
                _offset = Vector3.zero;
            }
        }
    }
    
    private void Drag(Vector2 touchPosition)
    {
        if (_mainCamera == null) return;
        
        Ray ray = _mainCamera.ScreenPointToRay(touchPosition);
        
        if (_dragPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            Vector3 targetPosition = hitPoint + _offset;
            
            // Apply drag speed
            if (dragSpeed != 1f)
            {
                targetPosition = Vector3.Lerp(transform.position, targetPosition, dragSpeed * Time.deltaTime);
            }
            
            transform.position = targetPosition;
        }
    }
    
    // Mouse support for editor testing
    private void OnMouseDown()
    {
        if (_mainCamera != null)
        {
            StartDrag(Input.mousePosition);
        }
    }
    
    private void OnMouseDrag()
    {
        if (_isDragging && _mainCamera != null)
        {
            Drag(Input.mousePosition);
        }
    }
    
    private void OnMouseUp()
    {
        _isDragging = false;
    }
}
