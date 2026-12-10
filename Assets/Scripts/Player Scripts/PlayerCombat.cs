using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    //public Animator animator; (for when animation is made)
    //video name MELEE COMBAT IN UNITYBY BRACKEYS
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemyLayers;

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

        Collider[] hitEnemies = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayers); //detect enemies in range of attack
        
        //damage enemies
        foreach(Collider enemy in hitEnemies)
        {
            Debug.Log(" Enemy " + enemy.name + " hit");
        }
    }
       void OnDrawGizmosSelected()
        {
            if (attackPoint == null)
                return;
                
            Gizmos.DrawWireSphere(attackPoint.position,attackRange);
        }
    
}
