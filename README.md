# IdeaPad Charge

Switch between **Battery care** and **Full charge** on compatible Lenovo IdeaPad 310-15IKB laptops. This portable Windows x64 app is 28 KB and adds no startup task or background service.

| Battery care | Full charge |
| --- | --- |
| ![Battery care selected at 60%](screenshots/battery-care.png) | ![Full charge selected at 100%](screenshots/full-charge.png) |
| Charging pauses near 60% to reduce wear while plugged in. | Charge up to 100% for more time away from the outlet. |

## Get started

1. Check **Device Manager → System devices** for **Lenovo ACPI-Compliant Virtual Power Controller**. Install the driver first if missing. Use Windows Update or the [Lenovo driver download from Microsoft (.cab)](https://catalog.s.download.windowsupdate.com/c/msdownload/update/driver/drvs/2024/08/8ade1da3-bfdc-4927-8bb9-a41c7f7fef1e_27805ce95882479f25d9b5c24c6a89317df7dc06.cab) for matching hardware (`ACPI\VPC2004`).
2. [Download IdeaPadCharge.exe](https://github.com/MasumUJN/IdeaPadCharge/releases/latest/download/IdeaPadCharge.exe) and open it. The executable is unsigned.
3. Choose a mode. The green checkmark shows the setting confirmed by the laptop. You can then close the app.

**Compatibility** — The app checks the firmware table and driver file before enabling either option. Even laptops of the same model can differ. If the controls stay disabled, avoid downgrading firmware or drivers to force a match.

## Build

Run `build.cmd` on 64-bit Windows with the .NET Framework 4.x C# compiler installed.
