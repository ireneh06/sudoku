
namespace Sudoku 
{
    static partial class Sudoku
    {
        static bool CheckZeile(int zeile, int wert, int[,] arr)
        {
            for (int i = 0; i < 9; i++)
            {
                if (arr[i, zeile] == wert) return false;
            }
            return true;
        }
        static bool CheckSpalte(int spalte, int wert, int[,] arr)
        {
            for (int i = 0; i < 9; i++)
            {
                if (arr[spalte, i] == wert) return false;
            }
            return true;
        }
        static bool CheckBlock(int zeile, int spalte, int wert, int[,] arr)
        {
            for (int i = 0; i < 3; i++)
            {
                if (i == spalte) continue;
                for (int j = 0; j < 3; j++)
                {
                    if (j == zeile) continue;
                    if (arr[spalte - (spalte % 3) + i, zeile - (zeile % 3) + j] == wert) return false; //return was?
                }
            }
            return true;
        }
        static bool CheckMove(int zeile, int spalte, int wert, int[,] arr)
        {
            if (!CheckZeile(zeile, wert, arr)) return false;
            if (!CheckSpalte(spalte, wert, arr)) return false;
            if (!CheckBlock(zeile, spalte, wert, arr)) return false;
            return true;
        }

    }
}
