using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Enemy))]
public class EnemyHealth : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] int Maxhit=5;
    
    [Tooltip(" Add amount of Maxpoints when enemy dies.")]
    [SerializeField] int diffucltyramp=1;
    int hitpoints=0;
    Enemy enemy; 
    void Start(){
        enemy=GetComponent<Enemy>();
    }
    void OnEnable()
    {
        hitpoints=Maxhit;
    }

    // Update is called once per frame
     void OnParticleCollision(GameObject other) {
     ProcessHits();
    }

    void  ProcessHits(){
       hitpoints--;
       if(hitpoints<=0)
       {
        enemy.Reward();
        Maxhit+=diffucltyramp;
        gameObject.SetActive(false);
        
       }   
    }
}
