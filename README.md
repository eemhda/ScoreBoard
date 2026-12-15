# ScoreBoard

Ett litet exempel i C# för kursen GIK299 Objektorienterad programmering. Klassen `ScoreBoard` håller spelare och poäng i två arrayer och kan hitta, sortera och räkna ut medianen utan LINQ.

Exemplet visar:

- en klass med två privata arrayer som hör ihop via samma index
- högsta och lägsta värde när flera delar på samma värde
- sortering av en indexarray (bubbelsortering), så att originalarrayerna inte ändras
- median för både jämnt och udda antal värden, med `Array.Copy` och `Array.Sort` på en kopia

## Filer

- `ScoreDemo/ScoreBoard.cs` – klassen med metoderna `PrintAll()`, `PrintHighest()`, `PrintLowest()`, `PrintSortedDescending()` och `GetMedian()`
- `ScoreDemo/Program.cs` – `Main`, som skapar två objekt och anropar metoderna

## Köra

Öppna `ScoreDemo/ScoreDemo.csproj` i Visual Studio eller Rider, eller kör från terminalen:

```
cd ScoreDemo
dotnet run
```

## Prova själv

- Lägg till en metod som skriver ut topplistan i stigande ordning.
- Vad händer om arrayerna är tomma? Hur kan klassen skydda sig mot det?
