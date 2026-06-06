using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;

    [SerializeField] private float playerSpeed = 5f;

    [SerializeField] private float smoothTime = 0.1f;
    [SerializeField] private float gravity = -9.81f;

    private Vector2 currentSmoothInput;
    private Vector2 smoothVelocity;
    private Vector2 moveInput;
    private float verticalVelocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    // Update is called once per frame
    void Update()
    {
        // если игрок проваливается, то загружается сцена меню с сообщением о проигрыше
        if(characterController.transform.position.y < -10f)
        {
            MenuActions.hasLose = true;
            SceneManager.LoadScene(0);
        }

        // сглаживание сырых значений для плавной анимации
        currentSmoothInput.x = Mathf.SmoothDamp(currentSmoothInput.x, moveInput.x, ref smoothVelocity.x, smoothTime);
        currentSmoothInput.y = Mathf.SmoothDamp(currentSmoothInput.y, moveInput.y, ref smoothVelocity.y, smoothTime);

        if (characterController.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 moveDirection =
            transform.forward * currentSmoothInput.y * playerSpeed +
            transform.right * currentSmoothInput.x * playerSpeed;

        moveDirection.y = verticalVelocity;
        if (moveDirection.magnitude > 0.1f)
        {
            float targetAngle = cameraTransform.eulerAngles.y;

            transform.rotation = Quaternion.Euler(0, targetAngle, 0);
        }

        characterController.Move(moveDirection * Time.deltaTime);

        // воспроизведение анимации ходьбы
        animator.SetFloat("x", currentSmoothInput.x);
        animator.SetFloat("y", currentSmoothInput.y);

        // проверки на падение(для анимации)
        animator.SetBool("isGrounded", characterController.isGrounded);
    }
}
