# Astral Rift — Unity starter project

Ein eigenständiges Third-Person-Sci-Fi-Actionspiel für Unity 6. Enthält Parkour-Vault, Dash, Third-Person-Kamera mit Aim-Modus/Kollisionsschutz, Hitscan-Waffe mit prozeduralem Schuss-Sound, Gegner mit Sichtfeld und Distanzangriffen, drei Gegnerwellen und ein optionales Relaisziel.

## Unity-Version und Eingabe
Unity 6000.0 oder neuer. Die Spielskripte verwenden den klassischen Unity Input Manager. In **Edit → Project Settings → Player → Other Settings → Active Input Handling** muss **Both** oder **Input Manager (Old)** eingestellt sein.

## Starten
Öffne das Projekt im Unity Editor. Wähle **Starfall → Create Starter Mission** und danach **Play**.

## Steuerung
- WASD: bewegen; Shift: sprinten
- Space: springen oder über ein niedriges Hindernis vaulten
- Q: ausweichen
- Maus: Kamera; rechte Maustaste: zielen
- Linke Maustaste: feuern
- E am blauen Relais: Bonusziel aktivieren

## Windows-Build
1. Im Unity Hub sicherstellen, dass für die installierte Unity-Version das Modul **Windows Build Support (IL2CPP)** (oder verfügbarer Windows Build Support) installiert ist.
2. In Unity **Starfall → Create Starter Mission** aufrufen.
3. **Starfall → Build Windows Executable** wählen.
4. Die Anwendung liegt anschließend unter `Build/Windows/Starfall.exe`. Zum Weitergeben den gesamten Ordner `Build/Windows` zippen; die `.exe` benötigt die danebenliegende `*_Data`-Struktur.

Die Testarena verwendet prozedural erstellte Primitive und Materialien; der Schussklang wird zur Laufzeit synthetisiert. Es sind keine externen Modelle oder Audio-Dateien eingebunden. Für hochwertigere Art-Assets können später lizenzierte Modelle, Texturen und Sounds ergänzt werden.
