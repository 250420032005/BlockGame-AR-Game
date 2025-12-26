using UnityEngine;

public class TargetObject : MonoBehaviour
{
    [Header("Oyun Kuralları")]
    public float maxGracePeriod = 10f; // Kaç saniyede yok olsun?
    public float timeUntouched = 0f;   // Ne kadar süredir dokunulmuyor?

    [Header("Görsel Ayarlar")]
    public Color normalColor = Color.white; // Normal hali
    public Color hitColor = Color.green;    // Dokunuca parlayacağı renk

    [Header("Hareket Ayarları")]
    public Transform[] pathPoints;
    public float movementSpeed = 50f;
    public float rotationSpeed = 100f;

    [Header("Hit Ayarları")]
    public float hitDistanceThreshold = 100f;

    private int currentPathIndex = 0;
    private Renderer objRenderer;
    private bool isHovered = false; // O an el üzerinde mi?

    void Start()
    {
        objRenderer = GetComponent<Renderer>();

        // Başlangıçta normal renk
        if (objRenderer) objRenderer.material.color = normalColor;

        if (pathPoints != null && pathPoints.Length > 0)
        {
            // Z=80 sabitlemesi (Kamera önünde dursun diye)
            Vector3 startPos = pathPoints[0].position;
            startPos.z = 80f;
            transform.position = startPos;
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive) return;

        // 1. Dokunulma Durumu Kontrolü
        if (isHovered)
        {
            // El üzerindeyse süreyi sıfırla (Canlan!)
            timeUntouched = 0f;

            // Puan ver
            if (GameManager.Instance) GameManager.Instance.AddScore(10f * Time.deltaTime);
        }
        else
        {
            // El üzerinde DEĞİLSE süreyi artır (Ölüm sayacı)
            timeUntouched += Time.deltaTime;
        }

        // 2. Game Over Kontrolü (Tamamen görünmez olunca)
        if (timeUntouched >= maxGracePeriod)
        {
            if (GameManager.Instance) GameManager.Instance.GameOver();
            gameObject.SetActive(false);
        }

        // 3. Görsel Efektleri Güncelle (Burada şeffaflık hesaplanıyor)
        UpdateVisuals();

        // 4. Hareket ve Algılama
        MoveAlongPath();
        CheckForHit();
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    void UpdateVisuals()
    {
        if (objRenderer == null) return;

        // --- ŞEFFAFLIK HESABI (Can Damarı Burası) ---
        // timeUntouched arttıkça, alpha azalır.
        // Örnek: Süre 0 ise Alpha 1 (Tam Görünür). Süre 5 ise Alpha 0.5 (Yarı Hayalet).
        float alpha = Mathf.Clamp01(1f - (timeUntouched / maxGracePeriod));

        // Hangi rengi kullanacağız?
        Color targetColor = isHovered ? hitColor : normalColor;

        // Hesapladığımız şeffaflığı renge uygula
        targetColor.a = alpha;

        // Materyali güncelle
        objRenderer.material.color = targetColor;
    }

    void CheckForHit()
    {
        if (InputManager.Instance == null || InputManager.Instance.fingerCursors == null) return;

        Vector3 cubeScreenPos = Camera.main.WorldToScreenPoint(transform.position);
        bool foundHand = false;

        foreach (Transform finger in InputManager.Instance.fingerCursors)
        {
            if (finger == null || !finger.gameObject.activeSelf) continue;

            Vector3 fingerScreenPos = Camera.main.WorldToScreenPoint(finger.position);
            float distance = Vector2.Distance(new Vector2(cubeScreenPos.x, cubeScreenPos.y),
                                              new Vector2(fingerScreenPos.x, fingerScreenPos.y));

            if (distance < hitDistanceThreshold)
            {
                foundHand = true;
                break;
            }
        }
        isHovered = foundHand;
    }

    public void ResetTimer()
    {
        timeUntouched = 0f;
        isHovered = false;
        UpdateVisuals();
    }

    void MoveAlongPath()
    {
        if (pathPoints == null || pathPoints.Length == 0) return;

        Transform targetPoint = pathPoints[currentPathIndex];
        Vector3 targetPos = new Vector3(targetPoint.position.x, targetPoint.position.y, 80f);

        Vector3 currentPos = transform.position;
        currentPos.z = 80f;
        transform.position = currentPos;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, movementSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, targetPos) < 1.0f)
        {
            currentPathIndex = (currentPathIndex + 1) % pathPoints.Length;
        }
    }
}