using System;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif


public class ChibiGunnerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 4f;
    [SerializeField, Min(1f)] private float walkFramesPerSecond = 10f;

    [Header("Aiming")]
    [SerializeField] private Camera aimCamera;
    [SerializeField] private Transform visualRoot;
    [SerializeField] private float aimAngleOffset;

    [Header("Sprite Layers")]
    [SerializeField] private SpriteRenderer bodyRenderer;
    [SerializeField] private SpriteRenderer gunForegroundRenderer;

    private Sprite[] bodyWalkFrames = Array.Empty<Sprite>();
    private Sprite[] gunWalkFrames = Array.Empty<Sprite>();
    private int currentFrame = -1;

    private void Awake()
    {
        if (aimCamera == null)
            aimCamera = Camera.main;

        if (visualRoot == null)
            visualRoot = transform.Find("VisualRoot");

        if (bodyRenderer == null)
        {
            Transform body = transform.Find("VisualRoot/Body");
            if (body != null)
                bodyRenderer = body.GetComponent<SpriteRenderer>();
        }

        if (gunForegroundRenderer == null)
        {
            Transform gun = transform.Find("VisualRoot/GunForeground");
            if (gun != null)
                gunForegroundRenderer = gun.GetComponent<SpriteRenderer>();
        }

        bodyWalkFrames = Resources.LoadAll<Sprite>("ChibiGunner/BodyWalk");
        gunWalkFrames = Resources.LoadAll<Sprite>("ChibiGunner/GunWalk");
        Array.Sort(bodyWalkFrames, (a, b) => string.CompareOrdinal(a.name, b.name));
        Array.Sort(gunWalkFrames, (a, b) => string.CompareOrdinal(a.name, b.name));

        if (visualRoot == null)
        {
            Debug.LogError("ChibiGunner: VisualRoot is missing. Check the player prefab hierarchy.", this);
            enabled = false;
            return;
        }

        if (bodyRenderer == null)
        {
            Debug.LogError("ChibiGunner: Body SpriteRenderer is missing. Check the prefab hierarchy.", this);
            enabled = false;
            return;
        }

        if (bodyWalkFrames.Length == 0)
        {
            Debug.LogError("ChibiGunner: No body frames found. Keep BodyWalk under Resources/ChibiGunner.", this);
            enabled = false;
            return;
        }

        if (gunForegroundRenderer != null && gunWalkFrames.Length != bodyWalkFrames.Length)
        {
            Debug.LogWarning("ChibiGunner: Gun and body frame counts differ. Gun animation will stay on its first frame.", this);
        }

        SetAnimationFrame(0);
    }

    private void Update()
    {
        // Movement changes only the player root. It never controls the facing direction.
        Vector2 movement = ReadMovementInput();
        if (movement.sqrMagnitude > 1f)
            movement.Normalize();

        transform.position += (Vector3)(movement * moveSpeed * Time.deltaTime);

        // Walk animation runs while moving; the mouse aim runs separately in LateUpdate.
        if (movement.sqrMagnitude > 0.001f)
        {
            int frame = Mathf.FloorToInt(Time.time * walkFramesPerSecond) % bodyWalkFrames.Length;
            SetAnimationFrame(frame);
        }
        else
        {
            SetAnimationFrame(0);
        }
    }

    private void LateUpdate()
    {
        // Always aim every frame, including all frames of the walking animation.
        AimVisualsAtMouse();
    }

    private void SetAnimationFrame(int frame)
    {
        if (frame == currentFrame)
            return;

        currentFrame = frame;
        bodyRenderer.sprite = bodyWalkFrames[frame];

        if (gunForegroundRenderer != null && gunWalkFrames.Length > 0)
        {
            int gunFrame = gunWalkFrames.Length == bodyWalkFrames.Length
                ? frame
                : Mathf.Min(frame, gunWalkFrames.Length - 1);
            gunForegroundRenderer.sprite = gunWalkFrames[gunFrame];
        }
    }

    private void AimVisualsAtMouse()
    {
        if (aimCamera == null)
            aimCamera = Camera.main;

        if (aimCamera == null || visualRoot == null || !TryReadMousePosition(out Vector2 mouseScreenPosition))
            return;

        // Raycast the mouse onto the player's 2D world plane. This works with both
        // orthographic and perspective cameras as long as the game uses the XY plane.
        Ray mouseRay = aimCamera.ScreenPointToRay(mouseScreenPosition);
        Plane playerPlane = new Plane(Vector3.forward, visualRoot.position);

        if (!playerPlane.Raycast(mouseRay, out float enter))
            return;

        Vector3 mouseWorldPosition = mouseRay.GetPoint(enter);
        Vector2 direction = (Vector2)(mouseWorldPosition - visualRoot.position);
        if (direction.sqrMagnitude < 0.0001f)
            return;

        // Artwork's forward direction is local +X. The whole visual rig turns,
        // keeping the body facing and the foreground gun aligned with the cursor.
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + aimAngleOffset;
        visualRoot.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private Vector2 ReadMovementInput()
    {
        Vector2 value = Vector2.zero;
        bool receivedInput = false;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            float x = 0f;
            float y = 0f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;
            value = new Vector2(x, y);
            receivedInput = true;
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (!receivedInput)
        {
            value = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            receivedInput = true;
        }
#endif

        return receivedInput ? Vector2.ClampMagnitude(value, 1f) : Vector2.zero;
    }

    private bool TryReadMousePosition(out Vector2 screenPosition)
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
        {
            screenPosition = Mouse.current.position.ReadValue();
            return true;
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        screenPosition = Input.mousePosition;
        return true;
#else
        screenPosition = Vector2.zero;
        return false;
#endif
    }

    private void OnValidate()
    {
        moveSpeed = Mathf.Max(0f, moveSpeed);
        w...

< ...etc...>