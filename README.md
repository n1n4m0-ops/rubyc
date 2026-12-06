# Astral Rift — Unity starter project

Ein kleines, eigenständiges Third-Person-Action-Prototyp-Spiel für Unity 6. Der Prototyp enthält eine spielbare Testarena mit Kamera, Bewegung, Sprint, Sprung, Ausweich-Dash, Hitscan-Waffe, Gegnern und Missions-UI. Die Welt und Bezeichnungen sind eigens für dieses Projekt gedacht.

## Unity-Version

Unity **6000.0 oder neuer**. Es werden keine zusätzlichen Pakete benötigt; die Eingabe verwendet Unitys klassische Input Manager-Belegung.

## Schnellstart

1. Repository klonen und den Ordner `rubyc` in Unity Hub als Projekt öffnen. Falls Unity nach einer Version fragt, Unity 6 verwenden.
2. Nach dem Import im Editor **Starfall → Create Starter Mission** auswählen.
3. Die erzeugte Szene `Assets/Starfall/Scenes/StarterMission.unity` wird geöffnet. Mit **Play** starten.

Der Menüpunkt erstellt die Arena und trägt sie als erste Build-Szene ein. Die Szene lässt sich jederzeit erneut erzeugen.

## Steuerung

- **WASD**: bewegen
- **Maus**: Kamera drehen und zielen
- **Maus links**: schießen
- **Shift**: sprinten
- **Space**: springen
- **Q**: kurzer Ausweich-Dash

## Projektstruktur

- `Assets/Starfall/Scripts/Player`: Bewegung, Kamera, Gesundheit und Waffe
- `Assets/Starfall/Scripts/Combat`: Gegner-KI und Gegnergesundheit
- `Assets/Starfall/Scripts/Mission`: Missionsstatus und HUD
- `Assets/Starfall/Editor`: Editor-Menü zum Erzeugen der spielbaren Testszene
- `Assets/Starfall/Scenes`: Zielordner der generierten Szene
- `Assets/Starfall/Materials`: Materialien der Testarena

## Prototyp-Umfang

Besiege alle drei Gegner, bevor deine Gesundheit auf null sinkt. Die Bewegung setzt auf `CharacterController`; der Dash ist als einfacher Mobility-Move umgesetzt und die Waffe trifft Gegner über einen Raycast aus der Bildschirmmitte. Es ist bewusst ein kleiner, erweiterbarer Startpunkt und noch kein fertiges Spiel.
