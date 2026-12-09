using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Gerakan")]
    public float moveSpeed = 5f;

    [Header("Lompat")]
    public float jumpHeight = 1.5f;     // tinggi lompatan (meter)
    public float gravity = -20f;        // gravitasi (negatif)

    [Header("Mouse Look")]
    public float mouseSensitivity = 2f;
    public Transform cameraTransform;   // drag Main Camera ke sini di Inspector

    [Header("Yaw Keyboard")]
    public float yawSpeed = 90f;        // derajat per detik (tombol Q / E)

    [Header("Dorong Objek")]
    public float pushPower = 5f;        // gaya dorong ke Box & Bola

    private CharacterController controller;
    private float xRotation = 0f;       // untuk rotasi kamera (atas-bawah)
    private float verticalVelocity = 0f; // kecepatan vertikal untuk lompat & gravitasi

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            Debug.LogError("Tambahkan CharacterController ke GameObject Pemain!");
        }

        // kunci kursor di tengah layar
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        LookAroundWithMouse();
        MoveWithKeyboard();
    }

    void LookAroundWithMouse()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // yaw dari mouse (kiri-kanan)
        transform.Rotate(Vector3.up * mouseX);

        // yaw dari keyboard: Q = putar kiri, E = putar kanan
        float keyYaw = 0f;
        if (Input.GetKey(KeyCode.Q)) keyYaw -= 1f;
        if (Input.GetKey(KeyCode.E)) keyYaw += 1f;
        transform.Rotate(Vector3.up * keyYaw * yawSpeed * Time.deltaTime);

        // putar kamera (atas-bawah)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }
    }

    void MoveWithKeyboard()
    {
        // input WASD
        float moveX = Input.GetAxisRaw("Horizontal"); // A,D
        float moveZ = Input.GetAxisRaw("Vertical");   // W,S

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        move = move.normalized * moveSpeed;

        // reset kecepatan jatuh saat menyentuh tanah
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // lompat dengan Spasi
        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // terapkan gravitasi
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        // Move() butuh Time.deltaTime (berbeda dengan SimpleMove)
        controller.Move(move * Time.deltaTime);
    }

    // dipanggil ketika CharacterController menyentuh collider lain
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.rigidbody;

        // jika tidak ada rigidbody, tidak bisa didorong (Tiang1, Tiang2)
        if (body == null || body.isKinematic)
            return;

        // jangan dorong ke atas / bawah, hanya horizontal
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        body.AddForce(pushDir * pushPower, ForceMode.Impulse);
    }
}