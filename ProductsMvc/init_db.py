from pathlib import Path
import sqlite3
root = Path(__file__).resolve().parent
path = root / 'Data' / 'Products.db'
path.parent.mkdir(exist_ok=True)
if path.exists():
    raise SystemExit("Database already exists. No data overwritten.")
with sqlite3.connect(path) as db:
    db.executescript((root / 'Queries/04_Products_Manipulation.sql').read_text())
    print(db.execute('SELECT * FROM tblProducts ORDER BY ProductID').fetchall())
