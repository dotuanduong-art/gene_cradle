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

- [x] Task 4 — Sinh khối → ô máu (trần theo vùng), DNA, 6 đặc điểm khóa theo kỷ (`CanEquip`), di sản gen (`legacy_factor` 0,25), `EnemyKilled`, `PlayerTraits` (tốc độ, giáp, cắn, bất tử lao). Làm: implementer (sonnet) theo spec của phiên chính; phiên chính nhập Balance, gắn Boot, sửa 1 test thiếu DNA. Test: EditMode 81/81, PlayMode 33/33.
  Bán kính sáng, gai, hút sinh khối: đã tính trong `Stats`, áp ở task 5 / giai đoạn 2.

- [x] Task 5 — OxygenModel, HypoxicZone, DarkZone, PlayerOxygen (Mang mở rộng ×3), PlayerVision (Global Light 2D + vòng sáng quanh nhân vật, Mắt kép, Đốm phát sáng), `Room._ambient`. Làm: phiên chính. Test: EditMode 84/84, PlayMode 35/35.
  Sửa kèm: Rigidbody người chơi `NeverSleep` (đứng yên trong vùng thì không còn bị tính, oxy tự đầy lại).

PR: task 4 #21, task 5 #22.

**Giai đoạn 1 xong.** Hệ thống lõi đủ: năng lực + cổng, phòng + bản đồ, save 3 khe, kinh tế + đặc điểm, oxy + vùng tối.

## Giai đoạn 2 — Quái
- [x] Task 6 — `Enemy` (state machine enum: Idle, Patrol, Chase, Windup, Attack, Recover, Stunned, Dead), `Senses` (tầm + tầm nhìn, bỏ qua người chơi đang Đào bùn qua `Hurtbox.Hidden`), choáng theo ngưỡng (không khóa choáng), đẩy lùi, `ContactDamage`, `MeleeAttack`, `FlockAgent` + `FlockMath` (boids, tối đa 40/phòng). Importer đọc mọi dòng Kẻ địch + sheet mới `AI quái`. Làm: implementer (sonnet) theo spec phiên chính. Review: đạt (sửa thêm: rung tại chỗ khi đuổi, khóa choáng). Test: EditMode 93/93, PlayMode 44/44.
- [x] Task 7 — 10 loài: Marrella, Isoxys (khép vỏ), Bọ ba thùy (cuộn, chỉ pogo lọt), Sứa lược (trôi, phát sáng), Ottoia (phục kích dưới bùn), Hallucigenia (chặn đòn từ trên), Wiwaxia (vảy = giáp, vỡ khi choáng), Leanchoilia (quét xa), Haikouichthys hoang (bầy đuổi cắn), Vauxia (hút). `Health.Blocks`, `BottomCrawler`. Editor script `Gene/Build Enemy Prefabs` dựng sprite PH_ + prefab ở `Enemies/Species/<Loài>/`. Làm: implementer (sonnet); phiên chính sửa 1 lỗi biên dịch, dựng prefab. Review: sửa Vauxia giữ người chơi không thoát được, tầm đòn cận chiến tính cả trục y. Test: EditMode 96/96, PlayMode 56/56. PR #23 (task 6).
  Còn: Haikouichthys giật DNA (TODO, DNA chưa là vật rơi). Placeholder quái còn trơn (khối màu) — nâng ở giai đoạn 4.

**Giai đoạn 2 xong.**

