using UnityEngine;
using UnityEngine.UI;
public class WebcamController : MonoBehaviour
{
    public RawImage screenDisplay;
    void Start()
    {
        WebCamTexture tex = new WebCamTexture();
        screenDisplay.texture = tex;
        tex.Play();
    }
}