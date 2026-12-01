# PLAN M0 — Tiền sản xuất (Gene Cradle)

Ngày lập: 2026-12-01 · Trạng thái: **đã duyệt 2026-12-01** (cập nhật theo `DECISIONS.md` D01–D36)
Nguồn: `Backlog.xlsx` (14 task M0), TDD mục 2–5, 7, 8, 10, 11, CLAUDE.md.

Mục tiêu M0 (theo Backlog): một con dây sống bơi 8 hướng trên graybox, cắn và pogo giết được quái nộm, có hitstop/rung/nháy,
số liệu đọc từ ScriptableObject nhập từ `Docs/Balance/*.csv`, CI chạy test mỗi PR, rồi qua cửa playtest "Điều khiển vui?" (≥4/5 người).

Ký hiệu: **[AI]** agent làm được trọn · **[NGƯỜI]** cần người · **[AI+NGƯỜI]** AI viết code, người chốt cảm giác/duyệt.

---

## 1. Thứ tự và phụ thuộc

```
T1 git + Git LFS [NGƯỜI] ─┐
T2 Project Unity 6000.6.8f1 [NGƯỜI] ─┼─► T3 Unity MCP [NGƯỜI] ─► T4 Khung project (asmdef, test asm)
                                     │                              │
                                     │        ┌─────────────────────┴───────────┬────────────────────┐
                                     │        ▼                                 ▼                    ▼
                                     │   T5 EventBus + Services + Boot    T6 Pixel Perfect     T12 GameCI [AI+NGƯỜI]
                                     │        │                            + import preset         (cần license secret)
                                     │        ▼
                                     │   T7 Importer cân bằng: CSV → ScriptableObject
                                     │        │
                                     │        ▼
                                     │   T8 BodyProfile + SwimLocomotion + graybox ─► T9 Chỉnh cảm giác bơi [NGƯỜI]
                                     │        │
                                     │        ▼
                                     │   T10 Cắn, Hitbox/Hurtbox, Health, DamageInfo
                                     │        ├─► T11 HitFeedback
                                     │        └─► T13 Pogo
                                     │
T14 Font tiếng Việt [NGƯỜI] (song song, không chặn)
                                               T9 + T11 + T13 ─► T15 Playtest 5 người [NGƯỜI]
```

**Đã duyệt so với Backlog (D02):** thêm T4 khung asmdef; kéo importer cân bằng (T7) từ tuần 6 lên trước T8; cài Editor và tạo project là việc của người.

**Đã xong trong phiên duyệt (2026-12-01):** đổi tên `Docs/`, `DECISIONS.md`, sửa tài liệu theo D01–D31, `tools/xlsx_to_csv.py` và bộ CSV đầu tiên trong `Docs/Balance/`. Commit trên nhánh `docs/decisions-m0`.

---

## 2. Chi tiết từng task

Đường dẫn theo TDD mục 3 (gốc `Assets/_Project/`). Test đặt ở `Assets/Tests/EditMode|PlayMode/<Feature>/`.

### T1 — git, Git LFS, .gitignore · [NGƯỜI] · tuần 1
- Tạo: `.gitignore` (mẫu Unity), `.gitattributes` (LFS cho `*.aseprite *.png *.wav *.ogg *.psd`; `*.unity *.prefab *.asset` dùng `merge=unityyamlmerge`), nhánh `main`, remote GitHub.
- Thứ tự commit đề xuất để PR tài liệu có diff đọc được: (1) commit bản tài liệu **gốc** lên `main` (bản sao nằm ở scratchpad của phiên Claude, hoặc dùng bản bạn đang giữ); (2) agent tạo nhánh `docs/decisions-m0`, mỗi file sửa một commit, mở PR.
- Xong khi: clone sạch ở máy khác được; `git lfs ls-files` liệt kê một file `.aseprite` thử.

