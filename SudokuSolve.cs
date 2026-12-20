using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Sudoku
{
    public partial class Sudoku
    {
        public static List<int[,]> solutions = new List<int[,]>();
        public static int[,] Solve(int wert, int px, int py, int[,] field, ref int counter, ref int solved, int mode) //?
        {
            if (mode == 1 && solved >= 1) return null;
            if (mode == 2 && solved >= 2) return null;
            int[,] workerField = new int[9, 9];
            int bestVal = 1;
            bool chkSkip = false;
            Array.Copy(field, workerField, field.Length);
            workerField[px, py] = wert;

            for (int x = 0; x < 9; x++)
            {
                for (int y = 0; y < 9; y++)
                {
                    if (y == 0 && x == 0)
                    {
                        int[] BestPos = Anaylze(workerField); //Sudoko.Analyze
                        
                        y = (BestPos[0] % 9); //Klammern
                        x = (BestPos[0] / 9);
                        if (BestPos[1] == 1)
                        {
                            bestVal = BestPos[2];
                            chkSkip = true;
                        }
                    }
                    if (workerField[x, y] == 0)
                    {
                        for (int val = bestVal; val <= 9; val++) //=bestVal statt 0
                        {
                            if (chkSkip || CheckMove(y, x, val, workerField))
                            {
                                chkSkip = false;
                            }
                        }
                        return null;
                    }
                }
            }
            solutions.Add(workerField);
            solved++;
            return workerField;
        }
    }
}