## Giai đoạn 3
- [x] Fix — file save bị khóa: SaveStore thử lại 1 lần. PR #25. Làm: phiên chính. Review: sonnet đạt.
- [x] Fix — test bàn phím ảo cần Game view có focus: TestKeys bật `AllDeviceInputAlwaysGoesToGameView` trong lúc test. PR #26. Làm: phiên chính. Review: sonnet đạt.
- [x] Task 8a — Boss: khung Boss (vòng lặp báo trước → đòn → nghỉ, pha theo % máu, choáng ngắt đòn), Hurdia (húc / cào sỏi, húc đôi dưới 50%), Năm Mắt (vòi tóm + bấm Cắn để thoát / vòi quét), BossArena (đóng cửa, thắng thì lưu + thưởng năng lực), PlayerGrab, Projectile. Editor `Gene/Build Boss Prefabs`. Làm: phiên chính. Review opus: sửa 2 số viết cứng thành Balance (`boss_approach_timeout`, `hurdia_pebble_spread`), đòn lao bị chặn thì dừng, tắt boss reset vòng lặp. Test: EditMode 98/98, PlayMode 66/66. PR #27.


## Chỉ đạo thêm của người dùng (2026-12-01)
- Asset: tự dựng placeholder trước, nhưng phải **đầy đủ** (mỗi thứ game cần đều có hình thay thế, không bỏ trống). Được tìm mẹo trên mạng để dựng màn và UI/UX cho hoàn chỉnh.
- Ví dụ người dùng nêu: nền nhiều lớp, mỗi lớp trôi với tốc độ khác nhau khi nhân vật bơi. Art Bible §5 đã chốt 5 lớp: tiền cảnh 1,2 / gameplay 1,0 / trang trí gần 0,8 / nền giữa 0,5 / nền xa 0,2. Làm theo Art Bible (đủ 3 lớp nền người dùng nói, thêm tiền cảnh).
- Placeholder vẫn theo CLAUDE.md: hình học tạo bằng code, `Art/_Placeholder/PH_*`, màu lấy từ palette vùng.

- [x] Task 8b — cặp Amplectobelua (lao chéo; một con chết thì con kia nhanh ×1,3), Anomalocaris 3 pha (lao/quét càng → bật vùng tối, đánh từ bóng tối/tóm → tắt tối, lao 3 lần mất dấu khi người chơi đào, đuổi xuống vùng thiếu oxy rồi kiệt sức), đấu trường kết thúc chapter phát `ChapterCompleted`. Prefab PH Amplectobelua, Anomalocaris. Làm: phiên chính. Review opus: sửa đòn xen kẽ bị lặp sau choáng, thiếu đường oxy gây lỗi. Test: EditMode 98/98, PlayMode 73/73. PR #28.

**Giai đoạn 3 xong.**

## Giai đoạn 4
- [x] 4a — nền parallax 5 lớp (Art Bible §5), PNG placeholder theo palette từng vùng, prefab `PH_Background_<vùng>`. Làm: implementer (sonnet); phiên chính sửa 1 lỗi biên dịch test. Review sonnet: sửa mốc camera khi chuyển phòng. PR #29.
- [x] 4b — thành phần sự kiện: rương DNA, đền năng lực, cửa tắt, thảm sập, bùn H2S, lở bùn, bóng Anomalocaris, bàn/cửa ánh sáng; 4 dòng balance; `Gene/Build World Prefabs`. Làm: implementer (sonnet); phiên chính sửa fixture importer. Review sonnet: đạt. Test: EditMode 101/101, PlayMode 81/81. PR #30.
- [x] 4c — graybox chương 1: 26 phòng, 0 cửa hỏng, Boot dùng Map_Ch1. Làm: 3 implementer (sonnet) song song (khung+V1, V2+V3, V4+V5). Review sonnet: đạt. Test: EditMode 107/107, PlayMode 81/81. Cần chơi thử: sứa lược V4_03 có dẫn xuống bàn được không; dash qua dòng chảy V2_01; cổng G sát mép đấu trường; bầy Haikouichthys V2_03 có kẹt trong đá; lở bùn V3_03 60–90 s. Còn thiếu: PH xác trôi V5_01, biến thể ngũ giác V4_02.

