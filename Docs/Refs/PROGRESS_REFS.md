# PROGRESS_REFS — Ref Pipeline chapter 1

Đọc lại file này sau mỗi lần reset context. Nhánh `art/ref-pipeline-ch1`, worktree `D:\GeneCradle-refs` (checkout `D:\Gene Cradle` thuộc phiên build chapter 1; không đổi nhánh ở đó). Quyết định: DECISIONS D50–D54 (brief ghi D49–D53, dời vì D49 đã dùng).

## Pha 1 — Chuẩn bị (xong, chưa tốn credit)

**Đã làm**
- D50–D54 ghi vào DECISIONS; Art Bible §4 (dòng Mẫu Lỗi), §7 bước 7 (cột ảnh AI); LDD_Ch1 §4 (Dạng khởi đầu) theo D54; CLAUDE.md thêm 3 dòng.
- Thư mục `Docs/Refs/` (science, explore, locked, review/keys), `STYLE_PROMPT.md`, `log.csv`, `Docs/Balance/RefMap.csv` (header).
- `tools/xlsx_to_csv.py` không xóa `RefMap.csv` nữa (script xóa mọi CSV không có trong Balance.xlsx).
- Ref khoa học: 23 ảnh, 14 loài (LDD §3 có 14 dòng; brief ghi 13), Wikimedia Commons, giấy phép CC0 / PD / CC BY / CC BY-SA. Mỗi loài có `SOURCES.md` (tác giả, giấy phép, URL, bộ phận bắt buộc, TODO(science)).

**Giả định**
- Sứa lược dùng Ctenorhabdotus capulus làm mẫu; bọ ba thùy dùng Olenoides serratus (LDD không nêu chi).
- Haikouichthys giờ chỉ là quái bầy hoang (nhân vật không còn lấy nó làm mẫu, D54).

**Ước tính credit (estimate_only, 2026-12-02)**

| Model | 1 lệnh (4 ảnh) |
| --- | --- |
| gpt-image-2.5-sunburst | ~762 credit |
| flux-2-pro | ~1.091 credit |
| gemini-3-pro-image | ~4.872 credit |

Tài khoản: starter, đã dùng 33.491 / 40.000, **còn ~6.509**, reset 2026-12-24. Batch 1 (6 lệnh sunburst) ≈ **4.570** (chưa tính phụ phí ảnh đầu vào của sheet quái). Batch 2 (10 lệnh, phần lớn gemini theo brief) ≈ 20.000–45.000: **không đủ** với số dư hiện tại.
Ba lệnh estimate tạo ra 3 flow rỗng trên ElevenLabs (không tốn credit).

**Cần người:** duyệt chi tiêu batch 1 khi biết số dư (xem câu hỏi ở cửa trước Pha 2).

## Pha 2 — Batch 1 (đã đổi theo người, 2026-12-02)

Người chỉ đạo: **mỗi lệnh 1 ảnh**; thử trước quái, nhân vật chính, địa hình, các lớp nền, vật cản / bổ sung địa hình. Bỏ 2 cảnh V1 (Thức tỉnh, Cái bóng) khỏi batch này. 7 lệnh (vượt trần 6 của brief nhưng chi phí ~1.570 thay vì ~4.570; cách tính 1 ảnh do người yêu cầu).

Flow ElevenLabs: `us1FKxy3ttyLg14aGcVo` ("GeneCradle ch1 batch1"). Model: gpt-image-2.5-sunburst, mặc định 16:9 (1280×720).

| # | File | Credit | Trạng thái |
| --- | --- | --- | --- |
| 1 | `explore/batch1/01_hero_A.png` | 190 | xong |
| 2 | `explore/batch1/02_hero_B.png` | 190 | xong |
| 3 | `explore/batch1/03_hero_C.png` | 190 | xong |
| 4 | `explore/batch1/04_terrain_v1.png` | 190 | xong (nền trong suốt, có chữ) |
| 5 | `explore/batch1/05_bg_layers_v1.png` | 190 | xong |
| 6 | `explore/batch1/06_props_ch1.png` | 190 | xong (có chữ) |
| 7 | `explore/batch1/07_creatures_g1.png` | 433 | xong (ảnh đầu vào: `input_sci_group1.png` người tải lên) |

