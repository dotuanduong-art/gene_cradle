# QA Test Plan — Gene Cradle

Dec 1, 2026 · @(͡• ͜ʖ ͡•) dw

## 1. Phạm vi và các loại test

Mục tiêu: nhánh `main` luôn chơi được, và không lỗi nào làm mất save hay kẹt tiến trình lọt tới người chơi. Phần lớn kiểm tra chạy tự động; người tập trung vào cảm giác và những thứ máy không đánh giá được.

| Loại | Ai chạy | Khi nào | Chặn gộp PR? |
| --- | --- | --- | --- |
| EditMode test | CI (GameCI) | Mỗi pull request | Có |
| PlayMode test | CI | Mỗi pull request | Có |
| Kiểm tra dữ liệu (Id trùng, gate hỏng, phòng không đến được) | CI | Mỗi pull request | Có |
| Smoke test bản build | Người làm hoặc AI qua Unity MCP | Mỗi bản build đêm | Không |
| Kiểm tra hiệu năng | Người làm | Mỗi 2 tuần, trên Steam Deck | Không |
| Playtest | Người chơi ngoài | Mỗi 2 tuần và ở cửa kiểm tra | Không |
| Regression đầy đủ | Người làm | Trước mỗi bản demo, beta, phát hành | Có (chặn phát hành) |

**Smoke test (10 phút):** vào game từ màn tiêu đề, chơi 3 phòng, chết một lần và nhặt vỏ gen, lưu và thoát, vào lại, mở bản đồ và menu tiến hóa, đổi ngôn ngữ.

## 2. Danh sách test theo hệ thống

| Hệ thống | Test tự động bắt buộc | Kiểm tra thủ công |
| --- | --- | --- |
| Di chuyển | Vận tốc không vượt `maxSpeed`; dash đúng quãng đường và bất tử | Cảm giác, coyote time, input buffer |
| Chiến đấu | Sát thương đúng với Bảng cân bằng; bất tử sau khi trúng; Vỏ khoáng không giảm dưới 1 | Hitstop, rung, đọc được đòn báo trước |
| Tiến hóa | `CanEquip` từ chối trait khác kỷ; trừ DNA đúng; di sản gen giữ 25% | Sprite ghép đúng lớp, hitbox không đổi |
| Sinh khối | Đủ 30 điểm thì +1 máu; không vượt trần vùng | Thanh hiển thị đúng khi đạt trần |
| Chết và vỏ gen | Chết rơi vỏ gen đúng số DNA; chết lần hai mất vỏ cũ | Vỏ gen không rơi vào chỗ không tới được (gai, vực) |
| Save | Lưu rồi đọc lại cho kết quả giống hệt; file hỏng thì dùng bản dự phòng; chuyển đổi phiên bản save cũ | Tắt game giữa lúc lưu |
| Phòng và cửa | Mọi cửa nối đúng phòng; mọi `AbilityGate` trỏ đến năng lực có thật; mọi phòng đến được khi có đủ năng lực | Kẹt trong tường, rơi ra ngoài bản đồ |
| Tiến trình | Không có trạng thái kẹt (soft-lock): từ mọi ổ gen đều đi tiếp được với năng lực đang có | Thử đi sai thứ tự cố ý |
| Localization | Không còn chuỗi viết cứng; mọi key có bản vi và en | Chữ tiếng Việt không tràn khung, đủ dấu |
| Hiệu năng | — | 60 fps trên Steam Deck ở phòng đông nhất; qua phòng dưới 0,5 giây |

## 3. Playtest

Mỗi lần 3–5 người chưa từng chơi bản trước. Người làm chỉ quan sát, không hướng dẫn, không giải thích.

**Quy trình**

1. Quay màn hình và tay cầm (nếu được phép). Nhờ người chơi nói to suy nghĩ của mình.
2. Chơi 20–40 phút, người làm ghi mốc thời gian mỗi lần người chơi bị kẹt quá 1 phút, chết, hoặc nói "à" / "gì vậy".
3. Hỏi 5 câu sau khi chơi (bên dưới).
4. Gộp ghi chú và log của game, nhờ AI tổng hợp thành danh sách vấn đề xếp theo số người gặp.

**5 câu hỏi sau khi chơi**

1. Bạn có muốn chơi tiếp không? (thang 1–5)
2. Khoảnh khắc nào bạn thích nhất?
3. Chỗ nào bạn thấy khó chịu hoặc bị lạc?
4. Bạn nghĩ ổ gen là gì?
5. Nếu kể cho bạn bè về game này, bạn sẽ nói gì?

**Chỉ số game tự ghi (log)**

| Chỉ số | Dùng để |
| --- | --- |
| Thời gian mỗi phòng | Tìm chỗ bị lạc |
| Vị trí và nguyên nhân mỗi lần chết | Tìm đỉnh độ khó bất thường |
| Số lần thử mỗi boss | So với mục tiêu 3–8 lần thử |
| Sinh khối khi đến boss | Kiểm tra người chơi có bị thiếu máu không |
| Thời gian mở menu bản đồ | Người chơi hay mở bản đồ = có thể đang lạc |

**Cửa kiểm tra đạt khi:** ít nhất 4/5 người trả lời câu 1 từ 4 trở lên, và không ai bị kẹt quá 5 phút ở cùng một chỗ.

## 4. Mức độ lỗi và tiêu chí phát hành

| Mức | Định nghĩa | Ví dụ | Xử lý |
| --- | --- | --- | --- |
| S1 Nghiêm trọng | Mất save, crash, kẹt tiến trình viễn vĩnh | Rơi ra ngoài bản đồ mà không hồi sinh | Sửa ngay, chặn mọi bản build |
| S2 Nặng | Tính năng chính hỏng, có cách vòng | Boss không sang pha 2 | Sửa trong vòng 2 tuần hiện tại |
| S3 Vừa | Sai nhưng chơi được | Sprite nháy sai frame, âm thanh không khớp | Xếp vào backlog |
| S4 Nhẹ | Thẩm mỹ, chữ | Lỗi chính tả, căn lề lệch 1 px | Gom sửa trước phát hành |

**Mẫu báo lỗi (GitHub Issue)**

```
Tiêu đề: [S2] Hurdia không sang pha 2 khi máu dưới 50%
Bản build: nightly 2027-03-14 (commit abc123)
Phòng: Room_V1_06
Các bước tái hiện:
  1. ...
  2. ...
Kết quả mong đợi:
Kết quả thực tế:
Tần suất: 3/3 lần thử
Đính kèm: video, file log, file save
```

Khi giao lỗi cho AI sửa, kèm nguyên issue và yêu cầu viết test tái hiện trước (CLAUDE.md, nguyên tắc 4).

**Tiêu chí phát hành**

- [ ] Không còn lỗi S1 và S2
- [ ] Dưới 20 lỗi S3 đã biết, không cái nào gặp trên đường chính
- [ ] Chơi hết game từ đầu đến cuối 3 lần không crash, trên Windows và Steam Deck
- [ ] Save từ bản beta mở được ở bản phát hành
- [ ] Khai báo nội dung dùng AI trên trang Steam đã điền đầy đủ
