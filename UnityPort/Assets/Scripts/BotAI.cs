using UnityEngine;

public class BotAI : MonoBehaviour
{
    public float health = 100f;
    public float moveSpeed = 2.2f;
    public float attackRange = 18f;
    public float attackDamage = 8f;
    public float attackDelay = 1.1f;

    private Transform player;
    private float nextAttack;
    private Vector3 destination;
    private float nextDestination;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.transform;
        ChooseDestination();
    }

    void Update()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null) player = playerObject.transform;
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance < attackRange)
        {
            Vector3 look = player.position - transform.position;
            look.y = 0;
            if (look.sqrMagnitude > .01f)
                transform.rotation = Quaternion.LookRotation(look);

            if (Time.time >= nextAttack)
            {
                nextAttack = Time.time + attackDelay;
                RaycastHit hit;
                Vector3 origin = transform.position + Vector3.up * 1.4f;
                Vector3 target = player.position + Vector3.up * 1.2f;
                if (Physics.Linecast(origin, target, out hit))
                {
                    if (hit.collider.CompareTag("Player"))
                    {
                        PlayerController pc = hit.collider.GetComponent<PlayerController>();
                        if (pc != null) pc.ApplyDamage(attackDamage);
                    }
                }
            }
        }
        else
        {
            if (Time.time > nextDestination || Vector3.Distance(transform.position, destination) < 1f)
                ChooseDestination();
            Vector3 direction = destination - transform.position;
            direction.y = 0;
            if (direction.sqrMagnitude > .1f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 4f);
                transform.position += transform.forward * moveSpeed * Time.deltaTime;
            }
        }
    }

    void ChooseDestination()
    {
        destination = new Vector3(Random.Range(-19f, 19f), 0, Random.Range(-19f, 19f));
        nextDestination = Time.time + Random.Range(2f, 5f);
    }

    public void TakeDamage(float amount, Vector3 hitPoint)
    {
        health -= amount;
        if (health <= 0)
            Die();
    }

    void Die()
    {
        Destroy(gameObject);
    }
}