Đã tiêu: 1.573 credit (còn ~4.936). **CỬA 1: người đã chọn (2026-12-02), D59–D61.** Khóa vào `locked/`: 01_hero_A, 05_bg_layers_v1, 06_props_ch1, 07_creatures_g1 (+ 03_hero_C chỉ lấy đuôi, 04_terrain_v1 chỉ tham khảo màu). Contact sheet: `review/batch1_contact.png`. Nhận xét từng ảnh: `log.csv`.

**Đo được:** ô "24×12" trong ảnh nhân vật thật ra ~60×30 px; thu nhỏ thật xuống 24×12 thì cả 3 hướng thành khối màu, chỉ A còn thấy mắt.

**Lỗi / chưa làm:** Wikimedia trả 429 cho trình tải của ElevenLabs (chỉ Marrella qua được, node `BoKhKVLzmvwkwVAhF2VH`, không dùng) nên ảnh khoa học 6 loài được ghép thành một tấm `input_sci_group1.png` để người tải lên. Hallucigenia trong ảnh ghép là sơ đồ nhìn từ trên. Mỗi lệnh `estimate_only` tạo 1 node rỗng trên flow (không tốn credit).

## Batch 1 — prompt gốc 4 ảnh (thay bằng `explore/batch1/prompts.json`)

### hero_A — gpt-image-2.5-sunburst

```
Character design sheet on a flat dark blue-black background, strict side view, 2D pixel art with crisp hard-edged pixels, no anti-aliasing, no blur, no text, no UI, no logos. The same single creature shown in three poses in a row: drifting, lunging forward, biting. It is a tiny, slender swimming creature, clearly facing right (forward), with an eye that always has a bright highlight pixel. Its core colour is warm (around #F2A07B with highlights #FFE3C7, may be darker and more sickly) so it pops against a cold background; a faint jade #3EF0C8 vein runs along its body like an inherited alien gene line. 1-pixel outline in a darker shade of its own colour, never pure black, max 4 light levels per material, light from above. Concept: a gene sample built by an ancient alien intelligence that was mis-compiled. The error is shown through biology only: no digital glitch effects, no pixel corruption, no text, no circuitry. Dark and slightly unsettling, but appealing enough that a player wants to control it. Not any real animal species, not a modern fish. Bottom-right corner: one extra small inset showing the same creature drawn tiny at exactly 24x12 pixels, scaled up with hard pixels, to judge whether the silhouette reads. Direction A, 'misplaced embryo': translucent embryo-like body, a glowing jade notochord visible inside like a thread, internal organs placed in the wrong spots, an oversized eye.
```

### hero_B — gpt-image-2.5-sunburst

```
Character design sheet on a flat dark blue-black background, strict side view, 2D pixel art with crisp hard-edged pixels, no anti-aliasing, no blur, no text, no UI, no logos. The same single creature shown in three poses in a row: drifting, lunging forward, biting. It is a tiny, slender swimming creature, clearly facing right (forward), with an eye that always has a bright highlight pixel. Its core colour is warm (around #F2A07B with highlights #FFE3C7, may be darker and more sickly) so it pops against a cold background; a faint jade #3EF0C8 vein runs along its body like an inherited alien gene line. 1-pixel outline in a darker shade of its own colour, never pure black, max 4 light levels per material, light from above. Concept: a gene sample built by an ancient alien intelligence that was mis-compiled. The error is shown through biology only: no digital glitch effects, no pixel corruption, no text, no circuitry. Dark and slightly unsettling, but appealing enough that a player wants to control it. Not any real animal species, not a modern fish. Bottom-right corner: one extra small inset showing the same creature drawn tiny at exactly 24x12 pixels, scaled up with hard pixels, to judge whether the silhouette reads. Direction B, 'overlapping copy': muscle segments repeat in the wrong rhythm, some segments reversed, small extra eyes along the flank open and close unevenly, the body slightly asymmetric.
```

### hero_C — gpt-image-2.5-sunburst

```
Character design sheet on a flat dark blue-black background, strict side view, 2D pixel art with crisp hard-edged pixels, no anti-aliasing, no blur, no text, no UI, no logos. The same single creature shown in three poses in a row: drifting, lunging forward, biting. It is a tiny, slender swimming creature, clearly facing right (forward), with an eye that always has a bright highlight pixel. Its core colour is warm (around #F2A07B with highlights #FFE3C7, may be darker and more sickly) so it pops against a cold background; a faint jade #3EF0C8 vein runs along its body like an inherited alien gene line. 1-pixel outline in a darker shade of its own colour, never pure black, max 4 light levels per material, light from above. Concept: a gene sample built by an ancient alien intelligence that was mis-compiled. The error is shown through biology only: no digital glitch effects, no pixel corruption, no text, no circuitry. Dark and slightly unsettling, but appealing enough that a player wants to control it. Not any real animal species, not a modern fish. Bottom-right corner: one extra small inset showing the same creature drawn tiny at exactly 24x12 pixels, scaled up with hard pixels, to judge whether the silhouette reads. Direction C, 'dissected specimen': body like a laboratory specimen, suture lines and incisions rimmed in jade #3EF0C8, the tail frayed into many thin filaments, one five-petalled scar.
```

