# ♟️ MonoGame Chess

A 2D desktop chess game built from scratch in **C#** using the **MonoGame** framework. The project focuses on clean object-oriented piece architecture, grid-based board state management, and real-time move validation with check detection. **No code in this project was generated using AI** — every line was written manually from scratch.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-13-239120?style=flat&logo=csharp)
![MonoGame](https://img.shields.io/badge/MonoGame-3.8-E73C00?style=flat)
![Human Written](https://img.shields.io/badge/Code-100%25%20Human--Written-brightgreen?style=flat)

---

## ✨ Features

- **Complete Piece Movement:** Full legal move generation for all standard chess pieces — King, Queen, Rook, Bishop, Knight, and Pawn (including initial two-square pawn advance).
- **Interactive Visual Hints:** Selecting a piece highlights its hitbox and renders translucent target indicators (`ShadowPiece`) on all valid destination squares.
- **Check Validation & Board Simulation:** Every candidate move is evaluated on a simulated future board (`FutureGrid`) to ensure players cannot leave or place their own king in check, enforcing check evasion (blocking, capturing the attacker, or moving the king).
- **Turn-Based Gameplay:** Alternates turns between White and Black while restricting selection to the active player's pieces.
- **Single-Source-of-Truth Board State:** Uses a lightweight `8×8` 2D array (`ChessPiece?[,]`) to manage board occupancy, captures, and attack maps.

---

## 🛠️ Tech Stack

- **Language:** C# (.NET 9.0)
- **Framework:** MonoGame (DesktopGL / Cross-Platform)
- **Asset Pipeline:** MonoGame Content Pipeline (`Content.mgcb`)

---

## 📂 Project Structure

```text
MonoGame-Chess/
├── .config/
│   └── dotnet-tools.json      # Local MonoGame Content Builder (MGCB) tool manifest
└── Chess/
    ├── Content/               # Game textures (board & piece sprites) and Content.mgcb
    ├── Models/
    │   ├── Pieces/            # Piece-specific movement & attack logic (King, Queen, Rook, Bishop, Knight, Pawn)
    │   ├── Board.cs           # 8x8 grid state, attack maps, and check evaluation
    │   ├── ChessPiece.cs      # Base abstract class for all pieces
    │   └── ShadowPiece.cs     # Visual move preview indicators
    ├── Game1.cs               # Main game loop, mouse input handling, and rendering
    └── Program.cs             # Application entry point
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download) or newer

### Installation & Running

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/TeoSazima/MonoGame-Chess.git](https://github.com/TeoSazima/MonoGame-Chess.git)
   cd MonoGame-Chess
   ```

2. **Restore local .NET tools (required for MonoGame Content Pipeline):**
   ```bash
   dotnet tool restore
   ```

3. **Build and run the game:**
   ```bash
   dotnet run --project Chess/Chess.csproj
   ```

---

## 🎮 Controls

| Input | Action |
| :--- | :--- |
| **Left Mouse Click** | Select a piece / Move to a highlighted square |
| **Esc** | Exit the game |

---

## 🗺️ Roadmap

- [x] Board rendering and sprite pipeline setup
- [x] Movement and attack logic for all 6 piece types
- [x] Visual move previews and turn switching
- [x] Check detection and legal move filtering via board simulation
- [ ] Checkmate and stalemate detection
- [ ] Special chess rules (Castling, *En Passant*, Pawn Promotion)
- [ ] UI overlay (turn indicator, captured pieces, and game-over screen)
