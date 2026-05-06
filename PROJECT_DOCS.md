# ElectricalApp 项目二次开发文档

## 1. 项目概况
**项目名称**：ElectricalApp  
**项目类型**：Windows Forms 桌面应用程序  
**目标框架**：.NET 6.0 (net6.0-windows)  
**主要功能**：
本项目是一个电气检测系统，集成了扫码、视觉检测（相机）、电流检测、结果判定、数据记录及标签打印等功能。系统通过 TCP/IP 协议与外部设备（如相机、PLC/上位机）进行通信，并记录检测全过程数据。

---

## 2. 技术栈
| 类别 | 技术/库 | 说明 |
| :--- | :--- | :--- |
| **开发框架** | .NET 6.0 (WinForms) | 现代化桌面应用开发 |
| **数据库** | MySQL 8.0+ | 数据持久化存储 |
| **ORM 框架** | Dapper / Dapper.Contrib | 轻量级、高性能的数据访问层 |
| **日志系统** | log4net | 业务及系统日志记录 |
| **JSON 处理** | Newtonsoft.Json | 数据序列化与反序列化 |
| **Excel 处理** | EPPlus | 报表导出 |
| **数据库驱动** | MySqlConnector | MySQL 官方推荐驱动 |

---

## 3. 项目结构说明

```
ElectricalApp/
├── Dto/                # 数据传输对象 (Data Transfer Objects)
│   ├── CkResultDto.cs  # 检测结果传输对象
│   └── ...
├── Helpers/            # 通用工具类
│   ├── MySqlHelper.cs  # 数据库连接辅助
│   ├── LogHelper.cs    # 日志辅助
│   ├── TcpListenerService.cs # TCP 通信服务
│   └── ...
├── Model/              # 数据库实体模型 (对应数据库表)
│   ├── ParameterModel.cs # 参数配置模型
│   ├── TestRecordModel.cs # 检测记录模型
│   └── ...
├── Services/           # 业务逻辑层
│   ├── CheckService.cs # 核心检测逻辑
│   ├── PrintService.cs # 打印服务
│   └── ...
├── Templates/          # 打印模板文件
├── App.config          # 应用程序配置文件 (数据库连接、设备IP配置)
├── Program.cs          # 程序入口，TCP 监听初始化
├── BaseRepository.cs   # (在 MySqlHelper.cs 中) 泛型仓储基类
└── *.cs / *.Designer.cs # WinForms 窗体文件 (UI)
```

---

## 4. 核心架构与模块详解

### 4.1 数据访问层 (Repository Pattern)
项目采用了基于 Dapper 的泛型仓储模式，封装在 `Helpers/MySqlHelper.cs` 中的 `BaseRepository<T>` 类里。
- **特点**：无需手写 SQL，提供通用的 `Insert`, `Update`, `Delete`, `GetById`, `QueryPage` 等方法。
- **使用方式**：
  ```csharp
  // 实例化仓储
  private readonly BaseRepository<ParameterModel> _parameterRepo = new BaseRepository<ParameterModel>();
  
  // 查询数据
  var list = _parameterRepo.GetAll();
  
  // 插入数据
  _parameterRepo.Insert(new ParameterModel { ... });
  ```

### 4.2 核心业务逻辑 (CheckService)
`Services/CheckService.cs` 是系统的核心，负责协调各个硬件和流程：
1. **触发检测**：通过 TCP 接收检测指令。
2. **视觉检测**：调用 `CameraHelper` 发送 TCP 指令触发相机拍照，并接收结果。
3. **结果判定**：根据配置的规则判断 OK/NG。
4. **数据记录**：将结果写入 `TestRecordModel` 表。

### 4.3 通信模块 (TcpListenerService)
`Services/TcpListenerService.cs` (及 Program.cs 中的调用) 负责监听外部设备的请求。
- **机制**：异步 TCP 监听。
- **流程**：接收请求 -> 解析 JSON/指令 -> 触发 `CurrentTestReceived` 事件 -> UI 线程响应并执行检测。

### 4.4 配置管理
所有关键配置均在 `App.config` 中管理，包括：
- **数据库连接**：`MySqlConn`
- **相机配置**：IP、端口、触发指令 (`CameraCode01` 等)
- **打印机配置**：IP、端口、模板路径
- **项目代码**：不同检测模式对应的项目代号 (`ProjectCode01`)

---

## 5. 数据库设计
主要数据表（根据 Model 推断）：
- **business_log** (`BusinessLogModel`): 业务日志表，记录关键操作。
- **parameters** (`ParameterModel`): 检测参数配置表，存储机种对应的阈值、规则。
- **bar_code** (`BarCodeModel`): 条码规则表。
- **test_records** (`TestRecordModel`): 历史检测记录表，存储每次检测的详细结果。

---

## 6. 二次开发指南

### 6.1 环境搭建
1. **安装 IDE**：Visual Studio 2022 或 Rider (需支持 .NET 6)。
2. **数据库准备**：
   - 安装 MySQL 8.0。
   - 创建数据库 `xianshudb` (参考 `App.config`)。
   - 根据 `Model` 文件夹下的实体类创建对应数据表。
3. **配置修改**：
   - 打开 `App.config`。
   - 修改 `MySqlConn` 中的 `server`, `uid`, `pwd` 为你本地的配置。
   - 确保存放图片和模板的路径 (`BaseImagePath`, `TemplatePath`) 在本地存在。

### 6.2 如何添加新功能

#### 场景 A：添加一个新的数据表
1. **数据库**：在 MySQL 中创建新表，例如 `device_config`。
2. **模型**：在 `Model` 目录下创建 `DeviceConfigModel.cs`。
   ```csharp
   [Table("device_config")] // Dapper.Contrib 特性
   public class DeviceConfigModel : BaseModel
   {
       public string DeviceName { get; set; }
       // ... 其他属性
   }
   ```
3. **业务调用**：
   ```csharp
   var repo = new BaseRepository<DeviceConfigModel>();
   repo.Insert(new DeviceConfigModel { DeviceName = "Camera01" });
   ```

#### 场景 B：修改检测逻辑
1. 打开 `Services/CheckService.cs`。
2. 定位到 `Check()` 方法。
3. 在 `Task.Factory.StartNew` 块中修改相机触发逻辑，或在 `Task.WaitAll` 之后修改结果判定逻辑。

#### 场景 C：新增 UI 页面
1. 在项目根目录右键 -> 添加 -> 窗体 (Windows Form)。
2. 继承样式：建议参考 `FormMain` 或 `Home` 保持风格统一。
3. 绑定数据：使用 `BaseRepository<T>` 读取数据并绑定到 `DataGridView`。

### 6.3 常见问题排查
- **TCP 连接失败**：检查防火墙是否放行对应端口，检查 `App.config` 中的 IP 是否正确。
- **数据库连接报错**：检查 MySQL 服务是否启动，账号密码是否正确。
- **Dapper 映射错误**：确保 Model 类的属性名与数据库字段名严格一致（区分大小写）。

---

## 7. 调试与发布
- **调试**：选择 `Debug` 模式，点击启动。注意观察 `Log/` 目录下的日志文件排查错误。
- **发布**：
  1. 右键项目 -> 发布。
  2. 选择文件夹发布。
  3. 目标运行时：`win-x64` (建议)。
  4. 发布后，确保 `App.config`, `log4net.config` 和 `Templates` 文件夹随 `ElectricalApp.exe` 一起部署。
