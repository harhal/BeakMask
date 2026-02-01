using UnityEngine;

public class LeechEngine : MonoBehaviour
{
    Rigidbody2D body;
    Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        anim.SetFloat("AnimOffset", Random.value * 10);
    }

    // Update is called once per frame
    void Update()
    {
        body.AddForce(Random.insideUnitCircle * 0.2f);
        anim.SetFloat("SpeedMod", 0.2f + Random.value);
    }
}
