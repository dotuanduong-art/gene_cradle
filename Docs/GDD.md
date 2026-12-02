# GDD — Game Metroidvania Tiến Hóa (tên tạm: Gene Cradle)

Dec 1, 2026 · @(͡• ͜ʖ ͡•) dw

## 1. Tổng quan

Metroidvania 2D pixel art, làm bằng Unity, phát hành trước trên PC (Steam). Người chơi điều khiển một sinh vật tiến hóa qua 5 thời kỳ của Trái Đất. Thời lượng mục tiêu 12–16 giờ cho lần chơi đầu.

**Logline:** Bạn là một bản sao lỗi của sinh vật ngoài hành tinh đã gieo sự sống lên Trái Đất. Bạn không thể chết, chỉ được dựng lại. Hãy tiến hóa qua hàng trăm triệu năm để tìm ra vì sao mình được tạo ra.

**Ba trụ cột thiết kế**

1. **Cơ thể là vũ khí.** Mọi năng lực là một bộ phận sinh học có thật. Không có kiếm hay súng.
2. **Kỳ lạ nhưng có thật.** Mọi sinh vật và môi trường dựa trên khoa học cổ sinh vật. Yếu tố Lovecraft chỉ xuất hiện ở phế tích của Elder Thing.
3. **Chết là tái tạo.** Vòng chết–hồi sinh là một phần của cốt truyện, không chỉ là cơ chế.

**Thông tin chính**

| Mục | Nội dung |
| --- | --- |
| Thể loại | Metroidvania 2D, hành động, khám phá |
| Engine | Unity 6, URP 2D |
| Đồ họa | Pixel art, độ phân giải nội bộ 640×360 |
| Nền tảng | PC (Steam) trước; Nintendo Switch sau khi ra PC |
| Người chơi mục tiêu | Fan Hollow Knight, Ori, Blasphemous; người thích khủng long và cổ sinh vật; 16–35 tuổi |
| Thời lượng | 12–16 giờ (khoảng 2,5–3,5 giờ mỗi chapter) |
| Ngôn ngữ | Tiếng Việt và tiếng Anh lúc ra mắt |

**Game tham chiếu**

| Game | Lấy gì |
| --- | --- |
| Hollow Knight | Chiến đấu cận chiến, đòn pogo, bản đồ liền mạch, cơ chế nhặt lại vỏ sau khi chết |
| Ori and the Blind Forest | Cảm giác di chuyển mượt, màn chạy thoát |
| E.V.O.: Search for Eden (SNES) | Ý tưởng tiến hóa qua các kỷ địa chất |
| Rain World | Hệ sinh thái sống, kẻ săn mồi đáng sợ |
| Blasphemous | Pixel art tối, chi tiết |

**Điểm khác biệt:** ability gating của metroidvania gắn với tiến hóa thật (mắt, phổi, chân, lớp lông), trên nền bối cảnh địa chất chính xác và một lớp bí ẩn kinh dị vũ trụ.

## 2. Cốt truyện và lore

Câu chuyện được kể gần như không bằng lời: qua phù điêu, ký ức gen và môi trường. Người chơi dần hiểu rằng sự sống trên Trái Đất là một thí nghiệm, và chính mình là một lỗi trong thí nghiệm đó.

**Bối cảnh:** dựa trên truyện *At the Mountains of Madness* của Lovecraft. Elder Things đến Trái Đất khi hành tinh còn trẻ, xây thành dưới biển và tạo ra sự sống đầu tiên để làm nô lệ và nguyên liệu. Tạo vật mạnh nhất của chúng là Shoggoth, một khối thịt vô định hình có thể bắt chước mọi hình dạng. Shoggoth về sau nổi loạn.

**Nhân vật**

| Nhân vật | Vai trò | Mô tả |
| --- | --- | --- |
| Mẫu Lỗi (người chơi) | Nhân vật chính | Một mẫu gen mang một phần bộ gen Elder Thing. Không thể chết thật: mỗi lần chết lại được dựng ở một ổ gen |
| Kẻ Gieo | Thế lực đứng sau | Elder Thing cuối cùng, đang ngủ dưới băng Nam Cực. Các ổ gen vẫn chạy theo lệnh của nó |
| Shoggoth | Kẻ thù xuyên suốt | Xuất hiện ở mọi chapter, mỗi lần bắt chước sinh vật của kỷ đó. Truy đuổi người chơi trong các màn chạy thoát |
| Tiếng Vọng | Người dẫn đường | Ký ức của những mẫu lỗi trước đó, hiện ra ở ổ gen dưới dạng bóng mờ, để lại gợi ý |

