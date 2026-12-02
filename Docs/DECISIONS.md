# DECISIONS — Gene Cradle

Sổ quyết định. Mỗi dòng: ngày, quyết định, lý do. Quyết định mới ghi thêm xuống cuối; quyết định bị thay thì ghi dòng mới, không xóa dòng cũ.

## Thứ tự ưu tiên khi tài liệu mâu thuẫn

**Balance > LDD > Art Bible > TDD > GDD.** Thư mục `Docs/` trong repo là nguồn sự thật.

## 2026-12-01 — Phiên duyệt M0

| # | Chủ đề | Quyết định | Lý do | File sửa |
| --- | --- | --- | --- | --- |
| D01 | Thứ tự ưu tiên tài liệu | Balance > LDD > Art Bible > TDD > GDD | Tài liệu chi tiết hơn và gần code hơn thì thắng | CLAUDE.md |
| D02 | Kế hoạch M0 | Duyệt 3 thay đổi: thêm T4 khung asmdef; kéo importer cân bằng lên trước locomotion; cài Editor là việc của người | Xem `PLAN_M0.md` | PLAN_M0.md |
| D03 | Phiên bản Unity | **Đã thay thế bởi D36.** Khóa `6000.3.4f1`. Không bao giờ mở project bằng bản 6.6 | Máy có cả 6.3 và 6.6; mở nhầm sẽ nâng cấp project không quay lại được | CLAUDE.md |
| D04 | Phụ thuộc assembly | `Core` ← `Combat`, `Evolution` ← `Player`. Chỉ phụ thuộc một chiều, không vòng; giao tiếp ngang hàng qua EventBus | Mã mẫu TDD cần `Player` dùng `AbilityData` và `Health` | CLAUDE.md, TDD |
| D05 | Vị trí BodyProfile | Class ở `Player/`, asset ở `Data/` | Dạng cơ thể là dữ liệu của nhân vật | TDD |
| D06 | Nguồn số cân bằng | `tools/xlsx_to_csv.py` (openpyxl, chạy ngoài Unity) xuất mỗi sheet của `Balance.xlsx` thành `Docs/Balance/<sheet>.csv`, lấy giá trị đã tính. Mỗi sheet dữ liệu có cột `Id` ASCII làm khóa. Importer trong Unity chỉ đọc CSV | Người chỉnh trong bảng tính; Unity không phải đọc xlsx | CLAUDE.md, TDD, Balance.xlsx |
| D07 | Bơi dưới nước | Không trọng lực, độ nổi 0. Giảm tốc 30 unit/s². Nút Nhảy không dùng ở chapter 1 (để dành chapter 2) | Bơi 8 hướng tự do | Balance, GDD |
| D08 | Pogo | Đòn cắn xuống trúng mục tiêu thì đặt vận tốc Y = +8 unit/s | Dưới nước không có trọng lực nên dùng vận tốc đặt thẳng | Balance |
| D09 | Kiểu số | Máu và sát thương dùng `int`. Hàm răng = 8 sát thương (ghi thẳng, không nhân 1,5). Máu người chơi và sát thương quái tính theo ô; máu quái và sát thương người chơi theo thang sát thương. Hai thang riêng | Tránh số lẻ 7,5 | Balance, LDD_Ch1 |
| D10 | Sprite tạm | Agent được tạo sprite placeholder hình học bằng code (ô vuông, chữ nhật, caro) trong `Art/_Placeholder/`, tên bắt đầu `PH_`. Ngoại lệ duy nhất của quy tắc "không tạo art" | Cần sprite để test Pixel Perfect | CLAUDE.md |
| D11 | ProjectSettings | Được sửa `ProjectSettings/` trong T6 và T10; liệt kê từng thay đổi trong mô tả PR | Cần cho Preset, layer vật lý, ma trận va chạm | PLAN_M0.md |
| D12 | Tên tài liệu | Thư mục `Docs/`; file: GDD.md, TDD.md, ArtBible.md, LDD_Ch1.md, LDD_Ch2-4.md, LoreBible.md, Bestiary.md, AudioDesign.md, UIUX.md, QAPlan.md; `Balance.xlsx` + `Balance/` (CSV) | Khớp bảng trong CLAUDE.md | CLAUDE.md |
| D13 | Boss chapter 4 | Smilodon là mini-boss V4, Kẻ Gieo là boss cuối | Theo LDD_Ch2-4 | GDD, Bestiary |
| D14 | Hướng cắn | Theo hướng mặt; giữ lên/xuống thì cắn lên/xuống | Để pogo hoạt động | GDD |
| D15 | Báo trước đòn tối thiểu | Quái thường 0,3 giây; mini-boss 0,4 giây; boss 0,5 giây | Amplectobelua pha 2 có 0,4 giây | ArtBible |
| D16 | Kích thước sprite | Art Bible là chuẩn | Chi tiết hơn, gắn với hitbox | GDD |
| D17 | Layer sprite ghép | `body`, `head` + một layer cho mỗi lựa chọn: `weapon_spines`, `weapon_teeth`, `defense_shell`, `defense_soft`, `sense_lateral`, `sense_glow` (tên chapter 1; chapter sau theo cùng mẫu `<ô>_<lựa chọn>`). Bỏ "thân, đầu, phụ kiện" | Mỗi ô có 2 lựa chọn, một layer không đủ | ArtBible, TDD, GDD |
| D18 | Tag animation | Thêm `dash`, `attack_up`, `attack_down`, `evolve` vào bộ `idle, move, attack, hurt, death` | Thiếu tag cho dash, cắn lên/xuống, tiến hóa | ArtBible, TDD |
| D19 | Quy tắc thời kỳ | "Không có chân ở kỷ Cambri, không có công cụ trước thời người cổ." Nhánh nhân vật là thú có vú nên không có lông vũ | Câu cũ sai: đã có lông vũ từ kỷ Jura | GDD |
| D20 | Haikouichthys | "Khoảng 520 triệu năm trước" | Khớp với Chengjiang | LDD_Ch1, Bestiary |
| D21 | DNA | DNA không khóa theo kỷ, mang sang chapter sau; đặc điểm vẫn khóa theo kỷ. Mua đặc điểm là mở khóa vĩnh viễn trong kỷ đó; đủ 26 DNA mua cả 6 (cho người chơi 100%). Mua và đổi ở mọi ổ gen, đổi miễn phí. 6 DNA của Anomalocaris tiêu ở chapter 2 | Giải chỗ DNA của boss vô dụng và câu hỏi mở về đổi đặc điểm | LDD_Ch1, GDD, Balance |
| D22 | Oxy | Sức chứa 6 giây; hết thì mất 1 ô máu mỗi 3 giây. Mang mở rộng: sức chứa 18 giây, mất 1 ô mỗi 9 giây. Vòng oxy hiển thị % còn lại của sức chứa | Balance chỉ có tốc độ mất máu | Balance, LDD_Ch1 |
| D23 | Dash | "Công suất" của Bứt cơ là vận tốc dash, đơn vị unit/s: 14 unit/s trong 0,2 giây | Đơn vị cũ không rõ | Balance |
| D24 | Bất tử khi lao | Chỉ giữ ở sheet Năng lực (Thời lượng của Bứt cơ), xóa khỏi sheet Người chơi | Trùng hai chỗ | Balance |
| D25 | Giá trị mặc định | Không đặt giá trị mặc định cho số cân bằng trong code; field để trống, gán từ asset | Tránh số viết cứng | TDD |
| D26 | Thư mục Player | Dùng `Player/Locomotion/` theo CLAUDE.md | Khớp CLAUDE.md | TDD |
| D27 | Số năng lực | 16 năng lực chìa khóa + 2 năng lực cơ bản ở màn mở đầu | GDD ghi 18 nhưng chỉ liệt kê 16 | GDD |
| D28 | Thứ tự năng lực Ch3, Ch4 và cấu trúc lore | Theo LDD_Ch2-4 và LoreBible: mỗi chapter 3 phù điêu + 3 Tiếng Vọng | Ưu tiên LDD | GDD |
| D29 | Gấu chapter 4 | Gấu hang là mini-boss V2. Arctodus là elite tùy chọn ở V3 (châu Mỹ) | Đúng địa lý | Bestiary, LDD_Ch2-4 |
| D30 | Rung màn | Thanh trượt 0–100% theo UI/UX | Backlog ghi bật/tắt | Backlog |
| D31 | Save dự phòng | Mỗi lần lưu giữ bản trước dạng `.bak` | QA Plan yêu cầu bản dự phòng | TDD |