### T2 — Project Unity · [NGƯỜI tạo project] + [AI bổ sung package] · tuần 1
- Người tạo project bằng `6000.6.8f1` (D36), template Universal 2D, ở gốc repo. Editor Settings: Force Text, Visible Meta Files.
- AI thêm các package còn thiếu theo TDD mục 1 vào `Packages/manifest.json` (đã được yêu cầu trong task này).
- Xong khi: mở project không lỗi, Console sạch; `ProjectSettings/ProjectVersion.txt` ghi `6000.6.8f1`; Unity CLI chạy test EditMode rỗng, exit code 0.

### T3 — Unity MCP + kết nối Claude Code · [NGƯỜI] · tuần 1
- Cài package AI Assistant (có MCP Server) hoặc bản mã nguồn mở; thêm cấu hình MCP cho Claude Code.
- Xong khi: agent tạo được một GameObject qua MCP và đọc được Console.
- Chặn: mọi thao tác scene/prefab (CLAUDE.md cấm sửa `.unity/.prefab/.asset` bằng text).

### T4 — Khung project: thư mục + Assembly Definition · [AI] · tuần 2
- Tạo: `Core/Gene.Core.asmdef`, `Combat/Gene.Combat.asmdef`, `Evolution/Gene.Evolution.asmdef`, `Player/Gene.Player.asmdef`,
  `Assets/Tests/EditMode/Gene.Tests.EditMode.asmdef`, `Assets/Tests/PlayMode/Gene.Tests.PlayMode.asmdef`, asmdef Editor cho tool.
- Đồ thị đã chốt (D04): `Core` không tham chiếu ai; `Combat` → `Core`; `Evolution` → `Core`; `Player` → `Core`, `Combat`, `Evolution`. Không vòng.
- Test: một test EditMode giả chứng minh test assembly chạy; (tùy chọn) test đọc các file `.asmdef` khẳng định không có vòng và Core không tham chiếu ai.
- Xong khi: biên dịch sạch; `Unity -batchmode -runTests -testPlatform EditMode` ra test xanh.

### T5 — EventBus, Services, scene Boot · [AI] · tuần 2
- Tạo: `Core/EventBus.cs` (sự kiện có kiểu, `Subscribe<T>/Unsubscribe<T>/Raise<T>`), `Core/Services.cs`, `Core/Bootstrapper.cs`, `Scenes/Boot.unity` (qua MCP).
- Test EditMode: Raise gọi đúng handler; không subscriber thì không lỗi; Unsubscribe trong lúc Raise không làm hỏng vòng lặp; hai kiểu sự kiện không lẫn; Services báo lỗi rõ khi lấy dịch vụ chưa đăng ký; reset giữa các test.
- Xong khi: test xanh; Play scene Boot không lỗi Console.

### T6 — Pixel Perfect Camera 640×360, preset import PPU 16 · [AI] + [NGƯỜI nhìn] · tuần 2
- Tạo: Pixel Perfect Camera trong Boot (PPU 16, 640×360, Crop None, Upscale Render Texture); Cinemachine + Pixel Perfect extension; Preset import (PPU 16, Point, không nén, tắt mipmap) gán cho `Art/` qua Preset Manager.
- Sprite thử: agent tạo bằng code (Editor script) các PNG hình học `Art/_Placeholder/PH_Square16.png`, `PH_Rect24x12.png`, `PH_Checker64.png` (D10).
- Được sửa `ProjectSettings/` (Preset Manager); liệt kê từng thay đổi trong mô tả PR (D11).
- Test EditMode: Preset có PPU = 16, filter = Point, mipmap tắt; sprite `PH_*` import đúng preset. PlayMode: camera có đúng reference resolution.
- Xong khi: test xanh; **người** nhìn `PH_Checker64` ở 1080p và 1440p thấy sắc, không rung pixel khi camera di chuyển.