**Cấu trúc kể chuyện**

1. **Mở đầu:** người chơi thức dậy, không biết mình là gì.
2. **Chapter 1–2:** nhận ra các ổ gen không tự nhiên. Phù điêu cho thấy những sinh vật năm cánh gieo sự sống.
3. **Chapter 3:** phát hiện mình là mẫu lỗi, và mỗi đợt tuyệt chủng lớn đều có dấu vết của các ổ gen.
4. **Chapter 4:** đến Nam Cực thời băng hà, nơi thành phố của Elder Things bị băng phủ (đúng như trong truyện của Lovecraft). Đối mặt Kẻ Gieo.

**Kết thúc (2 nhánh)**

- **Phá ổ gen:** người chơi trở thành sinh vật bình thường, có thể chết. Sự sống trên Trái Đất được tự do tiến hóa.
- **Hợp nhất:** người chơi thay thế Kẻ Gieo và trở thành Elder Thing mới. Cảnh cuối là loài người đầu tiên nhìn lên bầu trời.

Một kết thúc ẩn thứ ba (Shoggoth) chỉ mở khi thu đủ 24 mảnh lore (mỗi chapter 3 phù điêu + 3 ký ức Tiếng Vọng, xem Lore Bible).

## 3. Core loop

Vòng lặp chính kéo dài 5–15 phút và luôn quay về ổ gen, nơi vừa tiến hóa vừa hồi sinh.

&#91;embedded content: core loop · 5 bước, 1 nhánh chết\]

Chết không đưa người chơi ra khỏi vòng lặp mà đưa họ về cùng điểm với tiến hóa; vòng lớn hơn là mỗi chapter, kết thúc bằng boss và một đợt tuyệt chủng.

## 4. Hệ thống gameplay

Mọi hệ thống phục vụ một ý: cơ thể thay đổi thì cách chơi thay đổi. Điều khiển và vật lý di chuyển khác nhau theo từng dạng cơ thể, nhưng phím bấm giữ nguyên.

### 4.1 Điều khiển

| Hành động | Tay cầm | Bàn phím | Ghi chú |
| --- | --- | --- | --- |
| Di chuyển | Cần trái | WASD | Dưới nước: 8 hướng, không trọng lực, độ nổi 0; trên cạn: trái/phải |
| Tấn công chính | X | J | Cắn, cào, húc tùy dạng cơ thể. Đánh theo hướng mặt; giữ lên/xuống thì đánh lên/xuống (đánh xuống trúng = pogo) |
| Nhảy | A | Space | Không dùng ở chapter 1. Từ chapter 2: giữ để nhảy cao hơn |
| Lao (dash) | R2 | Shift | Có bất tử ngắn |
| Năng lực đặc biệt | Y | K | Tùy năng lực chìa khóa đang chọn |
| Chọn năng lực | L1/R1 | Q/E | Chuyển giữa các năng lực đã có |
| Bản đồ | Select | Tab |  |

### 4.2 Chiến đấu

- Cận chiến là chính, nhanh và có phản hồi rõ (rung màn, dừng khung hình 2–4 frame khi trúng đòn).
- Đánh từ trên xuống (pogo) nảy lên khi trúng, dùng cho cả chiến đấu và platforming.
- Quái có điểm yếu theo sinh học: bụng mềm, mắt, khớp nối.
- Không có vũ khí rời. Mỗi chapter mở 1–2 bộ phận tấn công mới (hàm, càng, sừng, đuôi).

### 4.3 Tiến hóa

