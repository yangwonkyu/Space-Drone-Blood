using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    // Æø¹ß È¿°ú 
    Transform explosion;
    ParticleSystem expEffect;
    AudioSource expAudio;

    // Æø¹ß ¹üÀ§
    public float range = 30f;

    // Start is called before the first frame update
    void Start()
    {
       explosion = GameObject.Find("Explosion2 Variant").transform;
       expEffect = explosion.GetComponent<ParticleSystem>();
       //expAudio = explosion.GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        int droneLayer = LayerMask.NameToLayer("Drone");
        int bossLayer = LayerMask.NameToLayer("Boss");

        int combinedMask = (1 << droneLayer) | (1 << bossLayer);

        Collider[] hits = Physics.OverlapSphere(transform.position, range, combinedMask);

        foreach (Collider hit in hits)
        {
            float distance = Vector3.Distance(transform.position, hit.transform.position);

            if (hit.gameObject.layer == droneLayer)
            {
                int damage = 0;
                if (distance < 10f) damage = 50;
                else if (distance < 20f) damage = 40;
                else if (distance < 31f) damage = 20;

                if (damage > 0)
                {
                    DroneAI ai = hit.GetComponent<DroneAI>();
                    if (ai != null)
                        ai.OnDamageProcess(damage);
                }
            }
            else if (hit.gameObject.layer == bossLayer)
            {
                int damage = 0;
                if (distance < 10f) damage = 5;
                else if (distance < 20f) damage = 4;
                else if (distance < 31f) damage = 2;

                if (damage > 0)
                {
                    BossAI bai = hit.GetComponent<BossAI>();
                    if (bai != null)
                        bai.OnDamageProcess(damage);
                }
            }
        }

        explosion.position = transform.position;
        expEffect.Play();
        Destroy(gameObject);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
