using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu()]
public class FlowTile : Tile
{
    [SerializeField] TileBase _cornerTile = default;
    [SerializeField] TileBase _downTile = default;
    [SerializeField] TileBase _downMidTile = default;
    [SerializeField] TileBase _sideTile = default;
    [SerializeField] TileBase _downSideTile = default;
    [SerializeField] TileBase _downSideMidTile = default;
    [SerializeField] TileBase _downSideOtherTile = default;

    TileData _cornerRightData;
    TileData _cornerLeftData;
    TileData _downRightData;
    TileData _downLeftData;
    TileData _downMidData;
    TileData _sideRightData;
    TileData _downSideRightData;
    TileData _downSideLeftData;
    TileData _downSideMidData;
    TileData _downSideOtherRightData;
    TileData _downSideOtherLeftData;


    public override void RefreshTile(Vector3Int position, ITilemap tilemap)
    {
        base.RefreshTile(position, tilemap);
        tilemap.RefreshTile(position + Vector3Int.up);
        tilemap.RefreshTile(position + Vector3Int.up + Vector3Int.left);
        tilemap.RefreshTile(position + Vector3Int.up + Vector3Int.right);
        tilemap.RefreshTile(position + Vector3Int.down);
        tilemap.RefreshTile(position + Vector3Int.down + Vector3Int.left);
        tilemap.RefreshTile(position + Vector3Int.down + Vector3Int.right);
        tilemap.RefreshTile(position + Vector3Int.left);
        tilemap.RefreshTile(position + Vector3Int.right);
    }

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        tileData.colliderType = colliderType;
        tileData.color = color;
        tileData.flags = flags;
        tileData.gameObject = gameObject;


        _cornerTile.GetTileData(position, tilemap, ref _cornerRightData);
        _cornerTile.GetTileData(position, tilemap, ref _cornerLeftData);
        _cornerLeftData.transform = Rotate(180f, _cornerLeftData.transform);
        _cornerLeftData.flags = TileFlags.LockTransform;

        _downTile.GetTileData(position, tilemap, ref _downRightData);
        _downMidTile.GetTileData(position, tilemap, ref _downMidData);

        _downTile.GetTileData(position, tilemap, ref _downLeftData);
        _downLeftData.transform = Rotate(180f, _downLeftData.transform);
        _downLeftData.flags = TileFlags.LockTransform;

        _sideTile.GetTileData(position, tilemap, ref _sideRightData);

        _downSideTile.GetTileData(position, tilemap, ref _downSideRightData);
        _downSideMidTile.GetTileData(position, tilemap, ref _downSideMidData);
        _downSideTile.GetTileData(position, tilemap, ref _downSideLeftData);
        _downSideLeftData.transform = Rotate(180f, _downSideLeftData.transform);
        _downSideLeftData.flags = TileFlags.LockTransform;

        
        _downSideOtherTile.GetTileData(position, tilemap, ref _downSideOtherRightData);

        _downSideOtherTile.GetTileData(position, tilemap, ref _downSideOtherLeftData);
        _downSideOtherLeftData.transform = Rotate(180f, _downSideOtherLeftData.transform);
        _downSideOtherLeftData.flags = TileFlags.LockTransform;

        Vector3Int leftPos = position + Vector3Int.left;
        Vector3Int rightPos = position + Vector3Int.right;
        Vector3Int abovePos = position + Vector3Int.up;
        Vector3Int belowPos = position + Vector3Int.down;

        if (HasStationary(abovePos, tilemap) && !HasTile(leftPos, tilemap) && !HasTile(rightPos, tilemap) && !HasTile(belowPos, tilemap))
        {
            tileData.sprite = _downRightData.sprite;
            tileData.transform = _downRightData.transform;
            tileData.flags = TileFlags.LockTransform;
            return;
        }