## 2026-12-01 — Chốt bổ sung sau khi duyệt

| # | Chủ đề | Quyết định | Lý do | File sửa |
| --- | --- | --- | --- | --- |
| D32 | Công suất Mắt kép, Đào bùn | Mắt kép: bán kính nhìn trong vùng tối 6 ô. Đào bùn: tốc độ trong bùn 4 unit/s | Thay "chưa chốt" trong sheet Năng lực | Balance |
| D33 | Báo trước đòn của elite | Elite dùng cùng mốc với mini-boss: 0,4 giây (bổ sung D15) | D15 chưa nói elite | ArtBible |
| D34 | Pogo | Vận tốc nảy 10 unit/s (thay số 8 ở D08). Không áp giảm tốc bơi trong 0,1 giây đầu sau khi nảy (`pogo_no_decel_time`) | Với 8 unit/s và giảm tốc 30 unit/s² pogo chỉ lên được khoảng 1 ô | Balance, TDD |
| D35 | Phụ thuộc Python | `tools/requirements.txt` ghi openpyxl cho `tools/xlsx_to_csv.py` | Cài lại được trên máy khác | tools/ |

## 2026-12-01 — Đổi phiên bản Unity

| # | Chủ đề | Quyết định | Lý do | File sửa |
| --- | --- | --- | --- | --- |
| D36 | Phiên bản Unity (thay D03) | Khóa `6000.6.8f1` (Unity 6.6, bản Update). Không mở project bằng bản khác và không tự nâng cấp. Khi bản LTS kế tiếp ra thì nâng cấp lên một lần (quyết định riêng) và khóa luôn từ đó | Máy chỉ dùng bản 6000.6.8f1; Unity khuyên dùng bản Update cho dự án mới. Đánh đổi: bản Update có thời gian hỗ trợ ngắn hơn LTS | CLAUDE.md, TDD, PLAN_M0 |

