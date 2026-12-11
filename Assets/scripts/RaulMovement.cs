using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class RaulMovement : MonoBehaviour
{
    [Header("Velocidades")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float gravity = -9.81f;

    [Header("Inputs")]
    [SerializeField] private InputActionReference movements;
    [SerializeField] private InputActionReference mouse;

    [Header("Referencias")]
    [SerializeField] private Transform cameraTransform;

    [Header("AudioClips")]
    [SerializeField] AudioClip steps;
    [SerializeField] AudioClip scream;


    private CharacterController characterController;
    private float verticalVelocity;
    private float xRotation;
    private AudioSource audioS;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        audioS = GetComponent<AudioSource>();

        audioS.clip = steps;
        audioS.loop = true;
    }

    private void OnEnable()
    {
        if (movements == null || movements.action == null ||
            mouse == null || mouse.action == null || cameraTransform == null)
        {
            Debug.LogError(
                "RaulMovement: revisa Movements, Mouse y Camera Transform en el Inspector.",
                this);
            enabled = false;
            return;
        }

        movements.action.Enable();
        mouse.action.Enable();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        MoverCamara();

        if (characterController.enabled)
            MoverJugador();
    }

    private void MoverCamara()
    {
        Vector2 mouseDelta = mouse.action.ReadValue<Vector2>();

        // El jugador gira a la izquierda y a la derecha.
        transform.Rotate(Vector3.up * mouseDelta.x * mouseSensitivity);

        // Solo la cámara se inclina hacia arriba y hacia abajo.
        xRotation -= mouseDelta.y * mouseSensitivity;
        xRotation = Mathf.Clamp(xRotation, -75f, 75f);
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    private void MoverJugador()
    {
        Vector2 entrada = movements.action.ReadValue<Vector2>();
        Vector3 direccion = transform.right * entrada.x
                          + transform.forward * entrada.y;

        direccion = Vector3.ClampMagnitude(direccion, 1f);

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 movimiento = direccion * speed + Vector3.up * verticalVelocity;
        characterController.Move(movimiento * Time.deltaTime);

        Vector3 velocidad = characterController.velocity;
        bool seMueve = new Vector2(velocidad.x, velocidad.z).sqrMagnitude > 0.001f;
        bool caminando = entrada != Vector2.zero && seMueve && characterController.isGrounded;

        if (caminando && !audioS.isPlaying)
        {
            audioS.Play();
        }
        else if (!caminando && audioS.isPlaying)
        {
            audioS.Stop();
        }
    }


    private void OnDisable()
    {
        if (movements != null && movements.action != null)
            movements.action.Disable();

        if (mouse != null && mouse.action != null)
            mouse.action.Disable();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}