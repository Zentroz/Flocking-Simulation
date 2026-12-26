using System.Collections.Generic;
using UnityEngine;

public class SpatialGrid<T>
{
    private class Space
    {
        public Vector2 center;
        public float size;
        public List<T> Items;

        public Space(Vector2 center, float size)
        {
            this.center = center;
            this.size = size;
            Items = new List<T>();
        }

        public bool Contains(Vector2 position)
        {
            Vector2 min = center - Vector2.one * size;
            Vector2 max = center + Vector2.one * size;

            return (min.x <= position.x && min.y <= position.y) && (max.x >= position.x && max.y >= position.y);
        }
    }

    private Dictionary<Vector2Int, Space> spaces = new Dictionary<Vector2Int, Space>();

    private float cellSize;

    public SpatialGrid(float cellSize)
    {
        this.cellSize = cellSize;
    }

    public void Query(Vector2 position, List<T> output, float range)
    {
        Vector2Int cell = WorldToCell(position);

        if (!spaces.ContainsKey(cell)) return;

        int r = Mathf.CeilToInt(range / cellSize);

        for (int x = -r; x < r; x++)
        {
            for (int y = -r; y < r; y++)
            {
                if (spaces.TryGetValue(new Vector2Int(cell.x + x, cell.y + y), out var space))
                    output.AddRange(space.Items);
            }
        }

        output.AddRange(spaces[cell].Items);
    }
    public bool HasInRange(Vector2 position, float range)
    {
        Vector2Int cell = WorldToCell(position);

        if (!spaces.ContainsKey(cell)) return false;

        /*

        float dist = Mathf.CeilToInt(range / cellSize);

        for (int i = -range; i <= range; i++)
        {
            for (int j = -range; j <= range; j++)
            {
                Vector2Int current = new Vector2Int(i + cell.x, j + cell.y);

                if (spaces.TryGetValue(current, out Space space))
                    output.AddRange(space.Items);
            }
        }
        */

        return spaces[cell].Items.Count > 0;
    }

    private Vector2Int WorldToCell(Vector3 position)
    {
        int x = Mathf.FloorToInt(position.x / cellSize);
        int y = Mathf.FloorToInt(position.y / cellSize);

        return new Vector2Int(x, y);
    }

    public void Add(Vector3 position, T item)
    {
        Vector2Int key = WorldToCell(position);
        if (!spaces.ContainsKey(key))
        {
            spaces[key] = new Space(new Vector2(key.x * cellSize, key.y * cellSize), cellSize);   
        }

        spaces[key].Items.Add(item);
    }

    public void Clear()
    {
        foreach ((_, Space space) in spaces)
        {
            space.Items.Clear();
        }
    }

    public void DrawGizmos()
    {
        foreach ((_, Space space) in spaces)
        {
            Gizmos.DrawWireCube(space.center, new Vector3(cellSize, cellSize, 1));
        }
    }
}