## 2026-12-01 — EventBus

| # | Chủ đề | Quyết định | Lý do | File sửa |
| --- | --- | --- | --- | --- |
| D37 | Cách gọi EventBus | `EventBus` là class thường (không static), đăng ký một instance trong `Services` ở scene Boot. Gọi bằng `Services.Get<EventBus>().Raise(...)`, `Subscribe`/`Unsubscribe` tương tự. Sự kiện là `struct` | Đúng quy tắc "không singleton rải rác, dịch vụ toàn cục đăng ký trong Services"; test tạo `new EventBus()` riêng, không rò state giữa các test. Thay mẫu static `EventBus.Raise(...)` cũ trong TDD | TDD |

## 2026-12-01 — Build chapter 1 (bỏ cửa playtest M0)

Các dòng có nhãn **[AI-chốt, cần xem lại]** do agent tự chốt khi tài liệu chưa ghi; người duyệt lại sau.

| # | Chủ đề | Quyết định | Lý do | File sửa |
| --- | --- | --- | --- | --- |
| D38 | API năng lực [AI-chốt, cần xem lại] | `Ability` chỉ có `Data` + `Init(PlayerController)`; mỗi năng lực tự giữ hồi chiêu và cách kích hoạt. Bỏ `Activate/CanUse/ctx.Cooldowns/PlayerState` trong mẫu TDD §4. `PlayerAbilities` bật component khi `EvolutionService` có Id | Năng lực chapter 1 kích hoạt khác nhau (nút dash, đẩy vào thảm, thụ động); mẫu chung chưa cần | Player/Abilities |
| D39 | Dòng chảy mạnh [AI-chốt, cần xem lại] | `current_speed` = 8 unit/s (Người chơi). Dòng chảy giữ vận tốc dọc nó ≥ 8 nên bơi (6) không vượt; dash bỏ qua dòng chảy. Dòng chảy dày tối đa ~1,3 ô (dash 2,8 ô trừ thân 1,5 ô) và luôn chảy về phía người chơi đến từ, nên không thành bẫy một chiều | Balance chưa có số | Balance |
| D40 | Assembly World [AI-chốt, cần xem lại] | `Gene.World` tham chiếu Core, Combat, Evolution, Player (nằm trên Player). Player không biết World; thảm vi khuẩn nối với Đào bùn qua interface `IBurrowable` ở Player | Giữ phụ thuộc một chiều | World |
| D41 | Đào bùn [AI-chốt, cần xem lại] | Không có nút riêng: giữ hướng đẩy vào thảm (≥ ~60°) thì chui qua, tối đa 4 unit/s; ẩn khi ở trong; hồi chiêu 0,5 giây tính từ lúc ra | GDD không có nút cho Đào bùn | Player/Abilities |
| D42 | Save [AI-chốt, cần xem lại] | `SaveData` (Core) là nguồn sự thật khi chơi: `EvolutionService` đọc/ghi thẳng vào nó, `GameSession` (World, Boot) giữ khe đang chơi. Lưu ở `persistentDataPath/saves/slot{0..2}.json`, ghi file tạm rồi `File.Replace` giữ `.bak` (D31). File hỏng/rỗng/phiên bản mới hơn thì đọc `.bak`. Vỏ gen lưu `HasShell` + dữ liệu (JsonUtility không lưu null) | TDD §7 | Core, World |
| D43 | Ổ gen và chết [AI-chốt, cần xem lại] | Chạm ổ gen: thành điểm hồi sinh, hồi đầy máu, lưu. Chết: sinh khối chưa đầy + DNA chưa dùng thành vỏ gen ở chỗ chết (vỏ cũ mất), sau `respawn_delay` = 1 giây tỉnh ở ổ gen, phòng được tải lại (quái hồi sinh), lưu. Tiếp tục khe lưu luôn tỉnh ở ổ gen cuối | GDD 4.5; Balance chưa có thời gian hồi sinh | Balance, World |
| D44 | Số đặc điểm [AI-chốt, cần xem lại] | Đặc điểm.csv thêm cột số: `Kỷ` (ch1), `Hệ số tốc độ bơi` (Thân mềm 1.2, Vỏ khoáng 0.85), `Giáp` (Vỏ khoáng 1), `Sát thương cắn` (Hàm răng 8), `Bất tử lao thêm` (Thân mềm 0.1), `Bán kính sáng` (Đốm phát sáng 3), `Hút sinh khối` (Hàm răng 1), `Sát thương gai` (Gai lưng **3**, thang sát thương của quái: "mất 1 máu" trong mô tả quá nhỏ so với máu quái 5–300). `legacy_factor` = 0.25 (TDD §5). Di sản gen không đổi sát thương cắn | Số chỉ nằm trong chữ mô tả; code không đọc được | Balance |
| D45 | Oxy và vùng tối [AI-chốt, cần xem lại] | Ra khỏi vùng thiếu oxy: vòng oxy đầy lại trong `oxygen_refill_time` = 1 giây, đồng hồ mất máu đặt lại. Hết oxy mất `env_damage` mỗi `oxygen_drain_period`, không đẩy lùi. Chết thì oxy đầy. Vùng tối: Global Light 2D xuống `dark_ambient` = 0,05 (màu theo `Room._ambient`, vùng thiếu oxy ngả đỏ đặt ở phòng); vòng sáng quanh nhân vật bán kính `dark_vision` = 1,5 ô, có Mắt kép thì bằng Công suất (6 ô); Đốm phát sáng (bán kính sáng) sáng ở mọi nơi. Rigidbody người chơi `NeverSleep` để đứng yên trong vùng vẫn bị tính. Qua cửa (thân tắt vật lý) oxy và trạng thái vùng giữ nguyên, không nạp lại | D22, D32, Art Bible §5 chỉ có số chính | Balance, World |
| D46 | Khung AI quái [AI-chốt, cần xem lại] | State machine bằng enum trong lớp cơ sở `Enemy` (Idle, Patrol, Chase, Windup, Attack, Recover, Stunned, Dead), loài override phương thức ảo thay vì `IEnemyState` (CLAUDE.md: dùng enum state machine, không framework). `Senses`: OverlapCircle layer PlayerBody trong Tầm phát hiện + raycast tầm nhìn chặn bởi địa hình; bỏ qua `Hurtbox.Hidden` (Đào bùn). Choáng: sát thương dồn ≥ Ngưỡng choáng (0 = không choáng) → `stun_time`, dồn về 0; đòn trúng lúc đang choáng không dồn (không khóa choáng liên tục). Đẩy lùi quái = `enemy_knockback_speed` × Hệ số bị đẩy lùi. Hình hộp đòn đánh (vị trí, kích thước) là hình học trên prefab loài, không phải số cân bằng. Sheet mới `AI quái` cho số AI và bầy | TDD §6 chỉ nêu tên thành phần | Balance, Enemies |
| D47 | Hành vi 10 loài chương 1 [AI-chốt, cần xem lại] | Isoxys: trúng đòn thì khép vỏ bất tử `isoxys_shell_time`. Bọ ba thùy: thấy người chơi thì cuộn, chỉ đòn từ trên xuống (pogo) lọt. Hallucigenia: chặn đòn từ trên, gai lưng gây sát thương chạm, đâm gai lên khi người chơi ở trên. Wiwaxia: vảy = giáp `wiwaxia_scale_armor`, vỡ trong lúc choáng. Ottoia: ẩn dưới bùn, bùn sủi (báo trước) rồi cắn kéo xuống. Leanchoilia: quét tầm xa phía trước. Haikouichthys hoang: bầy không né, đuổi và cắn; **giật DNA để sau** (DNA chưa là vật rơi). Sứa lược: trôi, không đuổi, phát sáng (Light2D). Vauxia: không phá được, hút người chơi `vauxia_pull_speed`. Sứa lược: Light2D bán kính 2,5 ô là hình placeholder, chốt số khi làm câu đố ánh sáng V4. Đòn cận chiến chỉ bắt đầu khi người chơi nằm trong hộp đòn (cả x lẫn y). Hình placeholder: hình học từ palette Cambri, mút gai #D9434B; kích thước pixel tạm | LDD §3 chỉ mô tả một dòng mỗi loài | Balance, Enemies |
| D48 | Khung boss chương 1, Hurdia và Năm Mắt [AI-chốt, cần xem lại] | Boss chạy vòng lặp: đợi hết choáng, ra một đòn, nghỉ `Recovery`. Mỗi đòn là một dòng Boss.csv (báo trước, sát thương); pha = pha cao nhất có "Từ % máu" ≥ % máu còn lại; ô chữ (vd. "khi bạn chết") = theo sự kiện. Báo trước: sprite chuyển #D9434B. Đòn lao dừng khi gặp tường, đi hết quãng, hoặc bị chặn không nhích được. Choáng ngắt đòn đang ra và thả người chơi đang bị tóm; không choáng chồng. Tóm: không tóm được khi người chơi đang dash, đang đào hay đã chết; bấm Cắn đủ số lần để thoát; giữ hết giờ thì cắn và thả. Gai (trait) gây sát thương ngược khi bị tóm. Hurdia: húc ngang đấu trường xen kẽ cào sỏi (quạt ±`hurdia_pebble_spread` 25°); dưới 50% húc hai lần. Năm Mắt: áp sát (tối đa `boss_approach_timeout` 3 s) rồi xen kẽ vòi tóm và vòi quét. Đấu trường: vào thì đóng cửa; thắng thì mở cửa, mở khóa năng lực thưởng, lưu, phát BossDefeated; boss đã thắng không xuất hiện lại. Số mới trong AI quái (đều [AI-chốt, cần xem lại] trừ dòng cuối có nguồn): `boss_charge_speed_factor` 2,5; `grab_hold_time` 1,5; `grab_escape_presses` 6; `hurdia_pebble_count` 3; `hurdia_pebble_speed` 7; `anomalocaris_oxygen_time` 8; `boss_approach_timeout` 3; `hurdia_pebble_spread` 25; `amplectobelua_enrage_speed` 1,3 (theo Boss.csv). Prefab placeholder: Hurdia 48×24 px, Năm Mắt 32×16 px có 5 mắt, kích thước hộp đòn là hình tạm | LDD §3, §6 chỉ mô tả hành vi một dòng; Boss.csv có báo trước và sát thương nhưng thiếu tốc độ húc, thời gian tóm, số sỏi | Balance, Enemies, World, Player |
| D49 | Amplectobelua đôi, Anomalocaris, kết thúc chapter [AI-chốt, cần xem lại] | Amplectobelua: mỗi con báo trước rồi lao thẳng vào người chơi, hai con từ hai phía nên cắt chéo nhau; một con chết thì con còn lại dùng đòn "amplectobelua_enrage" (báo trước ngắn hơn) và lao nhanh ×`amplectobelua_enrage_speed`. Anomalocaris: mỗi pha xen kẽ hai đòn. Pha 1: lao qua đấu trường, áp sát rồi quét càng. Pha 2: bật vùng tối của đấu trường; áp sát đánh từ bóng tối, tóm kéo về miệng. Pha 3: tắt vùng tối (bùn lắng để thấy rõ chỗ đào và cuộc đuổi); lao 3 lần, người chơi đang đào thì nó mất dấu và đứng yên hết thời gian nghỉ; đuổi người chơi, ở dưới đường thiếu oxy đủ `anomalocaris_oxygen_time` thì kiệt sức (choáng `stun_time`), ở trên đủ thời gian đó mà không theo xuống thì thôi đuổi. Áp sát tối đa `boss_approach_timeout` như Năm Mắt. Đấu trường Anomalocaris có cờ kết thúc chapter: thắng thì phát `ChapterCompleted`; màn hình kết thúc làm ở Giai đoạn 5. DNA lớn = số DNA rơi của Anomalocaris trong sheet Kẻ địch. Prefab placeholder: Amplectobelua 40×20 px, Anomalocaris 128×56 px (LDD: chiếm gần hết màn hình), hộp đòn là hình tạm | LDD §6, §7 tả đòn theo pha nhưng không nói cách chọn đòn, khi nào thôi đuổi, vùng tối pha 3 | Enemies, World |