### v1_awakening — gpt-image-2.5-sunburst

```
2D side-view pixel art game screenshot, 640x360, 16x16 tile grid, crisp hard-edged pixels, no anti-aliasing, no blur, no smooth gradients (colour changes in hard bands), dithering only in the far background and light rays. Five depth layers: near-black foreground silhouettes; a high-contrast gameplay layer whose walkable top edges have a 1-pixel bright line; a decoration layer with lower contrast; a mid background tinted toward the water colour; a far background in 2-3 colours. Creatures have a 1-pixel outline in a darker shade of their own colour, never pure black. Light from above through the water. Tone: beautiful but quietly unsettling, a natural history illustration lit slightly wrong. Avoid: text, UI, logos, humans, modern fish, corals, seaweed, anything glossy or 3D-rendered. Scene, wide 16:9 frame: a shallow sunlit Cambrian sea floor of sand and low rock. A tiny slender warm-coloured creature (#F2A07B, bright eye) swims out of a small geometric five-petalled gene cradle pod carved with faint jade #3EF0C8 lines, half buried in the sand at the gameplay layer. A school of pale small Marrella arthropods (head shield with two pairs of long backward spines) drifts nearby. Slanted sun rays from the surface, dithered. Palette (dark to light): #0B2A3A #12445A #1D6B7D #2F9A9A #5CC7B8 #A8E6CF #D9B36C #F2E6B1. Danger accents #D9434B. Collectibles #F5D547.
```

### v1_shadow — gpt-image-2.5-sunburst

```
2D side-view pixel art game screenshot, 640x360, 16x16 tile grid, crisp hard-edged pixels, no anti-aliasing, no blur, no smooth gradients (colour changes in hard bands), dithering only in the far background and light rays. Five depth layers: near-black foreground silhouettes; a high-contrast gameplay layer whose walkable top edges have a 1-pixel bright line; a decoration layer with lower contrast; a mid background tinted toward the water colour; a far background in 2-3 colours. Creatures have a 1-pixel outline in a darker shade of their own colour, never pure black. Light from above through the water. Tone: beautiful but quietly unsettling, a natural history illustration lit slightly wrong. Avoid: text, UI, logos, humans, modern fish, corals, seaweed, anything glossy or 3D-rendered. Scene, wide 16:9 frame: the same shallow sunlit Cambrian sea. In the mid background, the huge dark silhouette of an Anomalocaris (stalked eyes, a pair of spiny frontal appendages, lateral swimming flaps, tail fan) glides past, tinted toward the water colour, much larger than the screen height suggests. In the gameplay layer a school of small bivalved Isoxys (two-valved shells with front and back spines, large stalked eyes) scatters in panic. A tiny warm-coloured creature (#F2A07B) hides near a rock. Palette (dark to light): #0B2A3A #12445A #1D6B7D #2F9A9A #5CC7B8 #A8E6CF #D9B36C #F2E6B1. Danger accents #D9434B. Collectibles #F5D547.
```

### creatures_g1 — gpt-image-2.5-sunburst (+ ảnh khoa học 6 loài, vai trò "chỉ lấy hình dáng giải phẫu")

```
Creature reference sheet, 2D pixel art, strict side view, flat dark background #0B2A3A, six cells in a 3x2 grid, one species per cell, at correct relative sizes, crisp hard pixels, no anti-aliasing, no text, no labels, no UI. 1-pixel outline in a darker shade of each creature's own colour, never pure black. Max 4 light levels, light from above. The attached reference images are scientific reconstructions: use them only for anatomical shape, never for colour or rendering style. Cells: (1) Marrella: head shield with two pairs of long backward-curving spines, two pairs of antennae, many-segmented body with paired legs. (2) Isoxys: bivalved carapace with long front and rear spines, large stalked eyes, paddle limbs below. (3) Trilobite (Olenoides): three longitudinal lobes, head with genal spines, segmented thorax, spiny tail shield, antennae. (4) Ottoia: annulated priapulid worm with an everted hooked proboscis, emerging from mud. (5) Hallucigenia: slender lobopodian with seven pairs of rigid dorsal spines and thin tube legs, small head with a neck. (6) Wiwaxia: flat oval body covered in overlapping scale rows and two rows of long dorsal spines. Prey creatures (Marrella, Isoxys, trilobite) are round, small, pale, no sharp corners. Defensive creatures (Hallucigenia, Wiwaxia) have spines whose tips are danger red #D9434B. Palette (dark to light): #0B2A3A #12445A #1D6B7D #2F9A9A #5CC7B8 #A8E6CF #D9B36C #F2E6B1. Danger accents #D9434B. Collectibles #F5D547. Each species may add at most 2 colours of its own.
```


