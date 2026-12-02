using UnityEngine;

public class PillarMovementScript : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;


    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);
    }

    private void Awake()
    {
        Debug.Log($"Movement attached to: {gameObject.name}", gameObject);
    }
}
