using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private int _width = 32;
    [SerializeField] private int _height = 32;
    [SerializeField] private Tile[] _groundTiles;
    
    private Tilemap _tilemap;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _tilemap = GetComponentInChildren<Tilemap>();
        
        GenerateTileMap();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void GenerateTileMap()
    {
        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                int tileNumber = Random.Range(0, _groundTiles.Length);
                _tilemap.SetTile(new Vector3Int(x, y, 0), _groundTiles[tileNumber]);
            }
        }
    }
}
