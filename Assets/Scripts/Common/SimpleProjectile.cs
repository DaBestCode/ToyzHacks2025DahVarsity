// Assets/Scripts/Common/SimpleProjectile.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleProjectile : MonoBehaviour
{
    public int damage = 10;
    public float lifeSeconds = 6f;

    private void Start()
    {
        Destroy(gameObject, lifeSeconds);
    }

    private void OnCollisionEnter(Collision collision)
    {
        var h = collision.gameObject.GetComponent<HealthComponent>();
        if (h != null)
        {
            h.ApplyDamage(damage);
        }
        Destroy(gameObject);
    }
}
