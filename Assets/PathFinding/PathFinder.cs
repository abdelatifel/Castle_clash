using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathFinder : MonoBehaviour
{
    [SerializeField] Node CurrentSearchNode;
    Vector2Int[] Directions= {Vector2Int.right ,Vector2Int.left ,Vector2Int.up, Vector2Int.down};
    GridManager gridManger;
    Dictionary<Vector2Int,Node> grid;

    void Awake()
    {
        gridManger=FindObjectOfType<GridManager>();
        if(gridManger!=null)
        {
            grid=gridManger.grid;
        }
    }
    void Start()
    {
        ExploreNeighbors();
    }

    void ExploreNeighbors(){
        List<Node > nieghbors = new List<Node>();
        foreach(Vector2Int Direction in Directions){

            Vector2Int neighbors_coord = CurrentSearchNode.coordinates + Direction;

            if(grid.ContainsKey(neighbors_coord)){
                nieghbors.Add(grid[neighbors_coord]);

                //ToDo : remove after test;

                 grid[neighbors_coord].isExplored=true;
                 grid[CurrentSearchNode.coordinates].isPath=true;
            }




        }
    }

}
