using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.InputSystem;

namespace Gene.Tests.EditMode
{
    public class GameControlsTests
    {
        [Test]
        public void Gameplay_HasMoveBiteDashAndMenuActions_BiteOnGamepadXAndKeyJ_DashOnR2AndShift()
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Player/GameControls.inputactions");
            var map = asset.FindActionMap("Gameplay", true);
            CollectionAssert.AreEquivalent(new[] { "Move", "Bite", "Dash", "Pause", "Map", "Interact" }, map.actions.Select(a => a.name));

            var bite = map.FindAction("Bite", true);
            Assert.AreEqual(InputActionType.Button, bite.type);
            CollectionAssert.AreEquivalent(new[] { "<Gamepad>/buttonWest", "<Keyboard>/j" }, bite.bindings.Select(b => b.path));

            var dash = map.FindAction("Dash", true); // GDD 4.1
            Assert.AreEqual(InputActionType.Button, dash.type);
            CollectionAssert.AreEquivalent(new[] { "<Gamepad>/rightTrigger", "<Keyboard>/leftShift" }, dash.bindings.Select(b => b.path));
        }

        [Test]
        public void Gameplay_MenuActions_AreOnEscStartTabSelectFAndEast()
        {
            var map = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Player/GameControls.inputactions").FindActionMap("Gameplay", true);
            CollectionAssert.AreEquivalent(new[] { "<Keyboard>/escape", "<Gamepad>/start" }, map.FindAction("Pause", true).bindings.Select(b => b.path));
            CollectionAssert.AreEquivalent(new[] { "<Keyboard>/tab", "<Gamepad>/select" }, map.FindAction("Map", true).bindings.Select(b => b.path));
            CollectionAssert.AreEquivalent(new[] { "<Keyboard>/f", "<Gamepad>/buttonEast" }, map.FindAction("Interact", true).bindings.Select(b => b.path));
        }

        [Test]
        public void UiMap_HasNavigateSubmitCancelTabsPauseMap()
        {
            var map = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Player/GameControls.inputactions").FindActionMap("UI", true);
            CollectionAssert.AreEquivalent(new[] { "Navigate", "Submit", "Cancel", "TabLeft", "TabRight", "Pause", "Map" }, map.actions.Select(a => a.name));
            Assert.AreEqual(InputActionType.Value, map.FindAction("Navigate", true).type);
            CollectionAssert.Contains(map.FindAction("Submit", true).bindings.Select(b => b.path), "<Gamepad>/buttonSouth");
            CollectionAssert.Contains(map.FindAction("Cancel", true).bindings.Select(b => b.path), "<Gamepad>/buttonEast");
            CollectionAssert.AreEquivalent(new[] { "<Keyboard>/q", "<Gamepad>/leftShoulder" }, map.FindAction("TabLeft", true).bindings.Select(b => b.path));
        }
    }
}
