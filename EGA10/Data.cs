using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGA10
{
    static internal class Data
    {
        
    public static List<int> deadline = new List<int> { 20, 25, 30, 35, 40, 45, 50, 55, 60, 65, 70, 75, 80, 85, 90 };

        public static List<List<int>> arr = new List<List<int>> {
            new List<int> {3, 23, 7, 4, 5},
            new List<int> {13, 9, 21, 15, 6},
            new List<int> {7, 11, 9, 1, 1},
            new List<int> {15, 8, 9, 1, 17},
            new List<int> {5, 11, 7, 12, 23},
            new List<int> {5, 22, 23, 12, 5},
            new List<int> {3, 10, 6, 7, 7},
            new List<int> {17, 15, 2, 24, 9},
            new List<int> {13, 4, 8, 19, 4},
            new List<int> {3, 6, 23, 24, 16},
            new List<int> {1, 5, 23, 9, 22},
            new List<int> {3, 5, 16, 12, 20},
            new List<int> {4, 7, 1, 2, 16},
            new List<int> {4, 9, 11, 11, 22},
            new List<int> {19, 10, 16, 16, 12}
        };

        public const int NumJobs = 15;
        public const int NumMachines = 5;
    }
}
