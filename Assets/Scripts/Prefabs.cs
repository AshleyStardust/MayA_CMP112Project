using UnityEngine;

//Simple script to ensure oil spill and explosion prefabs don't last forever
public class Prefabs : MonoBehaviour
{
    public float lifeTime = 2f;
    
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
}