- **Năng lực chìa khóa:** 4 cái mỗi chapter, bắt buộc, dùng để chặn đường. Mang sang chapter sau theo dạng phù hợp (ví dụ Bứt cơ dưới nước thành lướt trên cạn).
- **Đặc điểm nhánh:** 3 ô (Vũ khí, Phòng thủ, Giác quan), mỗi ô 2 lựa chọn riêng của từng kỷ. Không chặn đường chính, mỗi nhánh mở một bí mật riêng. Mua một đặc điểm là mở khóa vĩnh viễn trong kỷ đó; mua và đổi đặc điểm ở mọi ổ gen, đổi miễn phí.
- **Quy tắc thời kỳ:** chỉ tiến hóa được những gì có thật trong kỷ đó. Không có chân ở kỷ Cambri, không có công cụ trước thời người cổ. (Nhánh của nhân vật là thú có vú nên không có lông vũ.)
- **Sang chapter mới:** đặc điểm nhánh cũ chuyển thành một chỉ số cộng thêm nhỏ ("di sản gen"), và ô được làm trống cho lựa chọn của kỷ mới.

### 4.4 Sinh khối và DNA

| Tài nguyên | Cách có | Dùng để | Giới hạn |
| --- | --- | --- | --- |
| Sinh khối | Giết quái, ăn xác | Đầy thanh thì +1 máu tối đa | Mỗi vùng tối đa +2 |
| Mảnh DNA | Elite, boss, bí mật | Mở đặc điểm nhánh tại ổ gen | 3–5 mảnh mỗi đặc điểm; không khóa theo kỷ, mang sang chapter sau |
| Mảnh lore | Phù điêu (gần đường chính), ký ức Tiếng Vọng (bí mật khó) | Mở lore và kết thúc ẩn | 6 mỗi chapter: 3 phù điêu + 3 Tiếng Vọng |

### 4.5 Chết và hồi sinh

- Hồi sinh ở ổ gen gần nhất đã kích hoạt. Quái thường xuất hiện lại, elite và boss đã thắng thì không.
- DNA chưa dùng và phần sinh khối chưa đầy rơi lại thành **vỏ gen** ở chỗ chết. Chết lần hai trước khi nhặt thì mất.
- Ổ gen cũng là điểm lưu game và điểm dịch chuyển nhanh (từ chapter 2).

### 4.6 Bản đồ và lưu game

- Bản đồ tự vẽ khi khám phá, chia theo phòng. Đánh dấu cửa bị chặn bằng biểu tượng của năng lực cần có.
- Các chapter là thế giới riêng. Sau khi xong một chapter, có thể quay lại chapter cũ qua "ký ức gen" tại ổ gen để tìm bí mật bằng năng lực mới.
- Lưu tự động khi chạm ổ gen, khi qua cửa chapter và khi thoát game; 3 khe lưu.

## 5. Cấu trúc các chapter

Game có một màn mở đầu và 4 chapter. Nhân vật đi theo dòng tiến hóa có thật dẫn đến động vật có vú: sinh vật dây sống, cá vây thùy, thú nhỏ, rồi thú lớn thời băng hà. Mỗi chapter kết thúc bằng một đợt tuyệt chủng hoặc biến đổi lớn, dùng làm màn chạy thoát.

| Chapter | Thời kỳ | Môi trường | Dạng cơ thể | Năng lực chìa khóa | Boss | Sự kiện kết thúc |
| --- | --- | --- | --- | --- | --- | --- |
| Mở đầu (20–30 phút) | Ediacara, cuối Tiền Cambri | Biển sâu, thành phố Elder Thing dưới đáy | Khối tế bào mềm | 2 năng lực cơ bản (bơi, ăn), không phải năng lực chìa khóa | Không; Shoggoth đuổi | Thoát khỏi phòng thí nghiệm |
| 1 | Cambri | Biển nông, rạn archaeocyath, thảm vi khuẩn | Sinh vật dây sống giống Haikouichthys | Bứt cơ, Mắt kép, Đào bùn, Mang mở rộng | Anomalocaris | Lở bùn, vực thiếu oxy |
| 2 | Devon ("kỷ nguyên của cá") | Sông, đầm lầy ven biển, những khu rừng đầu tiên | Cá vây thùy, rồi sinh vật giống Tiktaalik | Hàm, Phổi (lên cạn ngắn), Vây thùy (bò, chống người), Vảy giáp | Dunkleosteus | Tuyệt chủng cuối Devon, biển mất oxy |
| 3 | Phấn trắng | Rừng có hoa, đồng bằng, hang động | Thú nhỏ hoạt động đêm | Leo trèo, Hàm khỏe (kiểu Repenomamus), Khứu giác (thấy dấu vết), Đào hang | Tyrannosaurus rex | Thiên thạch Chicxulub: chạy xuống hang trước sóng nhiệt |
| 4 | Băng hà (Pleistocene) | Thảo nguyên băng, sông băng, núi băng phía Nam | Thú lớn lông dày, rồi vượn người sơ khai | Lớp lông mỡ (chịu lạnh), Đứng thẳng, Chạy bền, Công cụ và lửa | Boss cuối: Kẻ Gieo (Smilodon là mini-boss V4) | Thành phố Elder Thing dưới băng, kết thúc game |

