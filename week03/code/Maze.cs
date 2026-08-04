using System;
using System.Collections.Generic;

public class Maze
{
    // The dictionary mapping (x,y) to a bool[] representing [left, right, up, down]
    private readonly Dictionary<(int, int), bool[]> _mazeMap;
    private int _currX = 1;
    private int _currY = 1;

    public Maze(Dictionary<(int, int), bool[]> mazeMap)
    {
        _mazeMap = mazeMap;
    }

    /// <summary>
    /// Check to see if you can move left. If you can, then move.
    /// Otherwise, throw an InvalidOperationException.
    /// </summary>
    public void MoveLeft()
    {
        var directions = GetCurrentDirections();
        if (directions[0]) // left is true
        {
            _currX -= 1;
        }
        else
        {
            throw new InvalidOperationException("Can't go that way!");
        }
    }

    /// <summary>
    /// Check to see if you can move right. If you can, then move.
    /// Otherwise, throw an InvalidOperationException.
    /// </summary>
    public void MoveRight()
    {
        var directions = GetCurrentDirections();
        if (directions[1]) // right is true
        {
            _currX += 1;
        }
        else
        {
            throw new InvalidOperationException("Can't go that way!");
        }
    }

    /// <summary>
    /// Check to see if you can move up. If you can, then move.
    /// Otherwise, throw an InvalidOperationException.
    /// </summary>
    public void MoveUp()
    {
        var directions = GetCurrentDirections();
        if (directions[2]) // up is true
        {
            _currY += 1;
        }
        else
        {
            throw new InvalidOperationException("Can't go that way!");
        }
    }

    /// <summary>
    /// Check to see if you can move down. If you can, then move.
    /// Otherwise, throw an InvalidOperationException.
    /// </summary>
    public void MoveDown()
    {
        var directions = GetCurrentDirections();
        if (directions[3]) // down is true
        {
            _currY -= 1;
        }
        else
        {
            throw new InvalidOperationException("Can't go that way!");
        }
    }

    /// <summary>
    /// Helper method to get directions from current location
    /// Throws KeyNotFoundException if current location doesn't exist in maze.
    /// </summary>
    /// <returns>bool[] directions: [left, right, up, down]</returns>
    private bool[] GetCurrentDirections()
    {
        if (!_mazeMap.TryGetValue((_currX, _currY), out var directions))
        {
            throw new KeyNotFoundException($"Maze location ({_currX},{_currY}) not found.");
            }

        if (directions == null || directions.Length != 4)
        {
            throw new InvalidOperationException("Invalid directions array for current location.");
        }

        return directions;
    }

    public string GetStatus()
    {
        return $"Current location (x={_currX}, y={_currY})";
    }
}