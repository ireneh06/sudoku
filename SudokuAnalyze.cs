
namespace Sudoku
{
    static partial class Sudoku
    {
        static int[] Anaylze(int[,] field)
        {
            int[,] PossibleMoves = new int[81, 10];
            int[] bestPos = new int[3];
            int tmpval = 0;
            bestPos[0] = 0; // Index
            bestPos[1] = int.MaxValue;
            bestPos[2] = 0;

            for (int i = 0; i < 81; i++)
            {
                if (field[i / 9, i % 9] == 0)
                {
                    for (int val = 1; val <= 9; val++) //val = 1 statt 0
                    {
                        if (CheckMove((i % 9), (i / 9), val, field))
                        {
                            PossibleMoves[i, val] = 1;
                            PossibleMoves[i, 0]++;
                            tmpval = val;
                        }
                    }
                }
                if (PossibleMoves[i, 0] > 0 && PossibleMoves[i, 0] < bestPos[1])
                {
                    bestPos[2] = tmpval;
                    bestPos[1] = PossibleMoves[i, 0];
                    bestPos[0] = i;

                }
            }
            return bestPos;
        }
    }
}
