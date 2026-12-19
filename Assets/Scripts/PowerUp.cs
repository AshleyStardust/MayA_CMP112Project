using UnityEngine;

public class PowerUp : MonoBehaviour
{
    //Script to animate the power-ups to float up and down
    public float height = 0.25f;
    public float speed = 2f;
    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        //Power-up assets move up and down along the y axis to the specified height and at the specified speed
        float offset = Mathf.Sin(Time.time * speed) * height;
        transform.position = startPos + new Vector3(0, offset, 0);
    }
}
