using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float MoveSpeed = 1;

    public Vector2 move;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        move = Vector2.zero;
        if (Input.GetKey(KeyCode.W))
        {
            //transform.Translate (new Vector2(0, MoveSpeed));
            //rb.AddForce(new Vector2(0f, MoveSpeed * Time.deltaTime));
            //rb.MovePosition(new Vector2(0, MoveSpeed));
            move += new Vector2(0, MoveSpeed);

        }
        if (Input.GetKey(KeyCode.S))
        {
            //transform.Translate(new Vector2(0, -MoveSpeed));
           // rb.AddForce(new Vector2(0f, -MoveSpeed * Time.deltaTime));
             //rb.MovePosition(new Vector2(0, -MoveSpeed));
            move += new Vector2(0, -MoveSpeed);
        }
        if (Input.GetKey(KeyCode.A))
        {
            //transform.Translate(new Vector2(-MoveSpeed, 0));
           rb.AddForce(new Vector2(MoveSpeed * Time.deltaTime, 0f));
            //move += new Vector2(-MoveSpeed, 0);
        }
        if (Input.GetKey(KeyCode.D))
        {
            //transform.Translate(new Vector2(MoveSpeed, 0));
            //rb.AddForce(new Vector2(-MoveSpeed * Time.deltaTime, 0f));
            move += new Vector2(MoveSpeed, 0);
        }
        transform.Translate(move.normalized * MoveSpeed * Time.deltaTime);
    }
}
