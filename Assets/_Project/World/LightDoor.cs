using System.Linq;
using UnityEngine;

namespace Gene.World
{
    /// <summary>Opens (blocker off) once every plate is lit at the same time; stays open.</summary>
    public sealed class LightDoor : MonoBehaviour
    {
        [SerializeField] private LightPlate[] _plates;
        [SerializeField] private GameObject _blocker;

        private bool _open;

        private void FixedUpdate()
        {
            if (_open || _plates.Length == 0 || !_plates.All(p => p.IsLit)) return;
            _open = true;
            _blocker.SetActive(false);
        }
    }
}
