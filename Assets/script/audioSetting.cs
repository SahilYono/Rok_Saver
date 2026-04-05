using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class audioSetting : MonoBehaviour
{
    [Header("UI References")]
    public GameObject settingsPanel;
    public Button settingsButton;
    public Button audioToggleButton;
    public Button backButton;

    [Header("Audio Toggle Button Text")]
    public TextMeshProUGUI audioButtonText;

    [Header("Optional Audio Button Images")]
    public Sprite audioOnSprite;
    public Sprite audioOffSprite;
    public Image audioButtonImage;

    private bool isAudioOn = true;
    private float savedVolume = 1f;
    private static audioSetting instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAudioSettings();
        }
        else if (instance != this)
        {
            if (instance.gameObject.scene != this.gameObject.scene)
            {
                this.isAudioOn = instance.isAudioOn;
                this.savedVolume = instance.savedVolume;
                Destroy(instance.gameObject);
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
    }

    void Start()
    {
        SetupButtonListeners();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        ApplyAudioSettings();
        UpdateAudioButtonUI();
    }

    void SetupButtonListeners()
    {
        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveAllListeners();
            settingsButton.onClick.AddListener(ShowSettingsPanel);
        }

        if (audioToggleButton != null)
        {
            audioToggleButton.onClick.RemoveAllListeners();
            audioToggleButton.onClick.AddListener(ToggleAudio);
        }

        if (backButton != null)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(HideSettingsPanel);
        }
    }

    public void ShowSettingsPanel()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            Debug.Log("Settings panel opened");
        }
        else
        {
            Debug.LogWarning("Settings panel reference is null!");
        }
    }

    public void HideSettingsPanel()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
            Debug.Log("Settings panel closed");
        }
    }

    public void ToggleAudio()
    {
        isAudioOn = !isAudioOn;
        ApplyAudioSettings();
        SaveAudioSettings();
        UpdateAudioButtonUI();

        // Restart music from beginning when unmuting
        if (isAudioOn && AudioManager.Instance != null)
        {
            if (AudioManager.Instance.musicSource != null && AudioManager.Instance.musicSource.clip != null)
            {
                AudioManager.Instance.musicSource.Stop();
                AudioManager.Instance.musicSource.Play();
            }
        }

        Debug.Log($"Audio toggled: {(isAudioOn ? "ON" : "OFF")}");
    }

    private void ApplyAudioSettings()
    {
        if (isAudioOn)
        {
            AudioListener.volume = savedVolume;
        }
        else
        {
            AudioListener.volume = 0f;
        }
    }

    private void UpdateAudioButtonUI()
    {
        if (audioButtonText != null)
        {
            audioButtonText.text = isAudioOn ? "OFF" : "ON";
        }

        if (audioButtonImage != null)
        {
            if (isAudioOn && audioOnSprite != null)
            {
                audioButtonImage.sprite = audioOnSprite;
            }
            else if (!isAudioOn && audioOffSprite != null)
            {
                audioButtonImage.sprite = audioOffSprite;
            }
        }
    }

    private void SaveAudioSettings()
    {
        PlayerPrefs.SetInt("GameAudioOn", isAudioOn ? 1 : 0);
        PlayerPrefs.SetFloat("GameVolume", savedVolume);
        PlayerPrefs.Save();
        Debug.Log($"Audio settings saved: AudioOn={isAudioOn}");
    }

    private void LoadAudioSettings()
    {
        isAudioOn = PlayerPrefs.GetInt("GameAudioOn", 1) == 1;
        savedVolume = PlayerPrefs.GetFloat("GameVolume", 1f);
        Debug.Log($"Audio settings loaded: AudioOn={isAudioOn}");
    }

    [System.Obsolete]
    void OnLevelWasLoaded(int level)
    {
        ApplyAudioSettings();
        Invoke("SetupButtonListeners", 0.1f);
    }

    void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        if (settingsPanel == null || settingsButton == null)
        {
            StartCoroutine(FindUIReferencesCoroutine());
        }

        ApplyAudioSettings();
    }

    System.Collections.IEnumerator FindUIReferencesCoroutine()
    {
        yield return new WaitForEndOfFrame();

        if (settingsPanel == null)
        {
            GameObject foundPanel = GameObject.Find("SettingsPanel");
            if (foundPanel != null) settingsPanel = foundPanel;
        }

        if (settingsButton == null)
        {
            GameObject foundButton = GameObject.Find("SettingsButton");
            if (foundButton != null) settingsButton = foundButton.GetComponent<Button>();
        }

        if (audioToggleButton == null)
        {
            GameObject foundButton = GameObject.Find("AudioToggleButton");
            if (foundButton != null) audioToggleButton = foundButton.GetComponent<Button>();
        }

        if (backButton == null)
        {
            GameObject foundButton = GameObject.Find("BackButton");
            if (foundButton != null) backButton = foundButton.GetComponent<Button>();
        }

        if (audioButtonText == null)
        {
            GameObject foundText = GameObject.Find("AudioButtonText");
            if (foundText != null) audioButtonText = foundText.GetComponent<TextMeshProUGUI>();
        }

        SetupButtonListeners();
        UpdateAudioButtonUI();
    }

    public bool IsAudioOn()
    {
        return isAudioOn;
    }

    public void SetAudio(bool audioOn)
    {
        isAudioOn = audioOn;
        ApplyAudioSettings();
        SaveAudioSettings();
        UpdateAudioButtonUI();

        // Restart music from beginning when unmuting
        if (isAudioOn && AudioManager.Instance != null)
        {
            if (AudioManager.Instance.musicSource != null && AudioManager.Instance.musicSource.clip != null)
            {
                AudioManager.Instance.musicSource.Stop();
                AudioManager.Instance.musicSource.Play();
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && settingsPanel != null && settingsPanel.activeInHierarchy)
        {
            HideSettingsPanel();
        }
    }
}