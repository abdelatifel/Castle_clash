using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Bank : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] int StartingBalance=150;
    [SerializeField]int currentBalance;
    [SerializeField] TextMeshProUGUI Goldbalance; 
    public int CurrentBalance
     {
          get
            { 
               return currentBalance; 
             } 
     }

    void  Awake() {
        currentBalance=StartingBalance;
        BalanceUpdate();
        
    }

  public   void Deposit(int amount)
    {
        currentBalance+=Mathf.Abs(amount);
        BalanceUpdate();
    }

   public void Withraw(int amount)
    {
        currentBalance-=Mathf.Abs(amount);
        BalanceUpdate();
    

        if(currentBalance<0)
        {
          //lose game
          ReloadScene();

        }
    }
    void BalanceUpdate()
    {

      Goldbalance.text= "Gold:" + currentBalance;
    }

    void ReloadScene(){

      Scene currentScene=SceneManager.GetActiveScene();
      SceneManager.LoadScene(currentScene.buildIndex);
    }
    

}
