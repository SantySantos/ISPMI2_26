using UnityEngine;

[RequireComponent(typeof(Camera))]
public class SpeedLines : MonoBehaviour
{
    [SerializeField] private Transform target;          // your UFO
    [SerializeField] private float speed = 20f;
    [SerializeField] private float linesPerSecond = 40f;
    [SerializeField] private float thickness = 0.04f;
    [SerializeField] private float length = 3000f;
    [SerializeField] private float radius = 1.5f;       // match the UFO's width
    [SerializeField] private float behindOffset = 1f;   // how far behind the UFO
    [SerializeField] private Color color = new Color(0.7f, 0.85f, 1f, 0.5f);

    private ParticleSystem ps;

    private void Start()
    {
        var lines = new GameObject("SpeedLinesEffect");
        ps = lines.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(thickness * 0.5f, thickness);
        main.startColor = color;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = linesPerSecond;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = radius;
        shape.radiusThickness = 0.3f; // spawn near the rim

        Vector3 direction = -transform.forward * speed; // toward the camera
        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = direction.x;
        velocity.y = direction.y;
        velocity.z = direction.z;

        var rend = lines.GetComponent<ParticleSystemRenderer>();
        rend.renderMode = ParticleSystemRenderMode.Stretch;
        rend.lengthScale = length;
        rend.material = new Material(Shader.Find("Sprites/Default"));
    }

    private void LateUpdate()
    {
        var emission = ps.emission;
        emission.enabled = target != null && target.gameObject.activeInHierarchy;
        if (!emission.enabled) return;

        ps.transform.SetPositionAndRotation(
            target.position + transform.forward * behindOffset,
            transform.rotation);

        // live just long enough to reach the screen
        float depth = Vector3.Dot(ps.transform.position - transform.position, transform.forward);
        var main = ps.main;
        main.startLifetime = Mathf.Max(depth / speed, 0.1f);
    }
}