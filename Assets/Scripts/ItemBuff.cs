using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemBuff : MonoBehaviour
{
    public enum BuffType { Dash, DoubleJump, SpeedBoost }
    public BuffType type;
    public float multiplier = 1.5f; // Dùng cho SpeedBoost
    public float duration = 5f;   // Thời gian tác dụng của SpeedBoost

    private IEnumerator OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerMovement player = collision.GetComponent<PlayerMovement>();
            
            if (player != null)
            {
                // 1. Kích hoạt buff
                player.ActivateBuff(type, multiplier, duration);

                // 2. Chạy Animation "ăn"
                Animator anim = GetComponent<Animator>();
                if (anim != null) {
                    anim.SetTrigger("Collected");
                }
                yield return new WaitForSeconds(0.3f); 
                Destroy(gameObject);
            }
        }
    }
}
