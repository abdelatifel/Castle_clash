using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


[ExecuteAlways]
[RequireComponent(typeof(TextMeshPro))]
public class CoordinateLabler : MonoBehaviour
{
   [SerializeField] Color defaultcolor=Color.white;
        [SerializeField] Color  blockedcolor=Color.gray;

   Waypoint waypoint;
   
   TextMeshPro label;
   Vector2Int coordinates =new Vector2Int();
    void Awake() {

        label =GetComponent<TextMeshPro>();
        waypoint=GetComponentInParent<Waypoint>();
        label.enabled=false;


        DisplayCoordinates();
    
   }

   

    
    // Update is called once per frame
    void Update()
    {
        if(!Application.isPlaying)
        {
         DisplayCoordinates();
         UpdateObjectName();
         label.enabled = true;
        }
        SetLableColor();
        ToggleLabel();
    }


    void SetLableColor()
    {
       if(waypoint.IsPlaceable)
       {
          label.color=defaultcolor;
       }
       else{
          label.color=blockedcolor;
       }
    }
    void DisplayCoordinates()
    {
        coordinates.x=Mathf.RoundToInt(transform.parent.position.x/ UnityEditor.EditorSnapSettings.move.x);
        coordinates.y=Mathf.RoundToInt(transform.parent.position.z/UnityEditor.EditorSnapSettings.move.z);
        label.text= coordinates.x+ ";" + coordinates.y;
    }


   void  UpdateObjectName()
   {
    transform.parent.name=coordinates.ToString();
   }
   void ToggleLabel()
   {
    if(Input.GetKeyDown(KeyCode.C))
    {
      label.enabled=!label.IsActive();
    }
   }
}
