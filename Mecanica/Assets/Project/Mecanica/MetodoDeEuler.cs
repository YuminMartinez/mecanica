using UnityEngine;

public class MetodoDeEuler : MonoBehaviour
{
    [Header("Particle")]
    Vector2 position;
    Vector2 velocity;
    Vector2 acceleration;

   



    [Header("Dynamics SetUp")]
    private float time;

    public float totalTimme= 100;
    public float stepTime = 0.01f;
    public float angle = 60f;
    public float speed = 10f;
    public float gravity = 10f;


    private Vector2 initialPosition = new Vector2(0,0);
    






    // Start is called once before the first execution of Update after the MonoBehaviour is created
   private void Start()
    {
        position= initialPosition;
        velocity = new Vector2(speed* Mathf.Cos(angle* Mathf.PI/180),speed * Mathf.Sin(angle * Mathf.PI/180));

        acceleration = new Vector2(0, -gravity);
        time = 0;
        transform.position = position;





    }


   

    // Update is called once per frame
    void Update()
    {
        if (time < totalTimme && position.y >= 0)
        {
            (position, velocity, time) = MetoDoDeEuler (position, velocity, time);

            transform.position = position;


        }
    }

    (Vector2, Vector2, float) MetoDoDeEuler(Vector2 position, Vector2 velocity, float time)
    {
        Vector2 newPosition = position + velocity * stepTime;
        Vector2 newVelocity = velocity + acceleration * stepTime;
        time += stepTime;


        return (newPosition, newVelocity, time);
    }
}
