cd "C:\Pious window manager"
@"


<img width="200" height="200" alt="travel-06" src="https://github.com/user-attachments/assets/16c0c46d-f3f1-4ae6-abb8-2bd037691957" />

# Pious Window Manager (Mini-Bot)

Windows desktop window manager with:
- Hide/unhide apps from taskbar, Alt+Tab, and screen capture (via helper DLL injection)
- Fullscreen popup Apps / Hidden / Settings launcher (5-column grid)
- Eye-ray projection beam from the robot to the popup
- Red glow/border on hidden apps
- Reset / Refresh per app

<img width="200" height="200" alt="idle-06" src="https://github.com/user-attachments/assets/c4b6dfdc-6e33-49c2-8cff-6f07d3c5d10f" />

## Build
Requires .NET Framework 4.8 (`csc.exe`) and WPF reference assemblies.

\`\`\`powershell
\$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
\$ref = "C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8"
& \$csc /target:winexe /platform:x64 /out:"Pious Mini-Bot.exe" `
  /r:"\$ref\PresentationCore.dll" /r:"\$ref\PresentationFramework.dll" `
  /r:"\$ref\WindowsBase.dll" /r:"\$ref\System.Xaml.dll" `
  /r:"\$ref\System.Speech.dll" /r:"\$ref\UIAutomationClient.dll" `
  /r:"\$ref\UIAutomationTypes.dll" `
  WindowManagerFinal.cs MascotFinal.cs ApprovedRigAsset.cs
\`\`\`


<img width="200" height="200" alt="travel-01" src="https://github.com/user-attachments/assets/e5f85385-2a53-4b58-9f44-fe41ee39b95a" />


## Files
- \`WindowManagerFinal.cs\` — main app
- \`MascotFinal.cs\` — robot mascot
- \`ApprovedRigAsset.cs\` — rig assets
- \`PiousHiderHelper.cpp\` / \`PiousHiderHelper.dll\` — hide/unhide helper
- \`Robot3D/\` — 3D assets and audio

## Publisher
Pious, India — version d.p.1
"@ | Set-Content README.md -Encoding UTF8
