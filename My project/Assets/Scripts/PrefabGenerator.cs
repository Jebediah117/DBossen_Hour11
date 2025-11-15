using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefabGenerator : MonoBehaviour
{
    public GameObject prefab;
    public Vector3 spawnRange;
    public float spacing = 2f;
    // Start is called before the first frame update
    void Start()
    {
        for (int i=1; i <= 10; i++)
        {
            Vector3 spawnPosition = new Vector3(spawnRange.x + i * spacing, spawnRange.y,spawnRange.z);
            Instantiate<GameObject>(prefab, spawnPosition, Quaternion.identity);
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            Instantiate(prefab);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(prefab, transform.position, transform.rotation);
        }
    }
}
