using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.InputSystem;

namespace Gene.Tests.EditMode
{
    public class GameControlsTests
    {
        [Test]
        public void Gameplay_HasMoveBiteDash_BiteOnGamepadXAndKeyJ_DashOnR2AndShift()
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Player/GameControls.inputactions");
            var map = asset.FindActionMap("Gameplay", true);
            CollectionAssert.AreEquivalent(new[] { "Move", "Bite", "Dash" }, map.actions.Select(a => a.name));

            var bite = map.FindAction("Bite", true);
            Assert.AreEqual(InputActionType.Button, bite.type);
            CollectionAssert.AreEquivalent(new[] { "<Gamepad>/buttonWest", "<Keyboard>/j" }, bite.bindings.Select(b => b.path));

            var dash = map.FindAction("Dash", true); // GDD 4.1
            Assert.AreEqual(InputActionType.Button, dash.type);
            CollectionAssert.AreEquivalent(new[] { "<Gamepad>/rightTrigger", "<Keyboard>/leftShift" }, dash.bindings.Select(b => b.path));
        }
    }
}
