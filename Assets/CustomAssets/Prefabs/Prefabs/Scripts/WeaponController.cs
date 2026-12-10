using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class WeaponController : MonoBehaviour
{

    public GameObject weaponHitbox, weapon;



    private Animator animator; //Bool de l'attack
    private string attackTriggerName = "Attack";
    private float attackCooldown = 0.5f;



    private float nextAttackTime;



    // Update is called once per frame

    private void Start()
    {
        HitboxOff();
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            animator.SetTrigger(attackTriggerName);

        }
    }
    // TAKEN FROM THE NPC SCRIPT.
    //POUR L'ANIMATION
    private void HitboxOn()
    {
        if (weaponHitbox != null) weaponHitbox.SetActive(true);
    }
    private void HitboxOff()
    {
        if (weaponHitbox != null && weaponHitbox.activeSelf) weaponHitbox.SetActive(false);
    }

    private void Attack()
    {
        if (Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;
        
    }


}