**Vì sao chọn dòng tiến hóa này:** nó nối thẳng từ những sinh vật có dây sống đầu tiên đến con người, nên cảnh kết có sức nặng. Khủng long và các loài ngoài dòng này xuất hiện làm quái và boss.

**Twist trụ cột ở chapter 4:** lần đầu tiên nhân vật dùng công cụ bên ngoài cơ thể (đá, lửa). Đây là biểu tượng: tiến hóa văn hóa bắt đầu thay tiến hóa sinh học, và cũng là thứ duy nhất Kẻ Gieo không thiết kế.

**Khoảng trống giữa các kỷ** (Silur, Than đá, Permi, Tam điệp, Jura) được thể hiện bằng đoạn chuyển cảnh "giấc ngủ gen" 30–60 giây, và có thể thành DLC sau này.

## 6. Tiến trình cả game

Mỗi chapter đổi hẳn cách di chuyển: hai chapter đầu ở dưới nước, chapter Devon là bước chuyển lên cạn, hai chapter cuối trên cạn.

&#91;embedded content: tiến trình cơ thể · 5 thời kỳ, 16 năng lực chìa khóa + 2 năng lực cơ bản ở màn mở đầu\]

Năng lực của kỷ trước được giữ lại dưới dạng mới phù hợp cơ thể mới; "Công cụ, lửa" ở cuối game là năng lực duy nhất nằm ngoài cơ thể.

## 7. Định hướng pixel art

Game render ở độ phân giải nội bộ 640×360, với ô tile 16×16 px. 640×360 phóng to chẵn lên mọi màn phổ biến: 720p (×2), 1080p (×3), 1440p (×4), 4K (×6), nên pixel luôn sắc nét, kể cả trên Switch.

**Quy chuẩn kích thước sprite**

| Loại | Kích thước (px) | Ghi chú |
| --- | --- | --- |
| Nhân vật | Theo Art Bible mục 4: mở đầu 12×12, Cambri 48×24 (D60), Devon 40×16, Phấn trắng 24×16, Băng hà 24×40 | Art Bible là chuẩn. Chapter 1 nhỏ cố ý để thấy mình yếu |
| Creep | 8×8 đến 16×16 | Đọc được ngay từ bóng đen |
| Quái thường | 16×16 đến 48×32 |  |
| Elite / mini-boss | 48×48 đến 96×96 |  |
| Boss | 128×128 đến 256×192 | Chia nhiều bộ phận để animate riêng |
| Tile | 16×16 | Rule tile cho địa hình tự nối |

**Palette**

- Một palette tổng khoảng 48 màu cho cả game; mỗi vùng dùng một tập con 12–16 màu.
- Nhân vật và vật nguy hiểm luôn có độ tương phản cao hơn nền. Nền xa dùng màu nhạt, ít chi tiết.
- Riêng phế tích Elder Thing dùng màu "lệch" (xanh ngọc bích lạnh) không có ở nơi nào khác.

**Animation**

| Hành động | Số frame | Tốc độ |
| --- | --- | --- |
| Đứng yên / trôi | 4–6 | 8 fps |
| Bơi / chạy | 6–8 | 12 fps |
| Tấn công | 4–6, có 1 frame vệt mờ (smear) | 15–20 fps |
| Bị đánh | 2–3, nháy trắng |  |
| Tiến hóa (biến hình) | 12–16 | Hoạt cảnh ngắn |

**Kỹ thuật thể hiện**

