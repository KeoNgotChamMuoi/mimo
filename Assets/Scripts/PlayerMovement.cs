using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;
    private float defaultSpeed;
    public float jumpForce = 12f;
    private float moveInput;
    private bool hasDashedInAir = false;

    [Header("Abilities Status")]
    public bool canDashAbility = false;      // Phải ăn item mới có
    public bool canDoubleJumpAbility = false; // Phải ăn item mới có
    
    [Header("Dash Settings")]
    public float dashForce = 24f;
    public float dashTime = 0.2f;
    public float dashCooldown = 1f;
    private bool canDash = true; 
    private bool isDashing;

    [Header("Physics & Grounding")]
    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    public Transform groundCheck;
    public float checkRadius = 0.2f;
    public LayerMask whatIsGround;
    private int extraJumps;
    [Header("Save System")]
    private Vector2 respawnPoint; // Lưu tọa độ điểm hồi sinh
    [Header("Trap Settings")]
    public float respawnDelay = 0.5f; // Thời gian chờ trước khi hồi sinh
    [Header("Game State")]
    private bool isFinished = false;
    void Start() {
        Time.timeScale = 1f;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        defaultSpeed = moveSpeed;
        respawnPoint = transform.position; // Khởi tạo điểm hồi sinh ban đầu
    }

    void Update() {
        if (isDashing) return; // Nếu đang dash thì không nhận input di chuyển khác

        moveInput = Input.GetAxisRaw("Horizontal");
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, whatIsGround);
        RaycastHit2D hit = Physics2D.BoxCast(groundCheck.position, new Vector2(0.05f, 0.1f), 0, Vector2.down, 0.1f, whatIsGround);
        isGrounded = hit.collider != null;

        if (isGrounded) {
            hasDashedInAir = false; 
            extraJumps = 1;
        }
        
        if (isGrounded) extraJumps = 1;
        if (isFinished) {
            rb.velocity = new Vector2(0, rb.velocity.y);
            return;
        }

        // Logic Nhảy
        if (Input.GetKeyDown(KeyCode.Space)) {
            if (isGrounded) {
                Jump();
            } else if (canDoubleJumpAbility && extraJumps > 0) {
                Jump();
                extraJumps--;
                anim.SetTrigger("DoubleJump");
            }
        }

        // Logic Dash (Nhấn Shift Trái)
        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash && canDashAbility && !hasDashedInAir) {
            StartCoroutine(PerformDash());
        }

        UpdateAnimations();
        Flip();
    }

    void FixedUpdate() {
        if (isDashing) return;
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    void Jump() {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
    }

    // --- HỆ THỐNG BUFF ---
    public void ActivateBuff(ItemBuff.BuffType type, float mult, float dur) {
        switch (type) {
            case ItemBuff.BuffType.Dash:
                canDashAbility = true;
                break;
            case ItemBuff.BuffType.DoubleJump:
                canDoubleJumpAbility = true;
                break;
            case ItemBuff.BuffType.SpeedBoost:
                StartCoroutine(SpeedBoostCoroutine(mult, dur));
                break;
        }
    }

    IEnumerator SpeedBoostCoroutine(float mult, float dur) {
        moveSpeed = defaultSpeed * mult;
        yield return new WaitForSeconds(dur);
        moveSpeed = defaultSpeed;
    }
    
    IEnumerator PerformDash() {
        canDash = false;
        isDashing = true;

        if (!isGrounded) {
            hasDashedInAir = true;
        }
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0; // Tắt trọng lực khi dash để bay ngang
        
        rb.velocity = new Vector2(transform.localScale.x * dashForce, 0);
        
        yield return new WaitForSeconds(dashTime);
        
        rb.gravityScale = originalGravity;
        isDashing = false;
        
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    void Flip() {
        if (moveInput > 0) transform.localScale = new Vector3(3, 3, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-3, 3, 1);
    }

    void UpdateAnimations() {
        anim.SetFloat("Speed", Mathf.Abs(moveInput));
        anim.SetBool("isGrounded", isGrounded);
    }
    // Hàm xử lý va chạm với Checkpoint và Trap
    void OnTriggerEnter2D(Collider2D collision) {
        Animator checkpointAnim = collision.GetComponent<Animator>();
        // Nếu chạm vào điểm Save
        if (collision.CompareTag("Checkpoint")) {
            respawnPoint = collision.transform.position; // Cập nhật điểm lưu mới
            Debug.Log("Đã lưu điểm Checkpoint!");
            if (checkpointAnim != null) {
                checkpointAnim.SetTrigger("Activate");
            }
        }
        
        // Nếu chạm vào bẫy (Trap)
        if (collision.CompareTag("Trap")) {
            StartCoroutine(Respawn());
        }
        // Nếu chạm vào đích (Finish)
        if (collision.CompareTag("Finish")) {
            if (checkpointAnim != null) {
                checkpointAnim.SetTrigger("Activate");
            }
            WinGame();
    }
    }

    IEnumerator Respawn() {
        // Tắt các hoạt động của nhân vật khi chết (tùy chọn)
        rb.velocity = Vector2.zero;
        
        // Hiệu ứng chờ một chút cho người chơi kịp nhìn
        yield return new WaitForSeconds(0.5f);
        
        // Đưa nhân vật về điểm lưu gần nhất
        transform.position = respawnPoint;
    }
    void WinGame() {
        if (isFinished) return;
        Debug.Log("Chúc mừng! Bạn đã về đích.");
        rb.velocity = Vector2.zero;
        rb.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings) {
            SceneManager.LoadScene(nextSceneIndex);
        } else {
            Debug.Log("Đây là màn cuối cùng rồi!");
        }
    }
    IEnumerator HandleDeath()
    {
        Debug.Log("Ouch! Trúng bẫy rồi.");

        // 1. Tạm thời dừng mọi chuyển động của nhân vật
        rb.velocity = Vector2.zero;
        rb.simulated = false; // Vô hiệu hóa vật lý để không bị rơi tiếp khi đang chờ

        // 2. Kích hoạt Animation chết
        // anim.SetTrigger("Die");

        // 3. Đợi một khoảng thời gian ngắn
        yield return new WaitForSeconds(respawnDelay);

        // 4. Đưa nhân vật về điểm lưu (Checkpoint)
        transform.position = respawnPoint;

        // 5. Kích hoạt lại vật lý và di chuyển
        rb.simulated = true;
    }
}