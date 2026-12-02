using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    //public Animator animator; (for when animation is made)
    //video name MELEE COMBAT IN UNITYBY BRACKEYS
    void Update()
    {
    
    if (Input.GetKeyDown(KeyCode.Z))
    {
        Attack();
    }
   
    }

    void Attack()
    {
    
    /*(for when animations are made)  
    animator.SetTrigger("Attack")
    */ 
    
    
    }
}
