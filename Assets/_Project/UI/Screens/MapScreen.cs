using System.Collections.Generic;
using System.Linq;
using Gene.Core;
using Gene.World;
using UnityEngine;
using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>
    /// The chapter map (Map action, pauses). One region at a time (TabLeft/TabRight; past the last region is the bestiary).
    /// Navigate moves the cursor room to room, Submit cycles the pin on that room (MapPins). Rooms are drawn from MapData by MapRect.
    /// The current-position marker sits at the middle of the current room (TODO: exact position inside the room).
    /// </summary>
    public sealed class MapScreen : UIScreen
    {
        private const float AreaWidth = 480f, AreaHeight = 216f; // matches .map-area in UI.uss
        private const float Dot = 6f;

        private static readonly Color ExploredFill = new Color32(0x2B, 0x48, 0x62, 0xFF);
        private static readonly Color Interactable = new Color32(0x8F, 0xE3, 0xFF, 0xFF);
        private static readonly Color Danger = new Color32(0xD9, 0x43, 0x4B, 0xFF);
        private static readonly Color Collectible = new Color32(0xF5, 0xD5, 0x47, 0xFF);
        // Pin kinds, same order as the strings map.pin.<name>; TODO(art): icons instead of colours.
        private static readonly string[] PinNames = { "secret", "enemy", "dna", "note", "door", "ability" };
        private static readonly Color[] PinColors =
        {
            new Color32(0xF5, 0xD5, 0x47, 0xFF), new Color32(0xD9, 0x43, 0x4B, 0xFF), new Color32(0x8F, 0xE3, 0xFF, 0xFF),
            new Color32(0xE8, 0xF0, 0xF7, 0xFF), new Color32(0xE0, 0x8A, 0x3C, 0xFF), new Color32(0x7F, 0xD6, 0x80, 0xFF),
        };

        private VisualElement _area;
        private Label _regionLabel;
        private Label _info;
        private readonly List<string> _regions = new();
        private int _regionIndex;
        private string _cursor;
        private string _message;
        private Dictionary<string, RoomVisibility> _visibility;

        public override ScreenId Id => ScreenId.Map;
        public override string OpenAction => "Map";

        protected override void OnBuilt()
        {
            _area = Root.Q("map-area");
            _regionLabel = Root.Q<Label>("region-name");
            _info = Root.Q<Label>("pin-info");
        }

        protected override void OnShow()
        {
            var map = Services.Get<RoomService>().Map;
            var data = Services.Get<GameSession>().Data;
            _regions.Clear();
            if (map) _regions.AddRange(map.Rooms.Select(r => r.Region).Distinct());
            _visibility = map ? MapVisibility.Compute(map.Rooms, data.ExploredRooms) : new Dictionary<string, RoomVisibility>();
            var current = Services.Get<RoomService>().Current;
            _regionIndex = current ? Mathf.Max(0, _regions.IndexOf(current.Region)) : 0;
            _cursor = current ? current.Id : null;
            _message = null;
            PickCursor();
            Redraw();
        }

        protected override void OnHide() => Services.Get<GameSession>().Save();

        protected override void OnLocaleChanged() => Redraw();

        public override void OnMapPressed() => Router.Close();

        public override void Tab(int direction)
        {
            var next = _regionIndex + direction;
            if (next >= _regions.Count)
            {
                if (Router.IsRegistered(ScreenId.Bestiary)) Router.Open(ScreenId.Bestiary);
                return;
            }
            if (next < 0) return;
            _regionIndex = next;
            _message = null;
            PickCursor();
            Redraw();
        }

        public override void Navigate(Vector2Int step)
        {
            var rooms = VisibleRooms().Select(r => (r.Id, r.MapRect.center)).ToList();
            if (rooms.Count == 0) return;
            _cursor = MapCursor.Move(rooms, _cursor, step);
            _message = null;
            Redraw();
        }

        public override void Submit()
        {
            if (_cursor == null) return;
            var data = Services.Get<GameSession>().Data;
            var room = Services.Get<RoomService>().Map.Find(_cursor);
            var result = MapPins.Cycle(data.Pins, data.ChapterId, room.Id, room.MapRect.center);
            _message = result == PinResult.Full ? Loc.Get("map.pins.full") : null;
            Redraw();
        }

        // Rooms of the shown region that are explored or outlined; the cursor never rests on a hidden room.
        private IEnumerable<RoomInfo> VisibleRooms() =>
            RegionRooms().Where(r => _visibility.TryGetValue(r.Id, out var v) && v != RoomVisibility.Hidden);

        private IEnumerable<RoomInfo> RegionRooms()
        {
            var map = Services.Get<RoomService>().Map;
            if (!map || _regions.Count == 0) return Enumerable.Empty<RoomInfo>();
            return map.Rooms.Where(r => r.Region == _regions[_regionIndex]);
        }

        private void PickCursor()
        {
            var visible = VisibleRooms().ToList();
            if (visible.Any(r => r.Id == _cursor)) return;
            _cursor = visible.Count > 0 ? visible[0].Id : null;
        }

        private void Redraw()
        {
            _area.Clear();
            var rooms = RegionRooms().ToList();
            if (rooms.Count == 0) return;
            var data = Services.Get<GameSession>().Data;
            _regionLabel.text = Loc.Get("map.region." + _regions[_regionIndex]);

            var xMin = rooms.Min(r => r.MapRect.xMin);
            var xMax = rooms.Max(r => r.MapRect.xMax);
            var yMin = rooms.Min(r => r.MapRect.yMin);
            var yMax = rooms.Max(r => r.MapRect.yMax);
            var scale = Mathf.Min(AreaWidth / (xMax - xMin), AreaHeight / (yMax - yMin));
            var offset = new Vector2((AreaWidth - (xMax - xMin) * scale) / 2f, (AreaHeight - (yMax - yMin) * scale) / 2f);
            Vector2 ToUi(Vector2 p) => new((p.x - xMin) * scale + offset.x, (yMax - p.y) * scale + offset.y); // map y points up

            foreach (var room in rooms)
            {
                var state = _visibility[room.Id];
                if (state == RoomVisibility.Hidden) continue;
                var rect = Place(new VisualElement(), ToUi(new Vector2(room.MapRect.xMin, room.MapRect.yMax)), room.MapRect.width * scale, room.MapRect.height * scale);
                if (state == RoomVisibility.Explored) rect.style.backgroundColor = ExploredFill;
                Border(rect, 1, Interactable);
                if (room.Id == _cursor) Border(rect, 2, Collectible);
                _area.Add(rect);
            }
            foreach (var room in rooms.Where(r => _visibility[r.Id] != RoomVisibility.Hidden))
                DrawBlockedDoors(room, data, ToUi);
            foreach (var pin in data.Pins.Where(p => p.Chapter == data.ChapterId && rooms.Any(r => r.Id == p.Room)))
                _area.Add(Marker(ToUi(pin.Position), Dot, PinColors[Mathf.Clamp(pin.Kind, 0, PinColors.Length - 1)], false));
            DrawMarkers(rooms, data, ToUi);

            var pinHere = data.Pins.Find(p => p.Chapter == data.ChapterId && p.Room == _cursor);
            var pinName = pinHere == null ? Loc.Get("map.pin.none") : Loc.Get("map.pin." + PinNames[Mathf.Clamp(pinHere.Kind, 0, PinNames.Length - 1)]);
            _info.text = _message ?? Loc.Fmt("map.info", pinName, MapPins.Count(data.Pins, data.ChapterId), MapPins.MaxPerChapter);
        }

        private void DrawBlockedDoors(RoomInfo room, SaveData data, System.Func<Vector2, Vector2> toUi)
        {
            var map = Services.Get<RoomService>().Map;
            foreach (var door in room.Doors)
            {
                if (door.Requires.Count == 0 || door.Requires.All(data.Abilities.Contains)) continue; // TODO: blink once when the ability is gained
                var target = map.Rooms.FirstOrDefault(r => r.Id == door.TargetRoom);
                if (target == null) continue;
                // TODO(art): the ability icon; for now a danger-coloured square on the room edge facing the target room.
                _area.Add(Marker(toUi(EdgeToward(room.MapRect, target.MapRect.center)), Dot, Danger, false));
            }
        }

        private void DrawMarkers(List<RoomInfo> rooms, SaveData data, System.Func<Vector2, Vector2> toUi)
        {
            Vector2? CenterOf(string roomId) => rooms.FirstOrDefault(r => r.Id == roomId)?.MapRect.center;
            if (CenterOf(data.CradleRoom) is { } cradle) _area.Add(Marker(toUi(cradle), Dot + 2f, Interactable, true));
            if (data.HasShell && CenterOf(data.Shell.Room) is { } shell) _area.Add(Marker(toUi(shell), Dot + 2f, Collectible, false));
            var current = Services.Get<RoomService>().Current;
            if (current && CenterOf(current.Id) is { } here) _area.Add(Marker(toUi(here), Dot + 2f, Color.white, false));
        }

        private static Vector2 EdgeToward(Rect rect, Vector2 target)
        {
            var d = target - rect.center;
            if (d == Vector2.zero) return rect.center;
            var tx = d.x != 0f ? rect.width / 2f / Mathf.Abs(d.x) : float.MaxValue;
            var ty = d.y != 0f ? rect.height / 2f / Mathf.Abs(d.y) : float.MaxValue;
            return rect.center + d * Mathf.Min(tx, ty);
        }

        private static VisualElement Place(VisualElement e, Vector2 topLeft, float width, float height)
        {
            e.pickingMode = PickingMode.Ignore;
            e.style.position = Position.Absolute;
            e.style.left = topLeft.x;
            e.style.top = topLeft.y;
            e.style.width = width;
            e.style.height = height;
            return e;
        }

        private static VisualElement Marker(Vector2 center, float size, Color color, bool diamond)
        {
            var e = Place(new VisualElement(), center - Vector2.one * size / 2f, size, size);
            e.style.backgroundColor = color;
            if (diamond) e.style.rotate = new Rotate(new Angle(45f));
            return e;
        }

        private static void Border(VisualElement e, float width, Color color)
        {
            e.style.borderTopWidth = e.style.borderBottomWidth = e.style.borderLeftWidth = e.style.borderRightWidth = width;
            e.style.borderTopColor = e.style.borderBottomColor = e.style.borderLeftColor = e.style.borderRightColor = color;
        }
    }
}
