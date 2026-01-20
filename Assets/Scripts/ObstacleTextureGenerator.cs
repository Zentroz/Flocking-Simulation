using UnityEngine;

public static class ObstacleMapGenerator
{
    public static Texture2D Generate(Grid grid, Vector2Int size)
    {
        Texture2D texture = new Texture2D(size.x, size.y);

        int halfWidth = size.x / 2;
        int halfHeight = size.y / 2;

        for (int x = -halfWidth; x < halfWidth; x++)
        {
            for (int y = -halfHeight; y < halfHeight; y++)
            {
                Vector3Int cellPosition = new Vector3Int(x, y, 0);
                Vector3 worldPosition = grid.CellToWorld(cellPosition) + new Vector3(grid.cellSize.x / 2, grid.cellSize.y / 2, 0);

                Vector2Int currentPixel = new Vector2Int(x + halfWidth, y + halfHeight);

                texture.SetPixel(size.x - currentPixel.x, size.y - currentPixel.y, Physics2D.OverlapBox(worldPosition, grid.cellSize * 0.9f, 0) ? Color.black : Color.white);
            }
        }

        texture.filterMode = FilterMode.Point;
        texture.Apply();

        return texture;
    }

    // private void OnDrawGizmos()
    // {
    //     int halfWidth = size.x / 2;
    //     int halfHeight = size.y / 2;

    //     for (int x = -halfWidth; x < halfWidth; x++)
    //     {
    //         for (int y = -halfHeight; y < halfHeight; y++)
    //         {
    //             Vector3Int cellPosition = new Vector3Int(x, y, 0);
    //             Vector3 worldPosition = grid.CellToWorld(cellPosition) + new Vector3(grid.cellSize.x / 2, grid.cellSize.y / 2, 0);

    //             Gizmos.DrawWireCube(worldPosition, new Vector3(grid.cellSize.x, grid.cellSize.y, 0));
    //         }
    //     }
    // }
}
