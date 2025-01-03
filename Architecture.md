# Erläuterungen zu unserer Architektur

_Das Ziel einer Software-Architektur ist es, das Projekt übersichtlich und effizeint zu halten.
Dafür erstellen wir eine Ordnerstruktur, die logisch zusammen gehörende Komponenten in eigenen Ordnern zusammenfasst.
Dadurch ist es für uns einfacher nachzuvollziehen wie das Spiel aufgebaut ist und in welchem Ordner wir nach einer bestimmten Datei suchen müssen.
Außerdem minimiert eine gute Architektur die Abhängigkeiten zwischen Dateien._

## Idee
Wir verfolgen einen Ansatz der Komponenten Basierten Architektur (Component-Based Architecture CBA). 
Allerdings mit kleinen Änderungen.
Dafür trennen wir nach Komponenten des Spiels:
**core**: hier sind Entitäten zb Enemy oder Player, aber auch Komponenten wie Weapon und Potion, die bestimmte Funktionen implementieren wie beispielswiese Weapon.
Im normalen CAD ist es so, das Entitäten eigentlich keine eigenen Funktionen haben sondern nur Komponten haben (bei Player zb Weapon, Cast, Potion...).
Deshalb gibt es beim normalen CAD zB eine einheitliche Draw Methode. 
Das machen wir erstmal anders, um nicht zu viel alten Code zu ändern. 
Im core stehen bei uns alle Einheiten, die quasi eigenständig verwendet werden.
data: alle Dateien zur Verwaltung von Daten und Dateien, die Daten speichern
scenes: Hier finden wir die Scenen, die wärend des Spiels die Entitäten usw verwalten.
system: hier finden wir Dateien, die Interaktionen zwischen Komponenten verarbeiten und organisieren 
enums: evtl ist es sinnvoller die Types in die Order der jeweiligen Entitäten/szene zu machen.
Rätzel: kann nicht genua sagen, wo diese dateien ab Besten rein passen würden

## Umsetzung
Wir haben folgende Ordner mit ihren jeweiligen Dateien:\
_füge ich später noch hinzu_