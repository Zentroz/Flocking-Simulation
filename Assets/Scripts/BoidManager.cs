using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
/*
public class BoidManager : MonoBehaviour
{
    public struct BoidData
    {
        public Vector3 velocity;
        public int ComputeDataIndex;
        public Boid boid;
    }

    public struct ComputeBoidData
    {
        public Vector3 position;
        public Vector3 direction;

        public Vector3 cohesion;
        public Vector3 alignment;
        public Vector3 seperation;
        public int numOfFlocksNearby;
    }

    public enum ExecutionMode { CPU, GPU, DOTS }

    [Header("Boid")]
    [SerializeField] private GameObject boidPrefab;
    [SerializeField] private int boidsCount;
    [SerializeField] private float moveSpeed;
    [Header("Rules Parameters")]
    [SerializeField] private float viewRadius;
    [SerializeField] private float avoidDistance;
    [SerializeField] private float seperationStrength;
    [SerializeField] private float alignmentStrength;
    [SerializeField] private float cohesionStrength;
    [Header("Compute Shader")]
    [SerializeField] private ComputeShader computeShader;
    [Header("Other")]
    public ExecutionMode executionMode;
    private BoidData[] boids;
    private ComputeBoidData[] boidComputeData;
    private Camera cam;

    private void Awake()
    {
        cam = Camera.main;

        boids = new BoidData[boidsCount];
        boidComputeData = new ComputeBoidData[boidsCount];

        Vector3 bottomLeft = cam.ScreenToWorldPoint(new Vector2(0, 0));
        Vector3 topRight = cam.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));

        for (int i = 0; i < boids.Length; i++)
        {
            BoidData boid = new BoidData();
            ComputeBoidData computeData = new ComputeBoidData();

            boid.ComputeDataIndex = i;

            Vector3 randomPos = new Vector3(Random.Range(bottomLeft.x, topRight.x), Random.Range(bottomLeft.y, topRight.y), 0f);
            boid.boid = Instantiate(boidPrefab, randomPos, Quaternion.identity, transform).GetComponent<Boid>();

            Vector3 velocity = new Vector3(Random.Range(0, 1.1f), Random.Range(0, 1.1f), 0).normalized;
            boid.velocity = velocity;

            computeData.direction = velocity;
            computeData.position = randomPos;

            boids[i] = boid;
            boidComputeData[i] = computeData;
        }

        computeShader.SetInt("size", boidsCount);
        computeShader.SetFloat("viewDist", viewRadius);
        computeShader.SetFloat("avoidDist", avoidDistance);
    }

    void Update()
    {
        switch (executionMode)
        {
            case ExecutionMode.CPU:
                BoidUpdate();
                break;
            case ExecutionMode.GPU:
                BoidUpdateCompute();
                break;
        }
    }

    private void BoidUpdate()
    {
        for (int i = 0; i < boids.Length; i++)
        {
            BoidData boid = boids[i];

            List<BoidData> nearbyBoid = GetNearbyBoids(boid, viewRadius);

            Vector3 seperation = Vector3.zero;
            Vector3 alignment = Vector3.zero;
            Vector3 cohesion = Vector3.zero;

            int seperationCount = 0;
            int alignmentCount = 0;
            int cohesionCount = 0;

            foreach (BoidData item in nearbyBoid)
            {
                Vector3 offset = item.boid.transform.position - boid.boid.transform.position;
                float sqrDst = offset.x * offset.x + offset.y * offset.y + offset.z * offset.z;

                seperation += (boid.boid.transform.position - item.boid.transform.position).normalized / sqrDst;
                // alignment += CalculateAlignment(boid, item);
                // cohesion += CalculateCohesion(boid, item);

                seperationCount++;
            }

            seperation /= seperationCount;
            alignment /= alignmentCount;
            cohesion /= cohesionCount;

            // Movement
            Vector3 velocity = Vector3.zero;

            if (seperationCount > 0) velocity += seperation;
            if (alignmentCount > 0) velocity += alignment;
            if (cohesionCount > 0) velocity += cohesion;

            boid.velocity = (boid.velocity + velocity).normalized;

            boid.boid.transform.position += boid.velocity * moveSpeed * Time.deltaTime;

            float angle = Mathf.Atan2(boid.velocity.y, boid.velocity.x) * Mathf.Rad2Deg - 90;
            boid.boid.transform.rotation = Quaternion.Slerp(boid.boid.transform.rotation, Quaternion.Euler(0, 0, angle), 2.5f * Time.deltaTime);

            BoundCheck(boid);
        }
    }

    private void BoidUpdateCompute()
    {
        for (int i = 0; i < boidComputeData.Length; i++)
        {
            BoidData boid = boids[i];
            boidComputeData[boid.ComputeDataIndex].position = boid.boid.transform.position;
            boidComputeData[boid.ComputeDataIndex].direction = boid.boid.direction;

            boidComputeData[boid.ComputeDataIndex].alignment = Vector3.zero;
            boidComputeData[boid.ComputeDataIndex].cohesion = Vector3.zero;
            boidComputeData[boid.ComputeDataIndex].seperation = Vector3.zero;

            boidComputeData[boid.ComputeDataIndex].numOfFlocksNearby = 0;
        }

        int size = sizeof(float) * 5 * 3 + sizeof(int);

        ComputeBuffer computeBuffer = new ComputeBuffer(boidComputeData.Length, size);

        computeBuffer.SetData(boidComputeData);

        computeShader.SetBuffer(0, "boids", computeBuffer);

        int threadGroupCount = Mathf.CeilToInt(boidsCount / 64f);
        computeShader.Dispatch(0, threadGroupCount, 1, 1);

        computeBuffer.GetData(boidComputeData);

        for (int i = 0; i < boidComputeData.Length; i++)
        {
            BoidData boid = boids[i];
            ComputeBoidData data = boidComputeData[boid.ComputeDataIndex];

            boid.boid.avgPosition = data.cohesion;
            boid.boid.avgVelocity = data.alignment;
            boid.boid.seperation = data.seperation;
            boid.boid.numOfBoidNearby = data.numOfFlocksNearby;

            boid.boid.UpdateBoid();
        }

        computeBuffer.Dispose();
    }

    private List<BoidData> GetNearbyBoids(BoidData boidData, float radius)
    {
        List<BoidData> gameObjects = new List<BoidData>();

        for (int i = 0; i < boids.Length; i++)
        {
            BoidData boid = boids[i];

            if (boid.boid == boidData.boid) continue;

            if (Vector3.Distance(boidData.boid.transform.position, boid.boid.transform.position) <= radius) gameObjects.Add(boid);
        }

        return gameObjects;
    }

    private void BoundCheck(BoidData boidData)
    {
        Vector3 bottomLeft = cam.ScreenToWorldPoint(new Vector2(0, 0));
        Vector3 topRight = cam.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));

        if (boidData.boid.transform.position.x < bottomLeft.x)
        {
            boidData.boid.transform.position = new Vector2(topRight.x, boidData.boid.transform.position.y);
        }
        else if (boidData.boid.transform.position.x > topRight.x)
        {
            boidData.boid.transform.position = new Vector2(bottomLeft.x, boidData.boid.transform.position.y);
        }

        if (boidData.boid.transform.position.y < bottomLeft.y)
        {
            boidData.boid.transform.position = new Vector2(boidData.boid.transform.position.x, topRight.y);
        }
        else if (boidData.boid.transform.position.y > topRight.y)
        {
            boidData.boid.transform.position = new Vector2(boidData.boid.transform.position.x, bottomLeft.y);
        }
    }
}
*/