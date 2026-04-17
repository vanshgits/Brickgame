using UnityEngine;

public class Brick : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            CameraShake shake = Camera.main.GetComponent<CameraShake>();
            if (shake != null)
            {
                StartCoroutine(shake.Shake(0.1f, 0.08f));
            }

            GameManager.Instance.BrickDestroyed();
            Destroy(gameObject);
        }
    }
}