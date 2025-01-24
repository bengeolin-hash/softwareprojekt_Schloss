namespace Schloss;

public enum MainMenuChoice
{
    
    /*
     Diese Enum States halten inne, ob im Hauptmenü der Button 'Neues Spiel' oder 'Spiel laden' innehalten wird.
     Das ist wichtig, um dann beim Umschalten der Scenes in Game1 richtig mit der Json-Datei zu verfahren. 
     */
    
    NEWGAME,
    LOADGAME,
    TECHDEMO,
    NOTCHOSEN,
};