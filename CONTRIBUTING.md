# 贡献指南

感谢你有意愿为本项目做出贡献！以下是一些指导原则。

## 如何贡献

### 报告问题
如果你发现了 bug 或有新功能建议，请先搜索 [Issue](https://github.com/YOUR_USERNAME/batch-rename-tool/issues) 确保问题未被报告。

提交 Issue 时请包含：
- 清晰的问题描述
- 复现步骤
- 预期的行为
- 截图（如适用）
- 你的环境信息（Windows 版本等）

### 代码贡献
1. Fork 本仓库
2. 创建你的特性分支 (`git checkout -b feature/AmazingFeature`)
3. 提交你的更改 (`git commit -m 'Add some AmazingFeature'`)
4. 推送到分支 (`git push origin feature/AmazingFeature`)
5. 创建 Pull Request

### 代码规范
- 代码使用中文注释
- 变量命名清晰易懂
- 遵循现有的代码风格

## 开发环境

- .NET 8.0 SDK
- Visual Studio 2022 或 VS Code + C# 插件

## 本地运行

```bash
# 克隆
git clone https://github.com/YOUR_USERNAME/batch-rename-tool.git

# 进入目录
cd batch-rename-tool

# 运行
dotnet run

# 发布
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## 问题反馈

如有任何问题，欢迎通过以下方式联系：
- GitHub Issues
- 邮箱: your.email@example.com
