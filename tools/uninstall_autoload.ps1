# uninstall_autoload.ps1
# 卸载 Linglong Matrix 插件
# 强校验版本 - 彻底清理

$ErrorActionPreference = "Continue"

# --- 0. 环境准备与路径解析 ---
$AppData = [Environment]::GetFolderPath('ApplicationData') 
$LocalAppData = [Environment]::GetFolderPath('LocalApplicationData')

$BundleDst = Join-Path $AppData 'Autodesk\ApplicationPlugins\LLMatrix.bundle'
$RegInstallDir = Join-Path $LocalAppData 'LinglongMatrix'

Write-Host "正在卸载 Linglong Matrix..." -ForegroundColor Cyan

# --- 1. 删除 Bundle ---
if (Test-Path $BundleDst) {
    Remove-Item -Path $BundleDst -Recurse -Force
    if (Test-Path $BundleDst) {
        Write-Error "Bundle 删除失败: $BundleDst"
    } else {
        Write-Host "已删除 Bundle: $BundleDst" -ForegroundColor Green
    }
} else {
    Write-Host "未发现 Bundle 安装。" -ForegroundColor Gray
}

# --- 2. 清理注册表 ---
Write-Host "正在扫描注册表..."
$AutoCADRoot = "HKCU:\Software\Autodesk\AutoCAD"
$RegCleanCount = 0

if (Test-Path $AutoCADRoot) {
    $Versions = Get-ChildItem -Path $AutoCADRoot
    foreach ($Ver in $Versions) {
        $Products = Get-ChildItem -Path $Ver.PSPath
        foreach ($Prod in $Products) {
            $AppKeyPath = Join-Path $Prod.PSPath "Applications\LLMatrix"
            if (Test-Path $AppKeyPath) {
                Remove-Item -Path $AppKeyPath -Force
                if (-not (Test-Path $AppKeyPath)) {
                    Write-Host "已移除注册表项: $($Ver.PSChildName) / $($Prod.PSChildName)" -ForegroundColor Green
                    $RegCleanCount++
                } else {
                    Write-Error "注册表项删除失败: $($Prod.PSChildName)"
                }
            }
        }
    }
}
Write-Host "清理了 $RegCleanCount 个注册表项。"

# --- 3. 删除固定安装目录 ---
if (Test-Path $RegInstallDir) {
    Remove-Item -Path $RegInstallDir -Recurse -Force
    if (Test-Path $RegInstallDir) {
        Write-Error "固定安装目录删除失败: $RegInstallDir"
    } else {
        Write-Host "已删除程序文件: $RegInstallDir" -ForegroundColor Green
    }
}

Write-Host "`n卸载完成。" -ForegroundColor Cyan
