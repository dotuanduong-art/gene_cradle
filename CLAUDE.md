# CLAUDE.md — Gene Cradle

Metroidvania 2D pixel art về một sinh vật tiến hóa qua các kỷ địa chất (Cambri → Devon → Phấn trắng → Băng hà), làm bằng Unity.
File này là quy tắc cho AI agent (Claude Code). Đọc hết trước khi làm bất kỳ task nào.

Phần 1 dựa trên bộ quy tắc "Karpathy-Inspired Claude Code Guidelines" (Forrest Chang, MIT),
tổng hợp từ nhận xét của Andrej Karpathy về những lỗi hay gặp khi LLM viết code. Phần 2 là quy tắc riêng của dự án.

**Đánh đổi:** các quy tắc này ưu tiên cẩn thận hơn tốc độ. Với task vặt (sửa typo, đổi một hằng số), tự cân nhắc.

---

## PHẦN 1 — Bốn nguyên tắc

### 1. Nghĩ trước khi code

**Không tự giả định. Không giấu chỗ chưa rõ. Nêu ra các đánh đổi.**

Trước khi viết code:
- Nói rõ các giả định của bạn. Không chắc thì hỏi.
- Nếu yêu cầu hiểu được theo nhiều cách, liệt kê ra, đừng âm thầm chọn một.
- Nếu có cách đơn giản hơn, nói ra. Phản biện khi cần.
- Có chỗ không hiểu thì dừng lại, nói rõ chỗ đó và hỏi.

Riêng dự án này:
- Quyết định gameplay (số liệu, hành vi quái, cảm giác điều khiển) nằm trong `Docs/`. Tài liệu không ghi thì **hỏi**, không tự bịa.
- Tài liệu mâu thuẫn với yêu cầu thì báo ra trước khi làm.

### 2. Đơn giản trước tiên

**Viết ít code nhất giải quyết được vấn đề. Không viết trước cho những thứ chưa ai yêu cầu.**

- Không thêm tính năng ngoài yêu cầu.
- Không tạo abstraction cho code chỉ dùng một lần.
- Không thêm "tính linh hoạt" hay cấu hình mà không ai yêu cầu.
- Không xử lý lỗi cho những trường hợp không thể xảy ra.
- Viết 200 dòng mà 50 dòng là đủ thì viết lại.
- Tự hỏi: "Một kỹ sư senior có thấy chỗ này phức tạp quá không?" Nếu có thì rút gọn.

Riêng dự án này:
- Không thêm framework: không DI container, không DOTS/ECS, không behaviour tree, không UniRx/async framework.
  Dùng MonoBehaviour, ScriptableObject, enum state machine và EventBus có sẵn.
- Không thêm package hay asset từ Asset Store khi chưa hỏi.

### 3. Sửa có chủ đích

**Chỉ đụng vào chỗ bắt buộc phải đụng. Chỉ dọn rác do chính mình tạo ra.**

Khi sửa code có sẵn:
- Không "tiện tay cải thiện" code, comment hay format bên cạnh.
- Không refactor thứ đang chạy tốt.
- Theo đúng style đang có, kể cả khi bạn sẽ viết khác.
- Thấy code chết không liên quan thì báo ra, không xóa.

Khi thay đổi của bạn làm sót lại thứ không dùng:
- Xóa import, biến, hàm mà **thay đổi của bạn** làm cho thừa.
- Không xóa code chết có sẵn từ trước, trừ khi được yêu cầu.

Phép thử: mỗi dòng thay đổi phải truy được về yêu cầu của task.

Riêng dự án này:
- **Không bao giờ** sửa `.unity`, `.prefab`, `.asset`, `.meta` bằng cách sửa text. Dùng Unity MCP hoặc Editor script.
- Không đổi tên hay di chuyển asset bên ngoài Unity: sẽ hỏng GUID và mất tham chiếu.
- Không sửa `ProjectSettings/` hay `Packages/manifest.json` khi chưa được yêu cầu.

### 4. Làm theo mục tiêu kiểm chứng được

**Đặt tiêu chí thành công. Lặp đến khi đạt.**

Biến task thành mục tiêu kiểm tra được:
- "Thêm validation" → viết test cho đầu vào sai, rồi làm cho test qua.
- "Sửa bug" → viết test tái hiện bug, rồi làm cho test qua.
- "Refactor X" → test phải qua cả trước và sau.

Với task nhiều bước, nêu kế hoạch ngắn trước:
```
1. [Bước] → kiểm tra: [cách kiểm tra]
2. [Bước] → kiểm tra: [cách kiểm tra]
3. [Bước] → kiểm tra: [cách kiểm tra]
```

Tiêu chí rõ ràng giúp bạn tự lặp đến khi xong. Tiêu chí mơ hồ ("làm cho nó chạy") thì phải hỏi lại liên tục.

