# JetInAir 项目计划（JetLancer 风格 2D 空战）

## 项目概览
- 类型：Unity 2D 横板空战狗斗，快速机动与高反馈射击体验
- 目标：实现稳定的核心玩法循环（移动→对战→奖励→进阶），并在视觉、音频、UI 与关卡上形成完整的可玩版本
- 当前状态：核心系统多为骨架，部分工具（对象池、音频、视差、相机）已有基础实现待接入

## 当前代码摘要
- 角色移动与旋转：`Assets/Scripts/Character/PlayerController.cs`
  - 自定义物理变量与速度/角速度更新，位置用 `Rigidbody2D.MovePosition`（d:\Unity\UnityProjects\JetInAir\Assets\Scripts\Character\PlayerController.cs:104,173）
  - 相机联动待完善
- 射击系统：`Assets/Scripts/Character/PlayerShooter.cs`（空白，需实现）
- 敌人工厂：`Assets/Scripts/Factory/EnemyFactory.cs`（接口骨架，未生成敌人/爆炸）
- 管理器：`GameManager`、`LevelManager`、`WaveManager`（骨架，未接入流程）
- 相机系统：`FollowCamera` 已实现跟随/边界/缩放/震屏，`CameraManager` 负责统一入口
  - `FollowCamera.cs` 更新与跟随（d:\Unity\UnityProjects\JetInAir\Assets\Scripts\Camera\FollowCamera.cs:40,65）
  - `CameraManager.cs` 绑定与效果转发（d:\Unity\UnityProjects\JetInAir\Assets\Scripts\Camera\CameraManager.cs:5-25）
- 视差背景：`ParallaxCamera`/`ParallaxBackground`/`ParallaxLayer` 已可用（摄像机位移事件驱动）
- 音频系统：`AudioManager`、`AudioPool`、`AudioSettings` 完整，需与事件接入
- 对象池：泛型池与父容器已实现，每池创建 `PoolName_ObjectPool`（d:\Unity\UnityProjects\JetInAir\Assets\Scripts\Tools\ObjectPool\ObjectPool.cs:1-154）
- 子弹：`PlayerBullet` 使用池与命中伤害，需完善发射与速度、特效（d:\Unity\UnityProjects\JetInAir\Assets\Scripts\Effect\Bullet\PlayerBullet.cs:28-67,74-85）

## 里程碑与进度安排

### 里程碑 1：核心玩法可玩（约 1 周）
- 完成玩家移动/旋转的自定义物理与状态机（推进、漂移、加力/过热、燃料）
- 实现 `PlayerShooter` 主武器（连发、过热、命中反馈）并接入对象池
- 敌人基础行为与生成（BasicEnemy、ThreeBulletEnemy）+ 简单波次驱动
- 相机跟随/缩放/震屏在关键事件触发（加速、命中、危险）
- 音效接入：射击、爆炸、UI 交互、BGM 循环

### 里程碑 2：内容扩展与反馈增强（约 1 周）
- 敌人类型扩展：HomingEnemy、GoldEnemy；完善 AI 行为树或状态机
- 特殊武器：导弹、激光、散弹；命中特效与擦弹奖励
- 视觉效果：速度拖尾、尾焰、爆炸特效（池化）
- UI：生命/燃料/加力/过热/弹药显示，暂停与设定菜单
- 波次与关卡流程衔接（开场、结束、统计）

### 里程碑 3：打磨与数据（约 1 周）
- 关卡数据与平衡（`Data/*`），统计数据收集与表现（`GameData/*`）
- 保存/加载设置（含音频设置、进度）
- 性能优化：对象池策略、GC 降低、物理与更新频率调优
- 体验打磨：屏幕特效、摄像机高级效果、震屏曲线、音频动态混音

## 任务清单（分系统）

### 角色与移动
- 完成推进/减速/漂移与阻尼，限制最大速度与角速度
- 加力与过热/冷却机制，燃料消耗与补给
- 受伤、无敌闪避、死亡/复活流程，碰撞反馈与相机/音效联动

### 射击与武器
- 实现 `PlayerShooter`：输入→开火→池化子弹→命中→回收
- 子弹速度、寿命、击中效果，擦弹判定与奖励
- 特殊武器：导弹（寻的）、激光（持续）、散弹（面覆盖）

### 敌人与 AI
- `EnemyBase` 行为：巡航、索敌、开火、受伤与死亡
- 具体敌人脚本完善：BasicEnemy、ThreeBulletEnemy、HomingEnemy、GoldEnemy
- `EnemyFactory`：按类型生成，绑定爆炸效果与掉落

### 关卡与波次
- `WaveManager` 从 `WaveData` 驱动生成与节奏（间隔、编队、Boss）
- `LevelManager` 流程：开场→战斗→结算→下一关；与 UI/统计联动

### 相机系统
- 跟随/边界/缩放/震屏：根据速度自动 Zoom；危险提示摇晃
- `CameraManager` 与 `GameManager` 对接，统一调用入口

### 音频系统
- 将射击、爆炸、推进、UI 行为接入 `AudioManager.PlaySFX/PlayBGM/PlayUI`
- 加速/过热时动态混音与淡入/淡出

### 视觉与特效
- 速度拖尾 `SpeedTrailEffect` 与 `PlayerWingTrail` 接入速度状态
- 尾焰 `TailGas` 随加速曲线变化；`ExplosionEffect` 完成并池化

### UI 系统
- HUD：生命、燃料、加力、过热、弹药；伤害闪烁与警告
- 暂停与设置面板；音量/静音与按键映射

### 数据与存档
- `StatisticsData` 战斗统计与关卡成绩
- `SaveLoadManager` 保存音频设置与进度，加载到启动

### 工具与优化
- 对象池扩展：可选根节点、统计面板、运行时扩容策略
- 更新频率与物理步优化，减少 GC 与不必要的分配

## 优先级与依赖
- 高：玩家移动与射击、敌人基础与生成、波次、相机与音频接入
- 中：特效与 UI、特殊武器、统计与存档
- 低：高级摄像机效果、动态混音、性能深度优化
- 依赖：射击→子弹池；敌人→工厂→波次；相机/音频→事件接入

## 验证与交付
- 单元/集成测试：对象池回收、相机边界、波次生成
- 试玩包：里程碑结束时构建可玩场景（`SampleScene.unity`）
- 调试面板：对象池/音频/相机参数可视化（已有部分 GUI）

## 下一步（起步 3 天）
- D1：实现 `PlayerShooter` 主武器与子弹池接入；相机速度 Zoom
- D2：`EnemyBase` 与两种敌人；`EnemyFactory` 完成；爆炸特效
- D3：`WaveManager` 波次流程；基础 UI（生命/燃料）；音频事件接入