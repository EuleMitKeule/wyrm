using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class DecorationComponent : MonoBehaviour
{
    [SerializeField] LightMapComponent _lightMap = default;

    Tilemap _tilemap;

    void Awake()
    {
        _tilemap = GetComponent<Tilemap>();
        if (_lightMap == null) _lightMap = GameObject.Find("map_light").GetComponent<LightMapComponent>();
        if (_lightMap == null) Debug.LogWarning("No LightMap Set in DecorationComponent of " + gameObject.name);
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
