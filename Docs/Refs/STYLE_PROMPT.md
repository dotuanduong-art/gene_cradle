# STYLE_PROMPT — dán nguyên văn đầu mọi prompt môi trường

Theo DECISIONS D50. Prompt tiếng Anh, không nêu tên game, studio hay họa sĩ (TDD §11.2 quy tắc 6).

## Khối STYLE (nguyên văn)

```
2D side-view pixel art game screenshot, 640x360, 16x16 tile grid, crisp hard-edged pixels, no anti-aliasing, no blur,
no smooth gradients (colour changes in hard bands), dithering only in the far background and light rays. Five depth layers:
near-black foreground silhouettes; a high-contrast gameplay layer whose walkable top edges have a 1-pixel bright line;
a decoration layer with lower contrast; a mid background tinted toward the water colour; a far background in 2-3 colours.
Creatures have a 1-pixel outline in a darker shade of their own colour, never pure black. Light from above through the water.
Tone: beautiful but quietly unsettling, a natural history illustration lit slightly wrong.
Avoid: text, UI, logos, humans, modern fish, corals, seaweed, anything glossy or 3D-rendered.
```

## Palette theo vùng (thêm cuối prompt)

Lấy từ Art Bible §3. Vùng chưa có palette thì tả bằng chữ theo LDD_Ch1 §9.

| Vùng | Dòng thêm cuối prompt |
| --- | --- |
| V1 Thềm Nông | `Palette (dark to light): #0B2A3A #12445A #1D6B7D #2F9A9A #5CC7B8 #A8E6CF #D9B36C #F2E6B1. Danger accents #D9434B. Collectibles #F5D547.` |
| V2 Rạn Archaeocyath | `No fixed palette: earthy orange and pale violet reef, dappled light that darkens toward the bottom.` |
| V3 Đồng Bằng Thảm Vi Khuẩn | `No fixed palette: grey-green and mud brown, murky water, short visibility.` |
| V4 Phế Tích Ngũ Giác | `Palette: void #06080C, jade glow #3EF0C8 in carved lines only; cold even light with no visible source.` |
| V5 Vực Thiếu Oxy | `Palette (dark to light): #05090F #0A1622 #10233A #1A2F4A #2A3D5C #4A3A52 #6E3B4E #9C4A55.` |

Màu chức năng (mọi vùng): nhân vật #F2A07B / #FFE3C7, nguy hiểm #D9434B, thu thập #F5D547, tương tác #8FE3FF, Elder Thing #3EF0C8 / #06080C.
