using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

[CreateAssetMenu()]
public class StationaryTile : Tile
{
    [SerializeField] TileBase _surfaceTile = default;
    [SerializeField] TileBase _bodyTile = default;
    [SerializeField] TileBase _splashTile = default;
    [SerializeField] TileBase _splashMidTile = default;
    [SerializeField] TileBase _splashRightTile = default;
    [SerializeField] TileBase _splashLeftTile = default;


    public override void RefreshTile(Vector3Int position, ITilemap tilemap)
    {
        base.RefreshTile(position, tilemap);
        tilemap.RefreshTile(position + Vector3Int.up);
        tilemap.RefreshTile(position + Vector3Int.down);
        tilemap.RefreshTile(position + Vector3Int.left);
        tilemap.RefreshTile(position + Vector3Int.right);
    }

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        tileData.colliderType = colliderType;
        tileData.color = color;
        tileData.flags = flags;
        tileData.gameObject = gameObject;
        tileData.transform = transform;

        TileData surfaceData = new TileData();
        _surfaceTile.GetTileData(position, tilemap, ref surfaceData);
        TileData bodyData = new TileData();
        _bodyTile.GetTileData(position, tilemap, ref bodyData);
        TileData splashData = new TileData();
        _splashTile.GetTileData(position, tilemap, ref splashData);
        TileData splashMidData = new TileData();
        _splashMidTile.GetTileData(position, tilemap, ref splashMidData);
        TileData splashRightData = new TileData();
        _splashRightTile.GetTileData(position, tilemap, ref splashRightData);
        TileData splashLeftData = new TileData();
        _splashLeftTile.GetTileData(position, tilemap, ref splashLeftData);

        TileBase aboveTile = tilemap.GetTile(position + Vector3Int.up);
        TileBase rightTile = tilemap.GetTile(position + Vector3Int.right);
        TileBase leftTile = tilemap.GetTile(position + Vector3Int.left);

        if (aboveTile is StationaryTile)
            tileData.sprite = bodyData.sprite;
        else if (aboveTile is FlowTile)
        {
            TileBase leftAboveTile = tilemap.GetTile(position + Vector3Int.up + Vector3Int.left);
            TileBase rightAboveTile = tilemap.GetTile(position + Vector3Int.up + Vector3Int.right);

            if (leftAboveTile is FlowTile && rightAboveTile is FlowTile)
            {
                tileData.sprite = splashMidData.sprite;
            }
            else if (leftAboveTile is FlowTile)
            {
                tileData.sprite = splashRightData.sprite;
            }
            else if (rightAboveTile is FlowTile)
            {
                tileData.sprite = splashLeftData.sprite;
            }
            else
            {
                tileData.sprite = splashData.sprite;
            }
        }
        else if (rightTile == _splashRightTile || rightTile == _splashMidTile)
        {
            tileData.sprite = splashLeftData.sprite;
        }
        else if (leftTile == _splashLeftTile || leftTile == _splashMidTile)
        {
            tileData.sprite = splashRightData.sprite;
        }
        else
            tileData.sprite = surfaceData.sprite;
    }

}