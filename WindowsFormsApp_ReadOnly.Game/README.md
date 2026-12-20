# WindowsFormsApp_ReadOnly.Game 模块导读

游戏自动化核心：**DMA 读内存**（`Data` + `Address`）+ **VNC 点键鼠**（`SimulatedKeyMouse` / `RoleRunning`）。

## 目录与职责

| 文件 | 职责 |
|------|------|
| `AotuThread.cs` | 启动/停止领航线程；加载 `AddressData.txt`；按 `General.GetThreadID()` 分派 BT/JQ/WY |
| `Address.cs` | 基址表静态字段；`LoadAddressFromFile` |
| `Data.cs` | 几乎全部游戏状态/背包/顺图/技能读链 |
| `Global.cs` | 运行期全局标志与统计 |
| `Config.cs` | 界面与存档配置项 |
| `GameCoor.cs` | 固定 UI 坐标（与 `Data` 里按负重档位算坐标互补） |
| `General.cs` | 模式识别、切角色、捡物、城镇瞬移等共用操作 |
| `RoleRunning.cs` | 移动内核、过图/靠近目标 |
| `BTWork.cs` / `HandleBt.cs` | 搬砖（ThreadID=0） |
| `JQWork.cs` / `HandleJq.cs` | 剧情（ThreadID=1） |
| `WYWork.cs` / `HandleWy.cs` | 未央（ThreadID=2） |
| `SpeedHack.cs` | 城镇移速内存写（可选） |
| `ConnectionMode.cs` / `DeviceInfo.cs` / `HyperVVirtualMachine.cs` | 连接方式与设备元数据 |

## 状态机（三种 Work 共用）

`Data.GetGameStatus()` 典型含义：

- `0` 选角
- `1` 城镇
- `2` 选图（未央无此态）
- `3` 副本内

各 `*Work.Work` 在 `while (Global.g_ThreadID == 模式)` 内 `switch (gameStatus)` 调 `Handle*`。

## 数据流

1. 启动：`AotuThread` → `Address.LoadAddressFromFile()`
2. 每轮：`Global.g_roleInfo = Data.GetRoleInfo()`（多处调用）→ `Knapsack`/`Equipment` 等供点击
3. 背包物品：`R64(R64(背包基址)+物品栏偏移)` → 分页偏移 → `R64(R64(slot)-64)`（见 `产物/自动化_人物技能背包仓库.md`）

## 维护约定

- **6.16 链变更**：优先改 `Data` 并注明 WeChat 混淆方法名；表更走仓库 `脚本/update_vm.ps1`
- **新增 Pilot 键**：`Address` 字段 + `UpdateAddress1` 一行 + `AddressData.txt`