## Giai đoạn 5
- [x] 5a — nền UI (PR #32): package Localization 1.5.14 (kéo theo Addressables), locale vi/en, chuỗi trong `Docs/Localization/UI.csv` (`Gene/Import UI Strings`), assembly Gene.UI (router, GamePause, scaler nguyên lần 640×360), màn Tiêu đề, Chọn khe, Tạm dừng, Kết thúc chapter (`Gene/Build UI`). Làm: implementer (sonnet). Review sonnet: đạt, đã sửa 2 ghi chú. Test: EditMode 133/133, PlayMode 87/87.
- [x] 5b — HUD, Bản đồ + ghim, Bách khoa, Menu tiến hóa, Cài đặt (5 nhóm, đổi phím, hỗ trợ). Làm: 3 implementer (sonnet) song song; phiên chính sửa 4 lỗi biên dịch sau khi gộp. Review sonnet: đạt. Test: EditMode 167/167, PlayMode 100/100 (2 lần liên tiếp; lần đầu ngay sau khi dựng UI có 7 test lỗi, chạy lại không tái hiện).
- Cần chơi thử: toàn bộ menu bằng bàn phím và tay cầm, viền tiêu điểm; Về tiêu đề rồi Chơi tiếp; HUD mờ sau 4 s; vòng oxy V4_05/V5; thanh máu boss và vạch pha; mũi tên vỏ gen; mở menu tiến hóa ở ổ gen (F), giữ Enter 1 s để mua; ghim bản đồ; đổi ngôn ngữ; game chậm 70%; giảm sát thương.
- Còn thiếu: font pixel đủ dấu tiếng Việt; âm thanh UI (chưa có AudioService); số hỗ trợ chưa vào Balance; 15/42 đoạn mô tả bách khoa và 4 dòng sinh học đặc điểm là `TODO(science)`; đổi phím tay cầm; hoạt cảnh biến hình.

## Giai đoạn 6
- [x] 6a — test không kẹt (EditMode `Chapter1ReachabilityTests`, mô hình `ProgressionGraph` có test riêng): đọc 26 scene đã dựng; mọi phòng, ổ gen C1–C9, đấu trường Anomalocaris tới được từ V1_01 không năng lực; cổng năng lực có chìa trước cổng; thứ tự năng lực theo LDD; cửa hai phòng hai chiều; không có cơ chế một chiều lạ; phòng có dòng chảy có cổng Dash. Test chạy nhanh PlayMode `Chapter1RunThroughPlayTests`: đi qua mọi cửa từng vùng, kiểm tra không kẹt trong tường, nghỉ ở mọi ổ gen. Làm: implementer (sonnet); review: opus 2 vòng.
- [x] 6b — sửa lỗi màn chơi do review opus tìm ra: câu đố ánh sáng V4_03 không giải được (sứa lược không theo người chơi; bàn sáng là một vệt mỏng) và cửa ánh sáng đóng lại sau khi nạp. Sứa lược bị dụ trong 5 ô, cửa ánh sáng lưu trong save, bàn phủ cả hố (D58). Test PlayMode dắt sứa thật qua V4_03. TestKeys giữ bàn phím ảo khi Editor không ở cửa sổ trước (trước đó 9 test PlayMode hỏng nếu người dùng đang làm cửa sổ khác). Test: EditMode 180/180, PlayMode 107/107.
- Cần chơi thử: dắt sứa xuống hố V4_03 (sứa có hay mắc vào tường không); sứa lược ở Rạn Tối V2 giờ trôi theo người chơi; đi lại V4_03 sau khi mở cửa.

## Task tiếp theo
- Chương 1 đã chơi được từ đầu tới Anomalocaris (graybox + placeholder). Chờ người chơi thử và duyệt các quyết định [AI-chốt].

## Quyết định [AI-chốt, cần xem lại]
- D58: sứa lược bị dụ (5 ô, giữ 1,5 ô), cửa ánh sáng lưu, bàn sáng phủ cả hình P, giả định của test không kẹt.
- D57: UI chương 1 (phím, khung menu, HUD mờ, bản đồ, bách khoa, menu tiến hóa, hỗ trợ).
- D56: graybox 26 phòng chương 1.
- D55: sự kiện màn chơi (rương DNA 1, thảm sập 0,6 s, H2S 1,5 s, lở bùn 3 unit/s).
- D49: Amplectobelua đôi, Anomalocaris 3 pha (vùng tối chỉ ở pha 2; đuổi thiếu oxy thôi sau 8 s không theo xuống), kết thúc chapter bằng sự kiện.
- D48: khung boss, Hurdia, Năm Mắt; 9 dòng AI quái mới (húc ×2,5, tóm 1,5 s, bấm 6 lần, 3 sỏi tốc độ 7 quạt ±25°, áp sát tối đa 3 s, Amplectobelua ×1,3, Anomalocaris chịu thiếu oxy 8 s).
- D47: hành vi 10 loài, Isoxys khép vỏ 1 s, giáp vảy Wiwaxia 3, Vauxia hút 2.
- D46: khung AI quái, sheet `AI quái` (choáng 1,2 s, đẩy lùi 6, quên mục tiêu 2 s, số bầy).
- D45: oxy nạp lại 1 giây, vùng tối 0,05, nhìn 1,5 ô (Mắt kép 6), NeverSleep.
- D44: cột hiệu ứng đặc điểm, sát thương gai 3, `legacy_factor` 0,25, di sản không đổi sát thương cắn.
- D38–D43 trong `Docs/DECISIONS.md` (API năng lực, current_speed = 8, assembly World, cách Đào bùn, cấu trúc save, ổ gen/chết, respawn_delay = 1).

## Vấn đề còn mở
- Phiên "Ref Pipeline + placeholder v2" chạy song song trên cùng thư mục D:\Gene Cradle, dùng D50–D54; quyết định của phiên này bắt đầu từ D55.
- Cần chơi thử (khi có V4/V5): Anomalocaris pha 2 có thấy bóng khi có Mắt kép; pha 3 đào xuống thảm có thoát đòn lao; đường thiếu oxy khớp vùng oxy thật.
- Cần chơi thử: Hurdia húc trên tilemap thật (khe giữa ô có thể làm đòn lao dừng sớm); bấm J thoát Năm Mắt 6 lần có vừa không; người chơi lần đầu chưa có dash nên phải bơi qua đòn húc Hurdia.
- Đã sửa (fix/save-file-lock): IOException chập chờn khi lưu (File.Replace gặp file bị tiến trình khác giữ). SaveStore thử lại 1 lần sau 100 ms; test đã dùng thư mục save tạm riêng. 3 lần chạy PlayMode liên tiếp không còn lỗi này.
- Đã sửa (fix/test-input-focus): test PlayMode dùng bàn phím ảo hỏng khi Game view không có focus (headless hoặc cửa sổ khác ở trước), do Input System mặc định chỉ đưa bàn phím vào Play Mode khi Game view có focus. TestKeys đặt `AllDeviceInputAlwaysGoesToGameView` trong lúc test rồi trả lại. PlayMode 3 lần liên tiếp trong Editor: 56/56.
- Cần chơi thử: trang bị Vỏ khoáng thấy bơi chậm ~15%, đòn 2 chỉ mất 1 ô (chưa có UI, cần menu tiến hóa ở giai đoạn 5).
- Cần chơi thử: Vauxia hút có thoát được dễ không; bọ ba thùy cuộn ép phải pogo; Ottoia bùn sủi 1 giây có kịp né.
- Cần chơi thử: độ tối vùng tối (0,05) và vòng sáng 1,5 ô có đủ thấy đường không; nhịp mất máu khi hết oxy.
- Cần chơi thử: dash qua dòng chảy, Đào bùn trên tilemap thật, đi qua cửa có tường/sàn gần điểm xuất hiện (khi có graybox).
