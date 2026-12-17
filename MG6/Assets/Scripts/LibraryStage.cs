using UnityEngine;
using UnityEngine.Tilemaps;

public class LibraryStage : MonoBehaviour
{
    public Sprite[] art;
    public const int TileCount = 5;

    void Awake()
    {
        if (!transform.Find("Ground")) CreateStage(null);
        Camera.main.orthographicSize = Mathf.Max(5f, 9f / Camera.main.aspect);
    }

    Tilemap Map(string label, int order)
    {
        var go = new GameObject(label);
        go.transform.SetParent(transform, false);
        var map = go.AddComponent<Tilemap>();
        go.AddComponent<TilemapRenderer>().sortingOrder = order;
        if (label != "Wall")
        {
            go.tag = label;
            go.AddComponent<TilemapCollider2D>();
        }
        return map;
    }

    public void CreateStage(Tile[] tiles)
    {
        if (!GetComponent<Grid>()) gameObject.AddComponent<Grid>();
        if (tiles == null)
        {
            tiles = new Tile[TileCount];
            for(int i=0;i<TileCount;i++)
            {
                tiles[i] = ScriptableObject.CreateInstance<Tile>();
                tiles[i].sprite = art[i];
                tiles[i].colliderType = Tile.ColliderType.Grid;
            }
        }
        var wall = Map("Wall",-20);
        wall.color = new Color(.42f,.43f,.62f);
        var floor = Map("Ground",-2);
        var shelves = Map("Platform",-1);
        shelves.tileAnchor = new Vector3(.5f,.875f,0);
        for(int x=-10;x<10;x++)
        {
            for(int y=-5;y<6;y++) wall.SetTile(new Vector3Int(x,y,0),tiles[0]);
            floor.SetTile(new Vector3Int(x,-5,0), tiles[1]);
        }
        // Solid lintel above the left shelf doubles as a collision test.
        for(int x=-8;x<-6;x++) floor.SetTile(new Vector3Int(x,1,0),tiles[1]);
        int[,] runs = { {-8,-4,-1}, {-2,2,-1}, {4,8,-1}, {-5,-1,2}, {1,5,2} };
        for(int i=0;i<runs.GetLength(0);i++)
            for(int x=runs[i,0];x<runs[i,1];x++)
                shelves.SetTile(new Vector3Int(x,runs[i,2]-1,0),tiles[x==runs[i,0]?2:x==runs[i,1]-1?4:3]);
        // DECOR
        Decor(5,-8f,-4f,2.05f);
        Decor(6,-4.6f,-4f,1.5f);
        Decor(7,-2.6f,-4f,1.5f);
        Decor(8,0f,-4f,1.95f);
        Decor(5,2.25f,-4f,2.04f);
        Decor(9,3.8f,-4f,1.35f);
        Decor(5,8f,-4f,2.04f);
        Decor(10,-3f,0f,2.4f);
        Decor(10,3f,0f,2.4f);
        Decor(11,0f,0.45f,1.15f);
        Decor(12,-7f,0.04f,0.85f);
        Decor(12,7f,0.04f,0.85f);
        Decor(13,-4.5f,2f,0.72f);
        Decor(14,4.5f,2f,0.9f);
        Decor(9,7.5f,-1f,1.01f);
        Decor(13,-1.55f,-1f,0.68f);
        Decor(13,-7.6f,2f,0.68f);
        Decor(6,-8.32f,-1f,1.2f);
        Decor(12,0f,3f,1.12f);
    }

    void Decor(int id,float x,float bottom,float height)
    {
        var go = new GameObject(art[id].name);
        go.transform.SetParent(transform,false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = art[id];
        sr.sortingOrder = -10;
        sr.color = new Color(.83f,.8f,.91f);
        float scale = height / sr.sprite.bounds.size.y;
        go.transform.localScale = Vector3.one * scale;
        go.transform.localPosition = new Vector3(x,bottom+height*.5f,0) - sr.sprite.bounds.center*scale;
    }
}
