using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class Characters : MonoBehaviour
{

    public static bool GameOver = false;

    protected Rigidbody rb;
    protected Animator anim;

    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("UI Settings")]
    [SerializeField] private UIDocument healthUIDocument;
    [SerializeField] private string barName;
    private ProgressBar healthBar;

    [Header("Shooting")]
    [SerializeField] protected Transform shootPoint;

    [Header("Sound")]
    [SerializeField] protected SoundManager sound;

    [SerializeField]
    protected GameObject BloodManager;

    // ---- Win UI ----
    private VisualElement winContainer;
    private Label winText;
    private Button newGameButton;

    // Make sure win screen shows only ONCE
    private static bool winShown = false;


    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
    }


    protected virtual void Start()
    {
        currentHealth = maxHealth;

        if (healthUIDocument != null)
        {
            var root = healthUIDocument.rootVisualElement;
            healthBar = root.Q<ProgressBar>(barName);

            if (healthBar != null)
            {
                healthBar.highValue = maxHealth;
                healthBar.value = currentHealth;
            }

            // Get Win UI
            winContainer = root.Q<VisualElement>("WinBox");
            winText = root.Q<Label>("WinText");
            newGameButton = root.Q<Button>("NewGame");

            // Hide until someone dies
            if (winContainer != null)
                winContainer.style.display = DisplayStyle.None;

            if (newGameButton != null)
                newGameButton.clicked += RestartGame;
        }
    }


    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        UpdateHealthBar();

        if (currentHealth == 0)
            Die();
    }


    private void UpdateHealthBar()
    {
        if (healthBar != null)
            healthBar.value = currentHealth;
    }


    protected virtual void Die()
    {
        anim.SetTrigger("Dead");

        // Show win screen only ONCE
        if (!winShown)
        {
            winShown = true;
            ShowWinScreen();
        }

        Destroy(gameObject, 3f);
    }


    private void ShowWinScreen()
    {
        if (winContainer != null)
            winContainer.style.display = DisplayStyle.Flex;

        if (winText != null)
        {
            winText.text = CompareTag("Player") ? "Enemy Wins!" : "Player Wins!";
        }

        GameOver = true; // <-- Disable gameplay
    }


    private void RestartGame()
    {
        GameOver = false;
        winShown = false; // reset
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
