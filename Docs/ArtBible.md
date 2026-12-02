# Art Bible — Gene Cradle (pixel art)

Dec 1, 2026 · @(͡• ͜ʖ ͡•) dw

## 1. Tầm nhìn hình ảnh

Thế giới trông như một bản minh họa bảo tàng cổ sinh vật, được vẽ lại bằng pixel và chiếu dưới ánh sáng sai lệch. Càng đi sâu, càng tối và càng lạ. Người chơi phải luôn đọc được màn hình trong nửa giây: mình ở đâu, cái gì nguy hiểm, đi được lối nào.

**Bốn trụ cột mỹ thuật**

1. **Dễ đọc trước, đẹp sau.** Lớp gameplay luôn tương phản cao hơn nền. Một chi tiết đẹp mà làm khó đọc thì bỏ.
2. **Không tô điểm cho khoa học.** Hình dạng sinh vật bám theo hóa thạch và phục dựng hiện đại. Được phóng đại tỷ lệ để dễ đọc, không được bịa thêm bộ phận.
3. **Độ sâu là cảm xúc.** Ánh sáng, độ bão hòa và độ chi tiết giảm dần theo độ sâu và theo mức nguy hiểm.
4. **Cái lạ phải hiếm.** Màu và hình học của Elder Thing chỉ xuất hiện ở phế tích, ổ gen và Shoggoth. Xuất hiện nhiều thì mất tác dụng.

**Tham chiếu tinh thần (không sao chép):** tranh phục dựng cổ sinh vật học, ảnh chụp hóa thạch Burgess Shale, ánh sáng dưới nước trong phim tài liệu đại dương, kiến trúc hình học lạnh trong minh họa truyện Lovecraft.

