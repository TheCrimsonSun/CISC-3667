using UnityEngine;

public class bird : MonoBehaviour
{
    public float speed = 3f;

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        if (Mathf.Abs(transform.position.x) > 30f) Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Pin"))
        {
            Destroy(other.gameObject);
        }
    }
}
