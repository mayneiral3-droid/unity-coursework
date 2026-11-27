using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    [SerializeField] private Transform player;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float gravity = -9.81f;
    Vector3 velocity;
    private void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj!= null)
        {
            player = playerObj.transform;
        }

        
    }
    void Update()
    {
        if (player != null && gameObject != null)
        {
            Vector3 direction = player.position - transform.position;
            direction.y = 0;
            if (direction.magnitude > 1.5f)
            {
                Vector3 move = direction.normalized;
                controller.Move(move * speed * Time.deltaTime);
                transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
            }
        }
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}     