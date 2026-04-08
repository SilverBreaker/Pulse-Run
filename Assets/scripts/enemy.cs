using UnityEngine;

public class enemy : MonoBehaviour
{
    public Transform target;
    public float speed;
    public float maxSpeed = 32;

    public float obstacleCheckDistance = 3f;
    public LayerMask obstacleLayer;

    public Rigidbody rb;

    private Vector3 dir;
    public float adder = 0;

    public bool canMove = true;

    float time,tempspeed;
    private void Start()
    {
         tempspeed = speed / 4;
    }
    void Update()
    {
        
        if (!gameObject.active)
        {
            adder = 0;
        }
        if (gameObject.active)
        {
            time += Time.deltaTime;
            if (time < 10)
            {
                speed = tempspeed + adder;
            }
            else if (time < 15 && time > 10)
            {
                speed = (tempspeed * 1.5f) + adder;
            }
            else
            {
                speed = (tempspeed * 2) + adder;
            }
            Vector3 toPlayer = target.position - transform.position;
            toPlayer.y = 0;
            dir = toPlayer.normalized;

            AvoidObstacles();
        }
        

     
    }

    void FixedUpdate()

    {
        if (canMove)
        {
            if(speed > maxSpeed)
            {
                speed = maxSpeed;
            }
            rb.linearVelocity = dir*speed;
        }
       
    }
    private void LateUpdate()
    {
        Vector3 pos = transform.position;
        pos.y = 0.5f;
        transform.position = pos;
    }
    void AvoidObstacles()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, dir, out hit, obstacleCheckDistance, obstacleLayer))
        {
            
            Vector3 avoidDir = Vector3.Cross(hit.normal, Vector3.up);
            dir = (dir + avoidDir).normalized;
        }
    }
}