## 2026-12-02 — Ref Pipeline

Người duyệt trong brief "Ref Pipeline + placeholder v2 chapter 1". Brief đánh số D49–D53; D49 đã dùng cho boss (feature/final-bosses) nên dời thành D50–D54 (người chốt 2026-12-02).

| # | Chủ đề | Quyết định | Lý do | File sửa |
| --- | --- | --- | --- | --- |
| D50 | Ảnh ref AI | Agent được gen ảnh ref qua ElevenLabs MCP vào `Docs/Refs/explore/`, ngoài `Assets/`, không bao giờ vào build. Chỉ người chọn ảnh vào `Docs/Refs/locked/` (agent chỉ copy sau khi người nêu tên file). Mọi lần gen ghi `Docs/Refs/log.csv`. Không gen ảnh khi người chưa yêu cầu | Cần định hướng hình ảnh trước khi vẽ sprite thật | CLAUDE.md, Docs/Refs/ |
| D51 | Ảnh ref không phải asset | Ảnh ref không phải asset. Sprite thật vẫn theo Art Bible §7 (người chỉnh trong Aseprite). Bảng theo dõi asset thêm cột "định hướng bằng ảnh AI" (khai báo Steam) | Khai báo Steam (TDD §11.2 quy tắc 7) | Art Bible §7 |
| D52 | Placeholder theo ref | Mở rộng D10: placeholder `PH_*` được vẽ bằng code theo ảnh ref đã khóa (bóng đen, palette vùng, viền, tầng sáng, frame animation), không chỉ hình học trơn. Vẫn nằm trong `Art/_Placeholder/` | Placeholder trơn không đủ để đánh giá đọc được | CLAUDE.md |
| D53 | Vai art-critic | Thêm vai `art-critic` (`.claude/agents/art-critic.md`); vòng critic mù tối đa 3 vòng, mỗi vòng có ngân sách | Đánh giá hình ảnh không thiên vị người dựng | .claude/agents |
| D54 | Nhân vật chính (Mẫu Lỗi) | Nhân vật chính không bắt buộc giống một loài cổ đại cụ thể: là mã gen lỗi mang gen Elder Thing, thiết kế sáng tạo và tối hơn. Vẫn giữ: kích thước/hitbox Art Bible §4 (Cambri 24×12), bơi, hướng về phía trước, mắt luôn thấy, nổi bật nhất trên nền (Art Bible trụ cột 1), đường vân ngọc gen Elder Thing, đủ 6 layer đặc điểm (`weapon_spines`, `weapon_teeth`, `defense_shell`, `defense_soft`, `sense_lateral`, `sense_glow`), đặc điểm không đổi bóng đen quá 20%. Quái và môi trường vẫn phải đúng khoa học | Người muốn nhân vật có bản sắc riêng | Art Bible §4, LDD_Ch1 §4 |

