using UnityEngine;

public class MovingHazardMover : MonoBehaviour
{
    [Tooltip("Choose a direction, for example X = 1, Y = 0, Z = 0 to move right")]
    [SerializeField] private Vector3 localDirection;

    [Tooltip("Choose how far the hazard travels from its starting point.")]
    [SerializeField, Min(0f)] private float travelDistance;
    
    [Tooltip("Choose how fast the hazard moves.")]
    [SerializeField, Min(0f)] private float moveSpeed;

    private Vector3 startLocalPosition; // remember our hazard origin position
    private Vector3 normalizedDirection; // Stores the direction in standard Lenght so speed works consistently
    private float elapsed; //Remember how much time has passed since movement began.
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startLocalPosition = transform.localPosition;
        normalizedDirection = localDirection.normalized; // Prepares the chose direction for steady movement.
    }

    // Update is called once per frame
    void Update()
    {
        if (travelDistance <= 0f || moveSpeed <= 0f || localDirection.sqrMagnitude <= 0f) // Here we can checking in the inspector setting will not start with -.
        {
            return;
        }
        elapsed += Time.deltaTime; 
        float distanceFromStart = Mathf.PingPong(elapsed * moveSpeed, travelDistance); // make the distance grow then shrink so the hazard go forth and back.
        transform.localPosition = startLocalPosition + normalizedDirection * distanceFromStart; // places the hazard along it chosen path from where it started 
    }
}
