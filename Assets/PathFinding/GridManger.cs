using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManger : MonoBehaviour
{
    [SerializeField] Vector2Int GridSize;
    Dictionary<Vector2Int,Node> Grid=new Dictionary<Vector2Int,Node>();

     void Awake() {
        CreateGrid();
        
    }
    public Node GetNode(Vector2Int coordinates){
      if(Grid.ContainsKey(coordinates)){
        return Grid[coordinates];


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
                Grid.Add(coordinates,new Node(coordinates,true));
                Debug.Log(Grid[coordinates].coordinates + " = " + Grid[coordinates].isWalkable);
            }

          }

    }
}
