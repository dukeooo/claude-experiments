using System;

class TicTacToe
{
    static char[] board = new char[9];
    static char currentPlayer = 'X';

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        InitBoard();
        Console.Clear();

        while (true)
        {
            DrawBoard();
            Console.WriteLine($"  Player {currentPlayer}'s turn. Enter position (1-9): ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int pos) || pos < 1 || pos > 9 || board[pos - 1] != ' ')
            {
                Console.WriteLine("  Invalid move. Press Enter to try again.");
                Console.ReadLine();
                Console.Clear();
                continue;
            }

            board[pos - 1] = currentPlayer;

            if (CheckWin(currentPlayer))
            {
                Console.Clear();
                DrawBoard();
                Console.WriteLine($"  Player {currentPlayer} wins!\n");
                break;
            }

            if (IsDraw())
            {
                Console.Clear();
                DrawBoard();
                Console.WriteLine("  It's a draw!\n");
                break;
            }

            currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
            Console.Clear();
        }

        Console.Write("  Play again? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() == "y")
        {
            currentPlayer = 'X';
            InitBoard();
            Console.Clear();
            Main();
        }
    }

    static void InitBoard()
    {
        for (int i = 0; i < 9; i++)
            board[i] = ' ';
    }

    static void DrawBoard()
    {
        Console.WriteLine();
        Console.WriteLine("  TIC TAC TOE");
        Console.WriteLine();
        Console.WriteLine($"   {Cell(6)} | {Cell(7)} | {Cell(8)}     7 | 8 | 9");
        Console.WriteLine("  ---+---+---   ---+---+---");
        Console.WriteLine($"   {Cell(3)} | {Cell(4)} | {Cell(5)}     4 | 5 | 6");
        Console.WriteLine("  ---+---+---   ---+---+---");
        Console.WriteLine($"   {Cell(0)} | {Cell(1)} | {Cell(2)}     1 | 2 | 3");
        Console.WriteLine();
    }

    static string Cell(int i) => board[i] switch
    {
        'X' => "\x1b[34mX\x1b[0m",
        'O' => "\x1b[31mO\x1b[0m",
        _ => " "
    };

    static bool CheckWin(char p)
    {
        int[][] lines = new int[][]
        {
            new[] {0, 1, 2}, new[] {3, 4, 5}, new[] {6, 7, 8},
            new[] {0, 3, 6}, new[] {1, 4, 7}, new[] {2, 5, 8},
            new[] {0, 4, 8}, new[] {2, 4, 6}
        };
        foreach (var line in lines)
            if (board[line[0]] == p && board[line[1]] == p && board[line[2]] == p)
                return true;
        return false;
    }

    static bool IsDraw() => Array.TrueForAll(board, c => c != ' ');
}
