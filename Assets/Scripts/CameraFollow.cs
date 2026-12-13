using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 25, -19);
    public float followSpeed = 7f;
    void LateUpdate()
    {
        if (target == null)
        {
            var player = FindObjectOfType<PlayerHero>();
            if (player != null) target = player.transform;
            else return;
        }
        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, followSpeed * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(target.position + Vector3.up - transform.position, Vector3.up);
    }
}
