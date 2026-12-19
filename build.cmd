@echo off
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /out:IdeaPadCharge.exe /win32icon:NativeCharge.ico IdeaPadCharge.cs
