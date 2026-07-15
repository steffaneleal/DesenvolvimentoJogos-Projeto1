using UnityEngine;
using UnityEngine.SceneManagement;

public class scriptVara : MonoBehaviour
{
    public float speed;
    public bool ground = true;
    public Transform groundCheck;
    public LayerMask groundlayer;
    public bool facing = true;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
        ground = ground = Physics2D.Linecast(groundCheck.position, groundCheck.position + Vector3.down * 0.2f, groundlayer);
        Debug.Log(ground);

        if (ground == false)
            speed *= -1;

        if (speed > 0 && !facing)
        {
            flip();
        }
        else if (speed < 0 && facing)
        {
            flip();
        }

    }
        void flip()
   

   
    {
        facing = !facing;
        Vector3 Scale = transform.localScale;
        Scale.x *= -1;
        transform.localScale = Scale;
    }
}
