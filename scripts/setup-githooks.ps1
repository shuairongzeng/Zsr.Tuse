# Setup Git Hooks for Zsr.Tuse Project
# This script configures Git hooks to ensure code quality

Write-Host "设置Git钩子..." -ForegroundColor Green

try {
    # 创建.githooks目录（如果不存在）
    if (!(Test-Path ".githooks")) {
        New-Item -ItemType Directory -Path ".githooks" | Out-Null
        Write-Host "创建.githooks目录" -ForegroundColor Cyan
    }

    # 配置Git使用.githooks目录
    git config core.hooksPath .githooks
    Write-Host "配置Git使用.githooks目录" -ForegroundColor Cyan

    # 创建pre-commit钩子
    $preCommitHook = @'
#!/bin/sh
# Pre-commit hook for Zsr.Tuse project

echo "运行预提交检查..."

# 检查是否有暂存的C#文件
staged_cs_files=$(git diff --cached --name-only --diff-filter=ACM | grep '\.cs$' || true)

if [ -n "$staged_cs_files" ]; then
    echo "发现C#代码更改，执行质量检查..."
    
    # 代码格式检查
    echo "检查代码格式..."
    if command -v powershell >/dev/null 2>&1; then
        powershell -Command "dotnet format --include $staged_cs_files --verify-no-changes --verbosity diagnostic 2>&1"
        format_result=$?
    else
        dotnet format --verify-no-changes --verbosity diagnostic
        format_result=$?
    fi
    
    if [ $format_result -ne 0 ]; then
        echo "❌ 代码格式不符合标准"
        echo "请运行: dotnet format 或 .\scripts\dev-tools.ps1 -Command format"
        exit 1
    fi
    
    # 快速构建检查
    echo "检查构建状态..."
    dotnet build --configuration Debug --no-restore --verbosity quiet
    if [ $? -ne 0 ]; then
        echo "❌ 构建失败"
        exit 1
    fi
    
    # 运行快速单元测试（跳过集成测试和性能测试）
    echo "运行单元测试..."
    dotnet test --configuration Debug --no-build --logger "console;verbosity=quiet" --filter "Category!=Integration&Category!=Performance&Category!=E2E"
    if [ $? -ne 0 ]; then
        echo "❌ 单元测试失败"
        exit 1
    fi
fi

echo "✅ 预提交检查通过"
exit 0
'@

    $preCommitPath = ".githooks/pre-commit"
    $preCommitHook | Out-File -FilePath $preCommitPath -Encoding ASCII -NoNewline
    Write-Host "创建pre-commit钩子" -ForegroundColor Cyan

    # 在Windows上，确保钩子可执行（虽然不是必需的，但是好习惯）
    if (Get-Command git -ErrorAction SilentlyContinue) {
        # 测试Git配置是否生效
        $hooksPath = git config core.hooksPath
        if ($hooksPath -eq ".githooks") {
            Write-Host "✅ Git钩子配置验证成功" -ForegroundColor Green
        } else {
            Write-Host "⚠️ Git钩子配置可能未生效" -ForegroundColor Yellow
        }
    }

    # 创建commit-msg钩子（可选）
    $commitMsgHook = @'
#!/bin/sh
# Commit message hook for Zsr.Tuse project

commit_regex='^(feat|fix|docs|style|refactor|test|chore|perf)(\(.+\))?: .{1,50}'

if ! grep -qE "$commit_regex" "$1"; then
    echo "❌ 提交消息格式不符合规范"
    echo "格式应为: type(scope): description"
    echo "类型: feat, fix, docs, style, refactor, test, chore, perf"
    echo "示例: feat(ui): add color picker component"
    exit 1
fi

echo "✅ 提交消息格式检查通过"
'@

    $commitMsgPath = ".githooks/commit-msg"
    $commitMsgHook | Out-File -FilePath $commitMsgPath -Encoding ASCII -NoNewline
    Write-Host "创建commit-msg钩子" -ForegroundColor Cyan

    Write-Host ""
    Write-Host "✅ Git钩子设置完成!" -ForegroundColor Green
    Write-Host ""
    Write-Host "已配置的钩子:" -ForegroundColor Cyan
    Write-Host "  • pre-commit: 代码格式检查、构建检查、单元测试" -ForegroundColor White
    Write-Host "  • commit-msg: 提交消息格式检查" -ForegroundColor White
    Write-Host ""
    Write-Host "现在提交代码时会自动运行质量检查。" -ForegroundColor Yellow
    Write-Host "如需绕过钩子检查，可使用: git commit --no-verify" -ForegroundColor Yellow

} catch {
    Write-Host "❌ Git钩子设置失败: $_" -ForegroundColor Red
    exit 1
}
'@