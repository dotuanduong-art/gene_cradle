using System.Linq;
using NUnit.Framework;
using Unity.Cinemachine;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Gene.Tests.EditMode
{
    // TDD §8 camera settings for the camera in Boot.unity.
    public class BootCameraTests
    {
        private const string BootPath = "Assets/_Project/Scenes/Boot.unity";

        private static T FindInBoot<T>() where T : Component
        {
            var scene = EditorSceneManager.OpenScene(BootPath);
            return scene.GetRootGameObjects().Select(go => go.GetComponentInChildren<T>(true)).FirstOrDefault(c => c);
        }

        [Test]
        public void PixelPerfectCamera_MatchesTdd()
        {
            var ppc = FindInBoot<PixelPerfectCamera>();

            Assert.IsNotNull(ppc, "No Pixel Perfect Camera in Boot");
            Assert.AreEqual(16, ppc.assetsPPU);
            Assert.AreEqual(640, ppc.refResolutionX);
            Assert.AreEqual(360, ppc.refResolutionY);
            Assert.AreEqual(PixelPerfectCamera.CropFrame.None, ppc.cropFrame);
            Assert.AreEqual(PixelPerfectCamera.GridSnapping.UpscaleRenderTexture, ppc.gridSnapping);
            Assert.IsNotNull(ppc.GetComponent<CinemachineBrain>(), "Camera needs a CinemachineBrain");
        }

        [Test]
        public void CinemachineCamera_HasPixelPerfectExtension()
        {
            var cam = FindInBoot<CinemachineCamera>();

            Assert.IsNotNull(cam, "No Cinemachine Camera in Boot");
            Assert.IsNotNull(cam.GetComponent<CinemachinePixelPerfect>());
        }
    }
}