## 2026-12-02 — Giai đoạn 4 (graybox chương 1)

D50–D54 dành cho phiên Ref Pipeline (nhánh art/ref-pipeline-ch1).

| # | Chủ đề | Quyết định | Lý do | File sửa |
| --- | --- | --- | --- | --- |
| D55 | Thành phần sự kiện màn chơi [AI-chốt, cần xem lại] | Rương DNA ẩn cho `dna_cache_amount` 1 DNA, lưu theo id trong `CollectedSecrets`. Đền năng lực (V3 Đào bùn sau lở bùn, V4 Mang mở rộng cuối đường đua). Cửa tắt mở khi boss id đã thắng (Amplectobelua → về V1). Thảm sập sau `mat_collapse_delay` 0,6 s (chạm từ bất kỳ phía nào), không hồi lại đến khi nạp lại phòng. Bùn H2S: mất sát thương môi trường mỗi `h2s_damage_period` 1,5 s, tính từ sau một chu kỳ. Lở bùn: bức tường bùn chạy `mudslide_speed` 3 unit/s (chậm hơn bơi 6), chạm thì mất sát thương môi trường và bị đẩy theo hướng lở, chạy một lần mỗi lần nạp phòng. Bóng Anomalocaris V1 chạy lại mỗi lần vào phòng (không lưu). Câu đố ánh sáng: cửa mở khi mọi bàn đều có sứa lược | LDD §6 chỉ mô tả sự kiện, không có số | Balance (Người chơi), World |
| D56 | Graybox chương 1 [AI-chốt, cần xem lại] | 26 phòng dựng bằng code (`Gene/Build Chapter 1 Graybox`, dữ liệu ASCII ở `Editor/Graybox/Chapter1Rooms_V*.cs`), theo nhịp LDD §6: V1 6 phòng (Hurdia V1_06), V2 7 phòng (Năm Mắt V2_05, Rạn Tối Amplectobelua V2_06 mở lối tắt về V1_01), V3 5 phòng (lở bùn V3_03 dài 200 ô, đền Đào bùn V3_04), V4 5 phòng (câu đố ánh sáng V4_03, đường đua oxy V4_05 với 3 dải thiếu oxy rộng 24 ô, ngắn hơn ~36 ô nhịn thở), V5 3 phòng (đấu trường Anomalocaris 80×45, nước thiếu oxy dưới hàng 24). Ổ gen C1–C9. Cửa rộng 3 ô; cửa hai phòng ghép bằng độ lệch hàng/cột. Vị trí trên bản đồ của V2_05↔V2_06 và V2_06↔V3_01 lệch nhau (chỉ ảnh hưởng hình bản đồ, không ảnh hưởng đường đi). Biến thể ngũ giác V4_02 và xác trôi V5_01 còn là marker `TODO_*` | LDD chỉ tả nhịp từng vùng, không có bản vẽ phòng | Editor/Graybox, Scenes/Chapter1, Data/World/Map_Ch1 |

