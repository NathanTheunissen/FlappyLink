using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{
    public GameObject objectToSpawn;
    public float spawnInteral;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(Spawn), spawnInteral, spawnInteral);
    }

    // Update is called once per frame
    public void Spawn()
    {
        GameObject newObject = Instantiate(objectToSpawn, transform.position, Quaternion.identity);
    }
}
