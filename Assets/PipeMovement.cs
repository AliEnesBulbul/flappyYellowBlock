using UnityEngine;

public class PipeMovement : MonoBehaviour
{

    [SerializeField] private float speed = 500f;

      void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if(transform.position.x < -1800f)
        {
            Destroy(gameObject);
        }
    }
}