## 2026-12-02 — Giai đoạn 5 (UI)

| # | Chủ đề | Quyết định | Lý do | File sửa |
| --- | --- | --- | --- | --- |
| D57 | UI chương 1 [AI-chốt, cần xem lại] | **Nhập liệu:** phím Tương tác = F / tay cầm B (GDD 4.1 không có dòng này); Tạm dừng Esc/Start; Bản đồ Tab/Select; action map `UI` riêng, menu tự điều khiển tiêu điểm (một bước mỗi lần bấm). **Khung:** mọi menu đều dừng game, kể cả Tiêu đề và Kết thúc chapter; Chơi tiếp = khe được ghi gần nhất (thời gian file); Chọn khe chỉ mở từ Chơi mới, khe đã dùng hỏi xác nhận; Về tiêu đề = lưu, gỡ phòng. Chữ dùng font mặc định UI Toolkit cho tới khi chọn font pixel đủ dấu tiếng Việt. **HUD:** máu, sinh khối, DNA, ô năng lực mờ sau 4 s trong 0,5 s xuống 25% (0,5 s và 25% là tự chọn); vòng oxy, máu boss, mũi tên vỏ gen không mờ; vẫn hiện đủ khi còn ≤1 ô máu; nhiều boss (cặp Amplectobelua) dùng chung một thanh máu cộng dồn; ô năng lực không có vòng hồi chiêu (chương 1 không có năng lực chủ động). **Bản đồ:** con trỏ nhảy theo phòng; ghim 1 cái mỗi phòng, đặt ở tâm phòng, 6 loại, tối đa 30; người chơi hiện ở tâm phòng. **Bách khoa:** loài tính là "đã gặp" từ lần hạ đầu tiên; tên là tên chi/nhóm; phần mô tả còn thiếu ghi `TODO(science)`; tên vùng và tên năng lực tiếng Anh là bản dịch tự chọn. **Menu tiến hóa:** chỉ mở khi đang chạm ổ gen; giữ xác nhận 1 s; mua xong trang bị luôn; trang bị đặc điểm đã có thì miễn phí. **Cài đặt:** lưu theo máy (`settings.json`), không theo khe. Hỗ trợ: giảm sát thương nhận 50% làm tròn lên, tối thiểu 1, chỉ áp cho người chơi (đòn 1 ô vẫn mất 1); tắt đồng hồ oxy; game chậm 70% qua `GamePause.BaseScale`. Số hỗ trợ (0,5 và 0,7) lấy từ UIUX §4, đang nằm trong `Data/Settings/AssistRules.asset`, chưa có trong Balance. Âm lượng, phụ đề, rung tay cầm, giữ để dash, chế độ mù màu: mới chỉ lưu, chưa áp dụng. Đổi phím chỉ cho bàn phím | UIUX chỉ mô tả màn hình, không nói cách điều hướng, cách đếm loài đã gặp, cách làm tròn hỗ trợ | UI, Core, Combat (Health, HealthModel, HitFeedback), World (GameSession, RoomService, GeneCradle, PlayerOxygen), Enemies (Boss), Player (GameControls) |

