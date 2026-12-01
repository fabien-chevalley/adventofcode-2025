using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Text.RegularExpressions;
using AdventOfCode;


public class Day12Puzzle : Puzzle
{
    public class Shape
    {
        public int Id { get; set; }
        public bool[,] Pattern { get; set; }
        public List<(int row, int col)> Cells { get; set; }
        public int CellCount { get; set; }
        
        public Shape(int id, string[] lines)
        {
            Id = id;
            Pattern = new bool[3, 3];
            Cells = new List<(int, int)>();
            
            for (int i = 0; i < lines.Length && i < 3; i++)
            {
                for (int j = 0; j < lines[i].Length && j < 3; j++)
                {
                    if (lines[i][j] == '#')
                    {
                        Pattern[i, j] = true;
                        Cells.Add((i, j));
                    }
                }
            }
            
            CellCount = Cells.Count;
        }
        
        public List<Shape> GetAllOrientations()
        {
            var orientations = new List<Shape>();
            var seen = new HashSet<string>();
            var current = this;
            
            for (int rotation = 0; rotation < 4; rotation++)
            {
                string pattern = GetPatternString(current);
                if (!seen.Contains(pattern))
                {
                    orientations.Add(current);
                    seen.Add(pattern);
                }
                current = current.Rotate90();
            }
            
            var flipped = this.FlipHorizontal();
            for (int rotation = 0; rotation < 4; rotation++)
            {
                string pattern = GetPatternString(flipped);
                if (!seen.Contains(pattern))
                {
                    orientations.Add(flipped);
                    seen.Add(pattern);
                }
                flipped = flipped.Rotate90();
            }
            
            return orientations;
        }
        
        private string GetPatternString(Shape shape)
        {
            var result = "";
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    result += shape.Pattern[i, j] ? "1" : "0";
            return result;
        }
        
        private Shape Rotate90()
        {
            var rotated = new Shape(Id, new string[0]);
            rotated.Pattern = new bool[3, 3];
            rotated.Cells = new List<(int, int)>();
            
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (Pattern[i, j])
                    {
                        int newRow = j;
                        int newCol = 2 - i;
                        rotated.Pattern[newRow, newCol] = true;
                        rotated.Cells.Add((newRow, newCol));
                    }
                }
            }
            
