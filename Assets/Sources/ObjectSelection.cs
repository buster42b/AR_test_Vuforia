using UnityEngine;
using UnityEngine.Events;

public class ObjectSelection : MonoBehaviour
{
    [Header("Selection Events")]
    [SerializeField] private UnityEvent onSelected;
    [SerializeField] private UnityEvent onDeselected;
    
    [Header("Selection Settings")]
    [SerializeField] private LayerMask selectionLayer = ~0;
    [SerializeField] private bool deselectOnEmptySpace = true;
    
    private static ObjectSelection _currentSelection;
    private bool _isSelected;
    
    public bool IsSelected => _isSelected;
    
    private void Update()
    {
        if (Input.touchCount > 0)
        {
            HandleTouch();
        }
        else if (Input.GetMouseButtonDown(0))
        {
            HandleMouseClick();
        }
    }
    
    private void HandleTouch()
    {
        Touch touch = Input.GetTouch(0);
        
        if (touch.phase == TouchPhase.Began)
        {
            HandleInputAtPosition(touch.position);
        }
    }
    
    private void HandleMouseClick()
    {
        HandleInputAtPosition(Input.mousePosition);
    }
    
    private void HandleInputAtPosition(Vector2 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, selectionLayer))
        {
            ObjectSelection hitSelection = hit.transform.GetComponent<ObjectSelection>();
            
            if (hitSelection != null)
            {
                if (hitSelection == this)
                {
                    // Touched this object
                    if (!_isSelected)
                    {
                        Select();
                    }
                }
                else
                {
                    // Touched a different selectable object
                    if (_isSelected)
                    {
                        Deselect();
                    }
                    hitSelection.Select();
                }
            }
            else if (deselectOnEmptySpace && _isSelected)
            {
                // Touched a non-selectable object
                Deselect();
            }
        }
        else if (deselectOnEmptySpace && _isSelected)
        {
            // Touched empty space
            Deselect();
        }
    }
    
    public void Select()
    {
        if (_isSelected) return;
        
        // Deselect current selection if it's not this
        if (_currentSelection != null && _currentSelection != this)
        {
            _currentSelection.Deselect();
        }
        
        _isSelected = true;
        _currentSelection = this;
        onSelected?.Invoke();
    }
    
    public void Deselect()
    {
        if (!_isSelected) return;
        
        _isSelected = false;
        
        if (_currentSelection == this)
        {
            _currentSelection = null;
        }
        
        onDeselected?.Invoke();
    }
    
    private void OnDestroy()
    {
        if (_isSelected)
        {
            Deselect();
        }
    }
}
