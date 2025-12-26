using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic; // Listeler ve Shuffle işlemi için gerekli

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Referansları")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public GameObject startPanel;
    public GameObject gameOverPanel;
    public GameObject gameUIPanel;

    [Header("Oyun Ayarları")]
    // BURASI ÖNEMLİ: Unity Editör'de Size'ı 10 yapıp, 10 farklı küpü buraya sürükleyeceksin.
    public TargetObject[] allTargetObjects;

    public bool IsGameActive { get; private set; } = false;

    private float score = 0f;
    private float highScore = 0f;

    // Round Sistemi
    private int currentRound = 1;
    private float roundTimer = 0f;
    private float currentRoundDuration = 40f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        highScore = PlayerPrefs.GetFloat("HighScore", 0);
        UpdateUI();
    }

    void Start()
    {
        ShowStartScreen();
    }

    void Update()
    {
        if (!IsGameActive) return;

        roundTimer += Time.deltaTime;

        if (roundTimer >= currentRoundDuration)
        {
            NextRound();
        }
    }

    public void StartGame()
    {
        IsGameActive = true;
        score = 0;
        currentRound = 1;
        roundTimer = 0;
        currentRoundDuration = 40f;

        if (startPanel) startPanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (gameUIPanel) gameUIPanel.SetActive(true);

        SetupRound(currentRound);
    }

    void NextRound()
    {
        currentRound++;
        roundTimer = 0;
        currentRoundDuration += 10f;
        SetupRound(currentRound);
    }

    // --- YENİ ROUND KURULUMU (RASTGELE SEÇİM) ---
    void SetupRound(int round)
    {
        if (allTargetObjects == null || allTargetObjects.Length == 0) return;

        // 1. Önce sahnedeki tüm küpleri kapat (Temiz bir sayfa açıyoruz)
        foreach (var obj in allTargetObjects)
        {
            obj.gameObject.SetActive(false);
        }

        // 2. Bu tur kaç obje aktif olacak? (Maksimum 6'da sabitliyoruz)
        int objectsToActivate = Mathf.Clamp(round, 1, Mathf.Min(6, allTargetObjects.Length));

        // 3. RASTGELE SEÇİM MANTIĞI (SHUFFLE)
        // 0'dan 9'a kadar (toplam obje sayısı kadar) sayıların olduğu geçici bir liste yapıyoruz.
        List<int> availableIndices = new List<int>();
        for (int i = 0; i < allTargetObjects.Length; i++)
        {
            availableIndices.Add(i);
        }

        // Bu listeyi karıştırıyoruz (Kart destesi karıştırır gibi)
        for (int i = 0; i < availableIndices.Count; i++)
        {
            int temp = availableIndices[i];
            int randomIndex = Random.Range(i, availableIndices.Count);
            availableIndices[i] = availableIndices[randomIndex];
            availableIndices[randomIndex] = temp;
        }

        // 4. Zorluk Ayarlarını Belirle
        float newSpeed = 20f + (round * 5f);
        float newGracePeriod = Mathf.Max(3f, 10f - (round * 0.5f));

        // 5. Karıştırılmış listeden ilk 'N' tanesini seçip aktif ediyoruz
        for (int i = 0; i < objectsToActivate; i++)
        {
            int selectedIndex = availableIndices[i]; // Rastgele gelen sıradaki numara
            TargetObject selectedObj = allTargetObjects[selectedIndex];

            selectedObj.gameObject.SetActive(true);
            selectedObj.movementSpeed = newSpeed;
            selectedObj.maxGracePeriod = newGracePeriod;
            selectedObj.ResetTimer();
        }

        Debug.Log($"Round {round} Başladı! Aktif Obje Sayısı: {objectsToActivate}, Hız: {newSpeed}");
    }

    public void AddScore(float amount)
    {
        if (!IsGameActive) return;

        score += amount;
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetFloat("HighScore", highScore);
        }
        UpdateUI();
    }

    public void GameOver()
    {
        if (!IsGameActive) return;

        IsGameActive = false;

        if (gameOverPanel) gameOverPanel.SetActive(true);
        if (gameUIPanel) gameUIPanel.SetActive(false);

        foreach (var obj in allTargetObjects)
        {
            if (obj != null) obj.gameObject.SetActive(false);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = "Puan: " + Mathf.FloorToInt(score).ToString();
        if (highScoreText) highScoreText.text = "En Yüksek: " + Mathf.FloorToInt(highScore).ToString();
    }

    void ShowStartScreen()
    {
        if (startPanel) startPanel.SetActive(true);
        if (gameUIPanel) gameUIPanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);

        if (allTargetObjects != null)
        {
            foreach (var obj in allTargetObjects)
            {
                if (obj != null) obj.gameObject.SetActive(false);
            }
        }
    }
}