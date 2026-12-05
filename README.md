# Proceduralne generowanie świata w Unity

Warsztat z programowania gier komputerowych 2026/27. Jeden chunk terenu 16×64×16, który generuje się z szumu, i trzy krótkie zadania (po 5 min).

## Wersja i uruchomienie

- Unity **6000.3.28f1** (URP), bez dodatkowych paczek ani assetów.
- Unity Hub → Add → Add project from disk → wskaż folder repozytorium.
- Otwórz scenę z `Assets/Scenes/` i wciśnij Play. Scena jest gotowa (kamera, menu i świat są już podpięte).
- Sterowanie: lewy przycisk myszy obraca kamerę, kółko zmienia zoom.

## Co gdzie jest

`Assets/Workshop/Scripts/`

| Plik | Opis |
|---|---|
| `TerrainNoise.cs` | **Zadanie 1**: wysokość terenu (szum fBm) |
| `OreGenerator.cs` | **Zadanie 2**: rudy (szum 3D + głębokość) |
| `ViewFilter.cs` | **Zadanie 3**: filtr podglądu (rudy, przekrój) |
| `ChunkGenerator.cs` | składa chunk: bedrock, kamień, ziemia, trawa, drzewa |
| `ChunkMesher.cs` | zamienia bloki na siatkę (face culling) |
| `WorldView.cs` | trzyma chunk, siatkę i materiał |
| `WorkshopMenu.cs`, `OrbitCamera.cs`, `Block.cs` | menu, kamera, typy bloków |

`Assets/Workshop/Shaders/` zawiera shader z kolorami wierzchołków i obwódką. `Solutions/` zawiera rozwiązania zadań (pliki `.cs.txt`, nie kompilują się).

## Zadania

Po każdym zadaniu uruchom grę i sprawdź efekt w menu.

1. **Teren (`TerrainNoise.cs`, `HeightAt`)**: zamień jedną warstwę szumu na sumę kilku oktaw (każda ma 2× większą częstotliwość i 2× mniejszą amplitudę). Efekt: teren dostaje detale, a `-` i `+` przy oktawach zaczynają działać.
2. **Rudy (`OreGenerator.cs`, `PickOre`)**: dla złota, żelaza i węgla sprawdź pasmo głębokości i próg szumu 3D. Efekt: w kamieniu widać żyły, a złoto leży najgłębiej.
3. **Podgląd (`ViewFilter.cs`, `IsVisible`)**: obsłuż tryby `OresOnly` i `Slice` (`x < Size / 2`). Efekt: przyciski „Rudy" i „Przekrój" działają.