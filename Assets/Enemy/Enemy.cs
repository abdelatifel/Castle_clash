using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] int GoldReward=25;
    [SerializeField] int GoldPenalty=25;

    Bank bank;
    void Start()
    {
        bank=FindObjectOfType<Bank>();
    }

    public void Reward(){
        if(bank==null){return;}
        bank.Deposit(GoldReward);
    }

    public void Stealgold()
    {
        if(bank==null){return;}
        bank.Withraw(GoldPenalty);
    }

    // Update is called once per frame
    
}
