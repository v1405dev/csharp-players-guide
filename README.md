# C# Player's Guide - My Solutions

These are my own solutions to the challenges and boss battles in RB Whitaker's book *The C# Player's Guide* (5th edition). This repository is a personal learning project.

> **Note:** My solutions are not the only correct way to solve these challenges. I recommend buying the book and trying the challenges on your own first: <https://csharpplayersguide.com>

## Requirements

- [.NET SDK](https://dotnet.microsoft.com/download) 11.0 or later (all projects target `net11.0`)

The book itself was written for C# 10 / .NET 6, but the projects in this repository target a newer version. To check your installation:

```bash
dotnet --version
```

## Run

```bash
# 1. Clone the repository
git clone https://github.com/v1405dev/csharp-players-guide.git
cd csharp-players-guide

# 2. Go to a challenge folder and run it
cd Part1-TheBasics/Level03-HelloWorld/HelloWorld
dotnet run
```

To build every project at once, run this from the repository root (it uses `CSharpPlayersGuide.slnx`):

```bash
dotnet build
```

## File Organization

```text
csharp-players-guide/
├── .gitattributes
├── .gitignore
├── CREDITS.md
├── CSharpPlayersGuide.slnx
├── LICENSE
├── README.md
└── Part1-TheBasics/
    ├── Level03-HelloWorld/
    │   ├── ConsolasAndTelim/
    │   ├── HelloWorld/
    │   └── ...
    ├── Level04-Comments/
    │   └── TheThingNamer/
    └── ...
```

More parts will be added as I work through the book.

Each challenge is a separate console project in its own folder, for example:

```text
Part1-TheBasics/
└── Level03-HelloWorld/
    └── HelloWorld/
        ├── HelloWorld.csproj
        └── Program.cs
```

## Notes

- This repository is for learning purposes. The code only uses topics covered in the book up to that point, and I may improve it in the future.
- I wrote the solutions myself while working through the book. I used an AI assistant as a helper for polishing some code comments, writing documentation like this README and `.gitattributes`, and checking the repository setup. I reviewed and edited the results myself.
- If you find a bug or have a suggestion, feel free to open an [issue](https://github.com/v1405dev/csharp-players-guide/issues).

## Credits

These solutions are based on what I learned from RB Whitaker's *The C# Player's Guide*. The book and the challenge ideas belong to the author.

- Book and resources: <https://csharpplayersguide.com>
- For third-party assets (if any) and licenses, see [CREDITS.md](CREDITS.md).

## License

The source code in this repository is licensed under the [MIT License](LICENSE). The text of the book, the challenge descriptions, and the images are not covered by this license and are the property of the author.
