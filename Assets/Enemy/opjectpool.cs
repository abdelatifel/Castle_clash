using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class opjectpool : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] GameObject enemyprefab;
    [SerializeField] [Range(0.1f,30f)]float spawnTimer=1f;
    [SerializeField] [Range(0,50)]int poolSize=5;

    GameObject[] pool;

     void Awake() {
        Populatepool();
        
    }
    void Start()
    {
       StartCoroutine( spawnEnemy());
    }
    
void Populatepool()
{
 pool= new GameObject[poolSize];

 for(int i=0;i<pool.Length;i++)
 {
    pool[i]=Instantiate(enemyprefab,transform);
    pool[i].SetActive(false);
 }

}

void enableObjectinpool()
{
    for(int i =0;i<pool.Length;i++)
    {
        if(pool[i].activeInHierarchy==false)
        {
            pool[i].SetActive(true);
            return;
        }
    }
}

   IEnumerator spawnEnemy(){
    while(true){
       
        enableObjectinpool();

    yield return new WaitForSeconds(spawnTimer);
    
    }
   }
    
   
    // Update is called once per frame
    
}
