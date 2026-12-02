# Chapter 1: Kỷ Cambri — Level Design Document

Dec 1, 2026 · @(͡• ͜ʖ ͡•) dw

## 1. Tổng quan chapter

Chapter 1 dạy người chơi ba thứ: bơi và cắn, nhặt DNA để tiến hóa, và chết không phải là hết. Mục tiêu là 2,5–3,5 giờ cho lần chơi đầu, kết thúc bằng trận boss Anomalocaris.

**High concept:** Bạn là một bản sao lỗi do Elder Thing tạo ra, bị thả vào biển nông kỷ Cambri đúng lúc sự sống bùng nổ. Bạn phải ăn, tiến hóa, và lần theo dấu vết của những kẻ đã gieo ra sự sống.

**Ba trụ cột thiết kế (design pillars)**

1. **Cơ thể là vũ khí.** Mọi đòn đánh và năng lực đều là một bộ phận sinh học có thật: hàm, gai, vỏ, mắt, dây sống.
2. **Kỳ lạ nhưng có thật.** Mọi con quái đều dựa trên hóa thạch thật. Cảm giác rùng rợn đến từ việc biết rằng chúng đã từng tồn tại.
3. **Chết là tái tạo.** Vòng lặp chết–hồi sinh gắn với cốt truyện: mỗi lần chết, gen được dựng lại ở một ổ gen (Gene Cradle).

**Đường cong cảm xúc**

| Giai đoạn | Người chơi cảm thấy | Cách tạo ra cảm giác đó |
| --- | --- | --- |
| Mở đầu | Nhỏ bé, bị săn đuổi | Nhân vật dài vài cm, Anomalocaris lướt qua ở hậu cảnh |
| Giữa chapter | Tự tin, bắt đầu đi săn | Có mắt kép và giáp, săn lại những con từng đuổi mình |
| Cuối chapter | Đối đầu kẻ đứng đầu chuỗi thức ăn | Boss chính là cái bóng ở đoạn mở đầu |

**Vai trò trong cả game:** chapter này vừa là tutorial vừa là hook. Gợi ý về Elder Thing được cài qua các cấu trúc đối xứng năm cánh ở đáy biển (Elder Things trong truyện của Lovecraft có cơ thể đối xứng năm cánh), nhưng chưa giải thích gì.

## 2. Nghiên cứu bối cảnh: kỷ Cambri

Kỷ Cambri (538,8–485,4 triệu năm trước) là lúc phần lớn các nhóm động vật lớn xuất hiện, chỉ trong khoảng 15 triệu năm. Mọi sinh vật lớn đều sống dưới biển; trên cạn gần như trống trơn. Vì vậy chapter 1 diễn ra hoàn toàn dưới nước.

| Sự thật khoa học | Ý nghĩa cho gameplay |
| --- | --- |
| Khí hậu nhà kính, biển nông ấm phủ nhiều lục địa | Vùng nước nông sáng, ấm là "vùng an toàn" đầu game |
| Oxy trong biển thấp và dao động mạnh; đáy biển sâu thường thiếu oxy, nhiều đợt tuyệt chủng do thiếu oxy | Mối nguy môi trường: vùng thiếu oxy rút cạn sức chứa oxy (6 giây) rồi làm mất 1 ô máu mỗi 3 giây; Mang mở rộng nâng lên 18 giây và 1 ô mỗi 9 giây. Cần đột biến để vào sâu |
| Đáy biển phủ thảm vi khuẩn; bên dưới là bùn thiếu oxy, giàu khí độc H2S. Các loài đào hang dần phá vỡ lớp thảm (cách mạng nền đáy) | Sàn thảm vi khuẩn phá được bằng năng lực Đào; bên dưới là tầng bùn độc |
| Rạn san hô động vật đầu tiên do bọt biển archaeocyath xây; phần lớn là ụ nhỏ cỡ một mét, nhưng có quần thể dài 1.500 km ở Siberia | Vùng rạn là mê cung dày đặc, nhiều ngóc ngách, nhiều creep |
| Mắt xuất hiện và tạo cuộc chạy đua vũ trang giữa kẻ săn và con mồi | Mắt kép là năng lực mở khóa lớn đầu tiên |
| Anomalocaris dài tới khoảng 1 m, mắt kép trên cuống với hơn 16.000 thấu kính, nhìn gần 360 độ, có càng tóm mồi và miệng tròn | Boss cuối, xuất hiện từ đầu như một mối đe dọa |
| Hóa thạch ở Burgess Shale được giữ nguyên nhờ các đợt lở bùn dưới biển chôn vùi sinh vật | Sự kiện màn chơi: lở bùn, chạy thoát trước khi bị chôn |
| Haikouichthys (khoảng 520 triệu năm trước, dài 2,5 cm) là một trong những sinh vật giống cá sớm nhất; Pikaia có dây sống và khối cơ phân đốt | Hình mẫu cho nhân vật chính: sinh vật có dây sống nhỏ bé |

