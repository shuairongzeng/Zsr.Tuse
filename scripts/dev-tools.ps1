# Zsr.Tuse Development Tools
# Usage: .\dev-tools.ps1 -Command <command>

param(
    [Parameter(Mandatory=$true)]
    [ValidateSet("test", "build", "clean", "format", "coverage", "quality-check", "setup")]
    [string]$Command
)

$SolutionFile = "Zsr.Tuse.sln"
$ErrorActionPreference = "Stop"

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

switch ($Command) {
    "test" {
        Write-Status "运行所有测试..."
        
        Write-Step "运行单元测试"
        dotnet test $SolutionFile --configuration Debug --logger "console;verbosity=normal" --filter "Category!=Integration&Category!=Performance&Category!=E2E"
        
        if ($LASTEXITCODE -eq 0) {
            Write-Step "运行集成测试"
            dotnet test $SolutionFile --configuration Debug --logger "console;verbosity=normal" --filter "Category=Integration"
        }
        
        if ($LASTEXITCODE -eq 0) {
            Write-Success "所有测试通过"
        } else {
            Write-Error "测试失败"
            exit 1
        }
    }
    
    "build" {
        Write-Status "构建解决方案..."
        
        Write-Step "还原NuGet包"
        dotnet restore $SolutionFile
        
        Write-Step "构建Debug版本"
        dotnet build $SolutionFile --configuration Debug --no-restore
        
        Write-Step "构建Release版本"
        dotnet build $SolutionFile --configuration Release --no-restore
        
        if ($LASTEXITCODE -eq 0) {
            Write-Success "构建完成"
        } else {
            Write-Error "构建失败"
            exit 1
        }
    }
    
    "clean" {
        Write-Status "清理项目..."
        
        Write-Step "清理解决方案"
        dotnet clean $SolutionFile
        
        Write-Step "删除bin和obj目录"
        Get-ChildItem -Path . -Recurse -Name "bin" -Directory | ForEach-Object {
            $path = $_.FullName ?? $_
            Write-Host "删除: $path" -ForegroundColor Cyan
            Remove-Item $path -Recurse -Force -ErrorAction SilentlyContinue
        }
        
        Get-ChildItem -Path . -Recurse -Name "obj" -Directory | ForEach-Object {
            $path = $_.FullName ?? $_
            Write-Host "删除: $path" -ForegroundColor Cyan
            Remove-Item $path -Recurse -Force -ErrorAction SilentlyContinue
        }
        
        Write-Step "清理测试结果"
        if (Test-Path "TestResults") {
            Remove-Item "TestResults" -Recurse -Force
        }
        
        if (Test-Path "coverage") {
            Remove-Item "coverage" -Recurse -Force
        }
        
        Write-Success "清理完成"
    }
    
    "format" {
        Write-Status "格式化代码..."
        
        Write-Step "运行代码格式化"
        dotnet format $SolutionFile --verbosity diagnostic
        
        if ($LASTEXITCODE -eq 0) {
            Write-Success "代码格式化完成"
        } else {
            Write-Error "代码格式化失败"
            exit 1
        }
    }
    
    "coverage" {
        Write-Status "生成代码覆盖率报告..."
        
        Write-Step "运行测试收集覆盖率"
        dotnet test $SolutionFile --collect:"XPlat Code Coverage" --results-directory TestResults --settings coverlet.runsettings
        
        Write-Step "安装reportgenerator工具"
        dotnet tool install -g dotnet-reportgenerator-globaltool --ignore-failed-sources
        
        Write-Step "生成HTML报告"
        reportgenerator "-reports:TestResults/**/coverage.cobertura.xml" "-targetdir:coverage" "-reporttypes:Html;JsonSummary"
        
        Write-Step "显示覆盖率统计"
        if (Test-Path "coverage/JsonSummary.json") {
            $coverage = Get-Content "coverage/JsonSummary.json" | ConvertFrom-Json
            $lineRate = $coverage.summary.linecoverage
            $branchRate = $coverage.summary.branchcoverage
            
            Write-Host "📊 代码覆盖率统计:" -ForegroundColor Cyan
            Write-Host "   行覆盖率: $lineRate%" -ForegroundColor $(if ($lineRate -ge 80) { "Green" } else { "Yellow" })
            Write-Host "   分支覆盖率: $branchRate%" -ForegroundColor $(if ($branchRate -ge 70) { "Green" } else { "Yellow" })
        }
        
        # 打开报告
        if (Test-Path "coverage/index.html") {
            Write-Success "覆盖率报告已生成"
            Write-Host "正在打开报告..." -ForegroundColor Cyan
            Start-Process "coverage/index.html"
        }
    }
    
    "quality-check" {
        Write-Status "执行质量检查..."
        
        Write-Step "检查代码格式"
        dotnet format $SolutionFile --verify-no-changes --verbosity diagnostic
        if ($LASTEXITCODE -ne 0) {
            Write-Error "代码格式不符合标准，请运行: .\dev-tools.ps1 -Command format"
            exit 1
        }
        
        Write-Step "还原依赖"
        dotnet restore $SolutionFile
        
        Write-Step "检查构建状态"
        dotnet build $SolutionFile --configuration Release --no-restore
        if ($LASTEXITCODE -ne 0) {
            Write-Error "构建失败"
            exit 1
        }
        
        Write-Step "运行测试"
        dotnet test $SolutionFile --configuration Release --no-build --logger "console;verbosity=quiet"
        if ($LASTEXITCODE -ne 0) {
            Write-Error "测试失败"
            exit 1
        }
        
        Write-Step "检查安全漏洞"
        dotnet list package --vulnerable --include-transitive > security-report.txt
        if (Select-String -Path security-report.txt -Pattern "has the following vulnerable packages" -Quiet) {
            Write-Error "发现安全漏洞，请检查security-report.txt"
            Get-Content security-report.txt
            exit 1
        } else {
            Remove-Item security-report.txt -ErrorAction SilentlyContinue
        }
        
        Write-Success "质量检查通过!"
    }
    
    "setup" {
        Write-Status "设置开发环境..."
        
        Write-Step "验证.NET SDK版本"
        $dotnetVersion = dotnet --version
        Write-Host "当前.NET SDK版本: $dotnetVersion" -ForegroundColor Cyan
        
        Write-Step "还原所有NuGet包"
        dotnet restore $SolutionFile
        
        Write-Step "构建解决方案"
        dotnet build $SolutionFile --configuration Debug
        
        Write-Step "运行快速测试验证"
        dotnet test $SolutionFile --configuration Debug --no-build --logger "console;verbosity=quiet" --filter "Category!=Integration&Category!=Performance&Category!=E2E"
        
        Write-Step "安装全局工具"
        dotnet tool install -g dotnet-reportgenerator-globaltool --ignore-failed-sources
        dotnet tool install -g dotnet-format --ignore-failed-sources
        
        Write-Step "设置Git钩子"
        if (Test-Path "scripts/setup-githooks.ps1") {
            & "scripts/setup-githooks.ps1"
        }
        
        Write-Success "开发环境设置完成!"
        Write-Host "可用命令:" -ForegroundColor Cyan
        Write-Host "  .\dev-tools.ps1 -Command build         # 构建项目" -ForegroundColor White
        Write-Host "  .\dev-tools.ps1 -Command test          # 运行测试" -ForegroundColor White
        Write-Host "  .\dev-tools.ps1 -Command coverage      # 生成覆盖率报告" -ForegroundColor White
        Write-Host "  .\dev-tools.ps1 -Command quality-check # 质量检查" -ForegroundColor White
        Write-Host "  .\dev-tools.ps1 -Command format        # 格式化代码" -ForegroundColor White
        Write-Host "  .\dev-tools.ps1 -Command clean         # 清理项目" -ForegroundColor White
    }
}