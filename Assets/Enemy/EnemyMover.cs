using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMover : MonoBehaviour
{

    [SerializeField] List<Waypoint> Path=new List<Waypoint>();
    [SerializeField] [Range(0f,5f)]float Speed;
    // Start is called before the first frame update
    Enemy enemy;
    void Start(){    
      enemy=GetComponent<Enemy>();  
    }
    void OnEnable()
    {
       FindPath();
       ReturnToStart();
       StartCoroutine( followpath());
    }
    void ReturnToStart()
    {
      transform.position=Path[0].transform.position;
    }
    void FindPath(){

      Path.Clear();
       GameObject parentPath = GameObject.FindWithTag("pathParent");
    
    // Iterate over the children of the parentPath in their order in the hierarchy
    foreach (Transform waypoint in parentPath.transform)
      {
        Path.Add(waypoint.GetComponent<Waypoint>());
      }
      

    }
    void FinishPath(){
       enemy.Stealgold();

       gameObject.SetActive(false);
    }

    IEnumerator followpath()
    {
        foreach (Waypoint var in Path)
        {
          
          Vector3 satrtPosition=transform.position;
          Vector3 endPosition= var.transform.position;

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
