using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GridManager : MonoBehaviour
{
    [SerializeField] Vector2Int GridSize;
    [SerializeField] int UnityGridSize=10;

    public int unityGridSize { get { return UnityGridSize; } }

    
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
                

            }

          }

    }

    public void BlockNode(Vector2Int coordinates){
      if(grid.ContainsKey(coordinates))
      {

        grid[coordinates].isWalkable=false;
      }
    }

    public Vector2Int GetCoordinatesfromPosition(Vector3 position){

     Vector2Int coordinates = new Vector2Int();
      
      coordinates.x =  Mathf.RoundToInt(position.x / UnityGridSize);
      coordinates.y = Mathf.RoundToInt(position.z / UnityGridSize);

      return coordinates;

    }

    public Vector3 GetPositionFromCoordinates(Vector2Int coordinates)
    {

      Vector3 position= new Vector3();

      position.x=coordinates.x * UnityGridSize;
      position.z=coordinates.y * UnityGridSize;

      return position;
    }

    public void ResetPath()
    {
      foreach(KeyValuePair<Vector2Int,Node>entry in _grid)
      {
        entry.Value.conectedToPath=null;
        entry.Value.isExplored=false;
        entry.Value.isPath=false;
      }
    }
}
