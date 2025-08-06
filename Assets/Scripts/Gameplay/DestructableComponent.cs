using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using System.Collections.Generic;

public class DestructableComponent : MonoBehaviour
{
    [SerializeField] List<TileBase> _dirtTiles = default;
    [SerializeField] List<TileBase> _dirtDestroyTiles = default;

    [SerializeField] DecorationComponent _decorationComponent = default;
    [SerializeField] HazardComponent _hazardComponent = default;

    Tilemap _tileMap;
    GridLayout _grid;

    float _animTime = 0.2f;

    void Awake()
    {
        _tileMap = GetComponent<Tilemap>();
        _grid = GetComponentInParent<GridLayout>();

        if (_decorationComponent == null) _decorationComponent = GameObject.Find("map_decoration").GetComponent<DecorationComponent>();
        if (_hazardComponent == null) _hazardComponent = GameObject.Find("map_hazard").GetComponent<HazardComponent>();
    }

    public void Destroy(Vector2 worldPos, float timeToDestroy)
    {
        Vector3Int cellPos = _grid.WorldToCell(worldPos);
        TileBase tile = _tileMap.GetTile(cellPos);
        if (tile == null) return;

        //_decorationComponent.DestroyCell(cellPos);
        //_hazardComponent.DestroyCell(cellPos);
        //_tileMap.SetTile(cellPos, null);
        StartCoroutine(Destroy(cellPos, timeToDestroy));
    }

    IEnumerator Destroy(Vector3Int cellPos, float timeToDestroy)
    {
        TileBase tile = _tileMap.GetTile(cellPos);
        _decorationComponent.DestroyCell(cellPos);
        _hazardComponent.DestroyCell(cellPos);

        List<TileBase> destroyTiles;
        if (_dirtTiles.Contains(tile)) destroyTiles = _dirtDestroyTiles;
        else destroyTiles = _dirtDestroyTiles;

        for (int i = 0; i < destroyTiles.Count; i++)
        {
            _tileMap.SetTile(cellPos, destroyTiles[i]);

            yield return new WaitForSeconds(timeToDestroy / destroyTiles.Count);
        }

        _tileMap.SetTile(cellPos, null);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.name == "wyrm_head")
        {
            //Vector3Int[] positions = new Vector3Int[collision.contactCount];
            //TileBase[] tiles = new TileBase[collision.contactCount];
            //Debug.Log(collision.contactCount);
            for (int i = 0; i < collision.contactCount; i++)
            {
                ContactPoint2D contact = collision.GetContact(i);
                Vector3Int cellPos = _grid.WorldToCell(contact.point - 0.1f * contact.normal);
                //positions[i] = cellPos;
                //tiles[i] = null;
                //_tileMap.SetTile(cellPos, null);
                StartCoroutine(Destroy(cellPos, 0.1f));
            }
            //_tileMap.SetTiles(positions, tiles);
        }
    }
}