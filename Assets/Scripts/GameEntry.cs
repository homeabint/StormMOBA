using UnityEngine;

public class GameEntry : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindObjectOfType<GameEntry>() != null) return;
        var root = new GameObject("StormMOBA_Runtime"); root.AddComponent<GameEntry>();
    }
    void Start()
    {
        GameFactory.InitMaterials();
        new GameObject("GameManager").AddComponent<GameManager>();
        GameFactory.CreateArena();
        GameFactory.CreateHero(Team.Blue,new Vector3(0,0,-18),true);
        GameFactory.CreateHero(Team.Red,new Vector3(0,0,18),false);
        for(int i=-1;i<=1;i++) { GameFactory.CreateMinion(Team.Blue,new Vector3(i*1.4f,0,-12)); GameFactory.CreateMinion(Team.Red,new Vector3(i*1.4f,0,12)); }
        var camObj=new GameObject("Main Camera"); camObj.tag="MainCamera"; var cam=camObj.AddComponent<Camera>(); cam.fieldOfView=55; camObj.AddComponent<AudioListener>();
        camObj.transform.position=new Vector3(0,25,-37); camObj.transform.rotation=Quaternion.Euler(42,0,0);
        camObj.AddComponent<CameraFollow>();
        var lightObj=new GameObject("Directional Light"); var light=lightObj.AddComponent<Light>(); light.type=LightType.Directional; light.intensity=1.25f; lightObj.transform.rotation=Quaternion.Euler(50,-30,0);
        new GameObject("HUD").AddComponent<MobaHUD>();
    }
}
