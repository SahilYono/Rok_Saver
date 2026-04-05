using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float thrustForce = 1f;
    public float maxSpeed = 5f;
    public GameObject boosterFlame;
    public GameObject explosionEffect;
    public Button restartButton;
    public Button mainMenuButton;
    public SCORE scoreScript;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        bool inputActive = false;
        Vector3 inputPosition = Vector3.zero;

        // Check for mobile touch input
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            inputActive = true;
            var touch = Touchscreen.current.primaryTouch;
            inputPosition = touch.position.ReadValue();
        }
        // If no touch input, check for mouse input
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            inputActive = true;
            inputPosition = Mouse.current.position.ReadValue();
        }

        if (inputActive)
        {
            // Convert screen position to world position
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(inputPosition);
            Vector2 direction = (worldPos - transform.position).normalized;

            transform.up = direction;
            rb.AddForce(direction * thrustForce);

            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }

        // Booster flame handling (pressed/released)
        bool inputJustPressed = false;
        bool inputJustReleased = false;

        if (Touchscreen.current != null)
        {
            var primaryTouch = Touchscreen.current.primaryTouch;
            inputJustPressed = primaryTouch.press.wasPressedThisFrame;
            inputJustReleased = primaryTouch.press.wasReleasedThisFrame;
        }

        if (!inputJustPressed && Mouse.current != null)
        {
            inputJustPressed = Mouse.current.leftButton.wasPressedThisFrame;
        }
        if (!inputJustReleased && Mouse.current != null)
        {
            inputJustReleased = Mouse.current.leftButton.wasReleasedThisFrame;
        }

        if (inputJustPressed)
        {
            boosterFlame.SetActive(true);
            // Start playing move sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayPlayerMove();
            }
        }
        else if (inputJustReleased)
        {
            boosterFlame.SetActive(false);
            // Stop playing move sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopPlayerMove();
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Stop move sound immediately
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopPlayerMove();
            AudioManager.Instance.PlayPlayerDestroy();
        }

        Destroy(gameObject);
        Instantiate(explosionEffect, transform.position, transform.rotation);

        GameObject[] allObstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obstacle in allObstacles)
        {
            Destroy(obstacle);
        }

        if (scoreScript != null)
        {
            scoreScript.OnPlayerDestroyed();
        }

        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(true);
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.gameObject.SetActive(true);
            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        }
        void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        void ReturnToMainMenu()
        {
            SceneManager.LoadScene("menu");
        }
    }

    
}