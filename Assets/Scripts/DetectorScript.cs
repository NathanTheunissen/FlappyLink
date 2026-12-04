using UnityEngine;

public class DetectorScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        var score = GameObject.FindAnyObjectByType<ScoreScript>();
        score.Increase();
    }
}
