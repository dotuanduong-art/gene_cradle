# PROGRESS — Build chapter 1 (Cambri) chơi được

Kế hoạch: prompt "Đổi kế hoạch: BỎ cửa playtest M0" (2026-12-01). Giai đoạn 0 → 6. Phiên sau đọc file này để làm tiếp.

## Giai đoạn 0 — Dọn việc cũ
- [x] `chore/live-editor-workflow`: đã merge từ trước (PR #15, #16).
- [x] Build playtest M0 và PLAN_M1: bỏ, không có file nào cần xóa.
- [x] PR CI (T12): chưa thấy nhánh trên remote; để nguyên.
- [x] 3 subagent (`.claude/agents/`): PR #17. Lưu ý: agent type tùy chỉnh chỉ nạp khi khởi động phiên; phiên này chạy vai trò bằng general-purpose + file vai trò.

## Giai đoạn 1 — Hệ thống lõi
- [x] Task 1 — Khung Ability, AbilityGate, Bứt cơ, Đào bùn, dòng chảy, thảm vi khuẩn, tường giả (Mắt kép). Nhánh `feature/abilities`. Làm: phiên chính. Review: reviewer (đạt). Test: EditMode 58/58, PlayMode 20/20.
  Mắt kép (vùng tối) và Mang mở rộng (oxy) nằm ở task 5.

- [x] Task 2 — Room, RoomTransition, RoomService (tải cộng thêm, Confiner2D), MapData + MapDataBuilder (menu Gene/Build Map Data), BrokenDoors. Phòng test ở `Scenes/Dev/Rooms`. Làm: phiên chính. Review: đạt (đã sửa: tắt vật lý người chơi + ẩn phòng cũ khi chuyển phòng). Test: EditMode 60/60, PlayMode 22/22.
  Boot `RoomService._map` để trống cho tới khi có `Map_Ch1.asset` (giai đoạn 4).

- [x] Task 3 — SaveStore (3 khe, .bak, ghi nguyên tử), GameSession (chơi mới/tiếp tục, ổ gen, chết → vỏ gen → hồi sinh), GeneCradle, GeneShell. Làm: phiên chính. Review: sửa xác chết vẫn trôi/chạm vật trong lúc chờ hồi sinh. Test: EditMode 65/65, PlayMode 27/27.

## Task tiếp theo
- Task 4 — Sinh khối (trần máu theo vùng), DNA, 6 đặc điểm (khóa theo kỷ), di sản gen. Nhánh `feature/economy`.

## Quyết định [AI-chốt, cần xem lại]
- D38–D43 trong `Docs/DECISIONS.md` (API năng lực, current_speed = 8, assembly World, cách Đào bùn, cấu trúc save, ổ gen/chết, respawn_delay = 1).

## Vấn đề còn mở
- Cần chơi thử: dash qua dòng chảy, Đào bùn trên tilemap thật, đi qua cửa có tường/sàn gần điểm xuất hiện (khi có graybox).