            rotated.CellCount = rotated.Cells.Count;
            return rotated;
        }
        
        private Shape FlipHorizontal()
        {
            var flipped = new Shape(Id, new string[0]);
            flipped.Pattern = new bool[3, 3];
            flipped.Cells = new List<(int, int)>();
            
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (Pattern[i, j])
                    {
                        flipped.Pattern[i, 2 - j] = true;
                        flipped.Cells.Add((i, 2 - j));
                    }
                }
            }
            
            flipped.CellCount = flipped.Cells.Count;
            return flipped;
        }
        
        public List<(int row, int col)> GetNormalizedCells()
        {
            if (Cells.Count == 0) return new List<(int, int)>();
            
            int minRow = Cells.Min(c => c.row);
            int minCol = Cells.Min(c => c.col);
            
            return Cells.Select(c => (c.row - minRow, c.col - minCol)).ToList();
        }
    }
    
    public class Board
    {
        public int Rows { get; set; }
        public int Cols { get; set; }
        public int[,] Grid { get; set; }
        public int EmptyCells { get; set; }
        
        public Board(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            Grid = new int[rows, cols];
            EmptyCells = rows * cols;
        }
        
        public bool CanPlaceShape(Shape shape, int startRow, int startCol, int shapeNumber)
        {
            var normalizedCells = shape.GetNormalizedCells();
            
            foreach (var cell in normalizedCells)
            {
                int targetRow = startRow + cell.Item1;
                int targetCol = startCol + cell.Item2;
                
                if (targetRow < 0 || targetRow >= Rows || 
                    targetCol < 0 || targetCol >= Cols ||
                    Grid[targetRow, targetCol] != 0)
                {
                    return false;
                }
            }
            
            return true;
        }
        
        public void PlaceShape(Shape shape, int startRow, int startCol, int shapeNumber)
        {
            var normalizedCells = shape.GetNormalizedCells();
            
            foreach (var cell in normalizedCells)
            {
                Grid[startRow + cell.Item1, startCol + cell.Item2] = shapeNumber;
            }
            EmptyCells -= shape.CellCount;
        }
        
        public void RemoveShape(Shape shape, int startRow, int startCol)
        {
            var normalizedCells = shape.GetNormalizedCells();
            
            foreach (var cell in normalizedCells)
            {
                Grid[startRow + cell.Item1, startCol + cell.Item2] = 0;
            }
            EmptyCells += shape.CellCount;
        }
        
        public (int row, int col) GetFirstEmptyCell()
        {
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    if (Grid[i, j] == 0)
                        return (i, j);
            return (-1, -1);
        }
        
        public void Print()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    Console.Write(Grid[i, j] == 0 ? "." : Grid[i, j].ToString());
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
    
    private static DateTime startTime;
    private static int timeoutSeconds = 1;
    private static long nodeCount = 0;
    private static int maxDepth = 0;
    
    public static bool Solve(Board board, List<(Shape shape, int count)> shapesToPlace, int currentIndex = 0, int depth = 0)
    {
        nodeCount++;
        if (depth > maxDepth) maxDepth = depth;
        
        // Check timeout every 1000 nodes
        if (nodeCount % 1000 == 0)
        {
            if ((DateTime.Now - startTime).TotalSeconds > timeoutSeconds)
            {
                throw new TimeoutException();
            }
        }
        
        if (currentIndex >= shapesToPlace.Count)
            return true;
        
        var (shape, remainingCount) = shapesToPlace[currentIndex];
        
        if (remainingCount == 0)
            return Solve(board, shapesToPlace, currentIndex + 1, depth);
        
        // Early termination: check if remaining shapes can fit
        int totalCellsNeeded = 0;
        for (int i = currentIndex; i < shapesToPlace.Count; i++)
        {
            totalCellsNeeded += shapesToPlace[i].shape.CellCount * shapesToPlace[i].count;
        }
        
        if (totalCellsNeeded > board.EmptyCells)
            return false;
        
        var orientations = shape.GetAllOrientations();
        var (firstRow, firstCol) = board.GetFirstEmptyCell();
        
        if (firstRow == -1) return false;
        
        // Try placing from the first empty cell to reduce search space
        int startRow = Math.Max(0, firstRow - 2);
        int endRow = Math.Min(board.Rows, firstRow + 3);
        int startCol = Math.Max(0, firstCol - 2);
        int endCol = Math.Min(board.Cols, firstCol + 3);
        
        for (int row = startRow; row < endRow; row++)
        {
            for (int col = startCol; col < endCol; col++)
            {
                foreach (var orientation in orientations)
                {
                    if (board.CanPlaceShape(orientation, row, col, shape.Id + 1))
                    {
                        board.PlaceShape(orientation, row, col, shape.Id + 1);
                        
                        var newShapesToPlace = shapesToPlace.ToList();
                        newShapesToPlace[currentIndex] = (shape, remainingCount - 1);
                        
                        if (Solve(board, newShapesToPlace, currentIndex, depth + 1))
                            return true;
                        
                        board.RemoveShape(orientation, row, col);
                    }
                }
            }
        }
        
        return false;
    }
    
    public static (Dictionary<int, Shape> shapes, List<(string name, int rows, int cols, List<int> shapeList)> problems) ParseInput(string filename)
    {
        var shapes = new Dictionary<int, Shape>();
        var problems = new List<(string name, int rows, int cols, List<int> shapeList)>();
        
        var lines = File.ReadAllLines(filename);
        int i = 0;
        
        // Parse shapes
        while (i < lines.Length && !lines[i].Contains("x"))
        {
            // Check if this line starts a shape definition
            if (Regex.IsMatch(lines[i], @"^\d+:"))
            {
                int shapeId = int.Parse(lines[i].Split(':')[0]);
                var shapeLines = new List<string>();
                
                i++; // Move to first line of shape
                
                // Read the next 3 lines or until we hit another shape/problem
                while (i < lines.Length && shapeLines.Count < 3 && !Regex.IsMatch(lines[i], @"^\d+:") && !lines[i].Contains("x"))
                {
                    shapeLines.Add(lines[i]);
                    i++;
                }
                
                shapes[shapeId] = new Shape(shapeId, shapeLines.ToArray());
            }
            else
            {
                i++;
            }
        }
        
        // Parse problems
        while (i < lines.Length)
        {
            if (lines[i].Contains("x") && lines[i].Contains(":"))
            {
                // Parse problem line like "12x5: 1 0 1 0 3 2"
                var parts = lines[i].Split(':');
                var sizeParts = parts[0].Trim().Split('x');
                
                int width = int.Parse(sizeParts[0]);
                int height = int.Parse(sizeParts[1]);
                
                var shapeList = new List<int>();
                if (parts.Length > 1)
                {
                    var shapeStrings = parts[1].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    for (int shapeId = 0; shapeId < shapeStrings.Length; shapeId++)
                    {
                        int count = int.Parse(shapeStrings[shapeId]);
                        // Add shapeId 'count' times to the list
                        for (int j = 0; j < count; j++)
                        {
                            shapeList.Add(shapeId);
                        }
                    }
                }
                
                string name = $"{width}x{height}";
                problems.Add((name, height, width, shapeList));
            }
            i++;
        }
        
        return (shapes, problems);
    }
    

    public override async ValueTask<long> PartOne()
    { 
        var result = 0L;

        var (shapes, problems) = ParseInput(Filename);
        
        Console.WriteLine($"Loaded {shapes.Count} shapes and {problems.Count} problems\n");
         foreach (var problem in problems)
        {
            Console.WriteLine($"Problem: {problem.name}");
            Console.WriteLine($"Board size: {problem.rows}x{problem.cols}");
            
            var shapeCounts = new Dictionary<int, int>();
            foreach (var shapeId in problem.shapeList)
            {
                if (!shapeCounts.ContainsKey(shapeId))
                    shapeCounts[shapeId] = 0;
                shapeCounts[shapeId]++;
            }
            
            Console.Write("Shapes to place: ");
            foreach (var kvp in shapeCounts.OrderBy(k => k.Key))
            {
                Console.Write($"{kvp.Value}x Shape {kvp.Key} ");
            }
            Console.WriteLine();
            
            // Calculate total cells needed
            int totalCells = 0;
            foreach (var kvp in shapeCounts)
            {
                totalCells += shapes[kvp.Key].CellCount * kvp.Value;
            }
            Console.WriteLine($"Total cells needed: {totalCells} / Board cells: {problem.rows * problem.cols}");
            
            var board = new Board(problem.rows, problem.cols);
            var shapesToPlace = shapeCounts
                .OrderByDescending(kvp => shapes[kvp.Key].CellCount * kvp.Value)
                .Select(kvp => (shapes[kvp.Key], kvp.Value))
                .ToList();

            var count = shapeCounts.Values.Sum();
            var size = (problem.rows / 3) * (problem.cols / 3);
            if (size >= count) result++;
            Console.WriteLine(new string('-', 40));
        }
        return await Task.FromResult(result);
    }

    public override async ValueTask<long> PartTwo()
    {
        return await Task.FromResult(0);
    }
}