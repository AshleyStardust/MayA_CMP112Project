using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public float height = 0.25f;
    public float speed = 2f;
    Vector3 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float offset = Mathf.Sin(Time.time * speed) * height;
        transform.position = startPos + new Vector3(0, offset, 0);
    }
}
