using Unity.Mathematics;
using UnityEngine;

public class raptor_generator : MonoBehaviour
{
    public GameObject myPrefab;
    public int n_enemies = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float x = 0;
        float y = 0;
        for (int i = 0; i < n_enemies; i++){
            x = 200 * math.sin(((float)i / n_enemies) * (2 * math.PI));
            y = 200 * math.cos(((float)i / n_enemies) * (2 * math.PI));

            Instantiate(myPrefab, new Vector3(x, y, 0), Quaternion.identity);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
