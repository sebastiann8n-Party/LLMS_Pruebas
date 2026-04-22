# Convertir XLSX a PDF (Windows)

Este pequeño proyecto contiene un script para convertir un archivo Excel (.xlsx) a PDF usando la automatización COM de Microsoft Excel en Windows.

Requisitos:

- Windows
- Microsoft Excel instalado
- Python 3

Instrucciones (PowerShell):

```powershell
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
```

Ejemplo de uso:

```powershell
python convert_xlsx_to_pdf.py "X:\\VSSTUDIO\\modelo_galaxia_VIS_colombia.xlsx" -o "X:\\VSSTUDIO\\modelo_galaxia_VIS_colombia.pdf"
```

Nota: el script usa la API COM de Excel, por lo que necesita Excel instalado en la máquina donde se ejecuta.
