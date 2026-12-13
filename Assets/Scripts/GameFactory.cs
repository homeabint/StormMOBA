using UnityEngine;

public static class GameFactory
{
    static Material blueMat, redMat, goldMat, grassMat, stoneMat;
    static Material Mat(Color c)
    {
        var m = new Material(Shader.Find("Standard")); m.color = c; return m;
    }
    public static void InitMaterials()
    {
        blueMat = Mat(new Color(0.12f, 0.48f, 0.95f)); redMat = Mat(new Color(0.88f, 0.18f, 0.16f));
        goldMat = Mat(new Color(1f, 0.72f, 0.16f)); grassMat = Mat(new Color(0.19f, 0.39f, 0.22f)); stoneMat = Mat(new Color(0.28f, 0.31f, 0.36f));
    }
    static GameObject Primitive(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat)
    {
        var o = GameObject.CreatePrimitive(type); o.name = name; o.transform.position = pos; o.transform.localScale = scale; o.GetComponent<Renderer>().material = mat; return o;
    }
    public static void CreateArena()
    {
        if (grassMat == null) InitMaterials();
        Primitive("战场地面", PrimitiveType.Cube, new Vector3(0,-0.6f,0), new Vector3(38,1,58), grassMat);
        Primitive("中路石道", PrimitiveType.Cube, new Vector3(0,-0.04f,0), new Vector3(7,0.12f,56), stoneMat);
        for (int z=-20; z<=20; z+=10) for (int x=-13; x<=13; x+=13) Primitive("草丛", PrimitiveType.Cylinder, new Vector3(x,0,z), new Vector3(2.4f,0.12f,2.4f), grassMat);
        CreateStructure(Team.Blue, new Vector3(0,0,-25), true);
        CreateStructure(Team.Red, new Vector3(0,0,25), true);
        CreateStructure(Team.Blue, new Vector3(-2.2f,0,-14), false);
        CreateStructure(Team.Blue, new Vector3(2.2f,0,-7), false);
        CreateStructure(Team.Red, new Vector3(2.2f,0,14), false);
        CreateStructure(Team.Red, new Vector3(-2.2f,0,7), false);
        Primitive("河道", PrimitiveType.Cube, new Vector3(12,-0.1f,0), new Vector3(3,0.08f,48), Mat(new Color(0.1f,0.42f,0.62f)));
    }
    static void CreateStructure(Team team, Vector3 pos, bool core)
    {
        var mat = team == Team.Blue ? blueMat : redMat;
        var o = Primitive(core ? "水晶基地" : "防御塔", core ? PrimitiveType.Cylinder : PrimitiveType.Capsule, pos + Vector3.up*(core?1.2f:1.0f), core?new Vector3(3,2.4f,3):new Vector3(1.5f,2,1.5f), mat);
        var c = o.AddComponent<Combatant>(); c.team=team; c.isStructure=true; c.maxHealth=core?1300:750; c.health=c.maxHealth; c.attackDamage=core?0:42; c.attackRange=core?0:8; c.attackCooldown=1.2f;
        if (!core) o.AddComponent<TowerAI>();
        if (core) { var crown=Primitive("水晶光冠",PrimitiveType.Sphere,pos+Vector3.up*3.0f,Vector3.one*1.1f,goldMat); crown.transform.SetParent(o.transform); }
    }
    public static GameObject CreateHero(Team team, Vector3 pos, bool player)
    {
        var mat = team==Team.Blue?blueMat:redMat;
        var root = new GameObject(player?"玩家英雄·曜刃":"敌方英雄·影猎"); root.transform.position=pos;
        var body = Primitive("英雄模型",PrimitiveType.Capsule,pos+Vector3.up*1f,new Vector3(0.9f,1.1f,0.9f),mat); body.transform.SetParent(root.transform); body.transform.localPosition=Vector3.up;
        var c=root.AddComponent<Combatant>(); c.team=team; c.isHero=true; c.maxHealth=1000; c.health=1000; c.attackDamage=70; c.attackRange=2.6f; c.moveSpeed=player?5.2f:3.5f;
        if(player) root.AddComponent<PlayerHero>(); else root.AddComponent<UnitAI>();
        return root;
    }
    public static void CreateMinion(Team team, Vector3 pos)
    {
        var mat=team==Team.Blue?blueMat:redMat;
        var o=Primitive("兵线单位",PrimitiveType.Capsule,pos+Vector3.up*0.45f,new Vector3(0.65f,0.5f,0.65f),mat);
        var c=o.AddComponent<Combatant>(); c.team=team; c.maxHealth=180; c.health=180; c.attackDamage=20; c.attackRange=1.8f; c.moveSpeed=2.5f; c.attackCooldown=1.3f;
        o.AddComponent<UnitAI>();
    }
}