### T7 — Importer cân bằng: CSV → ScriptableObject · [AI] · tuần 2–3
- Đã có: `tools/xlsx_to_csv.py` (cài phụ thuộc: `pip install -r tools/requirements.txt`) xuất `Docs/Balance/<sheet>.csv` (UTF-8, dấu chấm thập phân, cột `Id` ASCII, D06).
- Tạo: `Player/BodyProfile.cs` (D05), `Evolution/AbilityData.cs`, `Editor/BalanceImporter.cs` (menu "Gene/Import Balance"), asset ở `Data/Player/`, `Data/Abilities/`.
- Phần parse là class thuần (`BalanceCsvParser`), tra theo `Id`; dòng không có `Id` bị bỏ qua. Bản M0 đọc `Người chơi.csv` và `Năng lực.csv`; các sheet khác để M1.
- Field cân bằng không có giá trị mặc định trong code (D25).
- Test EditMode: parse đúng số thập phân bất kể locale máy (máy VN dùng dấu phẩy); ô có dấu phẩy trong ngoặc kép; dòng không `Id` bị bỏ qua; `Id` thiếu mà asset cần → lỗi rõ tên `Id`; `Id` lạ → cảnh báo; chạy importer hai lần cho kết quả như nhau.
- Xong khi: sửa số trong xlsx → chạy script → bấm menu → asset đổi đúng; test xanh.

### T8 — BodyProfile + SwimLocomotion + graybox · [AI] · tuần 2–3 · **Xong** (PR #10)
- Tạo: `Player/PlayerController.cs` (enum state machine theo TDD mục 4), `Player/PlayerContext.cs`, `Player/Locomotion/ILocomotion.cs`, `Player/Locomotion/SwimLocomotion.cs`, `GameControls.inputactions` (map `Gameplay`, `UI`; chưa gán Nhảy ở chapter 1, D07), scene `Scenes/Prototype/Graybox_Swim.unity` (qua MCP, khối hình học + `PH_*`).
- Dưới nước: `gravityScale = 0`, độ nổi 0 (D07). Gia tốc 40, giảm tốc 30, tốc độ tối đa 6 — đọc từ asset (`swim_acceleration`, `swim_deceleration`, `swim_speed`).
- Logic vận tốc là hàm thuần (`SwimMath.Step(current, input, profile, dt)`).
- Test EditMode: vận tốc không vượt `maxSpeed`; tăng tốc đúng `acceleration·dt`; thả cần thì giảm theo `deceleration·dt` về 0; input chéo được chuẩn hóa.
- Test PlayMode: giữ phải 1 giây → đi sang phải, tốc độ ≈ `maxSpeed`; thả cần → không trôi xuống (không trọng lực).
- Xong khi: test xanh; bơi 8 hướng trong graybox. **Người chơi thử:** graybox, cảm giác tăng/giảm tốc, đổi hướng.

### T9 — Chỉnh cảm giác bơi · [NGƯỜI] · tuần 3 · **Xong** (playtest 2026-12-01: giữ số 6 / 40 / 30)
- AI hỗ trợ: menu debug (F1, chỉ trong dev build qua scripting define) chỉnh số live và in ra để chép lại vào `Balance.xlsx`.
- Xong khi: người làm thấy "đã tay", số mới đã ghi vào `Balance.xlsx`, xuất lại CSV và nhập lại qua T7.

