using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 3f;

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (transform.position.x < -9f)
        {
            Destroy(gameObject);
        }
    }

}
