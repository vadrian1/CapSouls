using UnityEngine;
using UnityEngine.SceneManagement;

public class hasHealth : MonoBehaviour
{
    public int startingHealth = 10;
    public float playerVelocityInvincibility = 35f;

    PlayerMovement playerMovementObject;
    bool isPlayer;
    int currentHealth;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovementObject = GetComponent<PlayerMovement>();
        if (playerMovementObject == null )
        {
            isPlayer = false;
        }
        else
        {
            isPlayer = true;
        }
        currentHealth = startingHealth;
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
        if (other.tag == "PlayerWeapon" && !isPlayer)
        {
            subtractHealth(other.GetComponent<weaponInfo>().weaponDamage);
        }
        else if (other.tag == "EnemyWeapon" && isPlayer)
        {
            subtractHealth(other.GetComponent<weaponInfo>().weaponDamage);
        }
    }
    
    private void subtractHealth(int damage)
    {
        if (isPlayer)
        {
            if (playerMovementObject.getHorizontalVelocityMag() >= playerVelocityInvincibility || playerMovementObject.isDashing())
            {
                Debug.Log("Attack Dodged!");
                return;
            }
        }   // ignore if player is above threshold or dashing
        // Debug.Log("Entity Hit!");
        currentHealth -= damage;
    }

    public int getHealth()
    {
        return currentHealth;
    }
}
