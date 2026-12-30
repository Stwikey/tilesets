    using UnityEngine;
    using UnityEngine.InputSystem;
    using UnityEngine.Tilemaps;

    public class Hovering : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public Vector2 mousePos;
        public Tilemap tilemap;
        public Tile grass;
        public Tile newtile;

        public Vector3Int cellPos;
        Vector3Int lastPos; 

        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            cellPos = tilemap.WorldToCell(mousePos);
            Vector3 pos = tilemap.GetCellCenterWorld(cellPos);

            Debug.Log(tilemap.GetTile(cellPos));
            if (tilemap.GetTile(cellPos) == grass || tilemap.GetTile(cellPos) == newtile)
            { 
                if(cellPos!= lastPos){
                    tilemap.SetTile(lastPos, grass);
                    if (tilemap.GetTile(cellPos) == grass){
                        Debug.Log(tilemap.GetTile(cellPos));

                        tilemap.SetTile(cellPos, newtile);
                    }
                    lastPos = cellPos;


                }
            }
                





            



        }
    }
