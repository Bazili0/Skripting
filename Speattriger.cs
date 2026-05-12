using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Speattriger : MonoBehaviour
{ public float timeSkale = 3;
    private void OnTriggerEnter(Collider other)
    {
        other.GetComponent<FirstPersonMovement>().runSpeed *= timeSkale;


    }
    private void OnTriggerExit(Collider other)
    {
        other.GetComponent<FirstPersonMovement>().runSpeed /= timeSkale;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
