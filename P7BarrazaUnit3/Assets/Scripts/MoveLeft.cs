using Mono.Cecil.Cil;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private float speed = 15f;
    private PlayerController playerControllerScript;
    private float leftbounds = 30;
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerControllerScript.gameover == false)
        {
            if (gameObject.CompareTag("Background"))
            {
                transform.Translate(Vector3.left * Time.deltaTime * speed);
            }
            if (gameObject.CompareTag("Obstacle"))
            {
                transform.Translate(-Vector3.left * Time.deltaTime * speed);
            }
        }
        if (transform.position.x > leftbounds && gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
