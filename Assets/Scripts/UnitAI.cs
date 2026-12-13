using UnityEngine;

public class UnitAI : MonoBehaviour
{
    public Combatant body;
    public float retargetInterval = 0.35f;
    float retargetAt;
    Combatant target;
    Vector3 laneTarget;

    void Start()
    {
        if (body == null) body = GetComponent<Combatant>();
        laneTarget = body.team == Team.Blue ? new Vector3(0, 0, 23) : new Vector3(0, 0, -23);
    }

    void Update()
    {
        if (body == null || !body.IsAlive || GameManager.Instance == null || GameManager.Instance.GameOver) return;
        if (Time.time >= retargetAt || target == null || !target.IsAlive)
        {
            target = FindTarget();
            retargetAt = Time.time + retargetInterval;
        }
        if (target != null)
        {
            float d = Vector3.Distance(transform.position, target.transform.position);
            if (d > body.attackRange * 0.88f) Move(target.transform.position);
            else body.TryAttack(target);
        }
        else Move(laneTarget);
    }

    Combatant FindTarget()
    {
        Combatant[] all = FindObjectsOfType<Combatant>();
        Combatant best = null; float bestD = 999f;
        foreach (var c in all)
        {
            if (c == body || !c.IsAlive || c.team == body.team) continue;
            float d = Vector3.Distance(transform.position, c.transform.position);
            float limit = body.isHero ? 11f : 7f;
            if (d < limit && d < bestD) { best = c; bestD = d; }
        }
        return best;
    }

    void Move(Vector3 point)
    {
        Vector3 flat = point - transform.position; flat.y = 0;
        if (flat.sqrMagnitude < 0.04f) return;
        Vector3 dir = flat.normalized;
        transform.position += dir * body.moveSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
    }
}
