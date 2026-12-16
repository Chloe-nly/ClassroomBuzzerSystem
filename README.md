# ClassroomBuzzerSystem · 课堂抢答系统

一个用 C# 编写的课堂互动工具，适合在同一台电脑或局域网内演示。教师发布题目，学生在 Windows 客户端抢答或提交选项，服务端负责判定抢答顺序和更新积分。

## 主要功能

| 模式 | 教师端 | 学生端 |
| --- | --- | --- |
| 问答题 | 发布题目并设置分值，查看抢答结果，为抢到的学生判分 | 接收题目、发起抢答、查看判分结果 |
| 选择题 | 设置 A、B、C、D 选项和正确答案，结束作答后查看提交人数、答对人数和正确率 | 选择并提交答案，查看判题结果和得分 |

服务端按收到请求的顺序确定本轮首位抢答者。教师可查看在线学生、答题记录和积分排行。

## 项目结构

| 项目 | 用途 |
| --- | --- |
| [ClassroomBuzzerClient](ClassroomBuzzerClient/) | Windows Forms 客户端，包含登录、教师和学生界面 |
| [ClassroomBuzzerServer](ClassroomBuzzerServer/) | 接收 TCP 客户端连接，管理题目、抢答、判分和排行榜 |
| [ClassroomBuzzerServer/Data](ClassroomBuzzerServer/Data/) | 使用 EF Core 和 SQL Server LocalDB 管理账号、题目、作答记录及登录日志 |

## 本地运行

准备 Windows、.NET 10 SDK 和 SQL Server Express LocalDB。服务端使用默认的 `(localdb)\MSSQLLocalDB` 配置。

> **演示数据会被重置。** 服务端每次启动都会删除并重建本项目的 LocalDB 数据库 `ClassroomBuzzerDb`。请在演示环境中运行，并使用测试账号。

在 PowerShell 中克隆并构建项目。

```powershell
git clone https://github.com/Chloe-nly/ClassroomBuzzerSystem.git
cd ClassroomBuzzerSystem
dotnet build .\ClassroomBuzzerSystem.slnx
```

启动服务端并保持终端运行。

```powershell
dotnet run --project .\ClassroomBuzzerServer\ClassroomBuzzerServer.csproj
```

在另一个终端中启动 Windows 客户端。

```powershell
dotnet run --project .\ClassroomBuzzerClient\ClassroomBuzzerClient.csproj
```

1. 本机演示时，在客户端填入地址 `127.0.0.1` 和端口 `5000`。局域网演示时，其他电脑填入服务端的局域网 IP，端口相同。
2. 选择「教师」，使用登录窗口预填的演示账号进入课堂。
3. 再启动一个或多个客户端，选择「学生」，分别填写不同的测试账号。首次登录会登记学生账号。
4. 教师发布一道问答题或选择题。学生参与作答后，可在教师端查看结果与积分。

项目使用未加密的 TCP 连接和演示账号，适合本机或受控局域网内的课程演示。请使用测试数据，并避免将服务端端口暴露到公网。
