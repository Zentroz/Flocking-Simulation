using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    private Camera _camera;

    [Header("Scroll")]
    [SerializeField] private float scrollSpeed;
    [SerializeField] private float minOrthographicSize;
    [SerializeField] private float maxOrthographicSize;

    [Header("Move")]
    [SerializeField] private float moveSpeed;
    private bool isHoldingLeftClick;

    void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    void Update()
    {
        if (!isHoldingLeftClick && Input.GetKeyDown(KeyCode.Mouse0) && !EventSystem.current.IsPointerOverGameObject()) isHoldingLeftClick = true;
        if (!Input.GetKey(KeyCode.Mouse0)) isHoldingLeftClick = false;

        OnScroll();
        OnMove();
    }

    private void OnScroll()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;

        float delta = Input.mouseScrollDelta.y;
        _camera.orthographicSize = Mathf.Clamp(_camera.orthographicSize - delta * scrollSpeed * Time.deltaTime, minOrthographicSize, maxOrthographicSize);
    }
    private void OnMove()
    {
        if (!isHoldingLeftClick) return;
        transform.position = transform.position - Input.mousePositionDelta * moveSpeed * _camera.orthographicSize * Time.deltaTime;
    }
}