## 2026-12-02 — Giai đoạn 6 (kiểm tra không kẹt)

| # | Chủ đề | Quyết định | Lý do | File sửa |
| --- | --- | --- | --- | --- |
| D58 | Câu đố ánh sáng và kiểm tra không kẹt [AI-chốt, cần xem lại] | **Sứa lược bị dụ:** khi người chơi trong `ctenophore_lure_radius` 5 ô, sứa trôi theo và giữ cách `ctenophore_lure_keep` 1,5 ô; ra ngoài thì về tuần tra quanh chỗ đang đứng (không về chỗ sinh). **Cửa ánh sáng lưu:** mở rồi thì lưu id `light_<phòng>` trong `SaveData.OpenedDoors`, nạp lại vẫn mở. **Bàn sáng:** mỗi hình chữ nhật `P` là một bàn, vùng kích hoạt phủ cả hình (V4_03 phủ cả hố 5×2), hình vẽ vẫn nhỏ. **Test không kẹt (EditMode, đọc scene đã dựng):** mỗi phòng một hoặc vài vùng, cắt bởi cổng năng lực, cổng đấu boss, chặn lối tắt, cửa ánh sáng; vật phẩm thuộc vùng mà ô của nó loang tới. Giả định: thắng được boss khi tới được đấu trường; câu đố ánh sáng giải được khi tới được phòng (có test PlayMode dắt sứa thật ở V4_03); không mô hình oxy (tin vào cổng Mang mở rộng). Không có cơ chế một chiều nào ngoài danh sách đã biết; cửa hai phòng phải hai chiều; phòng có dòng chảy phải có cổng Dash (dòng chảy nhanh hơn bơi, chỉ dash vượt được) | Review opus thấy câu đố V4_03 không giải được (sứa không theo người chơi, bàn nằm sai chỗ) và cửa ánh sáng đóng lại sau khi nạp | Enemies (Ctenophore), World (LightDoor, SaveData), Editor/Graybox (RoomZones, V4), Balance (AI quái), Tests |

