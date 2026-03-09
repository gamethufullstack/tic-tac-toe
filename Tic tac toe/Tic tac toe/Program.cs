new TicTacToeGame().Run();

public class TicTacToeGame
{
    Board _board = new Board();
    BoardRerender _rerender = new BoardRerender();
    Player playerX = new Player(Cell.X);
    Player playerO = new Player(Cell.O);

    public void Run()
    {
        Player currentPlayer = playerX;
        while (true)
        {
            Console.Clear();
            _rerender.Render(_board);
            _rerender.Message($"It is {currentPlayer.Symbol}'s turn");

            int move = currentPlayer.GetMove();

            int row = (move - 1) / 3;
            int col = (move - 1) % 3;

            if(!_board.IsEmpty(row, col))
            {
                Console.WriteLine("Square already taken!");
                Console.ReadKey();
                continue;
            }

            _board.FillCell(row, col, currentPlayer.Symbol);

            if (_board.IsWin(currentPlayer.Symbol))
            {
                Console.Clear();
                _rerender.Render(_board);
                _rerender.Message($"It is {currentPlayer.Symbol}'s turn");
                Console.WriteLine($"Player {currentPlayer.Symbol} wins!");

                if (PlayAgain())
                {
                    ResetGame();
                    continue;
                }
                break;
            }

            if (_board.IsFull())
            {
                Console.Clear();
                _rerender.Render(_board);
                _rerender.Message("Draw!");
                if (PlayAgain())
                {
                    ResetGame();
                    continue;
                }
                break;
            }

            currentPlayer = currentPlayer == playerX ? playerO : playerX;
        }
    }

    private bool PlayAgain()
    {
        while (true)
        {
            Console.WriteLine("Do you want to play again (Y/n)? ");
            string choice = Console.ReadLine().Trim().ToLower();
            if (choice == "y") return true;
            else if (choice == "n") return false;
            else Console.WriteLine("Invalid choice.Try again!");
        }
    }

    private void ResetGame() => _board = new Board(); 
}

public class Player
{
    public Cell Symbol { get; }
    public Player(Cell symbol) => Symbol = symbol;
    public int GetMove()
    {
        while (true)
        {
            Console.Write("What square do you want to play in? ");
            int move = Convert.ToInt32(Console.ReadLine());
            if (move >= 1 && move <= 9)
                return move;
            Console.WriteLine("Invalid input.Try again!");
        }
    }
}

public class BoardRerender
{
    public void Render(Board board)
    {
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                Cell cell = board.ContentsOf(row, col);

                char symbol = cell switch
                {
                    Cell.X => 'X',
                    Cell.O => 'O',
                    _ => ' '
                };
                Console.Write($" {symbol} ");

                if (col < 2)
                    Console.Write("|");
            }
            Console.WriteLine();
            if (row < 2)
                Console.WriteLine("---+---+---");
        }
        Console.WriteLine();
    }
    public void Message(string message)
    {
        Console.WriteLine(message);
        Console.WriteLine();
    }
}

public class Board
{
    private Cell[,] _cells = new Cell[3, 3];
    public Cell ContentsOf(int row, int column) => _cells[row, column];
    public void FillCell(int row, int column, Cell value) => _cells[row, column] = value;
    public bool IsEmpty(int row, int column) => _cells[row, column] == Cell.Empty;
    public bool IsFull()
    {
        for(int row = 0; row < 3; row++)
            for(int column = 0; column < 3; column++)
                if (_cells[row, column] == Cell.Empty)
                    return false;
        return true;
    }
    public bool IsWin(Cell symbol)
    {
        for(int i = 0; i < 3; i++)
        {
            if (_cells[i, 0] == symbol && _cells[i, 1] == symbol && _cells[i, 2] == symbol) return true;
            if (_cells[0,i] == symbol && _cells[1,i] == symbol && _cells[2,i] == symbol) return true;
        }
        if (_cells[0, 0] == symbol && _cells[1, 1] == symbol && _cells[2, 2] == symbol) return true;
        if (_cells[0, 2] == symbol && _cells[1, 1] == symbol && _cells[2, 0] == symbol) return true;

        return false;
    }
}

public enum Cell { Empty, X, O }