### T10 — Cắn, Hitbox/Hurtbox, Health, DamageInfo · [AI] · tuần 3
- Tạo: `Combat/DamageInfo.cs` (struct, sát thương `int`), `Combat/HealthModel.cs` (logic thuần: trừ máu, bất tử, giảm sát thương tối thiểu 1, chết), `Combat/Health.cs` (MonoBehaviour mỏng, phát `Damaged`/`Died` qua EventBus), `Combat/Hitbox.cs`, `Combat/Hurtbox.cs`, `Player/BiteAttack.cs`, quái nộm `Data/Enemies/Enemy_Dummy.asset` + `EnemyData.cs`.
- Hai thang (D09): máu người chơi và sát thương quái tính theo ô; máu quái và sát thương người chơi theo thang sát thương (cắn 5, Hàm răng 8).
- Hướng cắn theo hướng mặt; giữ lên/xuống thì cắn lên/xuống (D14).
- Layer vật lý `PlayerAttack, EnemyAttack, PlayerBody, EnemyBody` + ma trận va chạm trong `ProjectSettings/` — được phép, liệt kê từng thay đổi trong PR (D11).
- Test EditMode: trừ đúng; trong bất tử không trừ; hết bất tử trừ lại; Vỏ khoáng giảm 1 nhưng không dưới 1; về 0 phát `Died` đúng một lần; số đòn hạ khớp cột "Số đòn để hạ" trong `Kẻ địch.csv`.
- Test PlayMode: cắn quái nộm 5 máu → chết sau 1 đòn; giữ lên/xuống thì hitbox ở trên/dưới.
- Xong khi: giết được quái nộm; test xanh. **Người chơi thử:** tầm cắn 1,2 ô, hồi đòn 0,35 giây, cắn lên/xuống.

### T11 — HitFeedback: hitstop, rung camera, nháy trắng · [AI] · tuần 3–4
- Tạo: `Combat/HitFeedback.cs` (nghe `Damaged`), material nháy trắng (Shader Graph), Cinemachine Impulse Source.
- Hitstop đếm frame bằng thời gian thực, không để kẹt `timeScale = 0` khi nhiều đòn chồng nhau.
- Cài đặt (D30): hitstop và nháy trắng bật/tắt; rung màn là hệ số 0–100%. M0 chỉ cần field trong một asset cài đặt, chưa cần UI.
- Test PlayMode: sau hitstop `timeScale` về giá trị cũ; hai hitstop chồng nhau không kéo dài vô hạn; rung 0% thì không phát impulse; tắt hitstop thì không đổi `timeScale`.
- Xong khi: test xanh. **Người chơi thử:** độ "nặng" của đòn.

### T12 — GitHub Actions + GameCI · [AI viết workflow] + [NGƯỜI thêm secret] · tuần 4–5
- Tạo: `.github/workflows/test.yml` chạy EditMode + PlayMode trên mỗi PR, cache `Library/`, Unity `6000.6.8f1`.
- Người: thêm `UNITY_LICENSE`/`UNITY_EMAIL`/`UNITY_PASSWORD` vào GitHub Secrets (agent không nhập credential).
- Xong khi: PR thử hiện kết quả test; một test cố ý sai làm PR đỏ (rồi bỏ test sai đó).

### T13 — Pogo · [AI] · tuần 4
- Đòn cắn xuống trúng `Hurtbox` hoặc vật tag `Bounceable` → đặt vận tốc Y = `pogo_bounce_speed` (10 unit/s), đặt thẳng, không cộng dồn; không áp giảm tốc trong `pogo_no_decel_time` (0,1 giây) đầu (D34). Sát thương pogo = `pogo_damage`.
- Test EditMode: hàm tính vận tốc sau pogo luôn có Y = 10 bất kể Y trước đó; trong 0,1 giây đầu vận tốc không giảm, sau đó giảm theo `swim_deceleration`. Test PlayMode: cắn xuống trúng quái nộm → Y = 10; trúng `Bounceable` → nảy; cắn ngang không nảy.
- Xong khi: test xanh. **Người chơi thử:** khối "bọ ba thùy giả" chặn đòn ngang trong graybox; độ cao nảy khi không có trọng lực kéo về.

### T14 — Font pixel đủ dấu tiếng Việt · [NGƯỜI] · tuần 4 (song song)
- AI hỗ trợ: scene thử hiển thị `ặ ệ ờ ự Ỹ ỗ` ở 8 và 16 px qua String Table, sau khi có font.
- Xong khi: hiển thị đúng ở cả hai cỡ, ở 1080p.

