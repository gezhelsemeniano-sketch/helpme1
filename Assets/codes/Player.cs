using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public float speedster = 2f;
    private Animator anim;
    private SpriteRenderer spriteR;

    void Start()
    {
        anim = GetComponent<Animator>();
        spriteR = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Get input
        float X = Input.GetAxisRaw("Horizontal");
        float Y = Input.GetAxisRaw("Vertical");


        Vector3 movement = new Vector3(X, Y, 0f) * speedster * Time.deltaTime;
        transform.Translate(movement);


        bool isRunning = (X != 0);
        bool isClimbing = Input.GetKey(KeyCode.UpArrow);

        anim.SetBool("Running", isRunning);
        anim.SetBool("Climbing", isClimbing);

    }
}
