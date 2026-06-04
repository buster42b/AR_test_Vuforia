using UnityEngine;

public class TouchRotation : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 1f;
    [SerializeField] private bool invertRotation = false;
    
    [Header("Touch Settings")]
    [SerializeField] private bool requireTouchOnObject = false;
    [SerializeField] private LayerMask touchLayer = ~0;
    
    private Vector2 _lastTouchPosition;
    private bool _isTouching;
    
    private void Update()
    {
        if (Input.touchCount > 0)
        {
            HandleTouch();
        }
        else
        {
            _isTouching = false;
        }
    }
    
    private void HandleTouch()
    {
        Touch touch = Input.GetTouch(0);
        
        if (touch.phase == TouchPhase.Began)
        {
            if (requireTouchOnObject)
            {
                if (!IsTouchOnObject(touch.position))
                    return;
            }
            
            _lastTouchPosition = touch.position;
            _isTouching = true;
        }
        else if (touch.phase == TouchPhase.Moved && _isTouching)
        {
            Vector2 currentPosition = touch.position;
            Vector2 deltaPosition = currentPosition - _lastTouchPosition;
            
            float rotationAmount = deltaPosition.x * rotationSpeed * Time.deltaTime;
            
            if (invertRotation)
                rotationAmount *= -1;
            
            transform.Rotate(Vector3.up, rotationAmount, Space.World);
            
            _lastTouchPosition = currentPosition;
        }
        else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            _isTouching = false;
        }
    }
    
    private bool IsTouchOnObject(Vector2 touchPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(touchPosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, touchLayer))
        {
            return hit.transform == transform || hit.transform.IsChildOf(transform);
        }
        
        return false;
    }
    
    private void OnMouseDrag()
    {
        // Fallback for mouse input in editor
        float rotationAmount = Input.GetAxis("Mouse X") * rotationSpeed;
        
        if (invertRotation)
            rotationAmount *= -1;
        
        transform.Rotate(Vector3.up, rotationAmount, Space.World);
    }
}
