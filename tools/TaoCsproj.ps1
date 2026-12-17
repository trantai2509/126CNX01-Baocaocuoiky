<#
  TaoCsproj.ps1 - Sinh lai file QuanLyNhanVienNhaHang.csproj (kieu .NET Framework co dien,
  mo duoc bang Visual Studio 2017/2019/2022) tu cac file dang co trong thu muc du an:
    - *.cs                    -> Compile (Form/UserControl/Component + DependentUpon cho *.Designer.cs)
    - Data\*.xml, Schemas\*.xsd, Schemas\DTD\*.dtd, Reports\*.xsl* -> Content, chep ra thu muc output
  Chay lai moi khi them/xoa file.
#>
$ErrorActionPreference = 'Stop'
$proj = (Resolve-Path (Join-Path $PSScriptRoot "..\QuanLyNhanVienNhaHang")).Path
$name = "QuanLyNhanVienNhaHang"
$guid = "{7C1A2B3D-4E5F-4A6B-9C8D-0E1F2A3B4C5D}"

function Get-Rel([string]$full) { return $full.Substring($proj.Length + 1) }

$baseRegex = 'class\s+\w+\s*:\s*(?:System\.Windows\.Forms\.)?(?:QuanLyNhanVienNhaHang\.GUI\.)?(\w+)'
$controlBases = @('Control', 'Button', 'Panel', 'Label', 'TextBox', 'ComboBox', 'DataGridView', 'FlowLayoutPanel',
                  'TableLayoutPanel', 'PictureBox', 'ProgressBar', 'CheckBox', 'RadioButton', 'TabControl', 'ListView',
                  'RichTextBox', 'ListBox', 'Component', 'ToolStrip', 'StatusStrip', 'MenuStrip', 'SplitContainer',
                  'GroupBox', 'NumericUpDown', 'DateTimePicker', 'ScrollableControl', 'ContainerControl', 'MaskedTextBox')

