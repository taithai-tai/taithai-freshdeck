param([switch]$Release)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
if($Release){
 $p=New-Object System.Security.Cryptography.CspParameters(24)
 $p.KeyContainerName='taithai.FreshDeck.release.1'
 $p.Flags='UseNonExportableKey'
 $rsa=[Security.Cryptography.RSACryptoServiceProvider]::new(3072,$p)
 $pub=$rsa.ToXmlString($false)
 if((Test-Path public.xml) -and ((Get-Content public.xml -Raw).Trim() -ne $pub)){throw 'Wrong release account'}
 $pub | Set-Content public.xml -Encoding ASCII
}
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /out:FreshDeck.exe /resource:catalog.txt,catalog /resource:public.xml,key /resource:site\index.html,page Deck.cs
if($LASTEXITCODE){throw 'Compile failed'}
if($Release){
 $file=Get-Item FreshDeck.exe
 $v=$file.VersionInfo.FileVersion
 $msg=$v+'|'+(Get-FileHash $file.FullName).Hash
 $sig=$rsa.SignData([Text.Encoding]::ASCII.GetBytes($msg),'SHA256')
 ($msg+'|'+[Convert]::ToBase64String($sig)) | Set-Content update.txt -Encoding ASCII
 $rsa.Dispose()
}
