using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMover : MonoBehaviour
{

    [SerializeField] [Range(0f,5f)]float Speed;

    List<Node> Path=new List<Node>();
    Enemy enemy;
    GridManager gridManager;
    PathFinder pathFinder;

    void Awake(){    
      enemy=GetComponent<Enemy>();
      gridManager=FindObjectOfType<GridManager>();
      pathFinder= FindObjectOfType<PathFinder>();
    }
    void OnEnable()
    {
       FindPath();
       ReturnToStart();
       StartCoroutine( followpath());
    }
    void ReturnToStart()
    {
      transform.position = gridManager.GetPositionFromCoordinates(pathFinder.startcoordinates);
    }
    void FindPath(){

      Path.Clear();
      Path = pathFinder.GetNewPath();

      
      

    }
    void FinishPath(){
       enemy.Stealgold();

       gameObject.SetActive(false);
    }

    IEnumerator followpath()
    {
      for(int i=0;i<pathFinder.Count;i++)
        {
          
          Vector3 satrtPosition=transform.position;
          Vector3 endPosition=  gridManager.GetPositionFromCoordinates(path[i].coordinates);

          float travelpercentage=0f;
          transform.LookAt(endPosition);

          while(travelpercentage<1)
          {
            travelpercentage+=Time.deltaTime *Speed 
            ;

           transform.position= Vector3.Lerp(satrtPosition,endPosition,travelpercentage);
           yield return   new WaitForEndOfFrame();
          }
        
            
        }
        FinishPath();
      
    }
    
}
