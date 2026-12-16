# FreshDeck by taithai.app

Run **FreshDeckSetup.exe** for a per-user installation. Open FreshDeck from Start. Uninstall via Windows Settings. Existing portable users can keep the standalone executable. Disable its sign-in updates before moving to Setup. The installer and program do not have a Windows publisher certificate.

**One download to set up a new Windows PC.** Pick a starter kit, add or remove apps and start a single WinGet queue. English by default • ภาษาไทยในตัว

[Download preview](https://taithai.app/freshdeck/) · [taithai.app](https://taithai.app/)

| Kit | Included apps |
| --- | --- |
| Essentials | Firefox, 7-Zip, VLC, LibreOffice |
| Study / Work | LibreOffice, 7-Zip, Chrome |
| Gaming | Steam, Discord, VLC |
| Developer | VS Code, Git, 7-Zip |
| Creator | OBS Studio, VLC, Spotify, Discord |

Press Ctrl+F to search in either language and Esc to clear. If a package takes longer than 15 minutes the queue stops waiting. Check Windows for a running installer before retrying. Kits add to your selection without duplicates. Review and remove items before installing. Click tiles to customize it. WinGet skips upgrades. Review installer prompts and licenses for each app. Third-party downloads require internet. Windows 10/11 with current App Installer and .NET Framework 4.8 recommended. This preview has no Authenticode certificate. If Windows blocks it, respect that policy.

![FreshDeck by taithai.app](preview/1.png)

[Thai interface](preview/2.png) · [Review](preview/3.png)

## Themes and Windows icons
Choose Ocean, Dusk or Graphite in Settings. Icons lets you show or hide desktop icons without deleting files, change a local .lnk icon, restore its saved original by path, or open Windows desktop icon settings. Keep your icon file in place. Explorer compatibility varies. Use desktop View > Show desktop icons as a fallback. App logos identify their respective products. See [icon sources](icons/sources.txt) in catalog order. Dashboard Icons by homarr-labs, VideoLAN, OBS and Microsoft.

## Help
Help opens Microsoft Quick Assist on request. Use it with a trusted helper only. Screen sharing and control are approved inside Quick Assist. Local checks run offline. No automatic AI connection.

## Desktop Studio
Preview Jade, Peach or Indigo and apply a 4K wallpaper, choose your own image, or open Windows settings for themes, colors, taskbar and lock screen. Windows may restrict some options.

## Updates and privacy

Keep the portable EXE in a permanent writable folder. Opt in to check taithai.app at Windows sign-in. FreshDeck registers the current path with --update in the current user's Run key. It checks an RSA-signed version and SHA-256 digest before replacing the EXE for next launch. Disable this option before moving or deleting the file. Errors are recorded under %LOCALAPPDATA%/taithai/FreshDeck. No third-party apps install on startup. Wallpaper changes use the Windows API. Windows activation, licensing and device policies still apply.

## Build and maintain

Run ./build.ps1 in Windows PowerShell or PowerShell 7 with the .NET Framework compiler. Change catalog.txt (name, exact WinGet ID, English and Thai labels), keeping the 12 positions in sync with Deck.cs presets and layout. The website is site/index.html. Change the home constant and page URLs for a different host.

For releases increase AssemblyVersion and the display version, run ./build.ps1 -Release under the original Windows signing account, then FreshDeck.exe --test and ./verify.ps1. Copy FreshDeck.exe and update.txt into release/, compile setup.iss with Inno Setup 6 and publish dist/FreshDeckSetup.exe, FreshDeck.exe, update.txt and site/index.html together at /freshdeck/. Only public.xml belongs in source. Signing uses a non-exportable Windows user key. Losing the key requires manual redistribution with a new trust root. Forks need their own key and public.xml.

## คู่มือภาษาไทย

ติดตั้งด้วย FreshDeckSetup.exe แล้วเปิด FreshDeck จากเมนู Start เลือกไทย เลือกชุดแอป ปรับรายการ กดตรวจรายการ แล้วกดติดตั้ง ตรวจชื่อโปรแกรมและคำขอสิทธิ์ก่อนยืนยัน ต้องใช้ WinGet และอินเทอร์เน็ต หาก Windows บล็อกไฟล์ให้ปฏิบัติตามนโยบายของเครื่อง โปรแกรมไม่เปลี่ยนสิทธิ์ Windows เปิดการอัปเดตตอนเข้าสู่ระบบได้จากเมนูตั้งค่า ปิดตัวเลือกนี้ก่อนย้ายหรือลบไฟล์








## 1.6 maintenance
Installed apps checks the catalog against WinGet on demand. Update appears for matching upgrades only. Confirm each operation. Windows Settings handles other apps. On launch the app checks the signed version feed for a FreshDeck update. The optional sign-in updater is separate. Use Setup for a registered uninstall. Screenshots 8 and 9 use example package data and simulated scaling respectively.
