using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private int _width = 32;
    [SerializeField] private int _height = 32;
    [SerializeField] private Tile[] _groundTiles;
    [SerializeField] private Tile[] _wallTiles;

    private Tilemap _tilemap;
    
    public class CellData
    {
        public bool Passable;
    }

    private CellData[,] _boardData;

    private Grid _grid;

    public PlayerController player;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _tilemap = GetComponentInChildren<Tilemap>();
        _boardData = new CellData[_width, _height];
        _grid = GetComponentInChildren<Grid>();
        
        GenerateTileMap();
        player.Spawn(this, new Vector2Int(1, 1));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Vector3 CellToWorld(Vector2Int cellIndex)
    {
        return _grid.GetCellCenterWorld((Vector3Int)cellIndex);
    }

    public CellData GetCellData(Vector2Int cellIndex)
    {
        if (cellIndex.x < 0 || cellIndex.x >= _width || cellIndex.y < 0 || cellIndex.y >= _height)
        {
            return null;
        }
        return _boardData[cellIndex.x, cellIndex.y];
    }
    
    void GenerateTileMap()
    {
        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                Tile tile;
                _boardData[x, y] = new CellData();
                
                if (x == 0 || y == 0 || x == _width - 1 || y == _height - 1)
                {
                    tile = _wallTiles[Random.Range(0, _wallTiles.Length)];
                    _boardData[x, y].Passable = false;
                }
                else
                {
                    tile = _groundTiles[Random.Range(0, _groundTiles.Length)];
                    _boardData[x, y].Passable = true;
                }
                
                _tilemap.SetTile(new Vector3Int(x, y, 0), tile);
            }
        }
    }
}
