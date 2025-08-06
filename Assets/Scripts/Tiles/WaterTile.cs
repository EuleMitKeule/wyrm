using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class WaterTile : Tile
{
    [SerializeField] TileBase _flowTile;
    [SerializeField] TileBase _stationaryTile;
    [SerializeField] TileBase _fallTile;

    public override void RefreshTile(Vector3Int position, ITilemap tilemap)
    {

        tilemap.RefreshTile(position);

    }

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        TileBase rightTile = tilemap.GetTile(position + Vector3Int.right);
        TileBase leftTile = tilemap.GetTile(position + Vector3Int.left);
        TileBase aboveTile = tilemap.GetTile(position + Vector3Int.up);
        TileBase belowTile = tilemap.GetTile(position + Vector3Int.down);
        

    }
}