**Hai hệ sinh vật tham chiếu:** Chengjiang (Vân Nam, Trung Quốc, 525–520 triệu năm trước) và Burgess Shale (Canada, muộn hơn ít nhất 10 triệu năm). Chapter dùng sinh vật của cả hai, sắp xếp từ sớm đến muộn theo độ sâu bản đồ.

**Lưu ý thiết kế:** nhiều nghiên cứu cho rằng Anomalocaris khó cắn vỡ vỏ bọ ba thùy, nên có lẽ nó săn con mồi thân mềm. Game có thể dùng chi tiết này: tiến hóa Vỏ giáp khiến boss khó gây sát thương hơn.

Nguồn: [Britannica – Cambrian Period](https://www.britannica.com/science/Cambrian-Period) · [Stanford – Oxygen levels](https://sustainability.stanford.edu/news/oxygen-levels-fluctuated-wildly-long-after-cambrian-explosion) · [Cambrian substrate revolution](https://en.wikipedia.org/wiki/Agronomic_revolution) · [Archaeocyath reefs – Cambridge](https://resolve.cambridge.org/core/journals/the-paleontological-society-papers/article/early-cambrian-experiment-in-reefbuilding-by-metazoans/59AF4FA6185CDDCF3439B8C8F3783F13) · [Anomalocaris eyes – Nature](https://www.nature.com/articles/nature10689.pdf) · [NHM – evolution of vision](https://nhm.ac.uk/discover/eyes-on-the-prize-evolution-of-vision.html) · [Haikouichthys](https://en.wikipedia.org/wiki/Haikouichthys) · [Burgess Shale – CBC](https://www.cbc.ca/natureofthings/m_features/meet-the-weird-wacky-and-wonderful-creatures-that-lived-in-cambrian-seas-ov) · [National Geographic – Anomalocaris](https://www.nationalgeographic.com/premium/article/was-this-prehistoric-killer-shrimp-as-fierce-as-it-looked)

## 3. Bestiary

Chapter 1 có 14 loại kẻ địch: 5 creep để farm, 5 quái thường, 3 elite/mini-boss và 1 boss. Mỗi con dạy một kỹ năng cụ thể, và cách đánh bại nó xuất phát từ sinh học thật.

| Kẻ địch | Sinh vật thật | Hạng | Hành vi | Dạy người chơi điều gì |
| --- | --- | --- | --- | --- |
| Bầy Marrella | Marrella, chân khớp nhỏ rất phổ biến ở Burgess Shale | Creep | Bơi theo đàn 5–8 con, chết sau 1 đòn | Đòn cơ bản, farm máu |
| Bầy Isoxys | Isoxys, chân khớp vỏ hai mảnh | Creep | Bơi nhanh, khép vỏ khi bị đánh (đỡ đòn 1 giây) | Canh thời điểm |
| Bọ ba thùy | Trilobite | Creep | Bò ở đáy, cuộn tròn chặn đòn trực diện | Đánh từ trên xuống (pogo) |
| Sứa lược | Ctenophore | Creep / vật cản | Trôi theo dòng, phát sáng, chạm vào thì mất máu | Đọc dòng chảy, dùng làm nguồn sáng |
| Ottoia | Giun priapulid đào hang | Creep phục kích | Chui lên từ bùn, cắn rồi kéo xuống | Để ý tín hiệu bùn sủi |
| Hallucigenia | Họ hàng giun nhung, gai trên lưng | Thường | Gai đâm lên trên; mặt dưới bụng mềm | Đánh từ dưới hoặc từ bên |
| Wiwaxia | Thân phủ vảy với hai hàng gai | Thường | Giáp vảy, phải đánh vỡ trước | Quản lý chuỗi đòn |
| Leanchoilia | Chân khớp có phần phụ dài | Thường | Quét tầm xa bằng phần phụ trước | Giữ khoảng cách, lao vào sau đòn |
| Bầy Haikouichthys hoang | Haikouichthys, sinh vật giống cá sớm nhất | Thường | Bầy cùng loài với nhân vật, tranh mồi, có thể giật DNA rơi | Cạnh tranh tài nguyên |
| Bọt biển Vauxia | Bọt biển Burgess Shale | Vật cản sống | Hút nước, kéo người chơi lại gần | Dòng hút như cơ chế platforming |
| **Năm Mắt** | Opabinia, 5 mắt và vòi dài | Elite | Vòi tóm và kéo người chơi; 5 mắt nhìn quanh nên không thể lén từ sau | Bảo vệ nhánh tiến hóa Mắt kép |
| **Hurdia** | Radiodont có vỏ đầu ba mảnh nhô ra trước | Mini-boss | Cào bới đáy, húc bằng vỏ đầu | Kiểm tra kỹ năng né |
| **Amplectobelua** | Radiodont ở Chengjiang, nhỏ hơn Anomalocaris | Mini-boss | Săn theo cặp trong rạn san hô tối | Giới thiệu kiểu tấn công của boss |
| **Anomalocaris** | Kẻ săn mồi đầu bảng dài khoảng 1 m | Boss | Xem mục 7 | Tổng hợp mọi kỹ năng |

**Biến thể "Bản lỗi"**: ở vùng Phế tích, một số quái là bản sao hỏng của Elder Thing (đối xứng năm cánh, đổi màu, hành vi lặp lại máy móc). Đây là đầu mối cốt truyện, không phải loài thật, và chỉ xuất hiện ở vùng đó để giữ trụ cột "kỳ lạ nhưng có thật".

## 4. Hệ tiến hóa chapter 1

Năng lực chia làm hai lớp. **Bốn năng lực chìa khóa** là bắt buộc và dùng để chặn đường đi (gating). **Các đặc điểm nhánh** do người chơi chọn, tạo ra lối chơi khác nhau nhưng không bao giờ chặn đường chính.

**Dạng khởi đầu (Mẫu Lỗi):** theo D54, một mẫu gen lỗi mang gen Elder Thing, nhỏ cỡ 2–3 cm (sprite ~48×24 px, D60), không bắt buộc giống một loài cổ đại cụ thể (thiết kế theo `Docs/Refs/locked/01_hero_A.png`). Bơi 8 hướng, cắn (đòn cận chiến), lao ngắn. Máu khởi đầu: 5 đơn vị.

**Năng lực chìa khóa (theo thứ tự nhận)**

| # | Năng lực | Gốc sinh học | Cách dùng | Mở được gì | Nhận ở đâu |
| --- | --- | --- | --- | --- | --- |
| 1 | Bứt cơ (dash) | Khối cơ phân đốt dọc dây sống | Lao nhanh, bất tử ngắn khi lao | Vượt dòng chảy mạnh | Cuối vùng 1, sau mini-boss Hurdia |
| 2 | Mắt kép | Mắt nhiều thấu kính của chân khớp | Nhìn trong vùng tối, thấy tường giả và quái ẩn | Rạn tối, lối bí mật | Đánh bại elite Năm Mắt |
| 3 | Đào bùn | Lối đào hang phá vỡ thảm vi khuẩn | Chui qua sàn thảm vi khuẩn, ẩn trong bùn | Tầng bùn dưới đáy | Vùng Bùn, sau sự kiện lở bùn |
| 4 | Mang mở rộng | Thích nghi với nước ít oxy | Ở lâu hơn trong vùng thiếu oxy | Vực sâu, đấu trường boss | Phế tích Elder Thing |

**Đặc điểm nhánh (trang bị 1 trong 2 mỗi ô; mua là mở khóa vĩnh viễn trong kỷ Cambri; mua và đổi ở mọi ổ gen, đổi miễn phí)**

| Ô | Lựa chọn A | Lựa chọn B | Bí mật riêng của nhánh |
| --- | --- | --- | --- |
| Vũ khí | **Gai lưng** (kiểu Hallucigenia): kẻ địch chạm vào bị sát thương, đỡ đòn bằng gai | **Hàm răng**: sát thương cắn 8 (thay cho 5), hút máu nhẹ từ creep | A đi qua bụi hải quỳ độc; B phá được vỏ trứng khổng lồ |
| Phòng thủ | **Vỏ khoáng**: giảm 1 sát thương mỗi đòn, bơi chậm hơn 15% | **Thân mềm**: bơi nhanh hơn 20%, thời gian bất tử khi lao dài hơn | A đứng vững trước dòng hút của bọt biển; B lách qua khe hẹp |
| Giác quan | **Đường bên**: cảm nhận rung, thấy quái dưới bùn (Ottoia) | **Đốm phát sáng**: tự chiếu sáng, thu hút bầy creep | A tìm được ổ DNA chôn dưới bùn; B mở cửa phát sáng trong Phế tích |

**Kinh tế máu và DNA**

- **Sinh khối (máu):** giết quái thì đầy thanh sinh khối; mỗi lần đầy thanh tăng 1 máu tối đa. Mỗi vùng có trần riêng (+2 mỗi vùng, tối đa +8 trong chapter) để tránh farm làm game hết khó.
- **Mảnh DNA:** rơi từ elite, rương ẩn và bí mật. Dùng tại ổ gen để mở đặc điểm nhánh (3–5 mảnh một đặc điểm). DNA không khóa theo kỷ: phần chưa tiêu mang sang chapter sau (6 DNA của Anomalocaris để tiêu ở chapter 2). Đủ 26 DNA của chapter thì mua được cả 6 đặc điểm (cho người chơi muốn hoàn thành 100%).
- **Khi chết:** hồi sinh ở ổ gen gần nhất, sinh khối chưa đầy và DNA chưa dùng rơi lại thành một "vỏ gen" ở chỗ chết. Chết lần nữa trước khi nhặt lại thì mất hết.
- **Lore:** mỗi lần hồi sinh là một bản sao gen mới được Elder Thing dựng lại; ổ gen chính là máy móc của chúng.

## 5. Cấu trúc thế giới

Bản đồ là một khối liền mạch, đi dần xuống sâu: mỗi năng lực chìa khóa mở đúng một cửa trên đường chính, rồi mở thêm bí mật ở các vùng đã qua.

&#91;embedded content: bản đồ chapter 1 · 6 khu vực, 4 năng lực chìa khóa\]

Đường chính chỉ có một thứ tự, nhưng mỗi vùng có nhánh phụ và bí mật nên người chơi vẫn có cảm giác tự khám phá. Lối tắt từ Rạn Tối về V1 giúp quay lại farm và tìm bí mật mà không phải đi lại cả đoạn đường.

## 6. Thiết kế từng vùng

Năm vùng đi từ nước nông sáng xuống vực tối thiếu oxy. Bản đồ càng xuống sâu càng tối, càng ít oxy và càng lạ. Mỗi vùng có một ý tưởng màn chơi chính và kết thúc bằng một năng lực mới.

### V1 — Thềm Nông (tutorial, 25–35 phút)

**Ý tưởng chính:** học bơi và cắn trong nước sáng, an toàn.

1. **Thức tỉnh:** nhân vật bước ra từ ổ gen đầu tiên. Không có chữ hướng dẫn; dòng nước và vệt sáng dẫn đường.
2. **Bữa ăn đầu tiên:** bầy Marrella không tấn công; người chơi học cắn và thấy thanh sinh khối đầy lên.
3. **Cái bóng:** Anomalocaris lướt qua hậu cảnh, ăn cả bầy Isoxys. Không chiến đấu, chỉ để gây án tượng.
4. **Bài học pogo:** bọ ba thùy cuộn tròn chặn đòn ngang, buộc người chơi đánh từ trên.
5. **Phục kích:** Ottoia chui lên từ bùn. Bùn sủi bọt trước 1 giây để cảnh báo.
6. **Mini-boss Hurdia:** đấu trường phẳng, Hurdia húc theo đường thẳng. Thưởng: **Bứt cơ (dash)**.

**Bí mật (quay lại sau):** vách đá giả (cần Mắt kép), ổ DNA dưới thảm vi khuẩn (cần Đào bùn). Ổ gen: 2.

### V2 — Rạn Archaeocyath (40–50 phút)

**Ý tưởng chính:** mê cung dọc nhiều nhánh, dòng chảy mạnh giữa các cột rạn. Đây là vùng farm chính.

1. **Cổng dòng chảy:** chỉ vượt được bằng dash, để người chơi thấy ngay giá trị của năng lực mới.
2. **Bọt biển hút:** bọt biển Vauxia kéo người chơi lại gần, kết hợp với Hallucigenia gai lưng để tạo thử thách platforming.
3. **Phòng đấu:** Wiwaxia và Leanchoilia cùng lúc, dạy người chơi ưu tiên mục tiêu.
4. **Ổ gen lớn đầu tiên:** thường là lúc người chơi đủ DNA để mua đặc điểm nhánh đầu tiên (mua được ở mọi ổ gen).
5. **Elite Năm Mắt (Opabinia):** vòi kéo người chơi vào gần. Thưởng: **Mắt kép**.
6. **Rạn Tối:** khu vực bên dưới rạn, không có Mắt kép thì gần như mù. Một cặp Amplectobelua săn người chơi; đánh bại chúng mở lối tắt về V1.

**Bí mật:** hốc vực thiếu oxy (cần Mang mở rộng), bầy Haikouichthys hoang canh giữ mảnh DNA. Ổ gen: 3.

### V3 — Đồng Bằng Thảm Vi Khuẩn (30–40 phút)

**Ý tưởng chính:** đáy biển trống trải, ít chỗ núp, sàn là thảm vi khuẩn có thể sập.

1. **Vùng trống:** ít địa hình, Leanchoilia tấn công từ xa. Người chơi phải di chuyển giữa các ụ đá để núp.
2. **Thảm sập:** vài đoạn sàn sập xuống lớp bùn có khí độc H2S, làm mất máu dần.
3. **Sự kiện lở bùn:** một đợt lở bùn tràn xuống sườn dốc (dựa trên cách Burgess Shale hình thành). Người chơi chạy thoát theo chiều ngang trong 60–90 giây.
4. **Sau lở bùn:** nhân vật bị chôn, tự đào đường ra. Thưởng: **Đào bùn**.
5. **Dưới thảm:** đào xuống phát hiện cấu trúc đối xứng năm cánh bị chôn, lối vào V4.

**Bí mật:** ổ Ottoia lớn giữ DNA (dễ tìm hơn nếu có Đường bên). Ổ gen: 2.

### V4 — Phế Tích Ngũ Giác (25–35 phút)

**Ý tưởng chính:** vùng duy nhất không tự nhiên. Kiến trúc hình học, yên tĩnh, rùng rợn.

1. **Phòng ấp:** hàng chục ổ gen giống hệt ổ hồi sinh của người chơi, phần lớn đã vỡ. Người chơi nhận ra mình là một sản phẩm.
2. **Bản lỗi:** quái biến thể đối xứng năm cánh, di chuyển theo khuôn mẫu lặp lại như máy.
3. **Câu đố ánh sáng:** cửa mở bằng cách dẫn sứa lược phát sáng vào đúng vị trí (nhánh Đốm phát sáng giải nhanh hơn).
4. **Ký ức gen:** bức phù điêu kể lại việc Elder Thing gieo sự sống, không có chữ, chỉ hình.
5. **Thử thách cuối:** đường đua xuyên vùng thiếu oxy. Thưởng: **Mang mở rộng**.

Ổ gen: 1 (cố ý ít để tăng căng thẳng).

### V5 — Vực Thiếu Oxy (10–15 phút + boss)

**Ý tưởng chính:** đoạn đường ngắn, đồng hồ oxy đếm ngược, không có creep để hồi máu. Xác Isoxys và bọ ba thùy bị cắn dở rơi lả tả báo hiệu boss. Một ổ gen đặt ngay trước cửa đấu trường.

## 7. Boss: Anomalocaris — "Con Mắt Không Ngủ"

Trận boss kiểm tra cả bốn năng lực chìa khóa, trong 3 pha, mục tiêu 4–6 phút. Điểm yếu sinh học là mắt: mắt rất sắc, nhìn gần 360 độ, nên cách thắng là làm nó mất dấu người chơi.

**Đấu trường:** một hố tròn rộng bằng 2 màn hình. Phía trên là nước sáng, phía dưới là vùng thiếu oxy tối, đáy là thảm vi khuẩn đào được.

| Pha | Máu boss | Đòn tấn công | Cách đối phó | Năng lực được kiểm tra |
| --- | --- | --- | --- | --- |
| 1. Săn mồi | 100–66% | Lao thẳng qua đấu trường; hai càng quét hình vòng cung | Dash xuyên qua đòn lao, cắn vào bụng/mắt khi nó quay đầu | Bứt cơ |
| 2. Thợ săn trong tối | 66–33% | Boss khuấy bùn làm tối đấu trường, tấn công từ bóng tối; tóm mồi và kéo về miệng tròn | Mắt kép để thấy bóng của nó; bị tóm thì bấm liên tục để thoát | Mắt kép |
| 3. Tuyệt vọng | 33–0% | Lao liên tiếp 3 lần, tiếng gầm mạnh hơn; đuổi người chơi xuống vùng thiếu oxy | Đào xuống thảm để trốn, nó mất dấu và đứng yên dò tìm; chồi lên cắn vào mắt. Chịu oxy thấp lâu hơn nó | Đào bùn, Mang mở rộng |

**Tương tác với nhánh tiến hóa:** Vỏ khoáng giảm sát thương từ càng (theo giả thuyết Anomalocaris khó cắn vỡ vỏ cứng). Gai lưng gây sát thương khi nó tóm người chơi. Thân mềm giúp né đòn lao liên tiếp dễ hơn.

**Kết thúc:** Anomalocaris chìm vào bùn. Người chơi nhận mảnh DNA lớn, lần đầu tiên có bộ xương sụn sơ khai, mở đường sang chapter tiếp theo. Cut-scene ngắn: một con mắt năm cánh mở ra trong lòng đất, nhìn theo người chơi.

## 8. Pacing và độ khó

Tổng thời lượng mục tiêu là 2,5–3,5 giờ cho lần đầu, thêm 1–1,5 giờ nếu tìm hết bí mật. Độ khó tăng theo bậc thang: mỗi vùng mở đầu dễ hơn đoạn cuối vùng trước, rồi tăng dần đến mini-boss.

| Vùng | Thời lượng | Độ khó (1–5) | Máu tối đa khi rời vùng | Năng lực mới | Ổ gen |
| --- | --- | --- | --- | --- | --- |
| V1 Thềm Nông | 25–35 phút | 1 | 5–7 | Bứt cơ | 2 |
| V2 Rạn Archaeocyath | 40–50 phút | 2–3 | 7–9 | Mắt kép | 3 |
| V3 Đồng Bằng Thảm Vi Khuẩn | 30–40 phút | 3 | 9–11 | Đào bùn | 2 |
| V4 Phế Tích Ngũ Giác | 25–35 phút | 3–4 | 11–13 | Mang mở rộng | 1 |
| V5 Vực Thiếu Oxy + boss | 10–15 phút + boss | 4–5 | 13 | — | 1 |

**Nguyên tắc nhịp độ**

- Cứ 8–12 phút có một khoảnh khắc mới: năng lực, quái mới, sự kiện hoặc đoạn hé lộ cốt truyện.
- Sau mỗi trận khó luôn có một phòng yên tĩnh để thở (ổ gen, cảnh đẹp, phù điêu).
- Người chơi không bao giờ phải đi ngược quá 3 phút để đến ổ gen gần nhất.
- Farm là tùy chọn: chơi bình thường đã đủ máu cho boss; farm chỉ để dễ hơn.

## 9. Định hướng hình ảnh và âm thanh

Mỗi vùng có bảng màu riêng để người chơi biết mình đang ở đâu chỉ bằng một cái nhìn. Càng xuống sâu, màu càng tối và ít bão hòa, trừ Phế tích dùng màu "sai" để tạo cảm giác lạ.

| Vùng | Bảng màu | Ánh sáng | Âm thanh nền |
| --- | --- | --- | --- |
| V1 Thềm Nông | Xanh ngọc, vàng cát | Vệt sáng mặt trời chiếu xuống | Sóng xa, bọt khí, nhạc nhẹ |
| V2 Rạn Archaeocyath | Cam đất, tím nhạt | Lốm đốm, tối dần về phía dưới | Tiếng lách cách của chân khớp, dòng chảy |
| V3 Đồng Bằng Thảm Vi Khuẩn | Xám lục, nâu bùn | Đục, tầm nhìn ngắn | Im lặng, bùn sủi, tiếng động trầm từ xa |
| V4 Phế Tích Ngũ Giác | Xanh lục ngọc bích, đen óng | Ánh sáng sinh học lạnh, hình học | Tiếng vọng, âm thanh không phải tự nhiên |
| V5 Vực Thiếu Oxy | Đen, đỏ sẫm | Gần như tối hẳn | Nhịp tim, tiếng thở nặng dần |

- **Tỷ lệ:** camera gần để nhân vật 2–3 cm vẫn rõ ràng; Anomalocaris chiếm gần hết màn hình khi xuất hiện để truyền tải sự chênh lệch kích thước.
- **Phong cách:** 2D vẽ tay hoặc pixel đều hợp; quan trọng là hình dạng quái phải nhận ra ngay từ bóng đen (silhouette).
- **Tiến hóa hiển thị trên người:** mỗi đặc điểm nhánh phải thấy được trên sprite (gai, vỏ, đốm sáng). Cần lên kế hoạch sprite theo lớp ghép (modular) ngay từ đầu.

## 10. Scope, rủi ro và bước tiếp theo

Bước tiếp theo là làm một **vertical slice**: chỉ V1 và mini-boss Hurdia, đạt chất lượng gần thành phẩm. Nếu 20 phút đó vui thì mới mở rộng sang các vùng sau.

**Rủi ro chính**

| Rủi ro | Mức độ | Cách giảm |
| --- | --- | --- |
| Bơi 8 hướng khó làm cho "đã tay" bằng nhảy/đáp kiểu Hollow Knight | Cao | Prototype điều khiển trước tiên, test với 5 người chơi trước khi làm nội dung |
| Sprite ghép theo đặc điểm làm tăng khối lượng art | Cao | Giới hạn 3 ô đặc điểm, mỗi ô 2 lựa chọn; dùng skeletal animation |
| Đáy biển trông đơn điệu qua 5 vùng | Trung bình | Bảng màu và ánh sáng riêng cho từng vùng (mục 9) |
| Người chơi không hiểu vùng thiếu oxy | Trung bình | Hiệu ứng màn hình mờ dần và âm thanh thở gấp trước khi mất máu |
| Nội dung phình to vì nhánh tiến hóa kéo sang chapter sau | Cao | Nhánh chỉ là đặc điểm, không đổi loài; dòng cơ thể chính giữ nguyên |

**Câu hỏi mở**

- ~~Cho đổi đặc điểm nhánh tự do tại ổ gen lớn, hay tốn DNA, hay không cho đổi?~~ Đã chốt: đổi miễn phí ở mọi ổ gen (DECISIONS D21).
- Sau chapter 1 có cho quay lại kỷ Cambri không? Nếu có thì qua cơ chế nào?
- Chapter 2 là kỷ Ordovic hay nhảy thẳng sang Devon?
- 2D vẽ tay hay pixel art?

**Việc cần làm cho vertical slice**

- [ ] Prototype điều khiển bơi, cắn, dash trên màn xám (graybox)
- [ ] Graybox V1 theo 6 beat ở mục 6
- [ ] AI cho Marrella, bọ ba thùy, Ottoia
- [ ] Mini-boss Hurdia
- [ ] Hệ sinh khối, ổ gen, vỏ gen khi chết
- [ ] Art test: nhân vật + 1 loại quái + nền V1
- [ ] Playtest với 5 người, ghi lại chỗ bị kẹt và chỗ chán
