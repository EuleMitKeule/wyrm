using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "BaseDecorationTile")]
public class CompositeTile : Tile
{
    [SerializeField] List<Vector3Int> _dependendDecorationDirections = default;
    
    [Space] [Header("Animation")]
    [SerializeField] List<TileBase> _animTiles = default;
    [SerializeField] int _animWaitFrames = default;
    [SerializeField] float _animSpeed = default;
    [SerializeField] Sprite[] _animSprites;

    public override bool StartUp(Vector3Int position, ITilemap tilemap, GameObject go)
    {
        if (_animSprites != null && _animSprites.Length == 0)
        {
            _animSprites = new Sprite[_animTiles.Count + _animWaitFrames];

            for (int i = 0; i < _animWaitFrames; i++)
            {
                TileBase tile = _animTiles[0];
                TileData tileData = new TileData();
                tile.GetTileData(position, tilemap, ref tileData);
                _animSprites[i] = tileData.sprite;
            }

            for (int i = 0; i < _animTiles.Count; i++)
            {
                TileBase tile = _animTiles[i];
                TileData tileData = new TileData();
                tile.GetTileData(position, tilemap, ref tileData);
                _animSprites[i] = tileData.sprite;
            }
        }

        return base.StartUp(position, tilemap, go);
    }

    public override void RefreshTile(Vector3Int position, ITilemap tilemap)
    {
        base.RefreshTile(position, tilemap);
    }

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        base.GetTileData(position, tilemap, ref tileData);
    }

    public override bool GetTileAnimationData(Vector3Int position, ITilemap tilemap, ref TileAnimationData tileAnimationData)
    {
        if (_animSprites == null) return false;

        Sprite[] animSprites = new Sprite[_animSprites.Length + _animWaitFrames];

        for (int i = 0; i < _animWaitFrames; i++)
        {
            animSprites[i] = _animSprites[0];
        }

        for (int i = 0; i < _animSprites.Length; i++)
        {
            animSprites[i + _animWaitFrames] = _animSprites[i];
        }

        tileAnimationData.animatedSprites = animSprites;
        tileAnimationData.animationSpeed = _animSpeed;

        return _animSprites.Length > 0;
    }

    public bool IsBased()
    {
        return _dependendDecorationDirections.Count > 0;
    }

    public void Refresh(Vector3Int position, Tilemap tilemap, LightMapComponent lightMap)
    {
        foreach (Vector3Int direction in _dependendDecorationDirections)
        {
            TileBase dependendTile = tilemap.GetTile(position + direction);

            if (dependendTile is CompositeTile)
            {
                CompositeTile compositeTile = (CompositeTile)dependendTile;
                tilemap.SetTile(position + direction, null);
                lightMap.DestroyCell(position + direction);
                compositeTile.Refresh(position + direction, tilemap, lightMap);
            }
        }
    }
}