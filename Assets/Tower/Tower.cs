using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] int cost=75;
     [SerializeField] int delay=1;

     void Start() {

      StartCoroutine(build());
        
    }
    public bool CreateTower(Tower tower,Vector3 position){

        Bank bank=FindObjectOfType<Bank>();

        if(bank==null)
        {
            return false;
        }



        if(bank.CurrentBalance>=cost){

             Instantiate(tower,position,Quaternion.identity);
             bank.Withraw(cost);
           return true;


        }
        return false;
       
    }

    IEnumerator build()
    {
        foreach(Transform child in transform)
        {
            child.gameobject.SetActife(false);
            foreach(Transform Gagrandchild in transform)
            {
                grandchild.gameobject.SetActif(false);
            }
        }

          foreach(Transform  child in transform)
        {
            child.gameobject.SetActife(true);
            yield return new WaitForSeconds(delay);
            foreach(Transform  grandchild in transform)
            {
                grandchild.gameobject.SetActif(true);
            }
        }

    }
}
