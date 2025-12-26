using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mediapipe.Unity
{
    public class WebCamSource : ImageSource
    {
        private WebCamTexture _webCamTexture;
        private int _preferredWidth;
        private ResolutionStruct[] _defaultAvailableResolutions;

        // CS1729 Hatasını Çözen Orijinal Constructor
        public WebCamSource(int preferredWidth, ResolutionStruct[] defaultAvailableResolutions)
        {
            _preferredWidth = preferredWidth;
            _defaultAvailableResolutions = defaultAvailableResolutions;
        }

        // --- ZORUNLU ÜYELER (ABSTRACT MEMBERS) ---
        public override string sourceName => _webCamTexture != null ? _webCamTexture.deviceName : null;
        public override int textureWidth => _webCamTexture != null ? _webCamTexture.width : 0;
        public override int textureHeight => _webCamTexture != null ? _webCamTexture.height : 0;
        public override bool isPrepared => _webCamTexture != null && _webCamTexture.width > 100;
        public override bool isPlaying => _webCamTexture != null && _webCamTexture.isPlaying;

        // CS1715 Çözümü: Tip 'ResolutionStruct[]'
        public override ResolutionStruct[] availableResolutions => _defaultAvailableResolutions ??
            new ResolutionStruct[] { new ResolutionStruct(640, 480, 30) };

        public override string[] sourceCandidateNames => WebCamTexture.devices.Select(device => device.name).ToArray();

        // --- METODLAR ---
        public override IEnumerator Play()
        {
            if (_webCamTexture == null && WebCamTexture.devices.Length > 0)
            {
                _webCamTexture = new WebCamTexture();
            }

            if (_webCamTexture != null)
            {
                _webCamTexture.Play();
                yield return new WaitUntil(() => _webCamTexture.width > 100);
            }
        }

        public override void SelectSource(int sourceIndex)
        {
            if (WebCamTexture.devices.Length > sourceIndex)
            {
                Stop();
                _webCamTexture = new WebCamTexture(WebCamTexture.devices[sourceIndex].name);
            }
        }

        public override void Pause() { if (_webCamTexture != null) _webCamTexture.Pause(); }

        // CS0508 Çözümü: IEnumerator dönüş tipi
        public override IEnumerator Resume()
        {
            if (_webCamTexture != null) _webCamTexture.Play();
            yield return null;
        }

        public override void Stop() { if (_webCamTexture != null) _webCamTexture.Stop(); }

        public override Texture GetCurrentTexture() => _webCamTexture;
    }
}