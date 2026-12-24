# 生化危机类个人项目 · 前期准备清单

> 状态：前期准备阶段
> 目标：一个人、边做边学，先完成一个**最小可玩版本**，再逐步扩展。
> 本文件只覆盖「前期准备」，正式开始开发后再补开发计划。

---

## 1. 目标与范围（先定死，避免贪大）

### 最小可玩版本（MVP）
一个房间 + 一扇锁着的门 + 一把钥匙 + 一个会追人的敌人 + 一个出口，通关约 3~5 分钟。

### 明确不做的内容（MVP 完成前）
- [ ] 不做美术替换（先用 ProBuilder 白盒 + 纯色材质）
- [ ] 不做剧情、对话、过场
- [ ] 不做多结局、存档系统
- [ ] 不做复杂战斗（第一版只做「被发现 → 逃跑/躲藏」）
- [ ] 不开新工程以外的坑（不在 Royal Run 课程工程里改）

### 需要尽早确定的方向
- [ ] 视角：第一人称 / 越肩第三人称（建议第一人称起步，工作量最小）
- [ ] 核心威胁：纯逃跑躲藏 / 可反击（刀或枪）
- [ ] 恐怖来源：追逐压迫 / 解谜紧张 / 资源匮乏
- [ ] 每周可用时间（用于安排节奏，不设死线）

---

## 2. 新工程搭建

> 和 Royal Run 分开建独立工程，不要在原工程上改。

- [ ] 安装或确认 Unity 版本（建议 LTS，例如 Unity 6 LTS），**所有开发设备统一同一版本**
- [ ] 用 **URP 模板** 新建项目（建议命名如 `Project_Horror`）
- [ ] 安装/启用以下包
  - [ ] Input System（新版输入系统）
  - [ ] Cinemachine（镜头）
  - [ ] ProBuilder（白盒搭建）
  - [ ] TextMeshPro / UGUI（UI 与文字）
  - [ ] URP 渲染管线相关（模板自带）
- [ ] 验证能正常打开工程、关闭、再次打开不报错
- [ ] 验证能打出一个 Windows 测试包

### 推荐文件夹结构
```
Assets/
  Scripts/        # 按系统分：Player / Interaction / Inventory / AI / UI / Core
  Prefabs/
  Scenes/
  Art/            # Models / Materials / Textures / Animations
  Audio/          # SFX / Music / Ambience
  Settings/       # 渲染、输入等配置
  Docs/           # 设计与计划文档
```

---

## 3. 多地点 / 多台 PC 开发（Git + GitHub）

> 你会在不同电脑上开发，这一块必须一开始就配好，否则后面很痛苦。

- [ ] 在 GitHub 新建独立仓库（不要和课程项目混在一个仓库）
- [ ] 配置 Unity 的 `.gitignore`（忽略 `Library/`、`Temp/`、`Obj/`、`Logs/`、`UserSettings/`、`Build/` 等）
- [ ] 安装并初始化 **Git LFS**（模型、贴图、音频、视频等大文件）：
  ```bash
  git lfs install
  git lfs track "*.png" "*.jpg" "*.fbx" "*.wav" "*.mp3" "*.ogg" "*.psd" "*.tga"
  git add .gitattributes
  ```
- [ ] 确认 `.meta` 文件**必须提交**，不要忽略
- [ ] 每台电脑都装好：Git、Unity 同一版本、VS/Rider（与 Unity 关联好）
- [ ] 测试流程：A 电脑提交 → 推送到 GitHub → B 电脑拉取 → 能正常打开运行
- [ ] 养成习惯：**开始开发前先 pull，结束工作前 commit + push**
- [ ] 小改动直接 main，尝试性大改动先开分支

### 多台电脑同步提醒
- **不要**把 `Library/` 同步到网盘或 Git，每台电脑各自重新生成即可（首次打开会慢）
- 大文件（模型、音频）走 LFS，少量小脚本走普通 Git
- 若遇到冲突：场景和 Prefab 最容易冲突，尽量避免两台电脑同时改同一个场景

---

