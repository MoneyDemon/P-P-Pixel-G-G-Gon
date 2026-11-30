using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif


public class ChibiAimAtMouse2D : MonoBehaviour
{
    [SerializeField] private Transform characterVisual;
    [SerializeField] private Camera aimCamera;
    [SerializeField] private float rotationOffset;

    private void Awake()
    {
        if (characterVisual == null) characterVisual = transform;
        if (aimCamera == null) aimCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (aimCamera == null || characterVisual == null) return;

        Vector2 mousePosition;

        if (Mouse.current == null) return;
        mousePosition = Mouse.current.position.ReadValue();


        float cameraDistance = Mathf.Abs(aimCamera.transform.position.z - characterVisual.position.z);
        Vector3 screenPosition = new Vector3(mousePosition.x, mousePosition.y, cameraDistance);

        Vector3 mouseWorld = aimCamera.ScreenToWorldPoint(screenPosition);
        Vector2 direction = mouseWorld - characterVisual.position;
        if (direction.sqrMagnitude < 0.0001f) return;
        if(Time.timeScale == 1)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            characterVisual.rotation = Quaternion.Euler(0f, 0f, angle + rotationOffset);
        }
        
    }
}
