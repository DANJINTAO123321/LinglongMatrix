# install_autoload.ps1
# 一键安装 Linglong Matrix 的 AutoCAD 自动加载
# 目标：运行一次脚本后，Bundle 必然落地；注册表兜底尽力写入；全程强日志 + 强校验，拒绝静默失败

$ErrorActionPreference = 'Stop'

Write-Host '[0/5] 初始化安装环境...' -ForegroundColor Cyan

$AppData = [Environment]::GetFolderPath('ApplicationData')            # Roaming
$LocalAppData = [Environment]::GetFolderPath('LocalApplicationData')  # Local

$AppPlugins = Join-Path $AppData 'Autodesk\ApplicationPlugins'
$BundleDst = Join-Path $AppPlugins 'LLMatrix.bundle'
$BundleContents = Join-Path $BundleDst 'Contents'
$RegInstallDir = Join-Path $LocalAppData 'LinglongMatrix\Contents'

$SourceDllDir = Join-Path $PSScriptRoot '..\src\LLMatrix.CadAdapter\bin\Debug\net48'
$SourceDllDir = (Resolve-Path $SourceDllDir).Path
$SourceBundleTemplate = Join-Path $PSScriptRoot 'Bundle\LLMatrix.bundle'
$SourceBundleXml = Join-Path $SourceBundleTemplate 'PackageContents.xml'

Write-Host ('Resolved AppPluginsPath = ' + $AppPlugins)
Write-Host ('Resolved BundleDst      = ' + $BundleDst)
Write-Host ('Resolved SourceDllDir   = ' + $SourceDllDir)
Write-Host ('Resolved RegInstallDir  = ' + $RegInstallDir)

Write-Host "`n[1/5] 检查构建产物..." -ForegroundColor Cyan
if (-not (Test-Path (Join-Path $SourceDllDir 'LLMatrix.CadAdapter.dll'))) {
    Write-Error ('找不到构建产物：' + (Join-Path $SourceDllDir 'LLMatrix.CadAdapter.dll'))
    throw
}
if (-not (Test-Path $SourceBundleXml)) {
    Write-Error ('找不到 PackageContents.xml：' + $SourceBundleXml)
    throw
}
Write-Host '构建产物校验通过。' -ForegroundColor Green

Write-Host "`n[2/5] 安装 Bundle（首选）..." -ForegroundColor Cyan
New-Item -Path $AppPlugins -ItemType Directory -Force | Out-Null

if (Test-Path $BundleDst) {
    Remove-Item -Path $BundleDst -Recurse -Force
}

Copy-Item -Path $SourceBundleTemplate -Destination $BundleDst -Recurse -Force
New-Item -Path $BundleContents -ItemType Directory -Force | Out-Null
Copy-Item -Path (Join-Path $SourceDllDir '*') -Destination $BundleContents -Recurse -Force

Write-Host '执行 Bundle 强校验...' -ForegroundColor Cyan
if (-not (Test-Path $BundleDst)) { Write-Error ('Bundle 目录不存在：' + $BundleDst); throw }
if (-not (Test-Path (Join-Path $BundleDst 'PackageContents.xml'))) { Write-Error 'Bundle 缺少 PackageContents.xml'; throw }
if (-not (Test-Path (Join-Path $BundleContents 'LLMatrix.CadAdapter.dll'))) { Write-Error 'Bundle 缺少 LLMatrix.CadAdapter.dll'; throw }

Write-Host ('Installed Bundle => ' + $BundleDst) -ForegroundColor Green
Write-Host ('Bundle dll       => ' + (Join-Path $BundleContents 'LLMatrix.CadAdapter.dll'))

Write-Host "`n[3/5] 部署注册表兜底（固定 DLL 路径 + HKCU 自动发现）..." -ForegroundColor Cyan
if (Test-Path $RegInstallDir) {
    Remove-Item -Path $RegInstallDir -Recurse -Force
}
New-Item -Path $RegInstallDir -ItemType Directory -Force | Out-Null
Copy-Item -Path (Join-Path $SourceDllDir '*') -Destination $RegInstallDir -Recurse -Force

$RegistryDll = Join-Path $RegInstallDir 'LLMatrix.CadAdapter.dll'
if (-not (Test-Path $RegistryDll)) { Write-Error ('注册表落地目录缺少 DLL：' + $RegistryDll); throw }
Write-Host ('Registry dll     => ' + $RegistryDll)

$AutoCADRoot = 'HKCU:\Software\Autodesk\AutoCAD'
$RegSuccessCount = 0

if (Test-Path $AutoCADRoot) {
    $Versions = Get-ChildItem -Path $AutoCADRoot -ErrorAction SilentlyContinue
    foreach ($Ver in $Versions) {
        $Products = Get-ChildItem -Path $Ver.PSPath -ErrorAction SilentlyContinue
        foreach ($Prod in $Products) {
            $AppsKey = Join-Path $Prod.PSPath 'Applications'
            if (-not (Test-Path $AppsKey)) {
                New-Item -Path $AppsKey -Force | Out-Null
            }

            $AppKey = Join-Path $AppsKey 'LLMatrix'
            New-Item -Path $AppKey -Force | Out-Null

            New-ItemProperty -Path $AppKey -Name 'DESCRIPTION' -Value 'Linglong Matrix' -PropertyType String -Force | Out-Null
            New-ItemProperty -Path $AppKey -Name 'LOADCTRLS' -Value 2 -PropertyType DWord -Force | Out-Null
            New-ItemProperty -Path $AppKey -Name 'MANAGED' -Value 1 -PropertyType DWord -Force | Out-Null
            New-ItemProperty -Path $AppKey -Name 'LOADER' -Value $RegistryDll -PropertyType String -Force | Out-Null

            $props = Get-ItemProperty -Path $AppKey
            Write-Host ('注册表写入 => ' + $AppKey) -ForegroundColor Green
            Write-Host ('  DESCRIPTION = ' + $props.DESCRIPTION)
            Write-Host ('  LOADCTRLS    = ' + $props.LOADCTRLS)
            Write-Host ('  MANAGED      = ' + $props.MANAGED)
            Write-Host ('  LOADER       = ' + $props.LOADER)

            if ($props.LOADER -eq $RegistryDll -and $props.LOADCTRLS -eq 2 -and $props.MANAGED -eq 1) {
                $RegSuccessCount++
            } else {
                Write-Warning ('注册表回读校验失败：' + $AppKey)
            }
        }
    }
} else {
    Write-Warning "未检测到 AutoCAD 注册表键值（可能未运行过 CAD），仅依赖 Bundle 加载。"
}

Write-Host "`n[4/5] 安装摘要（便于截图）" -ForegroundColor Cyan
Write-Host '----------------------------------------------------------------'
Write-Host ('Installed Bundle => ' + $BundleDst)
Write-Host ('Bundle dll       => ' + (Join-Path $BundleContents 'LLMatrix.CadAdapter.dll'))
Write-Host ('Registry dll     => ' + $RegistryDll)
Write-Host ('Registry Keys    => 已写入并校验通过：' + $RegSuccessCount + ' 个 AutoCAD 产品键')
Write-Host '----------------------------------------------------------------'

Write-Host "`n[5/5] 安装完成！" -ForegroundColor Green
Write-Host '下一步：重启 AutoCAD 2026，命令行必须出现：[LLMATRIX] AutoLoad OK (CadAdapter)'
