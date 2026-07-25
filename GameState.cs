namespace ConnectFour;

public class GameState
{
    public enum WinState
    {
        NoWinner,
        Player1_Wins,
        Player2_Wins,
        Tie
    }

    // 0 = empty, 1 = Player 1 (Red), 2 = Player 2 (Yellow)
    public int[] TheBoard { get; private set; } = new int[42];
    public int CurrentTurn { get; private set; } = 1;
    public int Player1Wins { get; private set; } = 0;
    public int Player2Wins { get; private set; } = 0;

    public void ResetBoard()
    {
        TheBoard = new int[42];
        CurrentTurn = 1;
    }

    public int PlayPiece(byte column)
    {
        // Find the lowest empty row in the selected column (0-6)
        for (int row = 5; row >= 0; row--)
        {
            int index = row * 7 + column;
            if (TheBoard[index] == 0)
            {
                TheBoard[index] = CurrentTurn;
                int landingIndex = index;

                // Check if this move results in a win
                WinState result = CheckForWin();
                if (result == WinState.Player1_Wins)
                {
                    Player1Wins++;
                }
                else if (result == WinState.Player2_Wins)
                {
                    Player2Wins++;
                }
                else
                {
                    // Switch turns if no win
                    CurrentTurn = (CurrentTurn == 1) ? 2 : 1;
                }

                return landingIndex;
            }
        }
        return -1; // Column is full
    }

    public WinState CheckForWin()
    {
        // Horizontal, Vertical, and Diagonal directions
        int[,] directions = new int[,]
        {
            { 0, 1 },  // Horizontal
            { 1, 0 },  // Vertical
            { 1, 1 },  // Diagonal Down-Right
            { 1, -1 }  // Diagonal Up-Right
        };

        for (int row = 0; row < 6; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                int player = TheBoard[row * 7 + col];
                if (player == 0) continue;

                for (int d = 0; d < 4; d++)
                {
                    int dr = directions[d, 0];
                    int dc = directions[d, 1];

                    if (row + 3 * dr < 6 && row + 3 * dr >= 0 &&
                        col + 3 * dc < 7 && col + 3 * dc >= 0)
                    {
                        if (TheBoard[(row + 1 * dr) * 7 + (col + 1 * dc)] == player &&
                            TheBoard[(row + 2 * dr) * 7 + (col + 2 * dc)] == player &&
                            TheBoard[(row + 3 * dr) * 7 + (col + 3 * dc)] == player)
                        {
                            return player == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                        }
                    }
                }
            }
        }

        // Check for tie (board full)
        bool isFull = true;
        foreach (var val in TheBoard)
        {
            if (val == 0) { isFull = false; break; }
        }

        return isFull ? WinState.Tie : WinState.NoWinner;
    }
} 