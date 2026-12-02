using UnityEngine;

public class PillarMovementScript : MonoBehaviour
{

    [SerializeField] private float moveSpeed = 3f;
    private Camera camera;

    private void Update()
    {
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);

        Vector3 viewport = camera.WorldToViewportPoint(transform.position);
        if (viewport.x < -0.2f)
        {
            Destroy(gameObject);
        }
    }

    private void Awake()
    {
        Debug.Log($"Movement attached to: {gameObject.name}", gameObject);
        camera = Camera.main;
    }

    //    public static void Destroy(Object obj, float it)
}
