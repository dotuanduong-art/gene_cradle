# Level Design Doc — Chapter 2–4

Dec 1, 2026 · @(͡• ͜ʖ ͡•) dw

## 1. Quy tắc chung

Mỗi chapter theo cùng khuôn với [chapter 1](https://claude.ai/artifact/A3won8cB3KinyvsfPHm2ri): 5 vùng, 4 năng lực chìa khóa, 2–3 mini-boss, 1 boss, 1 sự kiện tuyệt chủng làm màn chạy thoát, 2,5–3,5 giờ. Tài liệu này ở mức khung (vùng và beat chính); chi tiết từng phòng viết khi bắt đầu sản xuất chapter đó.

- **Phòng đầu tiên của chapter** dạy cách di chuyển mới trong môi trường an toàn, không có quái.
- **Năng lực cũ được giữ** dưới dạng mới (bảng ánh xạ trong `ChapterData`). Bí mật đầu chapter dùng năng lực cũ để thưởng cho người chơi nhớ.
- **Mỗi chapter có một màn Shoggoth** ở vùng 4 (xem Lore Bible).
- **Giấc ngủ gen giữa chapter** (chapter 3) dùng khi hai nhóm loài cách nhau quá xa về thời gian.

## 2. Chapter 2 — Devon

Nhân vật đi từ biển nông lên sông rồi lên cạn. Chapter này dạy cơ chế mới quan trọng nhất của game: chuyển qua lại giữa bơi và bò trên cạn trong cùng một màn.

| Vùng | Môi trường | Ý tưởng chính | Mini-boss / sự kiện | Nhận năng lực |
| --- | --- | --- | --- | --- |
| V1 Rạn San Hô Devon | Biển nông, rạn san hô và bọt biển | Đầu chapter là cá vây thùy nhỏ; cá bọc giáp và bọ cạp biển đầy rạn | Cladoselache | Hàm |
| V2 Cửa Sông | Nước lợ, đục, dòng chảy đổi chiều theo thủy triều | Thủy triều lên xuống mở và đóng lối đi theo chu kỳ | — | Phổi (ở trên cạn 5 giây) |
| V3 Đầm Rừng Đầu Tiên | Rừng Archaeopteris, vũng nước nông nối nhau | Nhảy từ vũng nước này sang vũng khác trước khi hết hơi | Hyneria rinh ở vũng sâu | Vây thùy (bò, chống người), biến thành dạng giống Tiktaalik |
| V4 Hang Thủy Triều | Hang ven biển, phế tích Elder Thing ngập nước | Shoggoth (cá bọc giáp mềm như thịt) đuổi ra khỏi hang; chỉ thoát được bằng cách lên cạn | Màn chạy thoát Shoggoth | Vảy giáp |
| V5 Vịnh Chết | Biển nông đang mất oxy, cá nổi bụng | Đấu trường vừa dưới nước vừa bãi bờ | Boss Dunkleosteus | — |

**Boss Dunkleosteus (3 pha):** pha 1 nó lùng săn dưới nước, cắn một đòn mất 2 máu; người chơi nhảy lên bãi bờ để tránh. Pha 2 nó húc vào bờ làm sập đá, đẩy người chơi xuống nước. Pha 3 nước mất oxy làm nó chậm lại; người chơi có Phổi chịu được lâu hơn. Điểm yếu: phần thân sau không có giáp.

**Sự kiện kết:** biển mất oxy lan rộng (tuyệt chủng cuối Devon). Người chơi bò lên cạn, nhìn biển đổi màu, rồi vào ổ gen ngủ.

## 3. Chapter 3 — Phấn trắng

Lần đầu người chơi là con mồi trên cạn, nhỏ bé giữa khủng long. Cơ chế chính là leo trèo, đào hang và ẩn náu; ban đêm an toàn hơn ban ngày. Chapter có một giấc ngủ gen ở giữa (sau V2) để nhảy từ đầu kỷ sang cuối kỷ.

| Vùng | Môi trường | Ý tưởng chính | Mini-boss / sự kiện | Nhận năng lực |
| --- | --- | --- | --- | --- |
| V1 Rừng Hồ Núi Lửa | Rừng đầu kỷ, tro núi lửa, hồ | Leo cây tránh Microraptor lượn săn; chu kỳ ngày đêm | Microraptor cặp | Leo trèo |
| V2 Bãi Ăn Cỏ | Đồng trống, đàn Psittacosaurus | Săn trứng và con non; con lớn đánh trả | Repenomamus đối thủ (cùng loài) | Hàm khỏe |
| V3 Đồng Bằng Có Hoa (cuối kỷ) | Hoa nở, sông ven biển, đàn Triceratops | Triceratops là vật cản sống; Deinosuchus phục ở bờ sông | Deinosuchus | Khứu giác (thấy dấu vết, tìm lối ẩn) |
| V4 Hầm Ngầm | Hang dưới đồng bằng, phế tích Elder Thing | Shoggoth (khủng long sai tỉ lệ) trong hang tối; Quetzalcoatlus săn ở cửa hang | Màn Shoggoth | Đào hang |
| V5 Rìa Rừng | Rừng cuối kỷ, đầm lầy | T. rex đi tuần theo mùi; người chơi phải ẩn dấu mùi | Boss Tyrannosaurus rex | — |

**Boss T. rex (én và đánh lén):** người chơi không thể đối đầu trực diện. Pha 1 trốn và dụ nó cắn vào cây mục, cây đổ đè lên nó. Pha 2 leo lên lưng nó và cắn vào vết thương. Pha 3 thiên thạch bắt đầu rơi, cả hai cùng chạy; T. rex bị lửa chặn lại.

**Sự kiện kết (thiên thạch Chicxulub):** màn chạy thoát 90 giây, bầu trời đỏ, lửa lan từ phía sau. Người chơi đào xuống lòng đất, sóng nhiệt quét qua trên đầu. Cảnh cuối: một ổ gen dưới đất, bản ghi của Tiếng Vọng số 18.

## 4. Chapter 4 — Băng hà

Chapter cuối trả lại cho người chơi cảm giác mạnh: nhân vật to lớn, dùng công cụ và lửa. Thử thách chuyển từ sinh tồn sang môi trường khắc nghiệt: cái lạnh là mối nguy thường trực, giống oxy ở chapter 1.

| Vùng | Môi trường | Ý tưởng chính | Mini-boss / sự kiện | Nhận năng lực |
| --- | --- | --- | --- | --- |
| V1 Thảo Nguyên Ma Mút | Đồng cỏ lạnh, đàn voi ma mút lông | Đàn thú lớn là vật cản và chỗ trú gió; bão tuyết theo chu kỳ | Linh cẩu hang theo bầy | Lớp lông mỡ (chịu lạnh) |
| V2 Hang Gấu | Hệ thống hang đá vôi | Gấu hang ngủ đông: đánh thức là nguy | Gấu hang | Đứng thẳng (với cao, nhìn xa) |
| V3 Thung Lũng Sông Băng | Sông băng và vực nứt | Tê giác lông húc; băng nứt dưới chân | Tê giác lông; Arctodus (elite tùy chọn, phía châu Mỹ) | Chạy bền (dash xa) |
| V4 Trại Lửa | Hang có người cổ ở | Shoggoth mang hình chính nhân vật; học giữ lửa | Màn Shoggoth, mini-boss Smilodon | Công cụ và lửa |
| V5 Núi Điên Loạn | Dãy núi băng, thành phố Elder Thing dưới băng | Kiến trúc khổng lồ, không có sinh vật tự nhiên; chỉ có ổ gen và bản lỗi | Boss cuối Kẻ Gieo | — |

**Mini-boss Smilodon:** nhanh, nhảy vồ từ trên cao, cắn một đòn mất 2 máu. Sợ lửa: người chơi dùng lửa để ép nó vào góc. Đặt trong V4 vì đây là bài kiểm tra năng lực lửa.

**Boss cuối Kẻ Gieo (4 pha):** mỗi pha nó tạo lại một môi trường của chapter trước (biển Cambri, đầm Devon, rừng Phấn trắng, băng), buộc người chơi dùng lại năng lực của kỷ đó. Pha cuối: Kẻ Gieo chỉ bị thương bởi lửa, thứ duy nhất nó không thiết kế.

**Kết thúc:** sau trận đấu, người chơi đứng trước ổ gen trung tâm và chọn Phá ổ gen hoặc Hợp nhất. Nếu đã thu đủ 24 mảnh lore, Shoggoth xuất hiện và mở lựa chọn thứ ba: bỏ đi.

**Lưu ý địa lý:** nếu muốn đúng khoa học, V1–V2 ở Âu–Á (voi ma mút, gấu hang), V3–V4 qua cầu đất Beringia sang châu Mỹ (Smilodon), V5 là Nam Cực qua một đường hầm Elder Thing.
