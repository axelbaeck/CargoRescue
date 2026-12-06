
using System.Collections.Generic;
using UnityEngine;


public class Vortex : MonoBehaviour
{
    public GameObject Droplet;
    public float Spawns = 400f;   // Spawns per second
    public float lifetime = 5f;
    public float startSpeed = 3f;
    public float cone = 20f;
    public float Lift = 1.2f;
    public float Wind = 1f;
    public float WindIncrease = .5f;
    public float ForceIn = 20f;

    private class Droplets
    {
        public Rigidbody rb;
        public float deathTime;
    }
    private List<Droplets> droplets = new List<Droplets>();

    private float spawnTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        spawnTimer += Time.deltaTime;
        
        while (spawnTimer >= 1f/ Spawns)
        {
            spawnTimer -= 1f/Spawns;
            Spawn();
        }

        for (int i = droplets.Count -1; i >=0; i--)
        {
            Droplets d = droplets[i];
            if (Time.time >= d.deathTime)
            {
                Destroy(d.rb.gameObject);
                droplets.RemoveAt(i);
            }
        }
    }



    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 axis = transform.position;

        foreach (Droplets d in droplets)
        {
            Vector3 p = d.rb.position - axis;
            float h = p.y;
            Vector2 flat = new Vector2 (p.x, p.z);
            float r = flat.magnitude;

        Vector3 Liftforce = Vector3.up * Lift;

        if (r > 0.001f)
            {
                Vector3 round = new Vector3(-p.z, 0f, p.x) / r ;
                Liftforce  += round * (Wind+WindIncrease * Mathf.Max(h,0f));

                Vector3 inward = new Vector3 (-p.x, 0f, -p.z) /r;
                Liftforce += inward * ForceIn;

            }
            d.rb.AddForce(Liftforce);
        }
        
    }


    void Spawn()
{
    GameObject drop = Instantiate(Droplet,transform.position,Quaternion.identity, this.transform);
    Rigidbody rb = drop.GetComponent<Rigidbody>();

    float tilt = Random.Range(0f, cone);
    float azimuth = Random.Range(0f, 360f);

    Vector3 dir = Quaternion.AngleAxis(azimuth, Vector3.up)*Quaternion.AngleAxis(tilt, Vector3.right)* Vector3.up;

    rb.AddForce(dir*startSpeed*rb.mass, ForceMode.Impulse);

    droplets.Add(new Droplets {rb = rb, deathTime = Time.time + lifetime});
}

}