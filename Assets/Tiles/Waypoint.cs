using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waypoint : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]  Tower prefabTower;

    [SerializeField] bool isPlaceable;
    public bool IsPlaceable{ get{   return isPlaceable;  } }
        void  OnMouseOver() {

            if(isPlaceable)
            {
             bool isplaced= prefabTower.CreateTower(prefabTower,transform.position);
               isPlaceable=!isplaced;
               
 
               
               

            }


       
        
    }
}
