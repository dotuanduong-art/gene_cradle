"""Xuất mỗi sheet của Docs/Balance.xlsx thành Docs/Balance/<sheet>.csv (UTF-8, dấu chấm thập phân).

Lấy giá trị đã tính của công thức (giá trị Excel lưu lần cuối), nên phải lưu file bằng Excel
trước khi chạy. Importer trong Unity chỉ đọc các file CSV này.

Chạy từ gốc repo:  python tools/xlsx_to_csv.py
"""
import csv
import sys
from pathlib import Path

import openpyxl

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "Docs" / "Balance.xlsx"
OUT = ROOT / "Docs" / "Balance"


def fmt(v):
    if v is None:
        return ""
    if isinstance(v, bool):
        return "true" if v else "false"
    if isinstance(v, float):
        return str(int(v)) if v.is_integer() else repr(round(v, 9))  # bỏ nhiễu dấu phẩy động (0.6000000000000001)
    return str(v)


def main():
    formulas = openpyxl.load_workbook(SRC, data_only=False)
    values = openpyxl.load_workbook(SRC, data_only=True)
    OUT.mkdir(parents=True, exist_ok=True)
    for old in OUT.glob("*.csv"):  # sheet bị xóa/đổi tên thì CSV cũ không còn sót lại
        if old.name != "RefMap.csv":  # RefMap.csv viết tay, không nằm trong Balance.xlsx (D52)
            old.unlink()

    errors = []
    for ws in values.worksheets:
        fws = formulas[ws.title]
        rows = []
        for row in ws.iter_rows():
            for c in row:
                f = fws[c.coordinate].value
                if isinstance(f, str) and f.startswith("=") and c.value is None:
                    errors.append(f"{ws.title}!{c.coordinate}: công thức chưa có giá trị đã tính ({f})")
            rows.append([fmt(c.value) for c in row])
        while rows and not any(rows[-1]):
            rows.pop()
        with open(OUT / f"{ws.title}.csv", "w", encoding="utf-8", newline="") as fh:
            csv.writer(fh, lineterminator="\n").writerows(rows)
        print(f"{ws.title}.csv: {len(rows)} dòng")

    # Ô công thức trả "" (ví dụ IF(D11=0,"",...)) cũng có value None trong openpyxl; chỉ báo lỗi khi
    # cả sheet không có giá trị đã tính nào, tức file chưa được Excel tính lại.
    by_sheet = {}
    for e in errors:
        by_sheet.setdefault(e.split("!")[0], []).append(e)
    fatal = [s for s, es in by_sheet.items()
             if len(es) == sum(1 for r in formulas[s].iter_rows() for c in r
                               if isinstance(c.value, str) and c.value.startswith("="))]
    if fatal:
        print("LỖI: các sheet chưa có giá trị đã tính, hãy mở và lưu Balance.xlsx bằng Excel:", ", ".join(fatal),
              file=sys.stderr)
        sys.exit(1)


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    main()
