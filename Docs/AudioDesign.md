# Audio Design Doc — Gene Cradle

Dec 1, 2026 · @(͡• ͜ʖ ͡•) dw

## 1. Nguyên tắc âm thanh

Âm thanh làm hai việc: báo trước nguy hiểm rõ hơn hình ảnh, và tạo cảm giác xa lạ cho thế giới cổ đại. Người chơi nhắm mắt vẫn phải biết sắp có đòn đánh.

1. **Mọi đòn của kẻ địch có tiếng báo trước** khớp với frame báo trước trong Bảng cân bằng. Tiếng báo trước của cùng một loại đòn giống nhau ở mọi loài (lao, tóm, bắn).
2. **Sinh vật cổ không "kêu" như động vật hiện đại.** Sinh vật dưới nước phát ra tiếng lách cách, rung, sủi bọt; chỉ từ chapter 3 mới có tiếng gầm, tiếng kêu.
3. **Elder Thing có bản sắc âm thanh riêng:** mô-típ 5 nốt hơi lệch tông, tiếng vọng lạnh, âm thanh không có nguồn tự nhiên. Chỉ dùng ở ổ gen, phế tích và Shoggoth.
4. **Im lặng là công cụ.** Trước boss và ở vùng sâu, cắt hết nhạc, chỉ còn tiếng nền và nhịp tim.
5. **Phụ đề âm thanh** cho mọi tiếng báo trước và tiếng quan trọng (accessibility).

## 2. Nhạc

Khoảng 25–30 bản nhạc cho cả game: mỗi chapter 1 chủ đề ổ gen, 5 nền không khí (mỗi vùng một), 1–2 bản mini-boss, 1 bản boss, 1 bản chạy thoát.

| Chapter | Nhạc cụ chủ đạo | Không khí |
| --- | --- | --- |
| Mở đầu | Synth trầm, mô-típ Elder Thing | Lạnh, nhân tạo |
| 1 Cambri | Synth nước, chuông, hộp nhạc bị làm chậm | Trong, ấm dần thành ngột ngạt |
| 2 Devon | Dây trầm, tiếng gỗ rỗng, bộ gõ nước | Nặng, ẩm, chuyển động chậm |
| 3 Phấn trắng | Trống, sáo, âm thanh côn trùng ban đêm | Căng thẳng, ẩn náu |
| 4 Băng hà | Giọng hát ngân không lời, bộ gõ đá | Rộng, cô đơn, rồi hùng vĩ khi có lửa |

**Nhạc động:** mỗi bản nền chia 3 lớp chạy song song: nền, căng thẳng, chiến đấu. `AudioService` tăng giảm âm lượng từng lớp theo số kẻ địch đang để ý đến người chơi và mức oxy, chuyển trong 1–2 giây. Nhạc boss đổi đoạn theo pha.

**Nguồn nhạc:** nên thuê nhạc sĩ. Nhạc là thứ người chơi nhớ lâu nhất và cũng là phần AI hiện tạo ra khó đồng bộ nhất với nhau. AI chỉ dùng để làm nhạc tạm trong prototype.

## 3. SFX cho vertical slice

Khoảng 60 hiệu ứng cho vertical slice. Mỗi hành động lặp lại nhiều có 3–4 biến thể, phát ngẫu nhiên kèm lệch cao độ ±5%.

| Nhóm | Hiệu ứng | Biến thể |
| --- | --- | --- |
| Người chơi | Bơi (vẫy đuôi), cắn trúng, cắn trượt, dash, pogo nảy, bị đánh, chết, hồi sinh, nhặt sinh khối, nhặt DNA, đầy thanh sinh khối | 3–4 mỗi loại |
| Kẻ địch | Báo trước lao, báo trước tóm, bị đánh, chết; bọ ba thùy cuộn tròn; Ottoia chui lên; bầy Marrella bơi | 2–3 |
| Boss Hurdia | Tiếng húc, cào bới, vỏ va đá, tiếng thở nặng, chết | 1–2 |
| Môi trường | Dòng chảy, bọt khí, bùn sủi, sóng xa, tia sáng (âm thanh cao nhẹ) | Vòng lặp |
| Ổ gen | Kích hoạt, mô-típ 5 nốt, dựng lại cơ thể | 1 |
| UI | Mở menu, di chuyển, chọn, không đủ DNA, tiến hóa xong | 1–2 |

**Quy trình tạo (có AI)**

1. Viết mô tả ngắn cho mỗi hiệu ứng: chất liệu, độ dài, cảm giác (ví dụ "cắn nhỏ dưới nước, ướt, 0,2 giây").
2. Tạo 4–6 bản nháp bằng ElevenLabs hoặc lấy từ thư viện SFX có giấy phép.
3. Xử lý trong phần mềm âm thanh: cắt, đổi cao độ, làm chậm, chồng lớp, chuẩn âm lượng.
4. Thử trong game cùng hoạt cảnh, chỉnh thời điểm khớp frame.
5. Ghi lại nguồn và có dùng AI hay không trong bảng theo dõi asset.

## 4. Mixer và kỹ thuật

| Nhóm mixer | Chứa | Ghi chú |
| --- | --- | --- |
| Master | Tất cả | Limiter cuối chuỗi |
| Music | Nhạc nền, nhạc boss | Tự giảm 3 dB khi có tiếng báo trước của kẻ địch (ducking) |
| SFX | Người chơi, kẻ địch | Tiếng báo trước ưu tiên cao nhất, không bao giờ bị cắt |
| Ambience | Tiếng nền môi trường | Theo vùng, chuyển mượt khi qua phòng |
| UI | Menu | Không bị ảnh hưởng bởi snapshot |

**Snapshot:** `Underwater` (lọc low-pass, thêm vang nhẹ), `LowOxygen` (lọc mạnh hơn, thêm nhịp tim), `Pause` (giảm mọi thứ trừ UI), `BossIntro` (cắt nhạc).

**Định dạng và ngân sách**

- SFX ngắn: WAV khi làm việc, nén ADPCM, Decompress On Load.
- Nhạc và tiếng nền dài: Vorbis, Streaming.
- Tối đa 32 tiếng phát cùng lúc; bầy Marrella dùng chung một nguồn âm thanh cho cả đàn.
- Ngân sách bộ nhớ âm thanh dưới 150 MB mỗi chapter.
