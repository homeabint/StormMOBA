using UnityEngine;

public class PlayerHero : MonoBehaviour
{
    public Combatant body;
    Vector2 moveInput;
    bool attackHeld;
    float skill1Ready, skill2Ready, ultimateReady;
    Camera cam;

    void Start() { body = GetComponent<Combatant>(); cam = Camera.main; }
    void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.GameOver || !body.IsAlive) return;
        ReadInput();
        Vector3 dir = new Vector3(moveInput.x, 0, moveInput.y);
        if (dir.sqrMagnitude > 0.02f)
        {
            transform.position += dir.normalized * body.moveSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 12f * Time.deltaTime);
        }
        if (attackHeld || Input.GetKey(KeyCode.Space)) BasicAttack();
        if (Input.GetKeyDown(KeyCode.Alpha1)) SkillOne();
        if (Input.GetKeyDown(KeyCode.Alpha2)) SkillTwo();
        if (Input.GetKeyDown(KeyCode.Alpha3)) Ultimate();
    }

    void ReadInput()
    {
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        attackHeld = false;
        if (Input.touchCount > 0)
        {
            foreach (Touch t in Input.touches)
            {
                Vector2 p = t.position;
                if (p.x < Screen.width * 0.42f)
                {
                    Vector2 center = new Vector2(Screen.width * 0.18f, Screen.height * 0.19f);
                    Vector2 delta = (p - center) / (Screen.height * 0.13f);
                    moveInput = Vector2.ClampMagnitude(delta, 1f);
                }
                else if (p.x > Screen.width * 0.72f && p.y < Screen.height * 0.48f) attackHeld = true;
            }
        }
    }

    Combatant NearestEnemy(float range)
    {
        Combatant best = null; float dBest = range;
        foreach (var c in FindObjectsOfType<Combatant>())
        {
            if (c == body || !c.IsAlive || c.team == Team.Blue) continue;
            float d = Vector3.Distance(transform.position, c.transform.position);
            if (d < dBest) { dBest = d; best = c; }
        }
        return best;
    }

    public void BasicAttack()
    {
        Combatant target = NearestEnemy(body.attackRange + 1.0f);
        if (target != null) body.TryAttack(target);
    }
    public void SkillOne()
    {
        if (Time.time < skill1Ready) return; skill1Ready = Time.time + 5f;
        Combatant target = NearestEnemy(6.5f); if (target != null) target.TakeDamage(105f);
    }
    public void SkillTwo()
    {
        if (Time.time < skill2Ready) return; skill2Ready = Time.time + 8f;
        body.Heal(100f);
        foreach (var c in FindObjectsOfType<Combatant>()) if (c.team == Team.Red && c.IsAlive && Vector3.Distance(transform.position, c.transform.position) < 4f) c.TakeDamage(55f);
    }
    public void Ultimate()
    {
        if (Time.time < ultimateReady) return; ultimateReady = Time.time + 22f;
        foreach (var c in FindObjectsOfType<Combatant>()) if (c.team == Team.Red && c.IsAlive && Vector3.Distance(transform.position, c.transform.position) < 8f) c.TakeDamage(190f);
    }

    public float Skill1Cooldown => Mathf.Max(0, skill1Ready - Time.time);
    public float Skill2Cooldown => Mathf.Max(0, skill2Ready - Time.time);
    public float UltimateCooldown => Mathf.Max(0, ultimateReady - Time.time);
}
