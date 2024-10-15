using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetLocater : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] Transform target;
    [SerializeField] Transform Weapon;
    [SerializeField] float range=15f; 
    [SerializeField] ParticleSystem projctilParticles;
    

    // Update is called once per frame
    void Update()
    {
        FindTheClosestTarget();
        AimWeapon();
    }

   void FindTheClosestTarget()
   {
    Enemy[] Enemies=FindObjectsOfType<Enemy>();
    Transform closesttarget=null;
    float Maxdistance=Mathf.Infinity;

    foreach(Enemy enemy in Enemies)
    {
        float targetDistance = Vector3.Distance(transform.position,enemy.transform.position);

        if(targetDistance<Maxdistance)
        {
            closesttarget=enemy.transform;
            Maxdistance=targetDistance;
        }

    }
    target=closesttarget;

   }
   void AimWeapon(){
     float targetDistance=Vector3.Distance(transform.position,target.position);
         Weapon.LookAt(target);

    if(targetDistance<range)
    {
        Attack(true);
    }
    else{
        Attack(false);
    }

    }

    void Attack(bool isActive)
    {
       
        var emmissionModule=projctilParticles.emission;
        emmissionModule.enabled=isActive;

    }
}
