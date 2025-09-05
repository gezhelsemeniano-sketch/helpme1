using UnityEngine;

public class NewMonoBehaviorScript : MonoBehaviour
{
    public Rigidbody2D myRigidBody2d;

    int numberOfTimes = 5;
    string nameOfTheKey = "ENTER";
    float speedOfBreaking = 6.94f;

    UnityEngine.Vector2 MaxBoundRight = new UnityEngine.Vector2(10f, 5.5f);
    UnityEngine.Vector2 MaxBoundLeft = new UnityEngine.Vector2(-10f, -5.5f);

    void Update()
    {
        // INPUT CONTROLS

        if (Input.GetKeyDown(KeyCode.Space))
        {
            myRigidBody2d.linearVelocity = new UnityEngine.Vector2(0f, 7f);
        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            myRigidBody2d.linearVelocity = new UnityEngine.Vector2(0f, 7f);
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            myRigidBody2d.linearVelocity = new UnityEngine.Vector2(7f, 0f);
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            myRigidBody2d.linearVelocity = new UnityEngine.Vector2(-7f, 0f);
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            myRigidBody2d.linearVelocity = new UnityEngine.Vector2(0f, -7f);
        }

        UnityEngine.Vector2 pos = myRigidBody2d.position;


        if (pos.x > MaxBoundRight.x || pos.y > MaxBoundRight.y || pos.x < MaxBoundLeft.x || pos.y < MaxBoundLeft.y)
        {
            UnityEngine.Debug.LogError("RigidBody is out of bounds in the position: " + pos);
        }
    }
}