**Tài liệu liên quan:** [GDD](https://claude.ai/artifact/ENqf5Gr1e9RR5WyGH2MMry) · [TDD](https://claude.ai/artifact/9dFxkaTLPoYtmi8ykkTfLr) · [LDD Chapter 1](https://claude.ai/artifact/A3won8cB3KinyvsfPHm2ri)

## 2. Quy tắc kỹ thuật pixel

Mọi asset được vẽ ở kích thước thật, 16 pixel = 1 ô tile, hiển thị ở độ phân giải nội bộ 640×360. Không có ngoại lệ nào cho quy tắc lưới.

| Chủ đề | Quy tắc |
| --- | --- |
| Lưới | Một kích thước pixel cho cả game. Không co giãn sprite, không xoay sprite trong engine (trừ hạt hiệu ứng nhỏ) |
| Đường viền | Nhân vật và kẻ địch có viền 1 px màu tối cùng sắc độ (không dùng đen thuần), viền sáng hơn ở phía có ánh sáng. Nền không có viền |
| Hướng sáng | Từ trên xuống (ánh mặt trời qua nước). Ở vùng tối, nguồn sáng là vật phát sáng sinh học gần nhất |
| Số tầng sáng | Tối đa 4 tầng cho mỗi chất liệu: tối, gốc, sáng, điểm sáng nhất |
| Khử răng cưa | Chỉ khử bằng tay ở đường cong lớn; sprite nhỏ hơn 24 px không khử |
| Hòa sắc (dithering) | Chỉ dùng ở nền xa và tia sáng. Không dùng trên nhân vật và quái |
| Chuyển màu mượt | Không dùng gradient máy. Mọi chuyển màu là các dải màu từng bậc |
| Mắt nhân vật | Luôn thấy được, tối thiểu 1 px sáng trên nền tối, ở mọi frame |

**Những điều cấm**

- Trộn kích thước pixel (mixel), ví dụ một sprite vẽ ở 32 px rồi thu nhỏ còn 16 px.
- Màu nằm ngoài palette của vùng.
- Viền đen thuần quanh toàn bộ sprite.
- Hiệu ứng làm mờ, glow phần mềm trực tiếp trên sprite (glow do 2D Light tạo thì được).
- Đường 1 px đứt đoạn hoặc bậc thang lộn xộn (jaggies) trên đường cong chính.

## 3. Palette

Mỗi chapter có một palette môi trường 8 màu, xếp từ tối đến sáng. Bên cạnh đó có một nhóm **màu chức năng** dùng chung cả game, để người chơi học một lần và nhận ra ở mọi nơi. Đây là bản khởi đầu; chốt lại sau art test ở vertical slice.

**Màu chức năng (dùng chung)**

| Vai trò | Hex | Quy tắc |
| --- | --- | --- |
| Nhân vật (gốc) | #F2A07B | Màu ấm duy nhất trên nền lạnh ở chapter 1–2 |
| Nhân vật (sáng) | #FFE3C7 | Điểm sáng, mắt |
| Nguy hiểm | #D9434B | Mọi đòn sắp đánh, gai độc, bẫy đều có màu này |
| Thu thập được | #F5D547 | Sinh khối, mảnh DNA |
| Tương tác được | #8FE3FF | Cửa, công tắc, tường phá được (viền mờ nhẹ) |
| Elder Thing (ngọc) | #3EF0C8 | Chỉ dùng ở phế tích, ổ gen, Shoggoth |
| Elder Thing (hư không) | #06080C | Màu đen thuần duy nhất trong game |

**Palette môi trường theo chapter (tối đến sáng)**

| Chapter | 8 màu | Cảm giác |
| --- | --- | --- |
| 1 Cambri: Thềm Nông | #0B2A3A, #12445A, #1D6B7D, #2F9A9A, #5CC7B8, #A8E6CF, #D9B36C, #F2E6B1 | Nước trong, ấm, an toàn |
| 1 Cambri: Vực Thiếu Oxy | #05090F, #0A1622, #10233A, #1A2F4A, #2A3D5C, #4A3A52, #6E3B4E, #9C4A55 | Đỏ sẫm dần, ngột ngạt |
| 2 Devon | #1A2416, #2E3B22, #4D5E2F, #7A8A3D, #A9A15A, #5B4632, #8A6A45, #D8CC8E | Đầm lầy, đục, ẩm |
| 3 Phấn trắng | #141A2E, #23304D, #3A4F6B, #5D7A6A, #9BB07A, #C45C7A, #E8C66B, #F4EEDB | Rừng đêm, hoa và ánh trăng |
| 4 Băng hà | #2B3D52, #4F6F8A, #85A8BF, #BCD3E0, #E9F1F5, #5E4636, #8A6A52, #E07A3A | Lạnh, trắng; lửa và lông là điểm ấm |

**Quy tắc dùng palette**

- Sprite quái dùng palette môi trường của vùng cộng tối đa 2 màu riêng của loài.
- Nhân vật giữ màu chức năng qua mọi chapter; ở chapter 4 (nền trắng), đảo viền thành màu tối hơn để vẫn nổi.
- File palette đặt ở `Art/Shared/Palettes/` dạng .gpl (Aseprite) và .hex (dán vào prompt AI).

## 4. Ngôn ngữ hình khối

Người chơi phải biết một sinh vật nguy hiểm hay không chỉ bằng bóng đen của nó. Mỗi nhóm có một kiểu hình khối riêng, giữ nguyên qua cả 4 chapter.

| Nhóm | Hình khối | Chi tiết nhận dạng | Ví dụ |
| --- | --- | --- | --- |
| Nhân vật | Đường cong mềm, thon dài, hướng về phía trước | Mắt sáng luôn thấy; một đường vân ngọc mờ (gen Elder Thing) chạy dọc thân | Mọi dạng tiến hóa |
| Con mồi, creep | Tròn, nhỏ, đối xứng | Không có góc nhọn, màu nhạt | Marrella, bọ ba thùy |
| Quái tự vệ | Tròn nhưng có gai hoặc vỏ | Gai luôn mang màu nguy hiểm ở đầu mút | Hallucigenia, Wiwaxia |
| Kẻ săn mồi | Tam giác, dài, chúi về phía trước | Miệng hoặc càng lớn so với thân; mắt hướng về phía người chơi | Anomalocaris, Dunkleosteus, T. rex |
| Elder Thing | Đối xứng năm cánh, hình học hoàn hảo | Đường thẳng và góc đều đặn không có trong tự nhiên; màu ngọc | Phế tích, ổ gen, Kẻ Gieo |
| Shoggoth | Không có bóng đen cố định | Nhiều mắt mở ra đóng lại, bề mặt sủi; bắt chước hình dạng loài của kỷ đó nhưng sai tỉ lệ | Xuất hiện mọi chapter |

**Nhân vật qua từng dạng**

| Dạng | Kích thước | Đặc điểm hình ảnh |
| --- | --- | --- |
| Khối tế bào (mở đầu) | 12×12 | Tròn, trong mờ, nhân ngọc ở giữa |
| Mẫu Lỗi (Cambri) | 48×24 | Theo D54 và D60 (24×12 cũ quá nhỏ để thấy mắt, vân ngọc, đuôi tua; hitbox giữ như cũ): mã gen lỗi mang gen Elder Thing, không bắt buộc giống một loài cổ đại. Thon, bơi, hướng về phía trước, mắt luôn thấy, vân ngọc gen Elder Thing; thiết kế chốt theo ảnh ref đã khóa (`Docs/Refs/locked/01_hero_A.png`, đuôi tua có thể lấy từ `03_hero_C`) |
| Cá vây thùy (Devon) | 40×16 | Vây dày có xương, đầu dẹt, mắt trên đỉnh đầu |
| Thú nhỏ (Phấn trắng) | 24×16 | Lông, tai to, mắt lớn phát sáng ban đêm |
| Vượn người (Băng hà) | 24×40 | Đứng thẳng, lông dày, cầm công cụ |

**Kích thước quái (D60):** quái nhỏ 16–24 px, quái vừa 32–48 px, boss giữ tỉ lệ LDD (Anomalocaris chiếm gần hết màn hình). Hitbox không đổi theo kích thước sprite trừ khi chơi thử cho thấy cần đổi.

**Lớp ghép đặc điểm:** mỗi dạng có các layer `body`, `head`, và một layer cho mỗi lựa chọn đặc điểm theo mẫu `<ô>_<lựa chọn>`. Chapter 1: `weapon_spines` (Gai lưng), `weapon_teeth` (Hàm răng), `defense_shell` (Vỏ khoáng), `defense_soft` (Thân mềm), `sense_lateral` (Đường bên), `sense_glow` (Đốm phát sáng). Đặc điểm nhánh chỉ vẽ trên layer của mình và không được thay đổi bóng đen tổng thể quá 20%, để hitbox không đổi.

## 5. Môi trường

Mỗi màn hình có 5 lớp cảnh. Độ tương phản và độ bão hòa giảm dần từ lớp gameplay ra phía xa, để mắt người chơi luôn dừng ở lớp có thể va chạm.

| Lớp | Nội dung | Tốc độ parallax | Quy tắc màu |
| --- | --- | --- | --- |
| Tiền cảnh | Rêu, cọng, bọt mờ phía trước | 1,2 | Rất tối, gần như bóng đen; không che nhân vật quá 25% màn hình |
| Gameplay | Địa hình va chạm, quái, vật phẩm | 1,0 | Tương phản cao nhất; cạnh trên của nền đứng được có 1 hàng pixel sáng |
| Trang trí gần | Rạn, bọt biển, cây không va chạm | 0,8 | Giảm 30% độ tương phản so với lớp gameplay |
| Nền giữa | Vách, rừng, núi xa | 0,5 | Nghiêng về màu nước hoặc trời của vùng |
| Nền xa | Ánh sáng mặt nước, bầu trời | 0,2 | 2–3 màu, được dùng dithering |

**Ánh sáng theo loại vùng**

| Loại vùng | Ánh sáng toàn cảnh | Nguồn sáng cục bộ |
| --- | --- | --- |
| Nước nông | Sáng, tia nắng xiên chuyển động chậm | Ít cần |
| Vùng tối (rạn tối, hang) | Rất tối, chỉ thấy viền địa hình | Sứa phát sáng, đốm phát sáng của nhân vật |
| Thiếu oxy | Tối, ngả đỏ | Không có; chỉ có vòng sáng nhỏ quanh nhân vật |
| Phế tích Elder Thing | Lạnh, đều, không có nguồn rõ ràng | Vân ngọc trên tường phát sáng theo nhịp chậm |

**Tileset:** 16×16, mỗi vùng có bộ 47 tile chuẩn cho Rule Tile (nối đủ 8 hướng) cộng 10–20 tile trang trí. Mỗi bộ tile cần ít nhất 3 biến thể cho ô phẳng để mặt đất không bị lặp lại.

## 6. Animation, VFX và UI

Animation ưu tiên phản hồi nhanh hơn là mượt. Đòn của người chơi phải ra trong 1–2 frame sau khi bấm; đòn của kẻ địch phải báo trước đủ lâu để phản ứng.

**Animation**

- **Nhân vật:** tấn công không có frame chuẩn bị dài; dùng 1 frame vệt mờ (smear) để thể hiện tốc độ.
- **Kẻ địch:** mọi đòn có frame báo trước tối thiểu 0,3 giây (elite và mini-boss 0,4 giây, boss 0,5 giây), trong đó bộ phận sắp đánh nháy màu nguy hiểm 1 lần.
- **Sinh vật dưới nước:** thân uốn theo sóng, không dừng hẳn kể cả khi đứng yên.
- **Tag animation:** mọi sinh vật có `idle`, `move`, `attack`, `hurt`, `death`. Nhân vật thêm `dash`, `attack_up`, `attack_down`, `evolve`.
- **Tiến hóa:** hoạt cảnh biến hình 12–16 frame, có một frame toàn màu ngọc Elder Thing ở giữa.
- **Bị đánh:** nháy trắng 2 frame (bằng shader), đẩy lùi theo hướng đòn.

**VFX**

- Vẽ bằng pixel, cùng lưới với sprite; không dùng particle mượt có alpha mờ.
- Hạt hiệu ứng (bọt khí, bụi, mảnh vỡ) là sprite 1–4 px, tối đa 3 màu.
- Hiệu ứng của người chơi dùng màu nhân vật; hiệu ứng của kẻ địch dùng màu nguy hiểm.

**UI**

- Khung UI như mô sinh học: viền bo tròn, hình tế bào. Trong menu ổ gen thì đổi sang hình học năm cánh của Elder Thing.
- Font pixel có đủ dấu tiếng Việt, cỡ 8 px và 16 px. Chữ luôn trên nền tối để đọc được trên cả Steam Deck.
- Biểu tượng năng lực 16×16, vẽ bộ phận cơ thể tương ứng (mắt, mang, vây), không dùng ký hiệu trừu tượng.

## 7. Quy trình tạo asset và checklist duyệt

AI được dùng để ra bản nháp nhanh, nhưng mọi asset vào game đều được người chỉnh lại trong Aseprite và qua checklist bên dưới.

**Các bước cho một sinh vật mới**

1. **Tham khảo khoa học:** gom 2–3 hình phục dựng hoặc ảnh hóa thạch, ghi lại những bộ phận bắt buộc phải có.
2. **Phác bóng đen:** vẽ 3 bóng đen ở đúng kích thước, kiểm tra theo ngôn ngữ hình khối (mục 4). Chọn 1.
3. **Bản nháp AI (tuỳ chọn):** dùng PixelLab hoặc Retro Diffusion, dán palette hex của vùng vào prompt, dùng bóng đen đã chọn làm ảnh tham chiếu.
4. **Vẽ lại trong Aseprite:** chuyển về đúng palette, sửa viền, số tầng sáng, mắt, đường cong.
5. **Animation:** vẽ keyframe trước, rồi đến frame trung gian. AI chỉ dùng gợi ý tư thế; frame cuối cùng do người vẽ.
6. **Thử trong game:** đặt vào phòng thật, kiểm tra trên nền tối nhất và sáng nhất của vùng.
7. **Ghi nguồn:** đánh dấu asset có dùng AI hay không trong bảng theo dõi asset (dùng cho khai báo Steam), thêm cột "định hướng bằng ảnh AI" (D51).

**Checklist duyệt asset**

- [ ] Đúng kích thước theo mục 4 (Art Bible là chuẩn khi khác GDD)
- [ ] Chỉ dùng màu trong palette vùng + tối đa 2 màu riêng
- [ ] Không có mixel, không có pixel bán trong suốt (trừ hiệu ứng được phép)
- [ ] Bóng đen nhận ra được nhóm (con mồi, kẻ săn, Elder Thing…)
- [ ] Viền và hướng sáng đúng quy tắc mục 2
- [ ] Đủ tag animation: idle, move, attack, hurt, death (nhân vật thêm dash, attack_up, attack_down, evolve)
- [ ] Đòn tấn công có frame báo trước đủ dài và có màu nguy hiểm
- [ ] Đọc được trên nền tối nhất và sáng nhất của vùng
- [ ] Hình dáng khớp với phục dựng khoa học, không bịa thêm bộ phận
- [ ] Đã ghi có dùng AI hay không

**Việc cần làm tiếp:** art test cho vertical slice (nhân vật dạng dây sống, Marrella, bọ ba thùy, 1 màn hình V1 đủ 5 lớp), sau đó chốt palette chính thức.
