using UnityEngine;
public class FirstPersonController : MonoBehaviour
{
    [SerializeField] CharacterController character;
    [SerializeField] Transform cameraPivot;
    [SerializeField] MobileJoystick joystick;
    [SerializeField] MobileLookArea lookArea;
    [SerializeField] float moveSpeed = 3.4f;
    [SerializeField] float gravity = -18f;
    [SerializeField] float lookSensitivity = .12f;
    float verticalVelocity, pitch;
    void Awake()
    {
        if (character == null) character = GetComponent<CharacterController>();
        if (cameraPivot == null && Camera.main != null) cameraPivot = Camera.main.transform;
    }
    void Update()
    {
        Vector2 input;
        if (Application.isMobilePlatform && joystick != null) input = joystick.Value;
        else input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Vector3 motion = transform.right * input.x + transform.forward * input.y;
        if (motion.sqrMagnitude > 1f) motion.Normalize();
        if (character.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        motion.y = verticalVelocity;
        character.Move(motion * moveSpeed * Time.deltaTime);

        if (Application.isMobilePlatform && lookArea != null)
        {
            Vector2 d = lookArea.ConsumeDelta();
            RotateView(d.x * lookSensitivity, d.y * lookSensitivity);
        }
        else if (Application.isEditor || !Application.isMobilePlatform)
        {
            if (Input.GetMouseButton(1))
                RotateView(Input.GetAxis("Mouse X") * 2f, Input.GetAxis("Mouse Y") * 2f);
        }
    }
    void RotateView(float x, float y)
    {
        transform.Rotate(Vector3.up * x);
        pitch = Mathf.Clamp(pitch - y, -80f, 80f);
        if (cameraPivot != null) cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
