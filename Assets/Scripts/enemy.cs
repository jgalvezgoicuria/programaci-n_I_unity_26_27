using UnityEngine;

public class enemy : MonoBehaviour
{
    float speed = 0.1f;
    Vector3 pos_init;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        pos_init = this.transform.position;
        this.transform.position = new Vector3(pos_init.x + speed, pos_init.y, pos_init.z);

    }
}
