# UI/UX Spec — Gene Cradle

Dec 1, 2026 · @(͡• ͜ʖ ͡•) dw

## 1. Màn hình và luồng

Game có 9 màn hình. Từ gameplay, mọi menu mở bằng một nút và đóng bằng cùng nút đó hoặc nút Back. Menu tiến hóa chỉ mở khi đứng ở ổ gen.

| Màn hình | Mở từ | Nội dung | Game có dừng? |
| --- | --- | --- | --- |
| Tiêu đề | Khởi động | Chơi tiếp, Chơi mới, Cài đặt, Thoát | — |
| Chọn khe lưu | Tiêu đề | 3 khe: chapter, thời gian chơi, % hoàn thành, hình dạng nhân vật hiện tại | — |
| Gameplay + HUD | Khe lưu | Xem mục 2 | Không |
| Tạm dừng | Start / Esc | Tiếp tục, Cài đặt, Về tiêu đề | Có |
| Bản đồ | Select / Tab | Bản đồ vùng hiện tại, đổi vùng bằng L1/R1 | Có |
| Bách khoa | Từ Bản đồ (tab thứ hai) | Loài đã gặp, phù điêu, ký ức | Có |
| Menu tiến hóa | Tương tác với ổ gen | 3 ô đặc điểm, năng lực đã có, dịch chuyển nhanh (từ chapter 2) | Có |
| Cài đặt | Tiêu đề, Tạm dừng | Âm thanh, Hình ảnh, Điều khiển, Ngôn ngữ, Hỗ trợ | Có |
| Kết thúc chapter | Sau sự kiện tuyệt chủng | Tóm tắt: thời gian, số lần chết, % bí mật, loài đã gặp | — |

## 2. HUD

HUD chiếm tối đa 12% màn hình và tự mờ sau 4 giây không thay đổi. Mọi thành phần vẽ ở độ phân giải nội bộ 640×360.

| Thành phần | Vị trí (px từ góc) | Kích thước | Hành vi |
| --- | --- | --- | --- |
| Máu | Trên trái (8, 8) | Mỗi ô 12×12, cách 2 px | Ô mất vỡ ra có hoạt cảnh; còn 1 ô thì ô đó đập như nhịp tim |
| Thanh sinh khối | Dưới máu (8, 24) | 60×4 | Đầy thì chớp và thêm 1 ô máu; đạt trần vùng thì chuyển xám kèm biểu tượng khóa |
| DNA | Dưới thanh sinh khối (8, 32) | Biểu tượng 8×8 + số | Số nhảy lên khi nhặt |
| Năng lực đang chọn | Dưới phải | 16×16 | Vòng tròn quanh biểu tượng hiển thị hồi chiêu |
| Oxy | Quanh nhân vật | Vòng tròn 1 px | Chỉ hiện ở vùng thiếu oxy; đổi màu nguy hiểm khi dưới 30% |
| Máu boss | Dưới giữa | 240×6 | Chỉ hiện khi đấu boss; vạch chia pha |
| Vị trí vỏ gen | Mép màn hình | Mũi tên 8×8 | Chỉ về vỏ gen khi nó ở ngoài màn hình |

## 3. Menu tiến hóa, bản đồ, bách khoa

### Menu tiến hóa

- Cơ thể nhân vật phóng to ×4 ở giữa, 3 ô đặc điểm xếp quanh theo hình năm cánh của Elder Thing.
- Di chuyển tới một đặc điểm: sprite xem trước ngay, bên cạnh hiện hiệu ứng (số trước → sau, màu xanh/đỏ) và một dòng sinh học thật.
- Không đủ DNA: ô vẫn chọn được để xem, nút xác nhận mờ và ghi số DNA còn thiếu.
- Xác nhận tiến hóa bằng cách giữ nút 1 giây (tránh bấm nhầm), kèm hoạt cảnh biến hình.

### Bản đồ

- Phòng đã đi: vẽ đầy đủ. Phòng mới thấy qua cửa: chỉ viền. Phòng chưa thấy: không hiện.
- Cửa bị chặn hiện biểu tượng năng lực cần có; khi đã có năng lực đó, biểu tượng nhấp nháy một lần.
- Ghim: 6 loại (ô bí mật, quái khó, DNA, ghi chú…), tối đa 30 ghim mỗi chapter.
- Luôn hiển thị: vị trí hiện tại, ổ gen, vỏ gen.

### Bách khoa

- Ba tab: Sinh vật, Phù điêu, Ký ức.
- Mỗi trang sinh vật: sprite động, tên khoa học, thời kỳ, mô tả tối đa 60 chữ, số con đã hạ. Mô tả mở dần theo số con đã hạ (1, 5, 10).

## 4. Phản hồi, cài đặt và accessibility

**Phản hồi cho mọi thao tác:** mỗi lần bấm trong menu có âm thanh và chuyển động trong 0,1 giây. Tiêu điểm (focus) luôn thấy rõ bằng viền 1 px màu tương tác, dùng được hoàn toàn bằng tay cầm và bàn phím, không cần chuột.

**Cài đặt**

| Nhóm | Tùy chọn |
| --- | --- |
| Âm thanh | Âm lượng Master, Nhạc, SFX, Nền; phụ đề âm thanh |
| Hình ảnh | Toàn màn hình/cửa sổ, độ phân giải, VSync, giới hạn FPS, rung màn (0–100%), nháy sáng (bật/giảm) |
| Điều khiển | Đổi phím cho mọi hành động, rung tay cầm, giữ/bấm để dash |
| Ngôn ngữ | Tiếng Việt, English |
| Hỗ trợ | Giảm sát thương nhận (50%), tắt đồng hồ oxy và cái lạnh, làm chậm game (70%), chế độ màu cho người mù màu |

**Checklist accessibility**

- [ ] Màu nguy hiểm luôn kèm hình dạng hoặc hoạt cảnh, không chỉ dựa vào màu
- [ ] Chữ tối thiểu 8 px ở 640×360 (24 px ở 1080p), trên nền tối
- [ ] Không có thao tác bắt buộc phải bấm liên tục; có tùy chọn giữ nút thay thế (thoát khi bị tóm)
- [ ] Chế độ hỗ trợ không khóa thành tích hay kết thúc
- [ ] Tạm dừng được ở mọi nơi, kể cả trong đoạn cắt cảnh
