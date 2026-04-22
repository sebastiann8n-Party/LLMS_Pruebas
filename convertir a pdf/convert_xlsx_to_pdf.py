#!/usr/bin/env python3
"""Convierte un archivo .xlsx a .pdf usando la automatización COM de Excel (Windows).

Requisitos:
- Windows
- Microsoft Excel instalado
- pywin32 (pip install pywin32)

Uso:
  python convert_xlsx_to_pdf.py INPUT_XLSX [--output OUTPUT_PDF]
"""
import argparse
import os
import sys


def convert(input_path: str, output_path: str | None = None) -> int:
    if os.name != "nt":
        print("Error: este script solo funciona en Windows con MS Excel instalado.")
        return 2

    if not os.path.exists(input_path):
        print(f"Error: archivo no encontrado: {input_path}")
        return 3

    if output_path is None:
        base, _ = os.path.splitext(input_path)
        output_path = base + ".pdf"

    try:
        import win32com.client as win32
    except Exception as e:
        print("Error: falta la dependencia 'pywin32'. Instálala con: pip install pywin32")
        print(e)
        return 4

    excel = None
    wb = None
    try:
        excel = win32.DispatchEx("Excel.Application")
        excel.Visible = False
        excel.DisplayAlerts = False

        abs_input = os.path.abspath(input_path)
        abs_output = os.path.abspath(output_path)

        wb = excel.Workbooks.Open(abs_input)
        # 0 => xlTypePDF
        wb.ExportAsFixedFormat(0, abs_output)
        print(f"PDF generado: {abs_output}")
        return 0
    except Exception as e:
        print("Error al convertir el archivo:", e)
        return 5
    finally:
        try:
            if wb is not None:
                wb.Close(False)
        except Exception:
            pass
        try:
            if excel is not None:
                excel.Quit()
        except Exception:
            pass


def main() -> None:
    parser = argparse.ArgumentParser(description="Convertir XLSX a PDF usando Excel COM (Windows)")
    parser.add_argument("input", help="Ruta al archivo .xlsx")
    parser.add_argument("--output", "-o", help="Ruta de salida .pdf (opcional)")
    args = parser.parse_args()

    rc = convert(args.input, args.output)
    sys.exit(rc)


if __name__ == "__main__":
    main()
