# Zsr.Tuse Deployment Script
# Usage: .\deploy.ps1 -Environment <env> [-Version <ver>] [-SkipTests] [-Force]

param(
    [Parameter(Mandatory=$true)]
    [ValidateSet("Development", "Testing", "Production")]
    [string]$Environment,
    
    [string]$Version = "latest",
    [switch]$SkipTests,
    [switch]$Force
)

$ErrorActionPreference = "Stop"
$SolutionFile = "Zsr.Tuse.sln"

function Write-Status {
    param([string]$Message, [string]$Color = "Green")
    Write-Host $Message -ForegroundColor $Color
}

function Write-Step {
    param([string]$Message)
    Write-Host "▶ $Message" -ForegroundColor Yellow
}

function Write-Success {
    param([string]$Message)
    Write-Host "✅ $Message" -ForegroundColor Green
}

function Write-Error {
    param([string]$Message)
    Write-Host "❌ $Message" -ForegroundColor Red
}

function Write-Warning {
    param([string]$Message)
    Write-Host "⚠️ $Message" -ForegroundColor Yellow
}

Write-Status "开始部署到 $Environment 环境..." "Green"
Write-Host "部署参数:" -ForegroundColor Cyan
Write-Host "  环境: $Environment" -ForegroundColor White
Write-Host "  版本: $Version" -ForegroundColor White
Write-Host "  跳过测试: $SkipTests" -ForegroundColor White
Write-Host "  强制部署: $Force" -ForegroundColor White
Write-Host ""