## 4. 知识准备清单（碰到再学，但先知道有这些东西）

按优先级排列，每一项都建议在新工程里做 10 分钟小实验验证：

### 基础
- [ ] C#：类、接口、委托/事件、协程、`ScriptableObject`、简单报错阅读
- [ ] Unity 生命周期：`Awake / Start / Update / FixedUpdate`、物理与碰撞、Trigger、Prefab、场景切换

### 核心
- [ ] **新版 Input System**：Action Map、按键绑定、读取输入
- [ ] **角色控制器**：第一人称或第三人称移动、视角、重力、蹲/跑
- [ ] **交互系统雏形**：射线检测 + `IInteractable` 接口 + 按键提示
- [ ] **Cinemachine**：虚拟相机、跟随、视角碰撞
- [ ] **NavMesh**：烘焙导航网格、敌人寻路
- [ ] **简单状态机**：敌人 巡逻 → 发现 → 追击 → 攻击 → 丢失目标
- [ ] **ScriptableObject 物品数据**：钥匙、药品、弹药、文档

### 表现（靠后学）
- [ ] URP 光照、雾、Volume 后处理
- [ ] AudioMixer 与 3D 音效
- [ ] UI：主菜单、暂停、交互提示、物品栏
- [ ] 动画基础（Mixamo 资源使用）

### 学习渠道
- Unity 官方文档与 Unity Learn
- YouTube / B 站：搜索「Unity first person horror tutorial」「Resident Evil clone Unity」，**看思路，不照抄整个项目**

---

## 5. 需要提前准备的资源

### 开发工具
- [ ] Git + GitHub 账号
- [ ] Git LFS
- [ ] Unity 对应版本（记录版本号：________）
- [ ] 代码编辑器（Visual Studio / Rider / VS Code，与 Unity 关联）
- [ ] （可选）笔记工具：Obsidian / Notion / 纯 Markdown

### 免费美术与音频资源
- [ ] **Mixamo**（人物模型 + 基础动画）：https://www.mixamo.com
- [ ] **Kenney**（低多边形道具、音效、UI）：https://kenney.nl/assets
- [ ] **Quaternius**（低多边形模型与角色）：https://quaternius.com
- [ ] **Poly Haven**（HDRI、贴图、模型）：https://polyhaven.com
- [ ] **ambientCG**（PBR 材质贴图）：https://ambientcg.com
- [ ] **Freesound**（环境音、音效）：https://freesound.org
- [ ] **Pixabay**（音效/音乐）：https://pixabay.com/sound-effects/
- [ ] **Unity Asset Store 免费区**：https://assetstore.unity.com

### 资源整理建议
- [ ] 下载的资源统一放进 `Assets/Art`、`Assets/Audio`，按来源或用途建子目录
- [ ] 每个资源记录来源与授权（可建一个 `Docs/AssetCredits.md`）
- [ ] 前期**不要一次下载太多**，先准备白盒阶段够用的即可

### 可先收藏的关键词（需要时再找）
- 第一人称恐怖环境音 / 房屋内部 3D 模型 / 门与钥匙道具 / 敌人音效
- 生化危机风格 UI / 像素风或低保真贴图

---

## 6. 前期准备完成标准

全部勾选后即可进入正式开发（灰盒阶段）：

- [ ] 范围已确定：视角、威胁方式、不做清单
- [ ] 新工程已创建并配好包
- [ ] GitHub 仓库 + `.gitignore` + Git LFS 已配好，且两台/多台电脑同步测试通过
- [ ] 基础资源站已注册/收藏
- [ ] 知道第一个要做的机制：**第一人称控制器 + 走到门边按 E 提示交互**
- [ ] 有一份自己的问题/笔记记录位置（例如 `Docs/DevLog.md`）

---

## 7. 下一步（离开本清单后）

1. 在灰盒场景里用 ProBuilder 搭一个 10×10 的房间和一扇门
2. 写第一人称控制器，能走到门边
3. 加 `IInteractable` 接口，按 E 显示交互提示

> 做到这一步，后续所有系统都构建在这个基础上。

---

*最后更新：2026-12-24*
