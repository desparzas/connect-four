namespace ConnectFour;

public class GameState
{
    public enum WinState
    {
        No_Winner = 0,
        Player1_Wins = 1,
        Player2_Wins = 2,
        Tie = 3
    }

    public byte[,] Board { get; private set; } = new byte[7, 6];

    public byte PlayerTurn { get; private set; } = 1;

    public int CurrentTurn { get; private set; } = 0;

    public void ResetBoard()
    {
        Board = new byte[7, 6];
        PlayerTurn = 1;
        CurrentTurn = 0;
    }

    public byte PlayPiece(byte column)
    {
        if (column > 6)
        {
            throw new ArgumentException("Column must be between 0 and 6");
        }

        for (byte i = 0; i < 6; i++)
        {
            if (Board[column, i] == 0)
            {
                Board[column, i] = PlayerTurn;
                CurrentTurn++;
                PlayerTurn = PlayerTurn == 1 ? (byte)2 : (byte)1;
                return i;
            }
        }

        throw new ArgumentException("Column is full");
    }

    public WinState CheckForWin()
    {
        // Check for horizontal wins
        for (byte row = 0; row < 6; row++)
        {
            for (byte col = 0; col < 4; col++)
            {
                if (Board[col, row] != 0 &&
                    Board[col, row] == Board[col + 1, row] &&
                    Board[col, row] == Board[col + 2, row] &&
                    Board[col, row] == Board[col + 3, row])
                {
                    return Board[col, row] == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                }
            }
        }

        // Check for vertical wins
        for (byte col = 0; col < 7; col++)
        {
            for (byte row = 0; row < 3; row++)
            {
                if (Board[col, row] != 0 &&
                    Board[col, row] == Board[col, row + 1] &&
                    Board[col, row] == Board[col, row + 2] &&
                    Board[col, row] == Board[col, row + 3])
                {
                    return Board[col, row] == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                }
            }
        }

        // Check for diagonal wins (down-right)
        for (byte col = 0; col < 4; col++)
        {
            for (byte row = 0; row < 3; row++)
            {
                if (Board[col, row] != 0 &&
                    Board[col, row] == Board[col + 1, row + 1] &&
                    Board[col, row] == Board[col + 2, row + 2] &&
                    Board[col, row] == Board[col + 3, row + 3])
                {
                    return Board[col, row] == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                }
            }
        }

        // Check for diagonal wins (up-right)
        for (byte col = 0; col < 4; col++)
        {
            for (byte row = 3; row < 6; row++)
            {
                if (Board[col, row] != 0 &&
                    Board[col, row] == Board[col + 1, row - 1] &&
                    Board[col, row] == Board[col + 2, row - 2] &&
                    Board[col, row] == Board[col + 3, row - 3])
                {
                    return Board[col, row] == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                }
            }
        }

        // Check for tie
        if (CurrentTurn >= 42)
        {
            return WinState.Tie;
        }

        return WinState.No_Winner;
    }
}
