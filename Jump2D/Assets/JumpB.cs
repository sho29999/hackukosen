using UnityEngine;

public class PlayerJumpB : MonoBehaviour
{
    public float jumpHeight = 3.5f;   // 最高到達点
    public float jumpTime = 0.9f;   // 上昇→下降の合計時間

    private bool isJumping = false;
    private float timer = 0f;
    private Vector3 startPos;

    void Update()
    {
        if (isJumping)
        {
            timer += Time.deltaTime;
            float t = timer / jumpTime;

            // 放物線： -(t-1)^2 + 1 の形
            float height = 4 * jumpHeight * t * (1 - t);

            transform.position = startPos + Vector3.up * height;

            if (t >= 1f)
            {
                isJumping = false;
            }
        }
    }

    public void Jump()
    {
        if (isJumping) return;
        isJumping = true;
        timer = 0f;
        startPos = transform.position;
    }
}
