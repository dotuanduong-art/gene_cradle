# TDD — Gene Cradle (Unity 6, pixel art)

Dec 1, 2026 · @(͡• ͜ʖ ͡•) dw

## 1. Tổng quan kỹ thuật

Dùng Unity 6.6 (bản Update `6000.6.8f1`) với URP 2D, khóa phiên bản (DECISIONS D36). Unity khuyên dùng bản Update cho dự án mới; đánh đổi là thời gian hỗ trợ ngắn hơn LTS, nên khi bản LTS kế tiếp ra thì nâng cấp lên một lần và khóa luôn từ đó. Kiến trúc ưu tiên đơn giản, hướng dữ liệu (data-driven), để cả người lẫn AI đọc và sửa được dễ dàng. ([nguồn](https://unity.com/releases/unity-6-releases))

| Mục | Lựa chọn |
| --- | --- |
| Engine | Unity 6.6, khóa bản `6000.6.8f1` (không mở bằng bản khác, không tự nâng cấp) |
| Render pipeline | URP với 2D Renderer (ánh sáng 2D, shader graph) |
| Ngôn ngữ | C# |
| Nền tảng | Windows, macOS, Linux/Steam Deck; Switch sau |
| Độ phân giải nội bộ | 640×360, phóng chẵn bằng Pixel Perfect Camera |
| Pixels per unit | 16 (1 ô tile = 1 unit) |
| Khung hình mục tiêu | 60 fps ổn định, kể cả Steam Deck |
| Bộ nhớ mục tiêu | Dưới 1,5 GB RAM; mỗi chapter tải riêng |
| Thời gian tải | Dưới 0,5 giây khi qua phòng, dưới 5 giây khi đổi chapter |

**Package dùng**

| Package | Dùng cho |
| --- | --- |
| Universal RP (2D Renderer, Pixel Perfect Camera) | Render, ánh sáng 2D, giữ pixel sắc |
| Input System | Điều khiển, đổi phím |
| Cinemachine | Camera theo dõi, giới hạn trong phòng |
| 2D Tilemap + 2D Tilemap Extras | Vẽ màn, Rule Tile tự nối |
| 2D Aseprite Importer | Nhập thẳng file .aseprite |
| 2D Animation | Boss nhiều bộ phận, sprite ghép lớp |
| Addressables | Tải và giải phóng tài nguyên theo chapter |
| Localization | Tiếng Việt, tiếng Anh |
| UI Toolkit | Menu, HUD |
| Unity Test Framework | Test tự động |
| AI Assistant (có Unity MCP Server) | Cho AI agent thao tác trong Editor (xem mục 11) |

## 2. Kiến trúc

Kiến trúc có ba lớp: dịch vụ toàn cục, gameplay và dữ liệu. Gameplay và dịch vụ không gọi thẳng nhau mà báo sự kiện qua EventBus.

&#91;embedded content: kiến trúc · 3 lớp quanh một EventBus\]

Vì mỗi hệ thống chỉ biết EventBus và dữ liệu của mình, có thể giao cho AI viết hoặc sửa từng hệ thống riêng mà không làm hỏng phần khác.

## 3. Cấu trúc thư mục và quy ước code

Thư mục chia theo tính năng (feature), không chia theo loại file. Mỗi tính năng có Assembly Definition riêng để biên dịch nhanh và để AI chỉ cần đọc một thư mục khi sửa một tính năng.

```
Assets/
  _Project/
    Core/            # GameManager, EventBus, Services, SaveSystem
    Player/          # PlayerController, BodyProfile, Locomotion/, Abilities/
    Evolution/       # TraitData, AbilityData, EvolutionService
    Combat/          # Health, Hitbox, Hurtbox, DamageInfo
    Enemies/         # EnemyBrain, States/, từng loài trong Species/
    World/           # Room, RoomTransition, GeneCradle, MapService
    UI/              # HUD, EvolutionMenu, MapScreen (UI Toolkit)
    Audio/           # AudioService, Mixer, SFX bank
    Data/            # ScriptableObject: traits, abilities, enemies, chapters
    Art/
      Chapter1_Cambrian/  # .aseprite, tilesets, palettes
      Shared/
      _Placeholder/       # PH_*: sprite hình học tạo bằng code để test (ngoại lệ duy nhất agent được tạo)
    Scenes/
      Boot.unity
      Chapter1/      # mỗi phòng một scene
  Tests/
    EditMode/
    PlayMode/
Docs/                # GDD, TDD, Art Bible... bản markdown cho AI đọc; DECISIONS.md
  Balance.xlsx       # Bảng cân bằng, người sửa bằng Excel
  Balance/           # <sheet>.csv do tools/xlsx_to_csv.py xuất ra; Unity chỉ đọc thư mục này
tools/
  xlsx_to_csv.py     # Chạy ngoài Unity (Python + openpyxl)
  requirements.txt   # pip install -r tools/requirements.txt
CLAUDE.md            # Quy tắc cho AI agent (mục 11)
```

**Quy ước code**

- Tên class, method: PascalCase; biến private: `_camelCase`; hằng số: PascalCase.
- Không dùng singleton rải rác. Dịch vụ toàn cục (Save, Audio, Map) đăng ký một lần trong `Services` ở scene Boot.
- Các hệ thống nói chuyện qua `EventBus` (sự kiện có kiểu, ví dụ `PlayerDied`, `AbilityUnlocked`), không gọi thẳng nhau. `EventBus` là instance đăng ký trong `Services`, gọi bằng `Services.Get<EventBus>().Raise(...)` (D37).
- Assembly chỉ phụ thuộc một chiều, không có vòng: `Core` ← `Combat`, `Evolution` ← `Player`. Giao tiếp ngang hàng qua EventBus.
- Mọi con số cân bằng (máu, sát thương, tốc độ) nằm trong ScriptableObject, không viết cứng trong code. Field cân bằng không có giá trị mặc định; giá trị gán từ asset.
- Máu và sát thương là `int`. Máu người chơi và sát thương của quái tính theo ô; máu quái và sát thương của người chơi tính theo thang sát thương (cắn = 5).
- Mỗi file một class, dưới khoảng 300 dòng. File dài hơn thì tách.
- Dùng `[SerializeField] private` thay cho biến public.
- Logic thuần (tính sát thương, sinh khối, tiến hóa) viết trong class C# thường, không kế thừa MonoBehaviour, để test bằng EditMode test.

## 4. Player controller và hệ năng lực

Nhân vật gồm ba phần tách rời: **BodyProfile** (dạng cơ thể hiện tại, là dữ liệu), **Locomotion** (cách di chuyển, đổi theo môi trường) và **Abilities** (mỗi năng lực là một component riêng). Tiến hóa chỉ là đổi profile và bật thêm component, không sửa code controller.

**Trạng thái của nhân vật (state machine đơn giản bằng enum):** Normal, Dashing, Attacking, Hurt, Grabbed (bị boss tóm), Evolving, Dead.

**Dạng cơ thể và di chuyển**

```csharp
public enum Medium { Water, Land }

[CreateAssetMenu(menuName = "Gene/Body Profile")]
public class BodyProfile : ScriptableObject
{
    public string displayName;
    public Medium medium;
    // Không có giá trị mặc định: mọi số được importer gán từ Docs/Balance/*.csv
    public float maxSpeed;
    public float acceleration;
    public float deceleration;         // khi thả cần
    public float jumpForce;            // chỉ dùng trên cạn (từ chapter 2)
    public int baseHealth;             // theo ô máu
    public RuntimeAnimatorController animator;
}

public interface ILocomotion
{
    void Tick(PlayerContext ctx, Vector2 input, float dt);
}

public sealed class SwimLocomotion : ILocomotion
{
    public void Tick(PlayerContext ctx, Vector2 input, float dt)
    {
        // Dưới nước: không trọng lực, độ nổi 0 (Rigidbody2D.gravityScale = 0)
        var p = ctx.Profile;
        Vector2 target = Vector2.ClampMagnitude(input, 1f) * p.maxSpeed;
        float rate = input == Vector2.zero ? p.deceleration : p.acceleration;
        ctx.Rb.linearVelocity = Vector2.MoveTowards(
            ctx.Rb.linearVelocity, target, rate * dt);
    }
}
```

**Năng lực dạng module**

```csharp
public abstract class Ability : MonoBehaviour
{
    [SerializeField] protected AbilityData data;
    protected PlayerContext ctx;

    public AbilityData Data => data;
    public void Init(PlayerContext context) => ctx = context;
    public virtual bool CanUse() => ctx.Cooldowns.IsReady(data.Id);
    public abstract void Activate();
    public virtual void Tick(float dt) { }
}

public sealed class MyomereDash : Ability   // Bứt cơ
{
    public override void Activate()
    {
        if (!CanUse()) return;
        ctx.Rb.linearVelocity = ctx.AimDirection * data.Power;   // Power của Bứt cơ = vận tốc dash, unit/s
        ctx.Health.GrantInvulnerability(data.Duration);
        ctx.Cooldowns.Start(data.Id, data.Cooldown);
        ctx.State.Set(PlayerState.Dashing, data.Duration);
        Services.Get<EventBus>().Raise(new AbilityUsed(data.Id));
    }
}
```

**Cách ability gating hoạt động**

- `PlayerAbilities` giữ danh sách `AbilityId` đã mở và lưu vào file save.
- Trong màn, mỗi chướng ngại vật có component `AbilityGate` khai báo `AbilityId` cần có (ví dụ dòng chảy cần `MyomereDash`, sàn thảm vi khuẩn cần `Burrow`).
- Bản đồ đọc các `AbilityGate` để vẽ biểu tượng cửa bị chặn.
- Khi sang chapter mới, `EvolutionService` ánh xạ năng lực cũ sang dạng mới (ví dụ `MyomereDash` thành `GroundDash`) theo bảng trong `ChapterData`.

**Cảm giác điều khiển (cần có từ prototype):** coyote time 0,1 giây, input buffer 0,12 giây, hitstop 2–4 frame khi trúng đòn, gia tốc và giảm tốc riêng cho từng dạng cơ thể (số trong `Docs/Balance/`).

**Hướng đánh và pogo:** đòn đánh theo hướng mặt; giữ lên/xuống thì đánh lên/xuống. Đòn đánh xuống trúng mục tiêu thì đặt vận tốc Y bằng `pogo_bounce_speed` (đặt thẳng, không cộng dồn, vì dưới nước không có trọng lực), và không áp giảm tốc bơi trong `pogo_no_decel_time` giây đầu sau khi nảy.

## 5. Dữ liệu tiến hóa (ScriptableObject)

Toàn bộ nội dung tiến hóa nằm trong 4 loại asset. Thêm một đặc điểm mới chỉ cần tạo asset, không sửa code, nên designer (hoặc AI) làm được nội dung song song với lập trình.

| Asset | Chứa gì | Ví dụ |
| --- | --- | --- |
| `ChapterData` | Thời kỳ, BodyProfile khởi đầu, danh sách năng lực và đặc điểm được phép, bảng ánh xạ năng lực từ chapter trước | `Ch1_Cambrian.asset` |
| `AbilityData` | Id, tên, biểu tượng, mô tả sinh học, công suất, thời lượng, hồi chiêu | `Ability_MyomereDash.asset` |
| `TraitData` | Ô (Vũ khí / Phòng thủ / Giác quan), chi phí DNA, danh sách thay đổi chỉ số, lớp sprite cần bật | `Trait_DorsalSpines.asset` |
| `EnemyData` | Máu, sát thương, tốc độ, sinh khối và DNA rơi ra, trang bách khoa | `Enemy_Hallucigenia.asset` |

```csharp
public enum TraitSlot { Weapon, Defense, Sense }

[CreateAssetMenu(menuName = "Gene/Trait")]
public class TraitData : ScriptableObject
{
    public string Id;
    public TraitSlot Slot;
    public ChapterData Chapter;          // chỉ mở trong kỷ này
    public int DnaCost;                   // gán từ Balance, không có mặc định
    public StatModifier[] Modifiers;      // ví dụ Defense +1, SwimSpeed -15%
    public string[] SpriteLayersToEnable; // ví dụ "weapon_spines" (Art Bible mục 4)
    [TextArea] public string ScienceNote;
}
```

**Quy tắc thời kỳ trong code:** `EvolutionService.CanEquip(trait)` trả về false nếu `trait.Chapter` khác chapter hiện tại. Khi sang chapter mới, các trait cũ chuyển thành "di sản gen": giữ lại 25% giá trị `Modifiers`, bỏ phần hình ảnh.

**Nguồn số liệu:** các con số cân bằng được quản lý trong `Docs/Balance.xlsx`. `python tools/xlsx_to_csv.py` (openpyxl, chạy ngoài Unity) xuất mỗi sheet thành `Docs/Balance/<sheet>.csv`, lấy giá trị đã tính của công thức (file phải được lưu bằng Excel trước). Mỗi sheet dữ liệu có cột `Id` ASCII làm khóa; dòng không có `Id` (ví dụ dòng Tổng) bị bỏ qua. Một Editor script trong Unity chỉ đọc CSV và ghi vào asset. Nhờ vậy chỉnh cân bằng không cần mở từng asset.

**Mua đặc điểm:** DNA không khóa theo kỷ và mang sang chapter sau. Mua một đặc điểm là mở khóa vĩnh viễn trong kỷ đó; mua và đổi đặc điểm ở mọi ổ gen, đổi miễn phí. `CanEquip` vẫn kiểm tra kỷ.

## 6. Chiến đấu và AI quái

Chiến đấu dùng mô hình Hitbox/Hurtbox trên layer vật lý riêng; AI quái dùng state machine đơn giản. Không dùng behaviour tree vì quái trong game có hành vi ngắn, dễ đoán.

**Chiến đấu**

- `Hitbox` (gây sát thương) và `Hurtbox` (nhận sát thương) là collider trigger trên layer `PlayerAttack`, `EnemyAttack`, `PlayerBody`, `EnemyBody`. Ma trận va chạm chỉ bật các cặp cần thiết.
- Mọi lần trúng đòn tạo một `DamageInfo` (lượng, hướng, lực đẩy, loại, có trúng điểm yếu không). `Health` xử lý bất tử, giáp, và phát sự kiện `Damaged`, `Died`.
- Pogo: đòn đánh xuống trúng bất kỳ `Hurtbox` hay vật có tag `Bounceable` thì đẩy nhân vật lên.
- Hiệu ứng trúng đòn gom vào `HitFeedback`: hitstop (chỉnh `Time.timeScale` 2–4 frame), rung camera qua Cinemachine Impulse, nháy trắng bằng shader.

**AI quái**

| Thành phần | Vai trò |
| --- | --- |
| `EnemyBrain` | Giữ state hiện tại, chuyển state theo điều kiện |
| `IEnemyState` | Enter, Tick, Exit. Các state dùng chung: Idle, Patrol, Chase, Attack, Flee, Stunned, Dead |
| `Senses` | Tầm nhìn, góc nhìn, cảm nhận rung (cho Đường bên), kiểm tra vùng tối (cho Mắt kép) |
| `Species/` | Mỗi loài là một prefab ghép state có sẵn + 0–2 state riêng (ví dụ Trilobite có `CurlUp`) |
| `FlockAgent` | Bầy Marrella, Isoxys: thuật toán boids đơn giản, tối đa 40 con mỗi phòng |

**Boss:** dùng `BossBrain` với các pha là một danh sách pattern tấn công (`AttackPattern` ScriptableObject: thời gian báo trước, hitbox, hoạt cảnh). Chuyển pha theo % máu. Bộ phận boss dùng 2D Animation để animate rời (càng, thân, mắt).

## 7. Thế giới: scene, phòng, bản đồ, lưu game

Mỗi phòng là một scene riêng, tải cộng thêm (additive) vào scene `Boot` luôn mở. Cách này giữ bộ nhớ thấp, cho nhiều người (và AI) sửa các phòng khác nhau mà không xung đột file.

**Scene và phòng**

- `Boot.unity`: chứa Player, Camera, Services, UI, Audio. Không bao giờ bị gỡ.
- `Chapter1/Room_V1_03.unity`: chỉ chứa tilemap, quái, vật thể, cửa. Quy tắc đặt tên: `Room_<Vùng>_<số>`.
- `RoomTransition` ở rìa phòng: khi người chơi chạm, tải trước phòng kế bên bằng `SceneManager.LoadSceneAsync(..., LoadSceneMode.Additive)`, rồi gỡ phòng cũ sau khi qua hẳn.
- Mỗi phòng có `Room` component khai báo: Id, ranh giới camera (Cinemachine Confiner 2D), danh sách cửa và phòng nối tới, nhạc nền.

**Bản đồ**

- Một Editor script quét tất cả scene phòng, xuất ra `MapData` (hình dạng phòng, cửa, `AbilityGate`, ổ gen). In-game chỉ đọc `MapData`, không cần tải scene.
- Phòng được đánh dấu đã khám phá khi người chơi vào; lưu dưới dạng tập hợp Id phòng.

**Lưu game**

```csharp
[System.Serializable]
public class SaveData
{
    public int Version = 1;
    public string ChapterId;
    public string LastCradleId;
    public int MaxHealth, Biomass, Dna;
    public List<string> Abilities = new();
    public List<string> EquippedTraits = new();
    public List<string> DefeatedBosses = new();
    public List<string> ExploredRooms = new();
    public List<string> CollectedSecrets = new();
    public GeneShellData DroppedShell;   // vỏ gen rơi khi chết, có thể null
    public float PlayTimeSeconds;
}
```

- Ghi ra JSON trong `Application.persistentDataPath`, 3 khe. Ghi vào file tạm rồi đổi tên để không hỏng save khi mất điện.
- Mỗi lần lưu, giữ bản trước dưới dạng `.bak`. Khi đọc, file chính hỏng thì dùng `.bak`.
- Trường `Version` để chuyển đổi save cũ khi cập nhật game.
- Không lưu tham chiếu đến asset, chỉ lưu Id dạng chuỗi.

## 8. Pipeline pixel art

Nguyên tắc: mọi thứ phải nằm đúng lưới pixel 16 PPU, không bao giờ bị làm mờ hay co giãn lẻ. File gốc là .aseprite, nhập thẳng vào Unity, không xuất PNG trung gian.

**Cài đặt camera**

| Thiết lập | Giá trị |
| --- | --- |
| Pixel Perfect Camera: Assets PPU | 16 |
| Reference Resolution | 640 × 360 |
| Crop Frame | None (độ phân giải luôn chia hết) |
| Grid Snapping | Upscale Render Texture |
| Cinemachine | Dùng Pixel Perfect extension để camera không rung pixel |

**Thiết lập import (dùng Preset áp cho cả thư mục Art)**

| Thiết lập | Giá trị |
| --- | --- |
| Pixels Per Unit | 16 |
| Filter Mode | Point (no filter) |
| Compression | None |
| Generate Mip Maps | Tắt |
| Pivot | Bottom Center cho nhân vật, Center cho đạn và hiệu ứng |

**Quy trình một sprite**

1. Vẽ hoặc tạo bản nháp bằng AI (mục 11), rồi chỉnh lại trong Aseprite bằng đúng palette của vùng.
2. Đặt tên tag animation trong Aseprite theo chuẩn: `idle`, `move`, `attack`, `hurt`, `death`; nhân vật thêm `dash`, `attack_up`, `attack_down`, `evolve` (Art Bible mục 6).
3. Đặt tên layer cho sprite ghép: `body`, `head`, và một layer cho mỗi lựa chọn đặc điểm theo mẫu `<ô>_<lựa chọn>` (chapter 1: `weapon_spines`, `weapon_teeth`, `defense_shell`, `defense_soft`, `sense_lateral`, `sense_glow`; Art Bible mục 4).
4. Lưu file vào `Art/ChapterX/`. 2D Aseprite Importer tự tạo sprite, animation clip theo tag và layer.
5. Một Editor script kiểm tra: đúng palette, đúng kích thước theo Art Bible, đủ tag bắt buộc. Sai thì báo lỗi trong Console.

**Tilemap:** mỗi vùng một tileset 16×16, dùng Rule Tile cho địa hình tự nối. Tilemap chia 4 lớp: Background, Collision, Foreground, Decor.

**Ánh sáng:** URP 2D Lights. Đèn Global cho màu vùng, Point Light cho đốm phát sáng và Mắt kép. Sprite dùng material Sprite-Lit-Default; ánh sáng chỉ đổi màu từng pixel, không làm mờ.

## 9. Input, UI, audio, localization

| Hệ thống | Cách làm |
| --- | --- |
| Input | Input System với một file `GameControls.inputactions`, hai action map: `Gameplay`, `UI`. Đổi phím lưu bằng `SaveBindingOverridesAsJson`. Biểu tượng nút tự đổi theo tay cầm đang dùng |
| UI | UI Toolkit (UXML + USS) cho menu, HUD, bản đồ, bách khoa. Font pixel, kích thước chữ là bội số của 8 px. UI vẽ ở độ phân giải nội bộ rồi phóng chẵn như game |
| Audio | Audio Mixer với các nhóm Music, SFX, Ambience, UI. `AudioService` quản lý pool AudioSource. Snapshot `Underwater` bật bộ lọc low-pass khi ở dưới nước. Nhạc động bằng các track chồng lớp, điều chỉnh âm lượng theo cường độ trận đánh |
| Localization | Package Localization, String Table cho vi và en. Không viết cứng chữ nào trong code hoặc UXML. Font pixel phải hỗ trợ đầy đủ dấu tiếng Việt |

**Lưu ý font:** nhiều font pixel miễn phí không có đủ dấu tiếng Việt (ặ, ệ, ờ...). Cần chọn hoặc tự vẽ font có đủ bộ ký tự Latin mở rộng ngay từ giai đoạn prototype.

## 10. Build, test, version control

Mọi thay đổi, kể cả do AI viết, đi qua cùng một quy trình: nhánh riêng, test tự động, chơi thử, rồi mới gộp vào nhánh chính.

**Version control**

- Git + Git LFS trên GitHub. LFS cho `.aseprite`, `.png`, `.wav`, `.ogg`, `.psd`.
- `.gitignore` chuẩn Unity (bỏ `Library/`, `Temp/`, `Logs/`, `UserSettings/`).
- Editor Settings: Asset Serialization = Force Text, Version Control = Visible Meta Files.
- Nhánh: `main` luôn chơi được; mỗi tính năng một nhánh `feature/<tên>`; gộp bằng pull request.
- Dùng Unity Smart Merge (UnityYAMLMerge) cho scene và prefab. Mỗi phòng một scene nên hiếm khi xung đột.

**Test**

| Loại | Kiểm tra gì | Khi nào chạy |
| --- | --- | --- |
| EditMode | Logic thuần: sát thương, sinh khối, tiến hóa, quy tắc thời kỳ, save/load | Mỗi pull request |
| PlayMode | Nhân vật di chuyển, cửa năng lực mở đúng, chuyển phòng không lỗi | Mỗi pull request |
| Kiểm tra dữ liệu | Mọi asset có Id duy nhất, mọi `AbilityGate` trỏ tới năng lực có thật, mọi phòng đến được | Mỗi pull request |
| Playtest | Cảm giác, độ khó, chỗ bị kẹt | Mỗi 2 tuần và ở mỗi cửa kiểm tra |

**Build**

- GitHub Actions với GameCI: chạy test và build Windows mỗi khi gộp vào `main`.
- Build đêm (nightly) đẩy lên nhánh Steam beta riêng để playtester chơi thử.
- Bản build có menu debug (bật bằng phím F1): nhảy tới phòng bất kỳ, mở năng lực, bất tử. Menu này bị loại khỏi bản phát hành bằng scripting define.

## 11. Quy trình xây game với AI

AI làm bản nháp và việc lặp lại; người giữ quyết định thiết kế, chất lượng hình ảnh và cảm giác chơi. Mọi thứ AI tạo ra đều đi qua Git và được người duyệt trước khi vào nhánh chính.

&#91;embedded content: workflow với AI · 6 bước, vòng 2 tuần\]

Mỗi vòng 2 tuần kết thúc bằng một bản build chơi được; phản hồi playtest quay lại thành thay đổi thiết kế và task mới.

### 11.1 Công cụ

| Việc | Công cụ | Ghi chú |
| --- | --- | --- |
| Thiết kế, tài liệu, nghiên cứu cổ sinh vật | Claude | Viết GDD, LDD, Art Bible; kiểm tra khoa học |
| Code, thao tác trong Editor | Claude Code + Unity MCP Server | Unity MCP Server chính thức nằm trong package AI Assistant, cho agent như Claude Code xem scene, tạo object, chạy test trong Editor ([Unity](https://unity.com/blog/unity-ai-mcp-how-to-get-started)). Có cả bản mã nguồn mở nếu không dùng gói của Unity |
| Sprite và animation nháp | PixelLab hoặc Retro Diffusion | Cả hai sinh ảnh trên lưới pixel thật và có plugin cho Aseprite ([so sánh](https://app.cinevva.com/guides/ai-pixel-art-generators)) |
| Chỉnh sửa pixel art | Aseprite | Luôn là bước cuối của mọi sprite |
| Hiệu ứng âm thanh, giọng nháp | ElevenLabs | Tiếng sinh vật cần chỉnh thêm (làm chậm, chồng lớp) |
| Version control, CI | GitHub + GameCI | AI mở pull request, không push thẳng vào `main` |

### 11.2 Quy tắc làm việc với AI

1. **Tài liệu là nguồn sự thật.** GDD, TDD, Art Bible được xuất sang markdown trong thư mục `Docs/` để agent đọc trước khi làm.
2. **Task nhỏ.** Mỗi task giao cho AI gói trong một tính năng, có tiêu chí hoàn thành rõ ràng và kiểm tra được bằng test.
3. **Test trước khi tin.** Yêu cầu AI viết test cùng code. Code không có test thì không gộp.
4. **Người chơi thử mọi thay đổi về cảm giác.** AI không tự cảm nhận được độ "đã tay"; số liệu di chuyển và chiến đấu luôn do người chốt.
5. **Art AI chỉ là nháp.** AI hiện làm sprite tĩnh khá tốt nhưng còn khó giữ các frame animation nhất quán ([nguồn](https://freegamesprites.com/news/ai-pixel-art-generation-2026-tools-and-workflows)). Mọi sprite đều được vẽ lại hoặc chỉnh tay theo palette và quy chuẩn trong Art Bible.
6. **Không nhắc tên game hay họa sĩ khác trong prompt tạo hình**, để tránh sao chép phong cách có bản quyền.
7. **Khai báo trên Steam.** Steam yêu cầu khai báo nội dung có dùng AI tạo ra; ghi lại asset nào có dùng AI ngay từ đầu.

### 11.3 File CLAUDE.md (đặt ở gốc repo)

```markdown
# Gene Cradle – quy tắc cho AI agent
- Đọc Docs/TDD.md và Docs/GDD.md trước khi sửa code.
- Unity 6.6 (`6000.6.8f1`), URP 2D, C#. PPU = 16, độ phân giải nội bộ 640x360.
- Code đặt trong Assets/_Project/<Feature>/, mỗi feature có asmdef riêng.
- Không viết cứng số cân bằng: dùng ScriptableObject trong Data/.
- Các hệ thống giao tiếp qua EventBus, không gọi thẳng nhau.
- Dùng Rigidbody2D.linearVelocity (Unity 6), không dùng velocity.
- Mọi logic mới phải có EditMode test trong Assets/Tests/.
- Không sửa file .unity/.prefab bằng tay; dùng Unity MCP.
- Làm trên nhánh feature/<tên>, mở PR, không push vào main.
```

### 11.4 Prompt mẫu

**Giao task code cho Claude Code:**

```
Task: thêm năng lực Burrow (Đào bùn) theo TDD mục 4 và LDD chapter 1 mục 4.
- Kế thừa Ability, dữ liệu lấy từ AbilityData.
- Khi kích hoạt trên tile có tag MicrobialMat: chui xuống, ẩn khỏi Senses của quái.
- Thêm AbilityGate tương ứng.
- Viết EditMode test cho logic và PlayMode test cho việc đi qua sàn.
- Hoàn thành khi: test xanh, chạy được trong Room_V3_02, mở PR kèm mô tả.
```

**Tạo sprite nháp (PixelLab / Retro Diffusion):**

```
Side view pixel art, 24x12 px, tiny early chordate fish-like creature,
smooth eel body, small tail fin, visible muscle segments, dark eye,
limited palette of 8 colors (paste palette hex from Art Bible),
transparent background, no outline glow, no text.
```

### 11.5 Nhịp một vòng 2 tuần

- **Ngày 1:** chọn mục tiêu, nhờ Claude tách thành task, xếp vào backlog.
- **Ngày 2–8:** mỗi ngày giao 2–4 task cho AI, review PR, chơi thử; song song sửa art.
- **Ngày 9:** đóng tính năng, chỉ sửa lỗi.
- **Ngày 10:** build, playtest với 2–5 người, nhờ AI tổng hợp ghi chú thành danh sách vấn đề, cập nhật tài liệu.
