using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Player : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip damageSource;
    private int coins = 0;
    public GameObject fireballPrefab;
    public Transform attackPoint;
    private int heallth = 10;
    public void TakeDamege(int damage) { heallth -= damage;
    print (heallth); 
        if (heallth > 0)
        {
            audioSource.PlayOneShot(damageSource);
        }
        else
        {
            int sceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(sceneIndex);
        }
    }
    public void CollektCoins() {
        coins++;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Instantiate(fireballPrefab,attackPoint.position, attackPoint.rotation);
        }

    }
}
