// Assets/Scripts/CyberPhoenix/CyberPhoenixController.cs
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// High-level controller for the CyberPhoenix hero.
/// - Fires projectiles
/// - Dash with trail
/// - Toggle flight (wings VFX + aerial movement)
/// - Phoenix Rebirth (one-time passive revive)
///
/// Hook this to the Player GameObject (with CharacterController) or use it on a prefab.
/// Requires: PlayerInput on same root with a "Powers" action map (Power1..Power4) or custom bindings.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class CyberPhoenixController : MonoBehaviour
{
    [Header("References")]
    public PlayerInput playerInput;
    public Animator animator; // avatar animator
    public Transform firePoint;
    public GameObject fireballPrefab;
    public GameObject wingVFX;
    public GameObject dashTrailPrefab;
    public GameObject rebirthExplosionPrefab;

    [Header("Movement / Abilities")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.18f;
    public float fireballSpeed = 22f;
    public float flightMoveSpeed = 6f;
    public float teleportDistance = 0f; // not used here, reserved

    [Header("Rebirth")]
    public int maxHealth = 100;
    public int rebirthHealthRestore = 40;

    private CharacterController cc;
    private HealthComponent health;
    private bool isDashing;
    private float dashTimer;
    private Vector3 dashDirection;
    private bool isFlying;
    private GameObject dashTrailInstance;
    private bool rebirthAvailable = true;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (playerInput == null) playerInput = GetComponent<PlayerInput>();
        health = GetComponent<HealthComponent>();
        if (health == null) health = gameObject.AddComponent<HealthComponent>();
        health.SetMaxHealth(maxHealth);

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        if (playerInput == null) return;
        var map = playerInput.actions.FindActionMap("Powers", true);
        map["Power1"].performed += OnFire;
        map["Power2"].performed += OnDash;
        map["Power3"].performed += OnToggleFlight;
        // Power4 is passive (rebirth) — not bound to input, but we expose a manual trigger for testing
        map["Power4"].performed += OnManualRebirthTrigger;
    }

    private void OnDisable()
    {
        if (playerInput == null) return;
        var map = playerInput.actions.FindActionMap("Powers", false);
        if (map == null) return;
        map["Power1"].performed -= OnFire;
        map["Power2"].performed -= OnDash;
        map["Power3"].performed -= OnToggleFlight;
        map["Power4"].performed -= OnManualRebirthTrigger;
    }

    private void Update()
    {
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            cc.Move(dashDirection * dashSpeed * Time.deltaTime);
            if (dashTimer <= 0f) EndDash();
        }

        // simple flight control when enabled (uses Unity input as fallback for demo)
        if (isFlying)
        {
            Vector2 move = Vector2.zero;
            if (playerInput != null)
            {
                // try to get from default action "Move" if present
                var moveAction = playerInput.actions.FindAction("Move", false);
                if (moveAction != null) move = moveAction.ReadValue<Vector2>();
            }
            // fallback to Input.GetAxis for editor convenience
            if (move == Vector2.zero)
                move = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

            Vector3 forward = transform.forward * move.y + transform.right * move.x;
            Vector3 upMotion = Vector3.up * (Input.GetKey(KeyCode.Space) ? 1f : (Input.GetKey(KeyCode.LeftControl) ? -1f : 0f));
            cc.Move((forward.normalized * flightMoveSpeed + upMotion) * Time.deltaTime);
        }

        // monitor health for rebirth trigger
        if (rebirthAvailable && health.CurrentHealth <= 0)
        {
            StartCoroutine(PerformRebirth());
        }
    }

    #region Abilities
    private void OnFire(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (fireballPrefab == null || firePoint == null) return;
        if (animator) animator.SetTrigger("Cast");
        var go = Instantiate(fireballPrefab, firePoint.position, Quaternion.LookRotation(transform.forward));
        var rb = go.GetComponent<Rigidbody>();
        if (rb) rb.velocity = transform.forward * fireballSpeed;
        Destroy(go, 6f);
    }

    private void OnDash(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (isDashing) return;
        isDashing = true;
        dashTimer = dashDuration;
        dashDirection = new Vector3(transform.forward.x, 0, transform.forward.z).normalized;
        if (animator) animator.SetTrigger("Dash");
        if (dashTrailPrefab)
            dashTrailInstance = Instantiate(dashTrailPrefab, transform.position, Quaternion.identity, transform);
    }

    private void EndDash()
    {
        isDashing = false;
        if (dashTrailInstance) Destroy(dashTrailInstance);
    }

    private void OnToggleFlight(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        isFlying = !isFlying;
        if (animator) animator.SetBool("IsFlying", isFlying);
        if (wingVFX) wingVFX.SetActive(isFlying);
    }

    private void OnManualRebirthTrigger(InputAction.CallbackContext ctx)
    {
        // For testing: manually invoke rebirth when player presses Power4
        if (!ctx.performed) return;
        if (rebirthAvailable && health.CurrentHealth <= 0)
            StartCoroutine(PerformRebirth());
    }
    #endregion

    private IEnumerator PerformRebirth()
    {
        rebirthAvailable = false;
        // optional delay / death animation time
        if (animator) animator.SetTrigger("Rebirth");
        // spawn rebirth explosion VFX
        if (rebirthExplosionPrefab) Instantiate(rebirthExplosionPrefab, transform.position, Quaternion.identity);
        // restore health
        health.SetHealth(rebirthHealthRestore);
        yield return null;
    }
}
