using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class HazardComponent : MonoBehaviour
{
    [SerializeField] List<TileBase> _spikeTiles = default;
    [SerializeField] List<TileBase> _instaKillTiles = default;
    [SerializeField] LightMapComponent _lightMap = default;

    Tilemap _tilemap;

    void Awake()
    {
        _tilemap = GetComponent<Tilemap>();
        if (_lightMap == null) _lightMap = GameObject.Find("map_light").GetComponent<LightMapComponent>();
        if (_lightMap == null) Debug.LogWarning("No LightMap Set in HazardComponent of " + gameObject.name);
    }

    public float GetDamage(Vector2 worldPos)
    {
        Vector3Int cellPos = _tilemap.WorldToCell(worldPos);

        TileBase tile = _tilemap.GetTile(cellPos);

        if (tile == null) return 0f;

        if (_spikeTiles.Contains(tile)) return 10f;

        if (_instaKillTiles.Contains(tile)) return 100f;

        return 0f;
    }

    public void DestroyCell(Vector3Int cellPos)
    {
        TileBase tile = _tilemap.GetTile(cellPos);

        if (tile is CompositeTile)
        {
            CompositeTile compositeTile = (CompositeTile)tile;
            if (compositeTile.IsBased())
            {
                compositeTile.Refresh(cellPos, _tilemap, _lightMap);
            }
        }

        _tilemap.SetTile(cellPos, null);
        _lightMap.DestroyCell(cellPos);
    }
}