### T15 — Playtest điều khiển 5 người · [NGƯỜI] · tuần 8
- AI hỗ trợ: log tối thiểu (thời gian, số lần chết) và tổng hợp ghi chú sau playtest.
- Xong khi: ≥4/5 người chấm ≥4 câu "muốn chơi tiếp" (QA Plan mục 3).

---

## 3. Task đầu tiên của AI

Sau khi người làm xong T1 (git + LFS), T2 (project 6000.6.8f1), T3 (Unity MCP):
1. Commit nhánh `docs/decisions-m0` (mỗi file sửa một commit) và mở PR tài liệu.
2. **T4 + T5: khung asmdef + EventBus với EditMode test.**

Vì sao T4 + T5: mọi hệ thống sau phụ thuộc EventBus và sơ đồ assembly; là logic thuần, kiểm chứng trọn bằng test; chạy được lệnh test headless từ đầu, kiểm luôn đường ống "code → test → PR"; nhỏ, dễ review.

---

## 4. Rủi ro kỹ thuật và cách giảm

| Rủi ro | Mức | Cách giảm |
| --- | --- | --- |
| Bơi 8 hướng không "đã tay" (LDD xếp mức Cao) | Cao | Làm T8 sớm, menu chỉnh số live (T9), playtest sớm; không làm nội dung trước cửa T15 |
| Pogo không có trọng lực: nảy 10 unit/s, giữ nguyên 0,1 giây rồi giảm tốc 30 unit/s² → lên khoảng 2,7 ô; vẫn có thể thấy "hụt" hoặc "trôi" | Trung bình | Người chơi thử ở T13; chỉnh `pogo_bounce_speed`, `pogo_no_decel_time` trong Balance, không đổi code |
| `Balance.xlsx` được lưu bằng công cụ không tính lại công thức (ví dụ openpyxl) → CSV mất giá trị | Trung bình | Script báo lỗi khi sheet không có giá trị đã tính; chỉ sửa xlsx bằng Excel |
| Parse số CSV sai do locale Windows tiếng Việt | Trung bình | `CultureInfo.InvariantCulture` + test riêng |
| Lệch số giữa xlsx và asset (quên chạy script / importer) | Trung bình | Một nguồn duy nhất; importer báo `Id` thiếu/thừa; CI kiểm dữ liệu (M1) |
| Tên CSV có dấu tiếng Việt và dấu cách (`Người chơi.csv`) gây lỗi đường dẫn ở công cụ khác | Thấp | Importer đọc bằng API .NET hỗ trợ Unicode; nếu vướng thì đổi sang tên ASCII (cần quyết định mới) |
| Hitstop bằng `Time.timeScale` kẹt ở 0 hoặc xung đột với pause/menu | Trung bình | Một chỗ duy nhất sở hữu `timeScale`; test PlayMode chồng hitstop |
| EventBus tĩnh rò state giữa các test / khi tắt domain reload | Trung bình | Reset trong `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` và `[SetUp]` |
| GameCI cần license Unity Personal (activation thủ công) | Trung bình | Người làm bước license theo hướng dẫn GameCI; tạm chạy test local |
| Mở project bằng bản Unity khác hoặc tự nâng cấp | Thấp | Đã ghi vào CLAUDE.md (D36); CI khóa `6000.6.8f1` |

---

## 5. Còn mở (không chặn M0)
- Không còn. Hai mục trước (đơn vị Mắt kép/Đào bùn, mốc báo trước của elite) đã chốt ở D32, D33.

## 6. Ngoài phạm vi M0 (không làm)
Ability base / AbilityGate / Bứt cơ, Room/RoomTransition, Save (kể cả `.bak`), GeneCradle, sinh khối, oxy, EnemyBrain, HUD, bản đồ, audio, localization toàn bộ, build Steam Deck — đều là M1 theo Backlog.
