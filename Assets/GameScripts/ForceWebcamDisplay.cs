using UnityEngine;
using UnityEngine.UI;
using Mediapipe.Unity;
using Mediapipe.Unity.Sample; // <--- İŞTE EKSİK OLAN SİHİRLİ ANAHTAR BU!

public class ForceWebcamDisplay : MonoBehaviour
{
    private RawImage _screen;

    void Start()
    {
        _screen = GetComponent<RawImage>();
    }

    void Update()
    {
        // ImageSourceProvider artık tanınacak çünkü yukarıya kütüphanesini ekledik.
        if (_screen != null && ImageSourceProvider.ImageSource != null)
        {
            Texture webcamTexture = ImageSourceProvider.ImageSource.GetCurrentTexture();

            // Texture varsa ve henüz atanmamışsa ata
            if (webcamTexture != null && _screen.texture != webcamTexture)
            {
                _screen.texture = webcamTexture;
                _screen.color = Color.white; // Resmi görünür yap

                // Eğer görüntü ters veya yan gelirse aşağıdaki satırı açabilirsin:
                // _screen.uvRect = new Rect(0, 1, 1, -1); 
            }
        }
    }
}