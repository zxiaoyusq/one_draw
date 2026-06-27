# CONFIG-SCHEMA Verification

Date: 2026-06-27

## Checks

- `python -m py_compile tools/config_workbook.py`: PASS
- `python tools/config_workbook.py write-field-doc config/excel/one_draw_config_fields.csv`: PASS
- `python tools/config_workbook.py export-json config/excel/one_draw_config.xlsx game/Assets/_Game/Resources/Config/one_draw_config.json`: PASS
- `python tools/config_workbook.py create-template artifacts/evals/CONFIG-SCHEMA/template-with-fielddoc.xlsx`: PASS

## Workbook State

- Generated template includes `FieldDoc`.
- Existing `config/excel/one_draw_config.xlsx` was locked by Excel/another process, so this run did not write the `FieldDoc` sheet into the tracked workbook.
- Runtime JSON did not change after export.

## Follow-Up Command

After closing Excel, run:

```powershell
python tools\config_workbook.py update-field-doc config\excel\one_draw_config.xlsx
```
