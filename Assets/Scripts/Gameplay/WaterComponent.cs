using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WaterComponent : MonoBehaviour
{
    [SerializeField] Tilemap _solidMap = default;
    [SerializeField] TileBase _flowTile = default;
    [SerializeField] TileBase _stationaryTile = default;
    [SerializeField] float _waterTick = default;
    [SerializeField] BoundsInt _bounds = default;

    Tilemap _tilemap;
    [SerializeField] List<Vector3Int> _waterTiles = new List<Vector3Int>();

    void Awake()
    {
        _tilemap = GetComponent<Tilemap>();

        SetupWater();
    }

    void Start()
    {
        StartCoroutine(UpdateWater());
    }

    void SetupWater()
    {
        foreach (var pos in _tilemap.cellBounds.allPositionsWithin)
        {
            Vector3Int cellPos = new Vector3Int(pos.x, pos.y, pos.z);

            if (_tilemap.HasTile(cellPos))
            {
                _waterTiles.Add(cellPos);
            }
        }
    }

    void AddWater(Vector3Int cellPos, TileBase tile)
    {
        _tilemap.SetTile(cellPos, tile);
        _waterTiles.Add(cellPos);
    }

    bool IsSolid(Vector3Int cellPos)
    {
        return _solidMap.HasTile(cellPos);
    }

    bool IsWater(Vector3Int cellPos)
    {
        return _tilemap.HasTile(cellPos);
    }

    bool IsFlow(Vector3Int cellPos)
    {
        return _tilemap.GetTile(cellPos) is FlowTile;
    }

    bool IsStationary(Vector3Int cellPos)
    {
        return _tilemap.GetTile(cellPos) is StationaryTile;
    }

    IEnumerator UpdateWater()
    {
        while (true)
        {
            int count = _waterTiles.Count;
            for (int i = 0; i < count; i++)
            {
                Vector3Int cellPos = _waterTiles[i];

                if (!_bounds.Contains(cellPos)) continue;

                Vector3Int belowPos = cellPos - new Vector3Int(0, 1, 0);
                Vector3Int rightPos = cellPos + new Vector3Int(1, 0, 0);
                Vector3Int leftPos = cellPos - new Vector3Int(1, 0, 0);

                if (!IsSolid(belowPos) && !IsWater(belowPos))
                {
                    //flowing down
                    AddWater(belowPos, _flowTile);
                }

                else if ((IsSolid(belowPos) || IsStationary(belowPos)) && !IsSolid(rightPos) && !IsWater(rightPos))
                {
                    //flowing right
                    //_tilemap.SetTile(cellPos, _stationaryTile);
                    AddWater(rightPos, _flowTile);
                }

                else if ((IsSolid(belowPos) || IsStationary(belowPos)) && !IsSolid(leftPos) && !IsWater(leftPos))
                {
                    //flowing left
                    //_tilemap.SetTile(cellPos, _stationaryTile);
                    AddWater(leftPos, _flowTile);
                }
            }

            yield return new WaitForSeconds(_waterTick);
        }
    }
}
