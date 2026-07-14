using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scriptColliderTrigger : MonoBehaviour
{
    private Rigidbody2D rbd;

    // Start is called before the first frame update
    void Start()
    {
        rbd = GetComponent<Rigidbody2D>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            rbd.bodyType = RigidbodyType2D.Dynamic;
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