        if (HasAnyWater(abovePos, tilemap) && HasAnyWater(belowPos, tilemap))
        {
            if ((HasDown(rightPos, tilemap) || HasDownSide(rightPos, tilemap)) && (HasDown(leftPos, tilemap) || HasDownSide(leftPos, tilemap)))
            {
                tileData.sprite = _downMidData.sprite;
                tileData.transform = _downMidData.transform;
                tileData.flags = TileFlags.LockTransform;
            }
            else
            {
                if (HasTile(leftPos, tilemap) && !HasDown(leftPos, tilemap) && !IsFlipped(abovePos, tilemap) && (HasDown(abovePos, tilemap) || HasCorner(abovePos, tilemap)) && !HasDownSide(leftPos, tilemap))
                {
                    tileData.sprite = _downSideRightData.sprite;
                    tileData.transform = _downSideRightData.transform;
                    tileData.flags = TileFlags.LockTransform;

                }
                else if (HasTile(rightPos, tilemap) && !HasDown(rightPos, tilemap) && IsFlipped(abovePos, tilemap) && (HasDown(abovePos, tilemap) || HasCorner(abovePos, tilemap)) && !HasDownSide(rightPos, tilemap))
                {
                    tileData.sprite = _downSideLeftData.sprite;
                    tileData.transform = _downSideLeftData.transform;
                    tileData.flags = TileFlags.LockTransform;
                }
                else
                {
                    if (HasDown(abovePos, tilemap) || HasCorner(abovePos, tilemap))
                    {
                        tileData.sprite = IsFlipped(abovePos, tilemap) ? _downLeftData.sprite : _downRightData.sprite;
                        tileData.transform = IsFlipped(abovePos, tilemap) ? _downLeftData.transform : _downRightData.transform;
                        tileData.flags = TileFlags.LockTransform;
                    }
                    else if (HasDown(leftPos, tilemap))
                    {
                        tileData.sprite = _downLeftData.sprite;
                        tileData.transform = _downLeftData.transform;
                        tileData.flags = TileFlags.LockTransform;
                    }
                    else
                    {
                        tileData.sprite = _downRightData.sprite;
                        tileData.transform = _downRightData.transform;
                        tileData.flags = TileFlags.LockTransform;
                    }
                }
            }

            return;
        }
        else if (HasTile(abovePos, tilemap))
        {
            if (HasDownSide(leftPos, tilemap) && HasDownSide(rightPos, tilemap))
            {
                tileData.sprite = _downSideMidData.sprite;
                tileData.transform = _downSideMidData.transform;
                tileData.flags = TileFlags.LockTransform;
                return;
            }
            tileData.sprite = _downSideRightData.sprite;
            tileData.transform = IsFlipped(abovePos, tilemap) ? _downSideLeftData.transform : _downSideRightData.transform;
            tileData.flags = TileFlags.LockTransform;
            return;
        }
        else if (HasAnyWater(belowPos, tilemap) && (!HasAnyWater(leftPos, tilemap) || !HasAnyWater(rightPos, tilemap)))
        {
            if (!HasAnyWater(leftPos, tilemap))
            {
                tileData.sprite = _cornerRightData.sprite;
                tileData.transform = _cornerRightData.transform;
                tileData.flags = TileFlags.LockTransform;
            }
            else if (!HasAnyWater(rightPos, tilemap))
            {
                tileData.sprite = _cornerLeftData.sprite;
                tileData.transform = _cornerLeftData.transform;
                tileData.flags = TileFlags.LockTransform;
            }
            return;
        }
        else if (HasDownSide(leftPos, tilemap) && !IsFlipped(leftPos, tilemap))
        {
            tileData.sprite = _downSideOtherRightData.sprite;
            tileData.transform = IsFlipped(leftPos, tilemap) ? _downSideOtherLeftData.transform : _downSideOtherRightData.transform;
            tileData.flags = TileFlags.LockTransform;
            return;
        }
        else if (HasDownSide(rightPos, tilemap) && IsFlipped(rightPos, tilemap))
        {
            tileData.sprite = _downSideOtherRightData.sprite;
            tileData.transform = IsFlipped(rightPos, tilemap) ? _downSideOtherLeftData.transform : _downSideOtherRightData.transform;
            tileData.flags = TileFlags.LockTransform;
            return;
        }

        tileData.sprite = sprite;
        tileData.transform = transform;
    }

    bool HasTile(Vector3Int position, ITilemap tilemap)
    {
        return tilemap.GetTile(position) is FlowTile;
    }

    bool HasCorner(Vector3Int position, ITilemap tilemap)
    {
        return tilemap.GetSprite(position) == _cornerRightData.sprite;
    }

    bool HasDown(Vector3Int position, ITilemap tilemap)
    {
        return tilemap.GetSprite(position) == _downRightData.sprite || tilemap.GetSprite(position) == _downMidData.sprite;
    }

    bool HasDownSide(Vector3Int position, ITilemap tilemap)
    {
        return tilemap.GetSprite(position) == _downSideRightData.sprite || tilemap.GetSprite(position) == _downSideMidData.sprite;
    }

    bool IsFlipped(Vector3Int position, ITilemap tilemap)
    {
        TileData tileData = new TileData();
        tilemap.GetTile(position).GetTileData(position, tilemap, ref tileData);
        return tileData.transform == _cornerLeftData.transform;
    }

    Matrix4x4 Rotate(float angle, Matrix4x4 matrix)
    {
        var m = matrix;
        m.SetTRS(Vector3.zero, Quaternion.Euler(0f, angle, 0f), Vector3.one);
        return m;
    }

    bool HasAnyWater(Vector3Int position, ITilemap tilemap)
    {
        return tilemap.GetTile(position) is FlowTile || tilemap.GetTile(position) is StationaryTile;
    }

    bool HasStationary(Vector3Int position, ITilemap tilemap)
    {
        return tilemap.GetTile(position) is StationaryTile;
    }
}