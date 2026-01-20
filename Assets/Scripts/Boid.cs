using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/*
public class Boid : MonoBehaviour
{
    public float obstacleSpotDistance;
    public float minSpeed;
    public float maxSpeed;
    public float steerForce;
    public float avoidanceForce;
    public float seperationWeight;
    public float cohesionWeight;
    public float alignmentWeight;
    [Range(0f, 1f)] public float accelerationReductionIfCollidable;
    public LayerMask obstacleLayer;

    [HideInInspector] public Vector3 direction;
    [HideInInspector] public Vector3 avgPosition;
    [HideInInspector] public Vector3 avgVelocity;
    [HideInInspector] public Vector3 seperation;
    [HideInInspector] public int numOfBoidNearby;
    private Vector3 velocity;
    private SpriteRenderer spriteRenderer;

    private Camera cam;

    void Awake()
    {
        velocity = Random.onUnitSphere.normalized * Random.Range(minSpeed, maxSpeed);
        velocity.z = 0;
        cam = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void UpdateBoid()
    {
        Vector3 acceleration = Vector3.zero;

        if (numOfBoidNearby > 0)
        {
            avgPosition /= numOfBoidNearby;

            Vector3 offset = avgPosition - transform.position;

            acceleration += SteerTowards(offset) * cohesionWeight;
            acceleration += SteerTowards(avgVelocity) * alignmentWeight;
            acceleration += SteerTowards(seperation) * seperationWeight;
        }

        RaycastHit2D hit = IsHittingAhead();

        if (hit)
        {
            acceleration -= acceleration * accelerationReductionIfCollidable;

            Vector3 avoidForce = SteerTowards((AvoidanceDir() + (Vector3)hit.normal).normalized) * avoidanceForce;
            acceleration += avoidForce;

            spriteRenderer.color = Color.Lerp(spriteRenderer.color, Color.softRed, 4f * Time.deltaTime);

            Debug.DrawLine(transform.position, transform.position + avoidForce, Color.yellow);
        }
        else
        {
            spriteRenderer.color = Color.Lerp(spriteRenderer.color, Color.white, 4f * Time.deltaTime);
        }

        velocity += acceleration * Time.deltaTime;
        float speed = velocity.magnitude;
        Vector3 dir = velocity / speed;
        speed = Mathf.Clamp(speed, minSpeed, maxSpeed);
        velocity = dir * speed;

        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg - 90;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 0, angle), 2.5f * Time.deltaTime);

        transform.position += velocity * Time.deltaTime;
        direction = dir;

        // Debug.DrawLine(transform.position, transform.position + velocity, Color.red);
        // BoundCheck();
    }

    private Vector3 SteerTowards(Vector3 vector)
    {
        Vector3 v = vector.normalized * maxSpeed - velocity;
        return Vector3.ClampMagnitude(v, steerForce);
    }

    private RaycastHit2D IsHittingAhead()
    {
        int angleStep = 15;
        int maxAngle = 30;

        for (float angle = 0; angle <= maxAngle; angle += angleStep)
        {
            // alternate left/right to stay balanced
            float offset = (angle % (2 * angleStep) == 0 ? 1 : -1) * angle;

            Vector3 dir = Quaternion.Euler(0, 0, offset) * transform.up;

            RaycastHit2D hit = Physics2D.CircleCast(transform.position, 1f, dir, obstacleSpotDistance);

            if (hit) return hit;
        }
        return default(RaycastHit2D);
    }

    private Vector3 AvoidanceDir()
    {
        Vector3 bestDir = transform.up;

        int angleStep = 30;
        int maxAngle = 120;

        for (float angle = 0; angle <= maxAngle; angle += angleStep)
        {
            // alternate left/right to stay balanced
            float offset = (angle % (2 * angleStep) == 0 ? 1 : -1) * angle;

            Vector3 dir = Quaternion.Euler(0, 0, offset) * transform.up;

            RaycastHit2D hit = Physics2D.CircleCast(transform.position, 1f, dir, obstacleSpotDistance);
            // RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, obstacleSpotDistance, obstacleLayer);

            if (!hit)
            {
                bestDir = dir;
                break; // found a free direction
            }
            // else Debug.DrawLine(transform.position, hit.point);
        }

        return bestDir;
    }

    private void BoundCheck()
    {
        Vector3 bottomLeft = cam.ScreenToWorldPoint(new Vector2(0, 0));
        Vector3 topRight = cam.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));

        if (transform.position.x < bottomLeft.x)
        {
            transform.position = new Vector2(topRight.x, transform.position.y);
        }
        else if (transform.position.x > topRight.x)
        {
            transform.position = new Vector2(bottomLeft.x, transform.position.y);
        }

        if (transform.position.y < bottomLeft.y)
        {
            transform.position = new Vector2(transform.position.x, topRight.y);
        }
        else if (transform.position.y > topRight.y)
        {
            transform.position = new Vector2(transform.position.x, bottomLeft.y);
        }
    }


    void OnDrawGizmos()
    {
        // Gizmos.color = Color.white;
        // Gizmos.DrawWireSphere(transform.position, boidSpotDistance);

        // Gizmos.color = Color.red;
        // Gizmos.DrawWireSphere(transform.position, seperationDistance);


        // Gizmos.color = Color.white;
        // Gizmos.DrawWireSphere(transform.position, alignmentDistance);

        // Gizmos.DrawLine(transform.position, transform.position + transform.up * velocity.magnitude);

        // int angleStep = 15;
        // int maxAngle = 30;

        // for (float angle = 0; angle <= maxAngle; angle += angleStep)
        // {
        //     // alternate left/right to stay balanced
        //     float offset = (angle % (2 * angleStep) == 0 ? 1 : -1) * angle;

        //     Vector3 dir = Quaternion.Euler(0, 0, offset) * transform.up;

        //     Gizmos.DrawLine(transform.position, transform.position + dir * obstacleSpotDistance);
        //     Gizmos.DrawWireSphere(transform.position + dir * obstacleSpotDistance, 1f);
        // }
    }
}
*/