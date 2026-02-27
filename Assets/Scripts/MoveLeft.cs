using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 10f;
    public PlayerController player;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject go = GameObject.Find("Player");
        if(go != null)
        {
            player = go.GetComponent<PlayerController>(); 
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        
        if (player != null && player.isGameOver == false)
        {
            transform.Translate(speed * Time.deltaTime * Vector3.left);
        }
        
    }
}