Riêng dự án này: **cảm giác điều khiển không test tự động được.** Với thay đổi về di chuyển, chiến đấu, camera,
hãy nói rõ người cần chơi thử cái gì, ở phòng nào. Đừng tuyên bố là "đã ổn".

---

## PHẦN 2 — Thông tin dự án

### Stack
- Unity **6.6, khóa bản `6000.6.8f1`**, URP với 2D Renderer, C#. **Không mở project bằng bản khác và không tự nâng cấp** (DECISIONS D36).
- Pixel art: **PPU = 16**, độ phân giải nội bộ **640×360**, Pixel Perfect Camera, Filter Mode = Point.
- Package: Input System, Cinemachine, 2D Tilemap + Extras, 2D Aseprite Importer, 2D Animation,
  Addressables, Localization, UI Toolkit, Unity Test Framework.
- Unity 6 API: dùng `Rigidbody2D.linearVelocity`, **không** dùng `velocity` (đã lỗi thời).

### Tài liệu (nguồn sự thật)
| File | Đọc khi |
|---|---|
| `Docs/GDD.md` | Mọi task gameplay |
| `Docs/TDD.md` | Mọi task code: kiến trúc, quy ước, pipeline |
| `Docs/ArtBible.md` | Mọi task liên quan sprite, palette, animation, VFX, UI |
| `Docs/LDD_Ch1.md`, `Docs/LDD_Ch2-4.md` | Task về màn chơi, quái, boss của chapter đó |
| `Docs/Balance.xlsx` + `Docs/Balance/*.csv` | Mọi con số: máu, sát thương, tốc độ, chi phí DNA. Người sửa `.xlsx` bằng Excel; `python tools/xlsx_to_csv.py` xuất CSV; Unity chỉ đọc CSV, khóa là cột `Id` |
| `Docs/DECISIONS.md` | Trước mọi task: các quyết định đã chốt |
| `Docs/LoreBible.md`, `Docs/Bestiary.md` | Task về lore, tên loài, nội dung bách khoa |
| `Docs/UIUX.md`, `Docs/AudioDesign.md`, `Docs/QAPlan.md` | Task UI, âm thanh, test |

**Khi tài liệu mâu thuẫn, ưu tiên: Balance > LDD > Art Bible > TDD > GDD.** Báo ra chỗ mâu thuẫn và ghi quyết định vào `Docs/DECISIONS.md`.

### Bản đồ thư mục
```
Assets/_Project/
  Core/       EventBus, Services, SaveSystem, GameManager
  Player/     PlayerController, Locomotion/, Abilities/
  Evolution/  EvolutionService, TraitData, AbilityData, ChapterData
  Combat/     Health, Hitbox, Hurtbox, DamageInfo, HitFeedback
  Enemies/    EnemyBrain, States/, Species/<TênLoài>/
  World/      Room, RoomTransition, AbilityGate, GeneCradle, MapService
  UI/         UI Toolkit (UXML/USS) + controller
  Audio/      AudioService, mixer
  Data/       ScriptableObject asset (không chứa code)
  Art/        .aseprite, tileset, palette. Agent KHÔNG tạo file trong Art/,
              trừ Art/_Placeholder/PH_* (xem "Không bao giờ").
  Scenes/     Boot.unity + ChapterN/Room_<Vùng>_<Số>.unity
Assets/Tests/ EditMode/, PlayMode/
```
- `Docs/Refs/` (ảnh ref AI, ref khoa học, log) nằm **ngoài `Assets/`**, không bao giờ vào build (DECISIONS D50, D51).
- Placeholder `PH_*` được vẽ bằng code theo ảnh ref đã khóa trong `Docs/Refs/locked/` (bóng đen, palette, viền, tầng sáng, frame), không chỉ hình học trơn (D52).
- **Không gen ảnh** (ElevenLabs hay công cụ khác, tốn credit thật) khi người chưa yêu cầu; agent không tự chọn ảnh vào `locked/`.

### Quy tắc kiến trúc
- Mỗi feature có Assembly Definition riêng. Chỉ phụ thuộc theo một chiều, không có vòng phụ thuộc; giao tiếp ngang hàng qua `EventBus` với sự kiện có kiểu.
  Sơ đồ: `Core` ← `Combat`, `Evolution` ← `Player` (Player được tham chiếu Combat và Evolution; Core không tham chiếu ai).
- Không có singleton rải rác. Dịch vụ toàn cục đăng ký trong `Services` ở scene `Boot`.
- **Domain reload đang tắt.** Mọi biến static phải tự reset bằng `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`. Có test cho việc này nếu được.
- **Không viết cứng số cân bằng.** Mọi số nằm trong ScriptableObject ở `Data/`, nhập từ `Docs/Balance/*.csv`. Field cân bằng không có giá trị mặc định trong code.
- Logic thuần (sát thương, sinh khối, tiến hóa, quy tắc thời kỳ, save) viết trong class C# thường để test được bằng EditMode.
- Năng lực mới = một class kế thừa `Ability` + một `AbilityData` asset. Không sửa `PlayerController` để thêm năng lực.
- **Quy tắc thời kỳ:** trait chỉ trang bị được trong chapter của nó (`EvolutionService.CanEquip`). Không bao giờ bỏ qua kiểm tra này.

