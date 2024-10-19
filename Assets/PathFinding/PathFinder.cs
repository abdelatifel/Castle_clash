using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathFinder : MonoBehaviour
{
    [SerializeField] Vector2Int StartCoordinates;

    public startcoordinates{get{return StartCoordinates;}}

    [SerializeField] Vector2Int DestinationCoordinates;

    public destinationCoordinates{get{ return DestinationCoordinates;}}

    Node StartNode;
    Node DestinationNode;
    Node CurrentSearchNode;
    
    Queue<Node> frontier= new Queue<Node>();
    Dictionary<Vector2Int,Node> reached= new Dictionary<Vector2Int,Node>();
    Vector2Int[] Directions= {Vector2Int.right ,Vector2Int.left ,Vector2Int.up, Vector2Int.down};
    GridManager gridManger;
    Dictionary<Vector2Int,Node> grid = new Dictionary<Vector2Int, Node>();

    void Awake()
    {
        gridManger=FindObjectOfType<GridManager>();
        if(gridManger!=null)
        {
            grid=gridManger.grid;
            StartNode = gridManger.grid[StartCoordinates]; 
            DestinationNode = gridManger.grid[DestinationCoordinates];
            StartNode.isWalkable=true;
            DestinationNode.isWalkable=true;
            
        }
      
    }
    void Start()
    {
          
        GetNewPath();
    }

    public List<Node> GetNewPath()
    {
        gridManger.ResetPath();
         BreadthFirstSearch();
         return BuildPath();

    }

    void ExploreNeighbors(){
        List<Node > neighbors = new List<Node>();
        foreach(Vector2Int Direction in Directions){

            Vector2Int neighbors_coord = CurrentSearchNode.coordinates + Direction;

            if(grid.ContainsKey(neighbors_coord))
            {
                neighbors.Add(grid[neighbors_coord]);

                
            }
        }

        foreach(Node neighbor in neighbors)
        {
            if(!reached.ContainsKey(neighbor.coordinates) && neighbor.isWalkable)
            {
                neighbor.conectedToPath=CurrentSearchNode;
                reached.Add(neighbor.coordinates,neighbor);
                frontier.Enqueue(neighbor);
            }
        }


    }

    void BreadthFirstSearch()
    {
        frontier.Clear();
        reached.Clear();

        bool isrunning=true;
         
        frontier.Enqueue(StartNode);
        reached.Add(StartCoordinates,StartNode);

        while(frontier.Count>0 && isrunning){
            CurrentSearchNode=frontier.Dequeue(); 
            CurrentSearchNode.isExplored=true;
            ExploreNeighbors();
            if(CurrentSearchNode.coordinates ==DestinationCoordinates)
            {
                isrunning=false;
            }
        }
    }

    List<Node> BuildPath()
    {
        List<Node> Path=new List<Node>();
        Node currentNode = DestinationNode;

        Path.Add(currentNode);
        currentNode.isPath=true;

        while(currentNode.conectedToPath != null)
        {
           currentNode = currentNode.conectedToPath;
            Path.Add(currentNode);
            currentNode.isPath=true;
        }
        Path.Reverse();

        return Path;

    }
    
    public bool WillBlockPath(Vector2Int coordinates)
    {
      if(grid.ContainsKey(coordinates))
      {
        bool previousState= grid[coordinates].isWalkable;

        grid[coordinates].isWalkable=false;
        List<Node> NewPath = GetNewPath();
        grid[coordinates].isWalkable=previousState;

        if(NewPath.Count<=1)
        {
            GetNewPath();
            return true;
        }
      }

      return false;


    }
    

}
