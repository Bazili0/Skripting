using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enami : MonoBehaviour
{
    public float speed;
    public Transform target;
    private int playerDamage;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position =
            Vector3.MoveTowards(transform.position,
            target.position, speed * Time.deltaTime);
        transform.LookAt(transform.position);
    }
    private void OnTrigerEnter (Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null ) { player.TakeDamege(playerDamage); }
        
    }   
}

