using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


[ExecuteAlways]
[RequireComponent(typeof(TextMeshPro))]
public class CoordinateLabler : MonoBehaviour
{
   [SerializeField] Color defaultcolor=Color.white;
  [SerializeField] Color  blockedcolor=Color.grey;

   [SerializeField] Color Path=Color.yellow;
  [SerializeField] Color  explored= new Color(1f,0.5f,0,1);
  

  GridManager gridManager;   
   TextMeshPro label;
   Vector2Int coordinates =new Vector2Int();

    void Awake() {

        gridManager=FindObjectOfType<GridManager>();
        label =GetComponent<TextMeshPro>();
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
       if(gridManager==null){
       return;}

       Node node= gridManager.GetNode(coordinates);
      
      if(node== null){
      return;}

       if(!node.isWalkable){
         label.color=blockedcolor;
        

       }
       else if (node.isPath){
         label.color=Path;
       }
       else if( node.isExplored){
         label.color=explored;
       }

       else{
          label.color=defaultcolor;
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
