using UnityEngine;

public class MobaHUD : MonoBehaviour
{
    PlayerHero hero;
    GUIStyle title, button, small;
    void Start(){hero=FindObjectOfType<PlayerHero>();}
    void EnsureStyles()
    {
        if(title!=null)return;
        title=new GUIStyle(GUI.skin.label){fontSize=22,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter}; title.normal.textColor=Color.white;
        button=new GUIStyle(GUI.skin.button){fontSize=18,fontStyle=FontStyle.Bold};
        small=new GUIStyle(GUI.skin.label){fontSize=15}; small.normal.textColor=Color.white;
    }
    void OnGUI()
    {
        EnsureStyles();
        GUI.Box(new Rect(12,10,250,64),"");
        GUI.Label(new Rect(20,14,230,26),"风暴峡谷  ·  单机对战",title);
        GUI.Label(new Rect(22,42,230,24),hero==null?"英雄载入中":"曜刃  HP："+Mathf.CeilToInt(hero.body.health)+" / "+hero.body.maxHealth,small);
        float w=Screen.width, h=Screen.height;
        GUI.Box(new Rect(w-245,10,232,58),"");
        GUI.Label(new Rect(w-235,14,215,48),"摧毁敌方防御塔与水晶\n移动：左侧摇杆 / WASD",small);
        if(hero!=null)
        {
            if(GUI.Button(new Rect(w-102,h-105,88,88),"普攻",button)) hero.BasicAttack();
            if(GUI.Button(new Rect(w-300,h-88,72,72),"技能1\n"+hero.Skill1Cooldown.ToString("0.0"),button)) hero.SkillOne();
            if(GUI.Button(new Rect(w-220,h-88,72,72),"技能2\n"+hero.Skill2Cooldown.ToString("0.0"),button)) hero.SkillTwo();
            if(GUI.Button(new Rect(w-140,h-190,72,72),"大招\n"+hero.UltimateCooldown.ToString("0.0"),button)) hero.Ultimate();
        }
        GUI.Label(new Rect(18,h-34,380,25),"电脑：WASD 移动 · 空格普攻 · 1/2/3 释放技能",small);
        if(GameManager.Instance!=null && GameManager.Instance.GameOver)
        {
            GUI.Box(new Rect(w/2-190,h/2-80,380,160),"");
            GUI.Label(new Rect(w/2-180,h/2-58,360,48),GameManager.Instance.Result,title);
            if(GUI.Button(new Rect(w/2-80,h/2+12,160,42),"退出演示",button)) Application.Quit();
        }
    }
}
