using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku
{
    class Program
    {
        static void Main(string[] args)
        {

            int[,] myArray;
            myArray = new int[,]{
            {0, 2,  0, 0, 0, 0, 0, 4, 3},
            {0, 5,  0, 3, 0, 7, 0, 0, 0},
            {0, 0,  6, 0, 2, 0, 0, 0, 0},
            {0, 0,  3, 0, 4, 8, 0, 9, 0},
            {0, 0,  0, 0, 6, 0, 0, 0, 0},
            {0, 9,  0, 1, 5, 0, 0, 0, 0},
            {0, 0,  0, 0, 1, 0, 0, 0, 0},
            {0, 0,  0, 5, 0, 6, 0, 1, 0},
            {7, 1,  0, 0, 0, 0, 0, 5, 0}};

            DateTime Star = DateTime.Now;
            int counter = 0;
            int solved = 0;
            Sudoku.Solve(0, 0, 0, myArray, ref counter, ref solved, 0);
            int[,] Input;

            do
            {
                Input = Sudoku.Create(0);
                counter = 0;
                solved = 0;
                Sudoku.Solve(0, 0, 0, Input, ref counter, ref solved, 0);

            } while (counter < 1000);

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    Console.Write(Input[i, j]);
                }
                Console.WriteLine();
            }
            Console.WriteLine("Solved in {0}, Backtracking: {1}, Lösungen {2}", DateTime.Now);
        }
    }
}