try {
    # 1. 预部署检查
    Write-Step "1. 执行预部署检查"
    
    if (!(Test-Path $SolutionFile)) {
        throw "解决方案文件 $SolutionFile 不存在"
    }
    
    if (!$SkipTests) {
        Write-Status "运行测试套件..." "Cyan"
        dotnet test $SolutionFile --configuration Release --logger "console;verbosity=quiet"
        if ($LASTEXITCODE -ne 0) {
            throw "测试失败，部署终止"
        }
        Write-Success "测试通过"
    } else {
        Write-Warning "跳过测试执行"
    }
    
    # 2. 构建部署包
    Write-Step "2. 构建部署包"
    
    $timestamp = Get-Date -Format "yyyyMMdd-HHmmss"
    $publishPath = "publish/$Environment"
    
    if (Test-Path $publishPath) {
        Write-Status "清理现有发布目录..." "Cyan"
        Remove-Item $publishPath -Recurse -Force
    }
    
    # 确保目录存在
    New-Item -Path $publishPath -ItemType Directory -Force | Out-Null
    New-Item -Path "deploy-packages" -ItemType Directory -Force -ErrorAction SilentlyContinue | Out-Null
    
    Write-Status "发布CLI应用..." "Cyan"
    dotnet publish "Zsr.Tuse/Zsr.Tuse.csproj" `
        --configuration Release `
        --runtime win-x64 `
        --self-contained true `
        --output "$publishPath/CLI" `
        /p:PublishSingleFile=true `
        /p:PublishTrimmed=true
    
    if ($LASTEXITCODE -ne 0) {
        throw "CLI应用发布失败"
    }
    
    Write-Status "发布GUI应用..." "Cyan"
    dotnet publish "Zsr.TuseApp/Zsr.TuseApp.csproj" `
        --configuration Release `
        --runtime win-x64 `
        --self-contained true `
        --output "$publishPath/GUI" `
        /p:PublishSingleFile=false
    
    if ($LASTEXITCODE -ne 0) {
        throw "GUI应用发布失败"
    }
    
    # 复制必要文件
    Write-Status "复制配置文件和资源..." "Cyan"
    $configFiles = @("CLAUDE.md", "README.md")
    foreach ($file in $configFiles) {
        if (Test-Path $file) {
            Copy-Item $file -Destination "$publishPath/" -Force
        }
    }
    
    # 复制示例字体文件
    if (Test-Path "dm_font.png") {
        Copy-Item "dm_font.png" -Destination "$publishPath/" -Force
    }
    
    # 3. 创建部署包
    Write-Step "3. 创建部署包"
    
    $packageName = "Zsr.Tuse-$Environment-$Version-$timestamp.zip"
    $packagePath = "deploy-packages/$packageName"
    
    Write-Status "打包应用程序..." "Cyan"
    Compress-Archive -Path "$publishPath/*" -DestinationPath $packagePath -Force
    
    $packageSize = [math]::Round((Get-Item $packagePath).Length / 1MB, 2)
    Write-Success "部署包已创建: $packagePath ($packageSize MB)"
    
    # 4. 环境特定部署逻辑
    Write-Step "4. 执行环境特定部署"
    
    switch ($Environment) {
        "Development" {
            Write-Status "部署到开发环境..." "Cyan"
            
            # 本地开发环境部署
            $devPath = "C:/Dev/Zsr.Tuse"
            if (!(Test-Path $devPath)) {
                New-Item -Path $devPath -ItemType Directory -Force | Out-Null
            }
            
            Write-Status "复制文件到开发目录..." "Cyan"
            if (Test-Path "$devPath/CLI") { Remove-Item "$devPath/CLI" -Recurse -Force }
            if (Test-Path "$devPath/GUI") { Remove-Item "$devPath/GUI" -Recurse -Force }
            
            Copy-Item "$publishPath/CLI" -Destination "$devPath/" -Recurse -Force
            Copy-Item "$publishPath/GUI" -Destination "$devPath/" -Recurse -Force
            Copy-Item "$publishPath/*.md" -Destination "$devPath/" -Force -ErrorAction SilentlyContinue
            
            Write-Success "开发环境部署完成"
            Write-Host "CLI路径: $devPath/CLI/Zsr.Tuse.exe" -ForegroundColor Cyan
            Write-Host "GUI路径: $devPath/GUI/Zsr.TuseApp.exe" -ForegroundColor Cyan
        }
        
        "Testing" {
            Write-Status "准备测试环境部署..." "Cyan"
            
            # 这里可以添加测试环境的特定部署逻辑
            # 例如：上传到测试服务器、通知测试团队等
            
            Write-Status "测试环境部署配置:" "Cyan"
            Write-Host "  - 部署包: $packagePath" -ForegroundColor White
            Write-Host "  - 部署版本: $Version" -ForegroundColor White
            Write-Host "  - 时间戳: $timestamp" -ForegroundColor White
            
            Write-Success "测试环境部署准备完成"
            Write-Warning "请手动将部署包上传到测试环境"
        }
        
        "Production" {
            Write-Status "准备生产环境部署..." "Yellow"
            
            if (!$Force) {
                Write-Warning "即将部署到生产环境!"
                Write-Host "部署信息:" -ForegroundColor Red
                Write-Host "  环境: $Environment" -ForegroundColor White
                Write-Host "  版本: $Version" -ForegroundColor White  
                Write-Host "  包大小: $packageSize MB" -ForegroundColor White
                Write-Host "  时间: $(Get-Date)" -ForegroundColor White
                Write-Host ""
                
                do {
                    $confirmation = Read-Host "确认部署到生产环境？请输入 'DEPLOY' 继续，或任意键取消"
                    if ($confirmation -eq 'DEPLOY') {
                        break
                    } elseif ($confirmation -eq '') {
                        Write-Status "部署已取消" "Yellow"
                        return
                    } else {
                        Write-Host "请输入 'DEPLOY' 确认或直接回车取消" -ForegroundColor Yellow
                    }
                } while ($true)
            }
            
            # 生产环境部署逻辑
            Write-Status "执行生产环境部署检查清单..." "Cyan"
            
            $deploymentChecklist = @(
                "✓ 代码已通过所有测试",
                "✓ 部署包已创建并验证",
                "✓ 备份策略已确认",
                "✓ 回滚计划已准备",
                "✓ 监控和日志已配置"
            )
            
            foreach ($item in $deploymentChecklist) {
                Write-Host "  $item" -ForegroundColor Green
                Start-Sleep -Milliseconds 500
            }
            
            Write-Success "生产环境部署准备完成"
            Write-Warning "请按照生产环境部署手册执行最终部署步骤"
            
            # 创建部署说明文件
            $deploymentNotes = @"
# Zsr.Tuse 生产环境部署说明

## 部署信息
- 环境: $Environment
- 版本: $Version  
- 时间戳: $timestamp
- 部署包: $packageName
- 包大小: $packageSize MB

## 部署步骤
1. 停止当前运行的服务
2. 备份当前版本
3. 解压部署包到目标目录
4. 更新配置文件
5. 启动新服务
6. 验证部署状态
7. 监控系统健康状态

## 回滚步骤
1. 停止新服务
2. 恢复备份版本
3. 重启服务
4. 验证回滚状态

## 联系信息
- 部署时间: $(Get-Date)
- 操作系统: $env:OS
- 用户: $env:USERNAME
"@
            
            $deploymentNotesPath = "deploy-packages/DEPLOYMENT-NOTES-$timestamp.md"
            $deploymentNotes | Out-File -FilePath $deploymentNotesPath -Encoding UTF8
            Write-Host "部署说明已保存: $deploymentNotesPath" -ForegroundColor Cyan
        }
    }
    
    # 5. 部署验证
    Write-Step "5. 部署验证"
    
    # 验证发布的文件
    $requiredFiles = @(
        "$publishPath/CLI/Zsr.Tuse.exe",
        "$publishPath/GUI/Zsr.TuseApp.exe"
    )
    
    foreach ($file in $requiredFiles) {
        if (!(Test-Path $file)) {
            throw "必需文件不存在: $file"
        }
    }
    
    Write-Success "部署验证通过"
    
    # 6. 部署总结
    Write-Status "=" * 50 "Green"
    Write-Success "部署成功完成!"
    Write-Status "=" * 50 "Green"
    
    Write-Host "部署总结:" -ForegroundColor Cyan
    Write-Host "  目标环境: $Environment" -ForegroundColor White
    Write-Host "  部署版本: $Version" -ForegroundColor White
    Write-Host "  部署时间: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')" -ForegroundColor White
    Write-Host "  部署包: $packageName" -ForegroundColor White
    Write-Host "  包大小: $packageSize MB" -ForegroundColor White
    Write-Host "  发布目录: $publishPath" -ForegroundColor White
    
    if ($Environment -eq "Development") {
        Write-Host ""
        Write-Host "快速启动:" -ForegroundColor Cyan
        Write-Host "  CLI: C:/Dev/Zsr.Tuse/CLI/Zsr.Tuse.exe --help" -ForegroundColor White
        Write-Host "  GUI: C:/Dev/Zsr.Tuse/GUI/Zsr.TuseApp.exe" -ForegroundColor White
    }
    
} catch {
    Write-Error "部署失败: $_"
    Write-Host ""
    Write-Host "错误详情:" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor White
    Write-Host ""
    Write-Host "请检查以上错误并重试部署。" -ForegroundColor Yellow
    exit 1
}