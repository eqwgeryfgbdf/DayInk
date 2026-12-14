param([string]$Dotnet='dotnet',[string]$Wix='wix',[string]$Feed='')
$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
$env:DOTNET_CLI_TELEMETRY_OPTOUT=1
$env:DOTNET_CLI_HOME="$PSScriptRoot\.build"
$env:NUGET_PACKAGES="$PSScriptRoot\.build\nuget"
$extra=@()
if($Feed){$extra=@('--source',$Feed)}
# A changed crop origin appears in the filename. Never package two origins for one object.
$parts=Get-ChildItem assets/parts -File -Filter '*.png'
$dupes=$parts | Group-Object { ($_.BaseName.Split('.')[0..1]) -join '.' } | Where-Object Count -gt 1
if($dupes){throw "Duplicate moving objects: $($dupes.Name -join ', ')"}
if($parts.Count -ne 125 -or (Get-ChildItem assets/plates -File -Filter '*.jpg').Count -ne 49){throw 'Incomplete artwork. Rebuild with tools/Studio.csproj.'}
$expected=Get-ChildItem assets/plates -File -Filter '*.jpg' | Select-Object -ExpandProperty BaseName
$paintings=Get-ChildItem assets/paintings -File -Filter '*.png'
if(Compare-Object $expected $paintings.BaseName){throw 'Watercolor and classic IDs differ'}
if(($paintings|Get-FileHash|Group-Object Hash).Count -ne 49){throw 'Duplicate watercolor painting'}
foreach($font in 'SourceHanSansTC-Bold.otf','SourceHanSerifTC-Regular.otf','LXGWWenKaiTC-Regular.ttf','Sans-LICENSE.txt','Serif-LICENSE.txt','WenKai-OFL.txt'){
  if(!(Test-Path -LiteralPath "assets/fonts/$font" -PathType Leaf)){throw "Missing font asset $font"}
}
New-Item -ItemType Directory dist -Force | Out-Null
& $Dotnet publish src\SeasonWisp.csproj -c Release -o .build\SeasonWisp\publish @extra
if($LASTEXITCODE){throw 'Publish failed'}
foreach($name in 'fonts','paintings'){
  $assets=Get-ChildItem "assets/$name" -File
  $published=Get-ChildItem ".build/SeasonWisp/publish/$name" -File
  if(Compare-Object $assets.Name $published.Name){throw "Check published $name for stale files"}
}
$runtime=Get-ChildItem "$env:NUGET_PACKAGES\microsoft.netcore.app.runtime.win-x64" -Directory | Sort-Object LastWriteTime -Descending | Select-Object -First 1
Get-Content -LiteralPath "$($runtime.FullName)\LICENSE.TXT","$($runtime.FullName)\THIRD-PARTY-NOTICES.TXT","$env:NUGET_PACKAGES\microsoft.windowsdesktop.app.runtime.win-x64\$($runtime.Name)\LICENSE" | Set-Content -LiteralPath .build\SeasonWisp\publish\Runtime-Licenses.txt -Encoding utf8
$msi="dist\SeasonWisp-0.7.1-win-x64.msi"
$include='<Include xmlns="http://wixtoolset.org/schemas/v4/wxs">'
$files=@($include)
foreach($file in Get-ChildItem .build\SeasonWisp\publish -File | Where-Object Name -ne 'SeasonWisp.exe'){
  $files+='<File Source="'+$file.FullName+'"/>'
}
$files+='</Include>'
$files | Set-Content .build\Runtime.wxi -Encoding utf8
$locales=@($include)
$refs=@('<Wix xmlns="http://wixtoolset.org/schemas/v4/wxs"><Fragment><ComponentGroup Id="Locales">')
foreach($folder in Get-ChildItem .build\SeasonWisp\publish -Directory){
  $id='Locale'+$folder.Name.Replace('-','')
  $key=[guid]::new([byte[]]([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes("SeasonWisp-"+$id))[0..15]))
  $locales+='<Directory Name="'+$folder.Name+'" Id="D'+$id+'"><Component Id="'+$id+'" Guid="'+$key+'" Bitness="always64"><RegistryValue Root="HKCU" Key="Software\EMO Lab\SeasonWisp" Name="'+$id+'" Value="1" Type="integer" KeyPath="yes"/>'
  foreach($entry in Get-ChildItem $folder.FullName -File){$locales+='<File Source="'+$entry.FullName+'"/>'}
  $locales+='<RemoveFolder Id="Remove'+$id+'" On="uninstall"/></Component></Directory>'
  $refs+='<ComponentRef Id="'+$id+'"/>'
}
$locales+='</Include>'
$refs+='</ComponentGroup></Fragment></Wix>'
$locales | Set-Content .build\Locales.wxi -Encoding utf8
$refs | Set-Content .build\Locales.wxs -Encoding utf8
& $Wix build tools\Product.wxs .build\Locales.wxs -I .build -arch x64 -intermediateFolder .build\wix -pdbtype none -o $msi
if($LASTEXITCODE){throw 'MSI build failed'}
$hash=(Get-FileHash -LiteralPath $msi -Algorithm SHA256).Hash
"$hash  $(Split-Path $msi -Leaf)" | Set-Content -LiteralPath "$msi.sha256" -Encoding ascii
Get-Item $msi | Select-Object FullName,Length
