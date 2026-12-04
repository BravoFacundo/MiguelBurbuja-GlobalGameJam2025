using UnityEngine;

// Swings the tie around its pivot (the knot) against the player's movement, like a damped spring.
public class TieSwing : MonoBehaviour
{
    [Header("Swing")]
    [Tooltip("How much the velocity pushes the tie away from hanging down.")]
    [SerializeField] float dragAmount = 0.6f;
    [SerializeField] float maxAngle = 75f;
    [Tooltip("How fast the tie goes to its target angle.")]
    [SerializeField] float stiffness = 60f;
    [Tooltip("How fast the wobble calms down.")]
    [SerializeField] float damping = 6f;

    [Header("References")]
    [SerializeField] Rigidbody2D body;

    private float angle;
    private float angularVelocity;

    private void Awake()
    {
        if (body == null) body = GetComponentInParent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        angle = 0f;
        angularVelocity = 0f;
    }

    private void Update()
    {
        // The tie hangs down and trails opposite to the movement
        Vector2 hangDirection = Vector2.down - body.velocity * dragAmount;
        float targetAngle = Mathf.Clamp(Vector2.SignedAngle(Vector2.down, hangDirection), -maxAngle, maxAngle);

        angularVelocity += (targetAngle - angle) * stiffness * Time.deltaTime;
        angularVelocity *= Mathf.Exp(-damping * Time.deltaTime);
        angle += angularVelocity * Time.deltaTime;

        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}