## Sau cửa 1

- Bỏ batch 2 (không đủ credit). Không gen thêm ảnh.
- Phiên art/beauty-ch1 (checkout `D:\Gene Cradle`): giai đoạn 1 phòng mẫu V1_01–V1_03, sprite v2 bằng `tools/art/*.py` (D61). Tiến độ và credit âm thanh ghi ngay bên dưới.

### Giai đoạn 1 (art/beauty-ch1) — âm thanh và việc cần vẽ tay

- **Credit âm thanh:** ước tính trước khi chạy 493 credit (10 node, mỗi node 1 bản, chạy đúng 1 lần, không retry), trần giai đoạn 1 là 1.200. `account_get_usage` chỉ trả số ký tự (35.309/40.000), không trả số dư credit, nên chưa đối chiếu được số tiêu thật. Flow `7xsMmj0ZljzlMKcNs0zC`. 10 file nằm ở `Assets/_Project/Audio/Clips/`: swim, dash, bite_hit, bite_miss, creep_die, dna_pickup, player_hurt, shadow_pass (5 s), ambience_v1 (10 s, loop), music_v1 (12 s, instrumental).
- **Mixer:** `GeneMixer.mixer` có Master, Music, SFX, Ambience, UI. Chưa có snapshot (Underwater, LowOxygen, Pause, BossIntro), chưa có ducking, chưa lộ tham số âm lượng cho Settings (xem `SettingsData`, TODO(audio)).
- **Sprite cần vẽ lại bằng tay trong Aseprite (theo thứ tự ưu tiên):** (1) Mẫu Lỗi 48×24, 23 frame (`PH_Hero_*`), vì đây là thứ người chơi nhìn nhiều nhất; (2) Marrella, Isoxys, Trilobite (`PH_Marrella_Swim_*`, `PH_Isoxys_Swim_*`, `PH_Trilobite_Crawl_*`); (3) tileset cát/đá 47 mask (`PH_Tile_Sand_*`) và 4 lớp nền V1 (`PH_Bg_v1_*`); (4) bóng Anomalocaris (`PH_Anomalocaris_Shadow`); (5) props `PH_Deco_*`, ổ gen `PH_Deco_Cradle_*`; (6) VFX `PH_Fx_*`.
- **Vòng chỉnh theo nhận xét của người (sau khi xem giai đoạn 1):** (a) *Bóng Anomalocaris trông xấu* → vẽ lại: thân thoi có các thùy tròn gối nhau, đuôi quạt 3 thùy, mắt cuống, hai càng gai; phần thân mờ dần bằng dither ở rìa (không còn khối phẳng cứng với răng cưa vuông), sprite hiển thị alpha 0,8 và scale 1,15 thay vì 0,9 và 1,3. (b) *Địa hình vẫn vuông như Geometry Dash* → tile cát/đá mỗi mask có 3 biến thể ngẫu nhiên, bo góc r=7, cạnh trái/phải/đáy bị "gặm" 0–3 px theo hình gồ ghề, và `RoomDecor.Fringe` rải đồ trang trí không va chạm dọc mọi cạnh lộ ra (nhũ đá dưới trần, gò cát trên sàn, mấu đá bên vách). Cạnh cát phía trên gồ hơn. (c) Lớp tiền cảnh (`Foreground`) trước đây lơ lửng giữa phòng cao như V1_03; giờ đứng trên sàn như Mid/Near. **Còn lại:** hình khối lớn của phòng (trần bậc thang, trụ chữ nhật) là hình học màn chơi trong `Chapter1Rooms_V1.cs`, collider vẫn là lưới ô; muốn tự nhiên hẳn cần chỉnh layout từng phòng hoặc dùng collider theo hình sprite, việc này để người quyết.
