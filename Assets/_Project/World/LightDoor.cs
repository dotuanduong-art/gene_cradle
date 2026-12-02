using System.Linq;
using Gene.Core;
using Gene.Evolution;
using UnityEngine;

namespace Gene.World
{
    /// <summary>Opens (blocker off) once every plate is lit at the same time; stays open, also after a reload (id in SaveData.OpenedDoors).</summary>
    public sealed class LightDoor : MonoBehaviour
    {
        [SerializeField] private string _id; // unique per chapter: light_<RoomId>
        [SerializeField] private LightPlate[] _plates;
        [SerializeField] private GameObject _blocker;

        private bool _open;

        private void Start()
        {
            if (string.IsNullOrEmpty(_id) || !Services.Get<EvolutionService>().Data.OpenedDoors.Contains(_id)) return;
            _open = true;
            _blocker.SetActive(false);
        }

        private void FixedUpdate()
        {
            if (_open || _plates.Length == 0 || !_plates.All(p => p.IsLit)) return;
            _open = true;
            _blocker.SetActive(false);
            var data = Services.Get<EvolutionService>().Data;
            if (!string.IsNullOrEmpty(_id) && !data.OpenedDoors.Contains(_id)) data.OpenedDoors.Add(_id);
            Services.Get<GameSession>().Save();
        }
    }
}
