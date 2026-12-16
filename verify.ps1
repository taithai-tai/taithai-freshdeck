$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$a=(Get-Content update.txt -Raw).Trim().Split('|')
$rsa=New-Object Security.Cryptography.RSACryptoServiceProvider
$rsa.PersistKeyInCsp=$false
$rsa.FromXmlString((Get-Content public.xml -Raw))
$msg=[Text.Encoding]::ASCII.GetBytes($a[0]+'|'+$a[1])
$sig=[Convert]::FromBase64String($a[2])
if(!$rsa.VerifyData($msg,'SHA256',$sig)){throw 'Invalid signature'}
$msg[0]=$msg[0] -bxor 1
if($rsa.VerifyData($msg,'SHA256',$sig)){throw 'Mutation accepted'}
if((Get-FileHash FreshDeck.exe).Hash -ne $a[1]){throw 'Hash mismatch'}
if((Get-Item FreshDeck.exe).VersionInfo.FileVersion -ne $a[0]){throw 'Version mismatch'}
if((Get-Content catalog.txt).Count -ne 12){throw 'Catalog mismatch'}
'Signature, mutation rejection, hash, version and catalog OK'
