# Toy Pile

Tap-triple-match + **shockwave cascade** twist'i. 3D fizik kutusuna yığılmış objelerden
aynı türden 3'ünü bulup toplayarak kutuyu boşaltma; her pop fizik impulse'la yığını sarsar.

Bu repo **GameFactory** fabrikasının ürettiği bir oyun projesidir — süreç, ajan
mimarisi ve karar hafızası burada değil, `GameFactory` reposunda yaşar.

## Hat durumu

Güncel durum ve makine × doküman eşlemesi: [docs/00-DEVFLOW.md](docs/00-DEVFLOW.md)
Fabrika tarafındaki kayıt: `GameFactory/games/toy-pile/README.md`

## Kurulum

1. Unity Hub ile aç (LTS sürümü; proje ayarları için `ProjectSettings/`).
2. Açılış sahnesi: `Assets/Boot.unity` (Boot → Main akışı).
3. Geliştirme kuralları için [CLAUDE.md](CLAUDE.md) / [AGENTS.md](AGENTS.md)'yi oku.

## Doküman seti

`docs/00`–`docs/15` — GameFactory `templates/game-docs/` standardına uygun,
makine (M0–M8) numaralandırmasıyla. İndeks: [docs/00-DEVFLOW.md](docs/00-DEVFLOW.md)

## İş listesi

Görev bazlı takip: [docs/14-BACKLOG.md](docs/14-BACKLOG.md) (+ `aos.py` CLI —
bkz. CLAUDE.md "Yerel araçlar")
