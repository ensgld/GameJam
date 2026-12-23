using UnityEngine;
using UnityEngine.InputSystem; // InputValue sınıfını kullanabilmek için Input System namespace'ini ekliyoruz.

public class PlayerMovement : MonoBehaviour
{
    Vector2 moveInput; // Move (Hareket) eyleminin son değerini tutacak olan alan (field).
    Rigidbody2D body;    // Rigidbody2D referansını tutacak değişken
    Animator animator; // Animator'ı tutacak değişken

    BoxCollider2D feetCollider;       // Evren's feet: what he stands on
    int groundMask;      // the Ground layer as a layer mask (one bit per layer)
    int climbingMask;    // the Climbing layer as a layer mask
    int dangerMask;      // the Enemy and Hazards layers together, as one layer mask
    float gravityScaleAtStart;   // Evren's own Gravity Scale, from the Inspector
    bool isAlive = true;       // bir düşman onu yakaladığında false olur
    [SerializeField] float runSpeed = 10f; // Tam girdide saniyede gidilecek birim
    [SerializeField] float jumpSpeed = 25f; // Zıplama hızı (yukarı doğru fırlatma gücü)
    [SerializeField] float climbSpeed = 5f;  // units per second on a ladder
    [SerializeField] Vector2 deathKick = new Vector2(10f, 20f);   // his last velocity
    [SerializeField] GameObject bullet;   // the Bullet prefab: what Evren fires
    [SerializeField] Transform gun;       // the Gun child: where the stars appear



    static readonly int IsRunningHash = Animator.StringToHash("isRunning");
    static readonly int IsClimbingHash = Animator.StringToHash("isClimbing");
    static readonly int DyingHash = Animator.StringToHash("dying");   // a trigger

    void Start()
    {
        body = GetComponent<Rigidbody2D>(); // Bileşeni bul ve değişkene kaydet
        animator = GetComponent<Animator>(); // Bileşeni bul ve kaydet
        feetCollider = GetComponent<BoxCollider2D>();   // tek Box Collider 2D olduğu için doğrudan bulur
        groundMask = LayerMask.GetMask("Ground");   // look the layer up once
        climbingMask = LayerMask.GetMask("Climbing");
        dangerMask = LayerMask.GetMask("Enemy", "Hazards");
        gravityScaleAtStart = body.gravityScale;   // before any ladder changes it
    }

    void Update()
    {
        if (!isAlive) return;   // caught: nothing below runs any more
        Run(); // Her karede Run metodunu çağır
        FlipSprite(); // Her karede sprite'ı döndürmeyi kontrol et
        ClimbLadder();
        Die();   // last: has an enemy touched him? 
    }

    void ClimbLadder()
    {
        // Not touching anything on the Climbing layer? Then this is not a ladder:
        // leave the method and let Run and gravity do their usual work.
        if (!feetCollider.IsTouchingLayers(climbingMask))
        {
            body.gravityScale = gravityScaleAtStart;
            animator.SetBool(IsClimbingHash, false);   // off the ladder: not climbing
            return;
        }

        // On a ladder, the y of the input decides the vertical speed. The
        // horizontal speed stays whatever Run has just set.
        Vector2 climbVelocity = new Vector2(body.linearVelocity.x,
                                            moveInput.y * climbSpeed);
        body.linearVelocity = climbVelocity;
        body.gravityScale = 0f;   // no gravity on a ladder, so Evren stays put

        animator.SetBool(IsClimbingHash, true);   // first attempt
        // The climbing animation plays only while Evren moves up or down.
        animator.SetBool(IsClimbingHash, IsMovingVertically());
    }


    // The same test for the y velocity, used by ClimbLadder.
    bool IsMovingVertically()
    {
        return Mathf.Abs(body.linearVelocity.y) > Mathf.Epsilon;
    }
    void Run()
    {
        // Yatay hıza girdi karar verir; dikey hız ise fiziğin (yerçekimi, zıplama vb.) belirlediği değerde kalır.
        Vector2 playerVelocity = new Vector2(moveInput.x * runSpeed, body.linearVelocity.y);
        body.linearVelocity = playerVelocity;
        animator.SetBool(IsRunningHash, IsMovingHorizontally());
    }

    void FlipSprite()
    {
        // Yalnızca hareket halindeyken dön, böylece son koştuğu yöne bakmaya devam eder.
        if (IsMovingHorizontally())
        {
            // Scale x = 1 sağa, -1 sola bakar. Mathf.Sign 1 veya -1 verir.
            float direction = Mathf.Sign(body.linearVelocity.x); //
            transform.localScale = new Vector3(direction, 1f, 1f); //
        }
    }


    // Player Input, Move değeri değiştiğinde bu mesajı gönderir.
    // Oyuncu tuşu bıraktığında ise değeri (0, 0) olarak bir kez daha gönderir.
    void OnMove(InputValue value)
    {
        if (!isAlive) return;   // no new input once he is caught
        moveInput = value.Get<Vector2>(); // Gelen InputValue'nun içindeki Vector2 değerini okuyup moveInput değişkenine kopyalıyoruz.

    }

    void OnJump(InputValue value)
    {
        if (!isAlive) return;   // a caught explorer does not jump either

        // Not touching the Ground layer? Then leave the method: no jump.
        if (!feetCollider.IsTouchingLayers(LayerMask.GetMask("Ground"))) return;

        if (value.isPressed) // Tuşa basıldı mı kontrolü (bırakıldığında çalışmasını engeller)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpSpeed); // Dikey hızı jumpSpeed'e eşitle, yatay hızı (koşma) aynen koru.
        }
    }


    // Player Input sends this message when the Attack button is pressed:
    // the left mouse button or Enter.
    void OnAttack(InputValue value)
    {
        if (!isAlive) return;   // nor does he shoot

        // A new copy of the Bullet prefab, at the gun, turned the way Evren is.
        Instantiate(bullet, gun.position, transform.rotation);
    }


    // One test, used by Run and FlipSprite. Mathf.Epsilon is the smallest
    // positive float, so this simply means "the x velocity is not 0".
    bool IsMovingHorizontally()
    {
        return Mathf.Abs(body.linearVelocity.x) > Mathf.Epsilon;
    }

    public bool IsAlive()
    {
        return isAlive;
    }

    public void KillPlayer()
    {
        if (!isAlive) return;   // already dead, don't do it again

        isAlive = false;   // from now on Update, OnMove and OnJump stop at once
        animator.SetTrigger(DyingHash);   // Any State -> Dying
        body.gravityScale = gravityScaleAtStart;
        // he may have died on a ladder
        body.linearVelocity = deathKick;
        // up and awa
        GetComponent<SpriteRenderer>().color = Color.red;

        // Can ve sahne yönetimi GameSession'ın işi: onu bul ve ölümü bildir.
        GameSession session = FindAnyObjectByType<GameSession>();
     if (session != null)
    {
      session.RecordDeathLocation(transform.position);
       session.ProcessPlayerDeath();
    }





    }
    void Die()
    {
        // Is any of Evren's colliders, body or feet, touching an enemy or a hazard?
        // The Rigidbody 2D asks all of them at once. No? Then all is well.
        if (!body.IsTouchingLayers(dangerMask)) return;

        KillPlayer();   // ölüm işlemleri
    }



}