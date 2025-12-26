using System.Collections;
using System.Collections.Generic;
using Mediapipe.Tasks.Vision.HandLandmarker;
using UnityEngine;

namespace Mediapipe.Unity.Sample.HandLandmarkDetection
{
    public class HandLandmarkerRunner : VisionTaskApiRunner<HandLandmarker>
    {
        [Header("3D İmleç Ayarları")]
        public Transform[] fingerCursorObjects; // 3D objeler için Transform kullanıyoruz
        public float distanceFromCamera = 10f; // Objelerin kameradan uzaklığı
        public bool mirrorX = true;

        private HandLandmarkerResult _latestResult;
        private bool _newResultAvailable = false;
        private readonly object _lock = new object();

        [SerializeField] private HandLandmarkerResultAnnotationController _handLandmarkerResultAnnotationController;
        private Experimental.TextureFramePool _textureFramePool;
        public readonly HandLandmarkDetectionConfig config = new HandLandmarkDetectionConfig();

        public override void Stop()
        {
            base.Stop();
            _textureFramePool?.Dispose();
            _textureFramePool = null;
        }

        protected override IEnumerator Run()
        {
            config.NumHands = 2;
            yield return AssetLoader.PrepareAssetAsync(config.ModelPath);

            var options = config.GetHandLandmarkerOptions(config.RunningMode == Tasks.Vision.Core.RunningMode.LIVE_STREAM ? OnHandLandmarkDetectionOutput : null);
            taskApi = HandLandmarker.CreateFromOptions(options, GpuManager.GpuResources);
            var imageSource = ImageSourceProvider.ImageSource;

            yield return imageSource.Play();
            _textureFramePool = new Experimental.TextureFramePool(imageSource.textureWidth, imageSource.textureHeight, TextureFormat.RGBA32, 10);
            screen.Initialize(imageSource);
            SetupAnnotationController(_handLandmarkerResultAnnotationController, imageSource);

            var transformationOptions = imageSource.GetTransformationOptions();
            var imageProcessingOptions = new Tasks.Vision.Core.ImageProcessingOptions(rotationDegrees: (int)transformationOptions.rotationAngle);

            while (true)
            {
                if (isPaused) yield return new WaitWhile(() => isPaused);

                // ANA THREAD'de 3D pozisyon güncelleme
                if (_newResultAvailable)
                {
                    lock (_lock)
                    {
                        Update3DCursors(_latestResult);
                        _newResultAvailable = false;
                    }
                }

                if (!_textureFramePool.TryGetTextureFrame(out var textureFrame))
                {
                    yield return new WaitForEndOfFrame();
                    continue;
                }

                Image image = null;
                yield return new WaitForEndOfFrame();
                textureFrame.ReadTextureOnCPU(imageSource.GetCurrentTexture(), transformationOptions.flipHorizontally, transformationOptions.flipVertically);
                image = textureFrame.BuildCPUImage();
                textureFrame.Release();

                if (image != null && taskApi.runningMode == Tasks.Vision.Core.RunningMode.LIVE_STREAM)
                {
                    taskApi.DetectAsync(image, GetCurrentTimestampMillisec(), imageProcessingOptions);
                }
            }
        }

        private void OnHandLandmarkDetectionOutput(HandLandmarkerResult result, Image image, long timestamp)
        {
            _handLandmarkerResultAnnotationController.DrawLater(result);
            lock (_lock)
            {
                _latestResult = result;
                _newResultAvailable = true;
            }
        }

        private void Update3DCursors(HandLandmarkerResult result)
        {
            if (result.handLandmarks == null || fingerCursorObjects == null)
            {
                foreach (var obj in fingerCursorObjects) if (obj != null) obj.gameObject.SetActive(false);
                return;
            }

            for (int i = 0; i < fingerCursorObjects.Length; i++)
            {
                if (fingerCursorObjects[i] == null) continue;

                if (i < result.handLandmarks.Count)
                {
                    fingerCursorObjects[i].gameObject.SetActive(true);
                    var tip = result.handLandmarks[i].landmarks[8]; // Index Finger Tip

                    // 1. Normalize edilmiş koordinatları hazırla
                    float x = 1 - tip.x;
                    float y = 1 - tip.y;

                    // 2. Viewport koordinatını Dünya koordinatına çevir
                    // Z değeri kameradan ne kadar uzakta duracağını belirler
                    Vector3 viewportPos = new Vector3(x, y, distanceFromCamera);
                    Vector3 worldPos = Camera.main.ViewportToWorldPoint(viewportPos);

                    // 3. 3D objenin pozisyonunu güncelle
                    fingerCursorObjects[i].position = worldPos;
                }
                else
                {
                    fingerCursorObjects[i].gameObject.SetActive(false);
                }
            }
        }
    }
}