## 2026-12-02 — Cửa 1 Ref Pipeline: chọn hướng hình ảnh

Người chọn sau khi xem batch 1 (`Docs/Refs/review/batch1_contact.png`, nhận xét từng ảnh trong `Docs/Refs/log.csv`).

| # | Chủ đề | Quyết định | Lý do | File sửa |
| --- | --- | --- | --- | --- |
| D59 | Ảnh khóa cửa 1 | Khóa vào `Docs/Refs/locked/`: `01_hero_A` (nhân vật: phôi lạc chỗ, mắt to; được lấy đuôi tua của `03_hero_C` nếu hợp, 03 chỉ là tham khảo đuôi), `05_bg_layers_v1` (nền 4 dải + gameplay thành 5 lớp), `06_props_ch1` (vật cản, cổng, vật trang trí), `07_creatures_g1` (hình dáng quái nhóm 1). `04_terrain_v1` chỉ tham khảo màu tile, không lấy bố cục. Lỗi đã biết của ảnh khóa không được chép: chữ trong 06, nội tạng nhiều màu trong 01 (chỉ lấy tông tối cùng sắc độ với thân), cá hiện đại và cây quạt trong 05, Marrella/bọ ba thùy vẽ góc 3/4 trong 07 (sprite phải nhìn ngang) | Người chọn hướng nhân vật và bộ ảnh nền/quái | Docs/Refs |
| D60 | Kích thước sprite mới (thay D54 "Cambri 24×12") | Mẫu Lỗi (dạng Cambri) ~**48×24 px** (đo ảnh 01: ô "24×12" thật ra ~60×30 và chỉ ở cỡ đó mới thấy mắt, vân ngọc, đuôi tua). Quái nhỏ 16–24 px, quái vừa 32–48 px, boss giữ tỉ lệ LDD (Anomalocaris chiếm gần hết màn hình). **Hitbox giữ như cũ** (Rigidbody/Capsule không đổi) trừ khi chơi thử cho thấy cần đổi; bóng đen sprite lớn hơn hitbox nên người chơi thấy "chạm trước khi trúng", sẽ chỉnh khi thấy. Các dạng khác (Devon…) chốt khi tới chapter đó | Thu nhỏ thật xuống 24×12 thì mọi hướng thành khối màu, chỉ còn thấy mắt (đã đo ở batch 1) | ArtBible §4, LDD_Ch1 §4 |
| D61 | Quy trình sprite v2 và ngân sách | Không gen thêm ảnh; bỏ batch 2 (không đủ credit, ~4.900 còn lại). Sprite/nền/tile `PH_*` v2 vẽ bằng script Python `tools/art/*.py` (Pillow + numpy, đã có trên máy; ghi vào `tools/requirements.txt`), đầu ra là PNG trong `Art/_Placeholder/`, Unity chỉ nhập và nối. Mỗi khung là một file PNG riêng `PH_<Tên>_<Clip>_<NN>.png` (không cắt sheet). Âm thanh qua ElevenLabs: giai đoạn 1 tối đa 1.200 credit, giai đoạn 2 tối đa 2.500 (giữ ≥1.000 dự phòng), luôn `estimate_only` trước, không gọi lại để thử lại; prompt không nêu tên game hay họa sĩ. Giai đoạn 1 chỉ làm phòng mẫu V1_01–V1_03 (Thức tỉnh, Bữa ăn đầu tiên, Cái bóng); giai đoạn 2 chỉ chạy khi người nói "tiếp" | Python chạy lặp nhanh hơn biên dịch C# để chỉnh hình; PNG riêng mỗi khung tránh phải sửa `.meta` để cắt sheet | tools/art, Art/_Placeholder |
