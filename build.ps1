param([switch]$Release,[switch]$CiTest)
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
$mode=if($CiTest){"/define:CI"}else{"/define:PUBLIC"}
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo $mode /target:winexe /win32manifest:app.manifest /optimize+ /out:FreshDeck.exe /resource:catalog.txt,catalog /resource:public.xml,key /resource:site\index.html,page /resource:icons\0.png,logo0 /resource:icons\1.png,logo1 /resource:icons\2.png,logo2 /resource:icons\3.png,logo3 /resource:icons\4.png,logo4 /resource:icons\5.png,logo5 /resource:icons\6.png,logo6 /resource:icons\7.png,logo7 /resource:icons\8.png,logo8 /resource:icons\9.png,logo9 /resource:icons\10.png,logo10 /resource:icons\11.png,logo11 Deck.cs
if($LASTEXITCODE){throw 'Compile failed'}
if($Release){
 $file=Get-Item FreshDeck.exe
 $v=$file.VersionInfo.FileVersion
 $msg=$v+'|'+(Get-FileHash $file.FullName).Hash
 $sig=$rsa.SignData([Text.Encoding]::ASCII.GetBytes($msg),'SHA256')
 ($msg+'|'+[Convert]::ToBase64String($sig)) | Set-Content update.txt -Encoding ASCII
 $rsa.Dispose()
}


