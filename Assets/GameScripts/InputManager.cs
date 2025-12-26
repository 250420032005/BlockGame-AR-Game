using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    [Header("Takip Edilecek Objeler")]
    // Buraya Canvas üzerindeki Image'ları (FingerCursor1, FingerCursor2) sürükleyeceksin.
    public Transform[] fingerCursors;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
}