- Sprite nhân vật chia lớp (`body`, `head`, và một layer cho mỗi lựa chọn đặc điểm, ví dụ `weapon_spines`; xem Art Bible mục 4) để ghép đặc điểm nhánh mà không phải vẽ lại toàn bộ.
- Ánh sáng 2D động (URP 2D Lights) cho vùng tối, đốm phát sáng sinh học, lửa.
- 3–5 lớp parallax mỗi vùng; nước có shader gợn sóng nhẹ nhưng vẫn giữ đúng lưới pixel.

## 8. Âm thanh và nhạc

Âm thanh gánh một nửa cảm giác kinh dị, vì sinh vật cổ đại không có tiếng kêu quen thuộc. Nhạc ít, chủ yếu là nền không khí; giai điệu chỉ xuất hiện ở ổ gen và trận boss.

- **Nhạc theo chapter:** mỗi chapter một nhóm nhạc cụ chủ đạo. Cambri: synth nước, chuông. Devon: dây trầm, tiếng gỗ rỗng. Phấn trắng: trống, sáo. Băng hà: giọng hát ngân không lời, bộ gõ đá.
- **Chủ đề Elder Thing:** một mô-típ 5 nốt, hơi lệch tông, lặp lại ở mọi phế tích và ổ gen.
- **Nhạc động:** lớp nhạc tăng dần khi có kẻ địch gần và khi oxy thấp.
- **Hiệu ứng âm thanh:** mỗi hành động của người chơi có 3–4 biến thể để không nhàm. Dưới nước lọc cắt tần cao (low-pass).
- **Tiếng boss:** dựng từ tiếng động vật hiện đại bị làm chậm, đảo, chồng lớp.

## 9. UI/UX

HUD tối giản để không che màn hình pixel nhỏ. Mọi thông tin có thể thể hiện trên cơ thể nhân vật thì không đưa lên HUD.

| Thành phần | Vị trí | Nội dung |
| --- | --- | --- |
| Máu | Góc trên trái | Các ô hình tế bào; sinh khối là thanh nhỏ bên dưới |
| DNA | Dưới thanh máu | Số mảnh đang mang |
| Oxy | Hiện trên nhân vật | Vòng tròn quanh nhân vật, chỉ hiện khi ở vùng thiếu oxy |
| Năng lực đang chọn | Góc dưới phải | Biểu tượng nhỏ |

- **Menu tiến hóa (tại ổ gen):** hiển thị cơ thể nhân vật ở giữa, 3 ô đặc điểm xung quanh. Chọn đặc điểm thì xem trước ngay trên sprite. Mỗi đặc điểm có một dòng giải thích sinh học thật.
- **Bản đồ:** chia theo phòng, cửa bị chặn hiện biểu tượng năng lực cần có. Người chơi đặt được ghim tự do.
- **Bách khoa sinh vật:** mỗi loài đã gặp có một trang: tên khoa học, nơi tìm thấy hóa thạch, một sự thật thú vị. Đây là nơi kiến thức khoa học được trình bày, không nhét vào gameplay.
- **Accessibility:** đổi phím hoàn toàn; chế độ hỗ trợ (giảm sát thương nhận, tắt đồng hồ oxy); giảm rung màn và nháy sáng; phụ đề cho âm thanh quan trọng; chế độ màu cho người mù màu.

## 10. Scope và lộ trình

Lộ trình giả định 1–2 người làm cùng AI, khoảng 24 tháng. Cửa quan trọng nhất là vertical slice: nếu 20 phút đầu chưa vui thì sửa đến khi vui rồi mới làm nội dung.

&#91;embedded content: lộ trình · 5 giai đoạn, 4 cửa kiểm tra\]

Mỗi cửa là một lần playtest với người ngoài; không qua thì lùi lại sửa, không cắt giảm chất lượng để kịp mốc.

**Phương án cắt giảm nếu trễ** (theo thứ tự): bỏ kết thúc ẩn thứ ba, giảm đặc điểm nhánh xuống 2 ô mỗi chapter, ra chapter 3–4 dưới dạng cập nhật miễn phí sau Early Access.

**Tài liệu liên quan:** [Chapter 1: Kỷ Cambri — Level Design Document](https://claude.ai/artifact/A3won8cB3KinyvsfPHm2ri) · TDD (đi kèm).
