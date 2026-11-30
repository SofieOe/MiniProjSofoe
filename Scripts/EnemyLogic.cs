using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyLogic : MonoBehaviour
{

    public bool isNearby = false;
    public Transform target;
    public float rotationSpeed = 3f;
    private Quaternion lookRotation;
    private Vector3 directionTarget;
    private Vector3 movement;
    public int speed = 1;
    public Rigidbody rb;
    public BoxCollider bc;
    private Vector3 enemyPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyPos = transform.position;
        
    }

    // Update is called once per frame
    void Update()
    {
        
      if(isNearby == true)
        {
            directionTarget = (target.transform.position - transform.position).normalized;
            lookRotation = Quaternion.LookRotation(directionTarget);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
            transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0); 


            movement = transform.forward * speed;
            rb.linearVelocity = new Vector3(movement.x, 0, movement.z); //here we are ignoring the y sso that gravity still work


        }

        Vector3 targetPosition = isNearby ? target.position : enemyPos;
        MoveToPosition(targetPosition); //ensure the enemy goes back in position
        
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform == target)
        {
            Debug.Log("Player detected!");
            isNearby = true;
        }
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isNearby = false; //ensure the enemy does not follow when the player is out of range
        }
    }
    private void MoveToPosition(Vector3 targetPosition)
    {
        // Calculate direction to the target position
        Vector3 direction = (targetPosition - transform.position).normalized;

        // Move towards the target position
        float step = speed * Time.deltaTime; // Calculate the distance to move
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);
        
    }



}
