using UnityEngine;

public class player : MonoBehaviour
{
    public Rigidbody rb;
    public int vida;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        rb = GetComponent<Rigidbody>();
        //rb.transform.localPosition = new Vector3(0, 50, 200);

    }

    // Update is called once per frame
    void Update(){
        
    }
}