### Quy ước code
- PascalCase cho class, method, hằng số; `_camelCase` cho field private; `[SerializeField] private` thay cho field public.
- Một class một file, khoảng dưới 300 dòng.
- Không có chữ hiển thị viết cứng: mọi text đi qua String Table của Localization (vi, en).
- Không dùng `FindObjectOfType`/`GameObject.Find` trong code gameplay.

### Lệnh
**Luôn chạy test bằng `tools/run-tests.ps1`, không gõ lệnh Unity tay.** Script trả mã khác 0 nếu test hỏng, lỗi biên dịch, hoặc không chạy được; in tóm tắt và tên test hỏng.
- **Editor đang mở project** (thường gặp): script chạy test *trong* Editor đó qua Unity CLI + package Pipeline:
  kiểm tra Editor `ready`, không ở Play Mode, không có scene chưa lưu → `unity recompile` (in lỗi biên dịch) →
  `unity command test run` → ghi `Logs/tests/<platform>-<thời gian>.json`. Editor không cần focus.
- **Editor đóng**: script tự tìm Unity đúng phiên bản trong `ProjectVersion.txt`, chạy headless, ghi `.xml` + `.log`.
```powershell
powershell -ExecutionPolicy Bypass -File tools/run-tests.ps1 -Platform All   # hoặc EditMode / PlayMode
```

**Làm việc khi Editor đang mở** (người dùng giữ Editor mở để chơi thử):
- Kiểm tra trước: `unity status --project-path "D:\Gene Cradle" --format json` (state `ready`).
- Tạo/sửa scene, prefab, asset **trong Editor đang mở** bằng `unity command ...` hoặc `unity command script eval '<C#>'`
  (luôn kèm `--project-path`). Tìm lệnh bằng `unity command --query <từ khóa>`.
- **Không** chạy Editor headless song song (`-batchmode`, `-executeMethod`). **Không** bắt người dùng đóng Editor.
- Sau khi sửa code: `unity recompile --project-path "D:\Gene Cradle"`, đọc lỗi biên dịch, sửa xong mới chạy test.
- **Không bao giờ** vào hay thoát Play Mode khi người dùng đang chơi thử. Trước khi chạy test PlayMode, kiểm tra Editor không ở Play Mode
  (script tự kiểm tra và dừng). Đang ở Play Mode thì báo người dùng, không tự thoát.
- Lưu scene có thay đổi của mình (`unity command scene save --path <scene>`) trước khi chạy test; scene chưa lưu làm test runner treo ở hộp thoại lưu.
- Không sửa/khôi phục file scene trên đĩa (kể cả `git checkout`) khi scene đó đang mở: Editor hiện hộp thoại "modified externally" và khóa luồng chính,
  mọi `unity command` sẽ timeout.
- Lệnh `unity command` timeout: kiểm tra Play Mode (`script eval 'return UnityEditor.EditorApplication.isPlaying;'`) và hộp thoại modal trước khi thử lại.

### Git
- Làm trên nhánh `feature/<tên-ngắn>`. **Không bao giờ** push hay commit thẳng vào `main`.
- Commit nhỏ, message dạng `<feature>: <thay đổi>` (ví dụ `abilities: add Burrow`).
- Mở pull request kèm: đã đổi gì, vì sao, test nào chứng minh, người cần chơi thử cái gì.
- Không commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, hay file build.

### Định nghĩa "xong"
Task chỉ được coi là xong khi:
1. Code biên dịch được, Console không có lỗi hay cảnh báo mới.
2. Test mới cho logic mới qua; test cũ vẫn qua.
3. Không có số cân bằng nào bị viết cứng.
4. Diff chỉ chứa những gì task yêu cầu.
5. Mô tả PR ghi rõ những gì cần người chơi thử.

### Không bao giờ
- Bịa thông tin cổ sinh vật (tên loài, thời kỳ, giải phẫu). Không chắc thì hỏi hoặc ghi `TODO(science)`.
- Tạo hay sửa file pixel art. Art do người làm theo `Docs/ArtBible.md`.
  Ngoại lệ duy nhất: sprite placeholder hình học (ô vuông, chữ nhật, caro) tạo bằng code để test,
  đặt trong `Art/_Placeholder/`, tên bắt đầu bằng `PH_`.
- Mở project bằng Unity khác `6000.6.8f1`, hoặc tự nâng cấp phiên bản Unity / package của project (sẽ nâng cấp project không quay lại được). Nâng cấp chỉ làm khi có quyết định mới trong `Docs/DECISIONS.md`.
- Xóa hay tạo lại file `.meta`.
- Tắt test để làm CI xanh.
