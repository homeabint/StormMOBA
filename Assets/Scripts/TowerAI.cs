using UnityEngine;
public class TowerAI : MonoBehaviour
{
    Combatant body;
    void Start(){body=GetComponent<Combatant>();}
    void Update()
    {
        if(body==null || !body.IsAlive || GameManager.Instance==null || GameManager.Instance.GameOver) return;
        Combatant best=null; float dBest=body.attackRange;
        foreach(var c in FindObjectsOfType<Combatant>())
        {
            if(c.team==body.team || !c.IsAlive || c.isStructure) continue;
            float d=Vector3.Distance(transform.position,c.transform.position);
            if(d<dBest){dBest=d;best=c;}
        }
        if(best!=null) body.TryAttack(best);
    }
}
