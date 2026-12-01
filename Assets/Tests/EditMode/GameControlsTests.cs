using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.InputSystem;

namespace Gene.Tests.EditMode
{
    public class GameControlsTests
    {
        [Test]
        public void Gameplay_HasMoveAndBite_BiteOnGamepadXAndKeyJ()
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Player/GameControls.inputactions");
            var map = asset.FindActionMap("Gameplay", true);
            CollectionAssert.AreEquivalent(new[] { "Move", "Bite" }, map.actions.Select(a => a.name));

            var bite = map.FindAction("Bite", true);
            Assert.AreEqual(InputActionType.Button, bite.type);
            CollectionAssert.AreEquivalent(new[] { "<Gamepad>/buttonWest", "<Keyboard>/j" }, bite.bindings.Select(b => b.path));
        }
    }
}
