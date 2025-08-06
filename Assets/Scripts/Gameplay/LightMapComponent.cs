using UnityEngine;

public class LightMapComponent : MonoBehaviour
{
    [SerializeField] Vector2Int _mapSize = default;

    GameObject[,] _lightMap;

    void Awake()
    {
        _lightMap = new GameObject[_mapSize.x, _mapSize.y];
        
        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject child = transform.GetChild(i).gameObject;
            try
            {
                int x = (int)child.transform.position.x + _mapSize.x / 2;
                int y = (int)child.transform.position.y + _mapSize.y / 2;

                _lightMap[x, y] = child;
            }
            catch (System.Exception)
            {

                throw;
            }
        }
    }

    public void DestroyCell(Vector3Int cellPos)
    {
        int x = cellPos.x + _mapSize.x / 2;
        int y = cellPos.y + _mapSize.y / 2;
        if (_lightMap[x, y] == null) return;
        Destroy(_lightMap[x, y]);
    }
}
