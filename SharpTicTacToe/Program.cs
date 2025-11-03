namespace SharpTicTacToe;

class Program {
    public static GameBase? CurrentGame { get; set; }

    static void Main(string[] args) {
        InitializeGame();
    }

    static void InitializeGame() {
        Console.Clear();
        Console.WriteLine("TicTacToe - Console edition v1.0");
        Console.WriteLine("Player one, please type X or O to make your choice.");
        Moves playerOneSelection = GetPlayerOneSelection();
        CurrentGame = new(playerOneSelection);
        do {
            CurrentGame.DrawBoard();
            Console.WriteLine($"Player {CurrentGame.GetCurrentPlayerString()}, your move: ");
            WaitForMoveInput();
            if (CurrentGame.CheckForWin()) {
                Console.WriteLine("Game has ended! Press enter to play again, or close this window to exit.");
                Console.ReadLine();
                InitializeGame();
        }
        } while (!CurrentGame.HasGameEnded());
    }

    static Moves GetPlayerOneSelection() {
        string entry = Console.ReadLine();
        switch (entry.ToUpper()[0]) {
            case 'X':
                return Moves.X;
            case 'O':
                return Moves.O;
            default:
                Console.WriteLine("You have made an inappropriate selection. Please try again!");
                Task.Delay(2000).Wait();
                return GetPlayerOneSelection();
        }
    }

    static void WaitForMoveInput() {
        string entry = Console.ReadLine(); // Waits for AlphaNumeric input, example "A3".
        if (entry == null || entry.Length != 2) {
            Console.WriteLine("entry must be two digits, A letter followed by a number. I.E. A3");
            Task.Delay(2000).Wait();
            return;
        }
        if(entry.ToUpper()[0] >= 'A' ||
           entry.ToUpper()[0] <= 'C' ||
           entry[1] >= '1' ||
           entry[1] <= '3') {
            CurrentGame.PlayMove(entry.ToUpper()[0] - 65, entry.ToUpper()[1] - 49);
            return;
        }
        Console.WriteLine($"Position {entry} does not exist! Please try again.");
        Task.Delay(2000).Wait();
    }
}

public enum Moves {
    None,
    X,
    O
}

public class GameMove {
    public Moves Move;
    public int Row;
    public int Column;
    public int PlayerId;

    public GameMove(int row, int column) {
        Row = row;
        Column = column;
    }
}

class GameBase {
    private Moves _playerOneMove;
    private int _currentPlayer;
    private List<GameMove> _boardData;
    private bool _gameEnded = false;

    public GameBase(Moves playerOneSelection) {
        _boardData = [];
        _playerOneMove = playerOneSelection;
        _currentPlayer = 1;
        for (int row = 0; row < 3; row++) {
            for (int col = 0; col < 3; col++) {
                _boardData.Add(new GameMove(row, col));
            }
        }
    }

    public void DrawBoard() {
        Console.Clear();
        Console.WriteLine("      1   2   3");
        Console.WriteLine();
        for (int row = 0; row < 3; row++) {
            Console.Write($"{(char)(row + 65)} -  ");
            for (int col = 0; col < 3; col++) {
                Console.Write(" ");
                GameMove curMove = GetMoveAtPosition(row, col);
                switch (curMove.Move) {
                    case Moves.None:
                        Console.Write(" ");
                        break;
                    case Moves.X:
                        Console.Write("X");
                        break;
                    case Moves.O:
                        Console.Write("O");
                        break;
                }
                if(col != 2)
                    Console.Write(" |");
            }
            if(row != 2)
                Console.WriteLine("\r\n    _____________\r\n");
        }
        Console.WriteLine();
        Console.WriteLine();
    }

    public GameMove GetMoveAtPosition(int row, int column) {
        return _boardData.Where(x => x.Row == row && x.Column == column).First();
    }

    public void PlayMove(int row, int column) {
        GameMove currentMove = GetMoveAtPosition(row, column);
        if (currentMove.Move != Moves.None) {
            Console.WriteLine("This move is already taken! Please make another selection.");
            Task.Delay(2000).Wait();
            return;
        }
        currentMove.PlayerId = _currentPlayer;
        currentMove.Move = GetMoveToPlay();
        if (_currentPlayer == 1) {
            _currentPlayer = 2;
        } else {
            _currentPlayer = 1;
        }
    }

    public bool CheckForWin() {
        bool wonGame = false;
        DrawBoard();
        for (int i = 1; i < 3; i++) {
            List<GameMove> moves = _boardData.Where(x => x.Move == (Moves)i).ToList();
            string winningPlayerNum = i == 1 ? "One" : "Two";
            if (moves.Count > 0) {
                for (int j = 0; j < 3; j++) {
                    if (moves.Count(x => x.Row == j) == 3) {
                        Console.WriteLine($"Player {winningPlayerNum} wins with row {(char)(j + 65)}!");
                        wonGame = true;
                    }
                }
                for (int j = 0; j < 3; j++) {
                    if (moves.Count(x => x.Column == j) == 3) {
                        Console.WriteLine($"Player {winningPlayerNum} wins with column {j + 1}!");
                        wonGame = true;
                    }
                }
                if (GetMoveAtPosition(0, 0).Move == (Moves)i && GetMoveAtPosition(1, 1).Move == (Moves)i && GetMoveAtPosition(2, 2).Move == (Moves)i) {
                    Console.WriteLine($"Player {winningPlayerNum} wins with left diagonal!");
                    wonGame = true;
                }
                if (GetMoveAtPosition(2, 0).Move == (Moves)i && GetMoveAtPosition(1, 1).Move == (Moves)i && GetMoveAtPosition(0, 2).Move == (Moves)i) {
                    Console.WriteLine($"Player {winningPlayerNum} wins with right diagonal!");
                    wonGame = true;
                }
            }
        }
        if(!wonGame) {
            if(!_boardData.Any(x => x.Move == Moves.None)) {
                Console.WriteLine("No moves left! It's a draw!");
                wonGame = true;
            }
        }
        if (wonGame) {
            _gameEnded = true;
            return true;
        }
        return false;
    }

    public bool HasGameEnded() => _gameEnded;

    public string GetCurrentPlayerString() => _currentPlayer == 1 ? "One" : "Two";

    public Moves GetMoveToPlay() {
        if (_playerOneMove == Moves.X) {
            if (_currentPlayer == 1) {
                return Moves.X;
            } else return Moves.O;
        } else {
            if (_currentPlayer == 1) {
                return Moves.O;
            } else return Moves.X;
        }
    }
}