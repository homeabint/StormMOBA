# Storm MOBA（风暴峡谷）

原创 3D MOBA 单机原型，Unity 2022.3 LTS 项目。非《英雄联盟手游》官方产品，不包含其角色、商标、地图或美术资产。

## 当前原型内容

- 3D 俯视战场：草地、中路、河道、双方基地和防御塔。
- 原创英雄占位：蓝方玩家「曜刃」、红方 AI「影猎」。
- 操作：WASD / 方向键移动，空格普攻，数字键 1/2/3 释放技能；移动端左侧触摸区域控制移动，右侧触摸区域普攻，屏幕按钮释放技能。
- 技能：远程打击、范围伤害与治疗、范围终极技能，带冷却。
- AI：敌方英雄、小兵自动寻敌、移动和攻击；双方定时刷新兵线；防御塔自动攻击。
- 胜负：摧毁敌方三座结构获胜，己方三座结构被摧毁则失败。

## 打开和运行

1. 安装 Unity Hub 和 **Unity 2022.3 LTS**，安装 Android Build Support（Android SDK & NDK、OpenJDK）。
2. 在 Unity Hub 中打开本文件夹 `StormMOBA`。
3. 等待包导入完成，在顶部菜单选择 **Storm MOBA → 1. 创建演示场景**。
4. 打开 `Assets/Scenes/StormMOBA.unity`，点击 Play。

## 导出 APK

1. Unity Hub 确认当前 Unity 安装包含 Android Build Support。
2. 在 Unity 菜单选择 **File → Build Settings**，平台选择 Android（或使用 **Storm MOBA → 2. 构建 Android APK**）。
3. 选择输出位置并等待构建。应用 ID：`com.indie.stormmoba`；目标架构 ARM64；横屏。

## 说明与下一步

这是可扩展的玩法原型，当前模型、地形和 UI 由代码生成，尚未加入正式角色动画、音效、装备商店、匹配系统、寻路网格和完整美术资源。Android APK 必须由安装了 Unity Editor 与 Android Build Support 的环境构建；本交付环境没有 Unity/Android 构建工具，因此不能在此直接产出经过验证的 APK。


## GitHub Actions 云端 APK 自动构建

项目已附带 `.github/workflows/android-apk.yml`。推送到 GitHub 的 `main` 分支后会自动构建；也可在 GitHub 仓库的 **Actions → Build Android APK → Run workflow** 手动触发。

### 首次设置（必须）
1. 在 GitHub 新建一个空仓库，将本项目全部文件（包括隐藏的 `.github` 文件夹）推送到仓库的 `main` 分支。
2. 在 Unity 官网账号中确认拥有可用的 Unity 许可，并按 Unity/GameCI 的许可流程取得 `UNITY_LICENSE` 内容（通常为 `.ulf` 文件文本）。
3. 在 GitHub 仓库打开 **Settings → Secrets and variables → Actions → New repository secret**，添加 `UNITY_LICENSE`，值为 Unity 许可文件的完整文本。如所用许可流程要求账号凭据，再添加 `UNITY_EMAIL` 和 `UNITY_PASSWORD`。
4. 打开 **Actions**，启用工作流，然后运行 **Build Android APK**。
5. 构建成功后，在该次 Actions 运行页面底部的 **Artifacts** 下载 `StormMOBA-Android-APK`，解压即可获得 `StormMOBA.apk`。

### 重要说明
- 工作流会在 GitHub 托管的 Ubuntu runner 上运行 Unity 2022.3.62f1 Android 构建。
- APK 只有在构建成功后才会出现。首次构建可能因 Unity 许可、Android 模块或编译错误而失败，需要查看 Actions 日志。
- 当前是原创玩法原型工程，不代表已完成商业级美术、联网或完整平衡性开发。
