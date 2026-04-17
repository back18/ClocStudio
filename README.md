# Cloc Studio

<div align="center">

[![License: AGPL v3](https://img.shields.io/badge/License-AGPL%20v3-blue.svg)](https://www.gnu.org/licenses/agpl-3.0)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/Platform-Windows-brightgreen.svg)](https://www.microsoft.com/windows)

</div>

Cloc Studio 是一款基于 WPF 的代码行数统计与可视化工具，为 [Cloc](https://github.com/AlDanial/cloc)（Count Lines of Code）提供现代化的图形界面。通过直观的树形结构和丰富的统计图表，帮助开发者快速了解项目的代码规模、语言分布和复杂度。

<p align="center">
  <img src="docs/screenshot.png" alt="Cloc Studio 截图" width="800">
</p>

## ✨ 功能特性

### 📊 全面的代码统计
- **代码行、注释行、空白行** 三项核心指标
- 支持按**文件夹**、**文件**、**编程语言**多维度统计
- 自动识别 300+ 种编程语言（基于 Cloc）

### 🗂️ 直观的树形导航
- 按实际目录结构展示项目层级
- 文件夹和文件按代码量**降序排列**
- 节点旁显示占比百分比，**颜色渐变**直观反映规模

### 📈 丰富的详情面板
**文件夹视图：**
- 总文件数、总行数、平均每文件行数
- 各指标占比卡片（带可视化颜色）
- 按编程语言细分的统计表格
- 一键在文件资源管理器中打开

**文件视图：**
- 文件所属语言类型
- 详细的代码/注释/空白行分布
- 一键在文本编辑器中打开

### 🚀 便捷的操作体验
- **拖放分析**：直接将文件夹拖入窗口即可开始
- **多项目支持**：同时分析多个项目，互不干扰
- **上下文菜单**：右键快速打开文件夹或源文件
- **实时进度**：分析过程中显示加载状态

### ⚙️ 灵活的配置管理
- 可视化配置 Cloc 可执行文件路径
- 支持排除/包含特定目录、语言、文件扩展名
- 配置文件自动保存，一次配置持续使用

## 📋 系统要求

| 组件 | 要求 |
|------|------|
| 操作系统 | Windows 10 / 11（x64） |
| .NET Runtime | .NET 10.0 Desktop Runtime |
| Cloc | [cloc.exe](https://github.com/AlDanial/cloc/releases) v2.0+ |

## 🔧 安装与使用

### 1. 下载与安装

从 [Releases](https://github.com/back18/ClocStudio/releases) 页面下载最新版本的 `ClocStudio.exe` 运行即可。

### 2. 配置 Cloc 可执行文件

Cloc Studio **会在您首次执行代码分析时**，自动检查 Cloc 可执行文件是否已配置且存在：

- 如果未找到 `cloc.exe` 文件，将弹出设置对话框
- 您可以选择本地的 `cloc.exe` 文件，或点击链接前往 GitHub 下载
- 配置成功后，路径会自动保存，后续分析无需重复设置

### 3. 开始分析

- **拖放分析**：将项目文件夹直接拖入窗口
- **菜单打开**：点击「文件 → 打开」，选择一个或多个文件夹

分析完成后，左侧树形结构将展示统计结果，点击任意节点即可查看详情。

## 🤝 贡献指南

欢迎贡献代码、报告问题或提出建议！

### 提交 Issue
- 描述问题或功能请求
- 提供详细的复现步骤和环境信息

### 开发环境配置
- Visual Studio 2026 或 JetBrains Rider
- .NET 10.0 SDK
- Windows 10 SDK（用于 WPF 开发）

## 🙏 致谢

- [Cloc](https://github.com/AlDanial/cloc) - 强大的代码行数统计工具
- [QuanLib](https://github.com/back18/QuanLib) - QuanLib.ClocAnalyzer 工具库负责 Cloc 进程调用、参数构建、结果解析与数据汇总
- [CommunityToolkit.MVVM](https://github.com/CommunityToolkit/dotnet) - 现代化的 MVVM 工具包
- [Microsoft.Xaml.Behaviors.Wpf](https://github.com/microsoft/XamlBehaviorsWpf) - 官方 WPF 行为交互库

---

<div align="center">
  Made with ❤️ by back18 Developer
</div>