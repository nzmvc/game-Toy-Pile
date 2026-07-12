# aos.py - AI Native Game Studio OS (AOS) Orkestrasyon Yardımcı CLI Aracı
# Kullanım:
#   python aos.py status
#   python aos.py start T-101
#   python aos.py complete T-101
#   python aos.py verify

import sys
import os
import re

BACKLOG_PATH = "docs/14-BACKLOG.md"

def read_backlog():
    if not os.path.exists(BACKLOG_PATH):
        print(f"Error: {BACKLOG_PATH} not found.")
        sys.exit(1)
    with open(BACKLOG_PATH, "r", encoding="utf-8") as f:
        return f.read()

def write_backlog(content):
    with open(BACKLOG_PATH, "w", encoding="utf-8") as f:
        f.write(content)

def show_status():
    content = read_backlog()
    print("\n======================= AOS ORKESTRASYON PANELİ =======================")
    
    # Aktif aşamayı tespit etme
    lines = content.split("\n")
    active_phase = "Bilinmiyor"
    for line in lines:
        if "Aşama" in line and "section" not in line and "title" not in line and "gantt" not in line:
            if line.startswith("### "):
                active_phase = line.replace("### ", "").strip()
    
    print(f"Aktif Aşama: {active_phase}\n")
    print(f"{'ID':<8} | {'Görev Açıklaması':<60} | {'Makine':<10} | {'Durum':<15}")
    print("-" * 103)
    
    # Tablo satırlarını eşleştirme
    pattern = re.compile(r'\|\s*\*\*([A-Z0-9\-]+)\*\*\s*\|\s*([^|]+)\s*\|\s*([^|]+)\s*\|\s*([^|]+)\s*\|\s*([^|]+)\s*\|')
    for line in lines:
        match = pattern.search(line)
        if match:
            tid, desc, machine, priority, status = match.groups()
            # Kısa açıklama formatlama
            clean_desc = desc.strip()
            if len(clean_desc) > 57:
                clean_desc = clean_desc[:54] + "..."
            print(f"{tid.strip():<8} | {clean_desc:<60} | {machine.strip():<10} | {status.strip():<15}")
    print("=======================================================================\n")

def update_task(task_id, new_status):
    content = read_backlog()
    lines = content.split("\n")
    updated = False
    
    status_map = {
        "todo": "⬜ TODO",
        "in_progress": "⏳ IN_PROGRESS",
        "done": "✅ DONE"
    }
    
    status_str = status_map.get(new_status.lower(), new_status)
    
    new_lines = []
    for line in lines:
        if f"**{task_id}**" in line:
            parts = line.split("|")
            if len(parts) >= 6:
                parts[-2] = f" {status_str} "
                line = "|".join(parts)
                updated = True
        new_lines.append(line)
        
    if updated:
        write_backlog("\n".join(new_lines))
        print(f"AOS Güncelleme: {task_id} görevi '{status_str}' olarak değiştirildi.")
        # Status panelini tekrar bas
        show_status()
    else:
        print(f"AOS Hata: {task_id} kimlikli görev bulunamadı.")

def verify_code():
    print("\n=== AOS KOD DOĞRULAMA (TODO & FIXME taraması) ===")
    found = False
    for root, dirs, files in os.walk("Assets"):
        for file in files:
            if file.endswith(".cs"):
                path = os.path.join(root, file)
                with open(path, "r", encoding="utf-8", errors="ignore") as f:
                    lines = f.readlines()
                    for idx, line in enumerate(lines):
                        if "TODO" in line or "FIXME" in line:
                            # Relative path format
                            rel_path = os.path.relpath(path, start=os.getcwd())
                            print(f"  [BULUNDU] {rel_path}:{idx+1} -> {line.strip()}")
                            found = True
    if not found:
        print("  Mükemmel: Kodda bekleyen herhangi bir TODO veya FIXME bulunamadı.")
    print("=================================================\n")

if __name__ == "__main__":
    if len(sys.argv) < 2:
        print("Kullanım:")
        print("  python aos.py status")
        print("  python aos.py start <task_id>")
        print("  python aos.py complete <task_id>")
        print("  python aos.py verify")
        sys.exit(0)
        
    cmd = sys.argv[1].lower()
    if cmd == "status":
        show_status()
    elif cmd == "start" and len(sys.argv) >= 3:
        update_task(sys.argv[2], "in_progress")
    elif cmd == "complete" and len(sys.argv) >= 3:
        update_task(sys.argv[2], "done")
    elif cmd == "verify":
        verify_code()
    else:
        print("Geçersiz komut.")
