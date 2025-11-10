using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Based_RPG_Map_MatthewMcCulloch
{
    internal class Program
    {
        static char[,] map = {
        { '-', '-', '-', '-', '^', '-', '~', '-', '-', '^' },
        { '-', '-', '-', '^', '^', '-', '~', '-', '-', '^' },
        { '~', '~', '~', '-', '-', '-', '-', '-', '-', '-' },
        { '^', '-', '-', '~', '-', '-', '~', '-', '-', '~' },
        { '^', '-', '-', '~', '^', '^', '~', '~', '~', '~' },
        { '^', '-', '-', '~', '^', '-', '-', '~', '-', '-' },
        { '^', '-', '-', '~', '^', '-', '-', '~', '-', '-' },
        { '^', '-', '-', '~', '^', '^', '-', '~', '-', '-' },
        { '^', '-', '-', '~', '-', '-', '^', '^', '^', '-' },
        { '-', '^', '-', '-', '~', '-', '-', '^', '-', '^' }
    };
        static void DrawBorder(int width)
            {
                Console.Write("+");
                for(float i = 0; i < width * 1.8f; i++)
                {
                    Console.Write("-");
                }          
                Console.WriteLine("+");                     
            }
            static void DisplayMap()
            {
                int rows = map.GetLength(0);
                int cols = map.GetLength(1);
                DrawBorder(cols);
            for(int i = 0; i < rows;i++)
                {
                    Console.Write("| ");
                    for(int j = 0; j < cols; j++)
                    {
                        Console.Write(map[i, j] + " ");
                    }
                    Console.WriteLine("|");
                }
                DrawBorder(cols);
            }
        static void DisplayMap(int scale)
        {
            int rows = map.GetLength(0);
            int cols = map.GetLength(1);
            DrawBorder(cols * scale);
            for(int i = 0; i < rows;i++)
            {
                for(int r = 0; r < scale;r++)
                {
                    Console.Write("| ");
                    for(int j = 0; j < cols;j++)
                    {
                        for(int c = 0; c < scale;c++)
                        {
                            Console.Write(map[i, j]);
                        }
                        Console.Write(" ");
                    }
                    Console.WriteLine("|");
                }
            }
            DrawBorder(cols * scale);
        }

        static void Main(string[] args)
        {
            DisplayMap();
            DisplayMap(1);
            DisplayMap(2);
        }
    }
}