$compile = New-Object System.Collections.Generic.List[string]
$csFiles = Get-ChildItem $proj -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' } | Sort-Object FullName
foreach ($f in $csFiles) {
  $rel = Get-Rel $f.FullName
  if ($f.Name -like '*.Designer.cs') {
    $parent = $f.Name -replace '\.Designer\.cs$', '.cs'
    $compile.Add("    <Compile Include=`"$rel`">`r`n      <DependentUpon>$parent</DependentUpon>`r`n    </Compile>")
    continue
  }
  $sub = $null
  $designer = Join-Path $f.DirectoryName ($f.BaseName + ".Designer.cs")
  $content = [IO.File]::ReadAllText($f.FullName)
  $m = [regex]::Match($content, $baseRegex)
  if (Test-Path $designer) {
    if ($f.BaseName -like 'Frm*') { $sub = 'Form' } else { $sub = 'UserControl' }
  }
  elseif ($m.Success) {
    $b = $m.Groups[1].Value
    if ($b -eq 'Form') { $sub = 'Form' }
    elseif ($b -eq 'UserControl' -or $b -eq 'UcBase') { $sub = 'UserControl' }
    elseif ($controlBases -contains $b) { $sub = 'Component' }
  }
  if ($sub) { $compile.Add("    <Compile Include=`"$rel`">`r`n      <SubType>$sub</SubType>`r`n    </Compile>") }
  else { $compile.Add("    <Compile Include=`"$rel`" />") }
}

$content = New-Object System.Collections.Generic.List[string]
$patterns = @(@("Data", "*.xml"), @("Schemas", "*.xsd"), @("Schemas\DTD", "*.dtd"), @("Reports", "*.xsl*"))
foreach ($p in $patterns) {
  $dir = Join-Path $proj $p[0]
  if (-not (Test-Path $dir)) { continue }
  Get-ChildItem $dir -Filter $p[1] -File | Sort-Object Name | ForEach-Object {
    $rel = Get-Rel $_.FullName
    $content.Add("    <Content Include=`"$rel`">`r`n      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>`r`n    </Content>")
  }
}

$iconLine = ""
$iconItem = ""
if (Test-Path (Join-Path $proj "Resources\app.ico")) {
  $iconLine = "`r`n    <ApplicationIcon>Resources\app.ico</ApplicationIcon>"
  $iconItem = "`r`n    <Content Include=`"Resources\app.ico`" />"
}

$refs = @("System", "System.Core", "System.Data", "System.Design", "System.Drawing", "System.IO.Compression",
          "System.IO.Compression.FileSystem", "System.Security", "System.Windows.Forms",
          "System.Windows.Forms.DataVisualization", "System.Xml", "System.Xml.Linq", "Microsoft.CSharp")
$refLines = ($refs | ForEach-Object { "    <Reference Include=`"$_`" />" }) -join "`r`n"

$xml = @"
<?xml version="1.0" encoding="utf-8"?>
<Project ToolsVersion="15.0" xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
  <Import Project="`$(MSBuildExtensionsPath)\`$(MSBuildToolsVersion)\Microsoft.Common.props" Condition="Exists('`$(MSBuildExtensionsPath)\`$(MSBuildToolsVersion)\Microsoft.Common.props')" />
  <PropertyGroup>
    <Configuration Condition=" '`$(Configuration)' == '' ">Debug</Configuration>
    <Platform Condition=" '`$(Platform)' == '' ">AnyCPU</Platform>
    <ProjectGuid>$guid</ProjectGuid>
    <OutputType>WinExe</OutputType>
    <RootNamespace>$name</RootNamespace>
    <AssemblyName>$name</AssemblyName>
    <TargetFrameworkVersion>v4.8</TargetFrameworkVersion>
    <FileAlignment>512</FileAlignment>
    <AutoGenerateBindingRedirects>true</AutoGenerateBindingRedirects>
    <Deterministic>true</Deterministic>
    <LangVersion>7.3</LangVersion>
    <ApplicationManifest>app.manifest</ApplicationManifest>
    <StartupObject>$name.Program</StartupObject>$iconLine
  </PropertyGroup>
  <PropertyGroup Condition=" '`$(Configuration)|`$(Platform)' == 'Debug|AnyCPU' ">
    <PlatformTarget>AnyCPU</PlatformTarget>
    <DebugSymbols>true</DebugSymbols>
    <DebugType>full</DebugType>
    <Optimize>false</Optimize>
    <OutputPath>bin\Debug\</OutputPath>
    <DefineConstants>DEBUG;TRACE</DefineConstants>
    <ErrorReport>prompt</ErrorReport>
    <WarningLevel>4</WarningLevel>
    <Prefer32Bit>false</Prefer32Bit>
  </PropertyGroup>
  <PropertyGroup Condition=" '`$(Configuration)|`$(Platform)' == 'Release|AnyCPU' ">
    <PlatformTarget>AnyCPU</PlatformTarget>
    <DebugType>pdbonly</DebugType>
    <Optimize>true</Optimize>
    <OutputPath>bin\Release\</OutputPath>
    <DefineConstants>TRACE</DefineConstants>
    <ErrorReport>prompt</ErrorReport>
    <WarningLevel>4</WarningLevel>
    <Prefer32Bit>false</Prefer32Bit>
  </PropertyGroup>
  <ItemGroup>
$refLines
  </ItemGroup>
  <ItemGroup>
$($compile -join "`r`n")
  </ItemGroup>
  <ItemGroup>
    <None Include="App.config" />
    <None Include="app.manifest" />$iconItem
  </ItemGroup>
  <ItemGroup>
$($content -join "`r`n")
  </ItemGroup>
  <Import Project="`$(MSBuildToolsPath)\Microsoft.CSharp.targets" />
</Project>
"@

$xml = $xml -replace "`r?`n", "`r`n"
$out = Join-Path $proj "$name.csproj"
[IO.File]::WriteAllText($out, $xml, (New-Object System.Text.UTF8Encoding $true))
"Da tao $out : $($compile.Count) file ma nguon, $($content.Count) file noi dung."
