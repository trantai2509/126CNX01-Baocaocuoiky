<#
  cap-nhat-word.ps1 - Mo bao cao bang Microsoft Word (COM), cap nhat Muc luc / Danh muc hinh / Danh muc bang
  va cac truong (so trang), luu lai, xuat them ban PDF de doc thu.
#>
param(
  [string]$Docx = (Join-Path $PSScriptRoot "..\BaoCao_QuanLyNhanVienNhaHang.docx"),
  [string]$Pdf = (Join-Path $PSScriptRoot "..\BaoCao_QuanLyNhanVienNhaHang.pdf")
)
$ErrorActionPreference = 'Stop'
$Docx = (Resolve-Path $Docx).Path
$word = New-Object -ComObject Word.Application
$word.Visible = $false
$word.DisplayAlerts = 0
try {
  $doc = $word.Documents.Open($Docx, $false, $false, $false)
  for ($lan = 0; $lan -lt 2; $lan++) {
    foreach ($toc in $doc.TablesOfContents) { [void]$toc.Update() }
    [void]$doc.Fields.Update()
  }
  $doc.Save()
  "Trang: " + $doc.ComputeStatistics(2)
  if ($Pdf) {
    $doc.ExportAsFixedFormat($Pdf, 17)
    "PDF: $Pdf"
  }
  $doc.Close($false)
}
finally {
  $word.Quit()
  [void][System.Runtime.InteropServices.Marshal]::ReleaseComObject($word)
}
