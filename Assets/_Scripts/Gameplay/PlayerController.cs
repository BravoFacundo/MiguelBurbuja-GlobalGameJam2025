using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Configuration")]
    public bool canMove;
    public bool micInput;
    [SerializeField] float blowForce = 0.1f;
    [SerializeField] float blowCooldown = 0.5f;
    [SerializeField] float blowStamina = 250;
    [SerializeField] float blowCost = 100;
    [Tooltip("Air recovered per frame at 60 FPS. Time based: same speed at any frame rate.")]
    [SerializeField] float staminaRecoveryRate = 1;
    [Tooltip("After grabbing an inhaler, the next blow doesn't use air.")]
    [SerializeField] bool freeBlowAfterInhaler = true;
    [Tooltip("The first blow of each level (and each retry) doesn't use air.")]
    [SerializeField] bool freeFirstBlow = true;
    private bool canBlow = true;
    private bool freeBlow;
    float maxStamina;
    private Vector3 defaultScale;
    public bool LevelEnded { get; private set; } // Dead or absorbed by the goal: ignore hits until the next level

    [Header("Random Force")]
    float minInterval = 0.3f;
    float maxInterval = 1.0f;
    private float nextForceTime;

    [Header("Collision")]
    [SerializeField] LayerMask collisionLayer;
    [SerializeField] float wallDetectionDistance = .75f;
    [SerializeField] bool isCloseToWall;
    [SerializeField] bool lastCloseToWallValue;

    [Header("Sprites")]
    [SerializeField] Sprite defaultSprite;
    [SerializeField] Sprite tenseSprite;
    [SerializeField] Sprite deathSprite;
    private SpriteRenderer spriteRenderer;
    public SpriteRenderer SpriteRenderer => spriteRenderer;

    [Header("Sounds")]
    [SerializeField] AudioClip popSFX;
    [SerializeField] AudioClip inhalerSFX;
    [Tooltip("Plays together with the inhaler sound.")]
    [SerializeField] AudioClip inhalerPuffSFX;

    [Header("Death")]
    [Tooltip("The bubble swells up to this size before popping, like the buttons.")]
    [SerializeField] float deathGrowScale = 1.3f;
    [SerializeField] float deathGrowTime = 0.4f;

    [Header("Prefabs")]
    [SerializeField] GameObject blowObjectPrefab;

    [Header("Local References")]
    private Rigidbody2D rb;

    [Header("References")]
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private HUDManager uiManager;
    [SerializeField] private MusicManager musicManager;
    [SerializeField] ConfigurationManager micConfig;

    private void Awake()
    {
        levelManager = GameObject.FindWithTag("Levels").GetComponent<LevelManager>();
        GameObject managers = GameObject.FindGameObjectWithTag("Managers");       
        uiManager = managers.GetComponentInChildren<HUDManager>();
        musicManager = managers.GetComponentInChildren<MusicManager>();
        micConfig = FindObjectOfType<ConfigurationManager>();

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        defaultScale = transform.localScale;

        FindObjectOfType<ConfigurationManager>().OnMicrophoneStateChanged += Handle_MicState;
    }

    private void Start()
    {
        lastCloseToWallValue = isCloseToWall;
        maxStamina = blowStamina;
        
        uiManager.SetBlowBarDefaultValue(maxStamina);
    }

    private void Update()
    {
        if (canMove)
        {
            Handle_RandomForce();
            Handle_InputModes();
        }
        Handle_Collision();
        Handle_BlowStamina();
    }

    private void Handle_Collision()
    {
        bool prevState = isCloseToWall;
        isCloseToWall = Physics2D.OverlapCircle(transform.position, wallDetectionDistance, collisionLayer) != null;
        if (prevState == isCloseToWall) return;

        if (isCloseToWall)
        {
            spriteRenderer.sprite = tenseSprite;
            musicManager.EnableTenseTrack();
        }
        else
        {
            spriteRenderer.sprite = defaultSprite;
            musicManager.DisableTenseTrack();
        }
    }

    private void Handle_RandomForce()
    {
        nextForceTime -= Time.deltaTime;
        if (nextForceTime <= 0f)
        {
            Vector2 randomDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
            rb.AddForce(.1f * blowForce * randomDirection, ForceMode2D.Impulse);

            nextForceTime = Random.Range(minInterval, maxInterval);
        }
    }

    private void Handle_BlowStamina()
    {
        blowStamina = Mathf.Min(blowStamina + staminaRecoveryRate * 60f * Time.deltaTime, maxStamina);
        uiManager.SetBlowBarValue(blowStamina);
    }

    private void Handle_InputModes()
    {
        if ((blowStamina >= blowCost || freeBlow) && canBlow)
        {
            Handle_Inputs();
        }
    }
    private void Handle_Inputs()
    {
        bool usingMic = micConfig != null && micConfig.micEnabled; // Driven by the microphone toggle in Configuration
        if (!usingMic)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) Blow(Vector2.left);
            else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) Blow(Vector2.right);
            else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) Blow(Vector2.up);
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) Blow(Vector2.down);
        }
        else
        {
            if (micInput)
            {
                if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) Blow(Vector2.left);
                else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) Blow(Vector2.right);
                else if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) Blow(Vector2.up);
                else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) Blow(Vector2.down);
            }            
        }
    }
    private void Handle_MicState(bool isInputActive) => micInput = isInputActive;

    void Blow(Vector2 blowDirection)
    {
        StartCoroutine(nameof(BlowCooldown));
        rb.AddForce(blowDirection * blowForce, ForceMode2D.Impulse);
        bool wasFree = freeBlow;
        if (freeBlow) freeBlow = false;
        else blowStamina -= blowCost;

        GameObject newBlowObject = Instantiate(blowObjectPrefab, transform.position , Quaternion.identity);
        BlowObject newBlowObjectScript = newBlowObject.GetComponent<BlowObject>();
        newBlowObjectScript.playerPos = transform;
        newBlowObjectScript.blowDirection = blowDirection;
        newBlowObjectScript.timeAlive = 0.75f;
        if (!wasFree && blowStamina <= blowCost) newBlowObjectScript.startTired = true;
    }
    private IEnumerator BlowCooldown()
    {
        canBlow = false; micInput = false;
        yield return new WaitForSeconds(blowCooldown);
        canBlow = true;
    }

    //---------- PLAYER STATES ------------------------------------------------------------------------------------------------------------------

    private IEnumerator Player_Die()
    {
        LevelEnded = true;
        StartCoroutine(levelManager.PlayerDie());
        rb.constraints = RigidbodyConstraints2D.FreezePosition;
        spriteRenderer.sprite = deathSprite;

        // Swells up, then pops
        Vector3 startScale = transform.localScale;
        Vector3 endScale = startScale * deathGrowScale;
        for (float time = 0f; time < deathGrowTime; time += Time.deltaTime)
        {
            float t = time / deathGrowTime;
            transform.localScale = Vector3.Lerp(startScale, endScale, t * t); // Accelerates right before popping
            yield return null;
        }
        levelManager.SendPlayerToPool();
        SoundManager.PlaySoundAndDestroy(popSFX);
        yield return new WaitForSeconds(1f);
    }

    // Called by Goal: stop the player so the goal can animate it into the hole
    public void StartGoalAbsorb()
    {
        LevelEnded = true;
        canMove = false;
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
    }
    public void FinishGoal() => levelManager.PlayerReachedGoal();

    // Every level (and every retry) starts with the air bar full
    public void RefillAir()
    {
        if (maxStamina <= 0f) maxStamina = blowStamina; // Before Start ran
        blowStamina = maxStamina;
        freeBlow = freeFirstBlow;
        uiManager.SetBlowBarValue(blowStamina);
    }

    // Called by LevelManager before the player is placed in a new level
    public void ResetForLevel()
    {
        LevelEnded = false;
        RefillAir();
        rb.isKinematic = false;
        rb.velocity = Vector2.zero;
        transform.localScale = defaultScale;
        spriteRenderer.sprite = defaultSprite;
        Color color = spriteRenderer.color;
        spriteRenderer.color = new Color(color.r, color.g, color.b, 1f);
    }

    // Inhaler: fills the air at once (and the next blow is free, if enabled). It comes back after a while
    private void Player_Recharge(PowerUp inhaler)
    {
        blowStamina = maxStamina;
        freeBlow = freeBlowAfterInhaler;
        StopCoroutine(nameof(BlowCooldown)); // Can blow again right away
        canBlow = true;
        if (inhalerSFX != null) SoundManager.PlaySoundAndDestroy(inhalerSFX);
        if (inhalerPuffSFX != null) SoundManager.PlaySoundAndDestroy(inhalerPuffSFX);
        inhaler.Consume();
    }

    //---------- COLLISIONS ------------------------------------------------------------------------------------------------------------------

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (LevelEnded) return;
        if (collision.gameObject.layer == LayerMask.NameToLayer("Colliders"))
            StartCoroutine(nameof(Player_Die));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PowerUp") && !LevelEnded)
        {
            PowerUp inhaler = collision.GetComponentInParent<PowerUp>();
            if (inhaler != null && inhaler.IsAvailable) Player_Recharge(inhaler);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Wind"))
        {
            Vector2 windDir = collision.GetComponentInParent<Wind>().windDirection;
            rb.AddForce(.01f * blowForce * windDir, ForceMode2D.Impulse);
        }
    }

}
