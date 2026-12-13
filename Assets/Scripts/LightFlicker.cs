using UnityEngine;

// Makes a light flicker by changing its intensity with Perlin noise.
public class LightFlicker : MonoBehaviour
{
    [SerializeField] private float minIntensity = 1f;
    [SerializeField] private float maxIntensity = 3.5f;
    [SerializeField] private float speed = 6f;   // higher = faster flicker

    private Light lamp;
    private float seed;

    void Awake()
    {
        lamp = GetComponent<Light>();
        seed = Random.value * 100f;               // so lights don't flicker in sync
    }

    void Update()
    {
        // Perlin noise gives a smooth random value from 0 to 1
        float n = Mathf.PerlinNoise(seed, Time.time * speed);
        lamp.intensity = Mathf.Lerp(minIntensity, maxIntensity, n);
    }
}