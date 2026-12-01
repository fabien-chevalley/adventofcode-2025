using AdventOfCode.Helpers;
using AdventOfCode.Models;

namespace AdventOfCode.Puzzles;

public class Day7Puzzle : Puzzle
{
    private string[] _lines = Array.Empty<string>();

    public override async ValueTask<long> PartOne()
    {
        _lines = await File.ReadAllLinesAsync(Filename);
        
        var matrix = new Matrix(_lines
            .Select(l => l.Select(c => c).ToArray())
            .ToArray()
            .ConvertJaggedToRectangular());

        long result = 0;

        var start = matrix.GetCoordinate('S');

        var line = 0;
        matrix[start] = '|';
        while (line < _lines.Length -1)
        {
            foreach (var path in matrix.GetCoordinates('|').Where(x => x.X == line))
            {
                var value = matrix.GetValueInFront(Direction.Down, path);
                if (value == '^')
                {
                    matrix.SetValue(new Coordinates(path.X + 1, path.Y - 1), '|');
                    matrix.SetValue(new Coordinates(path.X + 1, path.Y + 1), '|');
                    result++;
                    continue;
                }
                else
                {
                    matrix.SetValue(new Coordinates(path.X + 1, path.Y), '|');
                } 
            }
           

            line++;
        }

        return result;
    }

    public override async ValueTask<long> PartTwo()
    {
        
        _lines = await File.ReadAllLinesAsync(Filename);
        
        // var matrix = new Matrix(_lines
        //     .Select(l => l.Select(c => c).ToArray())
        //     .ToArray()
        //     .ConvertJaggedToRectangular());
        //
        // long result = 0;
        //
        // var start = matrix.GetCoordinate('S');
        //
        // var line = 0;
        // matrix[start] = '1';
        // while (line < _lines.Length -1)
        // {
        //     foreach (var path in matrix.GetCoordinates(x => x != '^' && x != '.').Where(x => x.X == line))
        //     {
        //         var value = matrix.GetValueInFront(Direction.Down, path);
        //         if (value == '^')
        //         {
        //             matrix.SetValue(new Coordinates(path.X + 1, path.Y - 1), (char)(matrix[path] + 1));
        //             matrix.SetValue(new Coordinates(path.X + 1, path.Y + 1), (char)(matrix[path] + 1));
        //             result += 2;
        //             continue;
        //         }
        //         else
        //         {
        //             matrix.SetValue(new Coordinates(path.X + 1, path.Y), matrix[path]);
        //         } 
        //     }
        //    
        //
        //     matrix.Print();
        //     line++;
        // }

        return RunManifold(File.ReadAllText(Filename)).timelines;
        //
        // return matrix
        //     .Where(c => c.X == _lines.Length - 1)
        //     .Where(c => matrix[c] != '.')
        //     .Sum(x => (int)Char.GetNumericValue(matrix[x]));
    }
    
    public (int splits, long timelines) RunManifold(string input) {
        // Dynamic programming over the grid:
        //
        // Each cell in row i depends only on the values from row i-1 directly above it.
        // We propagate a vector of "timeline counts" downward row by row instead of
        // keeping a full 2D DP table, which reduces memory to O(columns).
        //
        // At forks ('^'), a timeline splits into left/right branches, and we count a
        // "split" whenever an active timeline actually forks (>0 incoming paths).

        var lines = input.Split("\n").Select(line => line.ToCharArray()).ToArray();
        var crow = lines.Length;
        var ccol = lines[0].Length;
        var splits = 0;
        var timelines = new long[ccol];

        for (int irow = 0; irow < crow; irow++) {
            var nextTimelines = new long[ccol];
            for (var icol = 0; icol < ccol; icol++) {
                if (lines[irow][icol] == 'S') {
                    nextTimelines[icol] = 1;
                } else if (lines[irow][icol] == '^') {
                    splits += timelines[icol] > 0 ? 1 : 0;
                    nextTimelines[icol - 1] += timelines[icol];
                    nextTimelines[icol + 1] += timelines[icol];
                } else {
                    nextTimelines[icol] += timelines[icol];
                }
            }
            timelines = nextTimelines;
        }
        return (splits, timelines.Sum());
    }
}
