using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] Vector2Int GridSize;
    Dictionary<Vector2Int,Node> _grid=new Dictionary<Vector2Int,Node>();
    public Dictionary<Vector2Int,Node> grid{
      get 
      {
        return _grid;
      }
    }

     void Awake() {
        CreateGrid();
        
    }
    public Node GetNode(Vector2Int coordinates){
      if(_grid.ContainsKey(coordinates)){
        return _grid[coordinates];


      }
      return null;
    }

    void CreateGrid()
    {
        for(int x =0;x<GridSize.x;x++)
          {
            for(int y=0;y<GridSize.y;y++)
            {
                Vector2Int coordinates=new Vector2Int(x,y);
                _grid.Add(coordinates,new Node(coordinates,true));
                Debug.Log(grid[coordinates].coordinates + " = " + grid[coordinates].isWalkable);

            }

          }

    }
}
