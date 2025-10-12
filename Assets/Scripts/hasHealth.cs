using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class hasHealth : MonoBehaviour
{
    public int startingHealth = 10;
    public float playerVelocityInvincibility = 35f;
    public float iFramesAfterHit = 1f;

    PlayerMovement playerMovementObject;
    bool isPlayer;
    bool invincible = false;
    int currentHealth;
    int maxHealth;
    Animator animator;
    PlayerHitEvent hitEvent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovementObject = GetComponent<PlayerMovement>();
        animator = GetComponent<Animator>();
        if (playerMovementObject == null )
        {
            isPlayer = false;
        }
        else
        {
            isPlayer = true;
        }
        maxHealth = startingHealth;
        currentHealth = startingHealth;
        hitEvent.iFrameTime = iFramesAfterHit;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentHealth <= 0)
        {
            if (!isPlayer)
            {
                Destroy(gameObject);
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (invincible)
        {
            // Debug.Log("Entity is Invincible");
            return;
        }
        if (other.tag == "PlayerWeapon" && !isPlayer)
        {
            subtractHealth(other.GetComponent<weaponInfo>().weaponDamage);
        }
        else if (other.tag == "EnemyWeapon" && isPlayer)
        {
            subtractHealth(other.GetComponent<weaponInfo>().weaponDamage);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (invincible) return;
        if (other.tag == "EnemyWeapon" && isPlayer)
        {
            subtractHealth(other.GetComponent<weaponInfo>().weaponDamage);
        }
    }   // for damage overtime

    private void subtractHealth(int damage)
    {
        if (isPlayer)
        {
            if (playerMovementObject.getHorizontalVelocityMag() >= playerVelocityInvincibility || playerMovementObject.isDashing())
            {
                // Debug.Log("Attack Dodged!");
                EventBus.Publish<AttackDodged>(new AttackDodged());
                return;
            }
            hitEvent.damage = damage;
            EventBus.Publish<PlayerHitEvent>(hitEvent);
            EventBus.Publish<freezeEvent>(new freezeEvent(gameObject));
        }   // ignore if player is above threshold or dashing
        // Debug.Log("Entity Hit!");

        if (animator  != null)
        {
            animator.SetTrigger("GotHit");
        }
        StartCoroutine(invincibilityTimer());

        currentHealth -= damage;
    }

    public void heal(int amt)
    {
        currentHealth += amt; 
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    IEnumerator invincibilityTimer()
    {
        invincible = true;
        yield return new WaitForSeconds(iFramesAfterHit);
        invincible = false;
    }

    public int getHealth()
    {
        return currentHealth;
    }

    public int getMaxHealth()
    {
        return maxHealth;
    }

    public void endHitAnimation()
    {
        EventBus.Publish<unfreezeEvent>(new unfreezeEvent(gameObject));
    }   
}
