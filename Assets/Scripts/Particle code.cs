using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class Particlecode : MonoBehaviour
{
    public float repulsionForce = .5f;
    public float repulsionRadius = 5f;

    public int mapSize;
    public int particlePerColor;

    public Sprite sprite;

    public ColorAttraction[] colorAttractions;
    static int particleNumber;

    Particle[] particles;

    void Start()
    {
        particleNumber = colorAttractions.Length * particlePerColor;
        particles = new Particle[particleNumber];

        CreateParticles();
    }

    void Update()
    {
        foreach (Particle particleA in particles) {
            foreach (Particle particleB in particles) {
                GameObject objectA = particleA.gameObject;
                GameObject objectB = particleB.gameObject;

                float relX = objectB.transform.position.x;
                float relY = objectB.transform.position.y;
                float distanceX = relX - objectA.transform.position.x;
                float distanceY = relY - objectA.transform.position.y;
                if (distanceX > mapSize/2) {
                    relX-=mapSize;
                } else if (distanceX < -mapSize/2) {
                    relX+=mapSize;
                }
                if (distanceY > mapSize/2) {
                    relY-=mapSize;
                } else if (distanceY < -mapSize/2) {
                    relY+=mapSize;
                }

                if (objectA == objectB || Math.Abs(objectA.transform.position.x-relX) > 15 || Math.Abs(objectA.transform.position.y-relY) > 15) {
                    continue;
                }

                float distance = Vector3.Distance(objectA.transform.position, new Vector3(relX,relY,0f)) + .001f;
                float force = colorAttractions[particleA.colorIndex].attractionForces[particleB.colorIndex];
                force = (distance < repulsionRadius)?repulsionForce:force;

                AttractParticles(objectA, new Vector3(relX, relY, 0f), force, distance);

                float x = objectA.transform.position.x;
                float y = objectA.transform.position.y;

                if (objectA.transform.position.x > mapSize/2) {
                    x-=mapSize;
                }
                if (objectA.transform.position.x < -mapSize/2) {
                    x+=mapSize;
                }
                if (objectA.transform.position.y > mapSize/2) {
                    y-=mapSize;
                }
                if (objectA.transform.position.y < -mapSize/2) {
                    y+=mapSize;
                }
                objectA.transform.position = new Vector3(x,y,0f);
            }
        }
    }


    void CreateParticles()
    {
        for (int i = 0; i < colorAttractions.Length; i++) {
            for (int j = 0; j < particlePerColor; j++) {
                int x = UnityEngine.Random.Range(-mapSize/2, mapSize/2);
                int y = UnityEngine.Random.Range(-mapSize/2, mapSize/2);
                particles[i*particlePerColor+j] = new Particle(x, y, colorAttractions[i].particleColor, sprite, colorAttractions[i].colorIndex, i*particlePerColor+j);
            }
        }
    }

    void AttractParticles(GameObject objectA, Vector3 posB, float force, float distance)
    {
        Vector3 movementDirection = (posB - objectA.transform.position).normalized;
        objectA.transform.Translate(movementDirection * (force / distance) * Time.deltaTime, Space.World);
    }
}


public struct Particle
{
    public Color color;
    public int colorIndex;
    public GameObject gameObject;

    public Particle(int x, int y, Color color, Sprite sprite, int colorIndex, int index)
    {
        this.color = color;
        this.colorIndex = colorIndex;
        this.gameObject = new GameObject($"Particle{index}");
        this.gameObject.transform.parent = GameObject.Find("Particle Holder").transform;
        this.gameObject.transform.position = new Vector3(x, y, 0f);

        SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        Material material = new Material(Shader.Find("Sprites/Default"));
        material.color = color;
        spriteRenderer.material = material;
    }
}

[System.Serializable]
public struct ColorAttraction
{
    public Color particleColor;
    public int colorIndex;
    public List<float> attractionForces;

    // Optional constructor to initialize the list
    public ColorAttraction(Color color, int colorIndex)
    {
        particleColor = color;
        this.colorIndex = colorIndex;
        attractionForces = new List<float>();
    }
}