# Lenovo LogoDiy Portable

[简体中文](README.md) · [Download ZIP](https://github.com/yhlapple15/Lenovo-LogoDiy-Portable/archive/refs/heads/main.zip) · [AI guide](llms.txt) · [Compatibility data](compatibility.json)

Change the UEFI boot logo on compatible Lenovo IdeaPad / Xiaoxin laptops without installing Lenovo PC Manager. This independent Windows launcher opens Lenovo’s Chinese-language customization window. Setup downloads the vendor plugin directly from Lenovo.

**Compatibility** — One Xiaoxin system running Windows 11 x64 with BIOS `J4CN46WW` was tested. Support varies by firmware. Other models are unverified.

## Quick start

1. Extract the full ZIP to a local folder only you can modify. Run **Prepare.cmd** as a regular user. It builds two executables with the Windows .NET Framework compiler, downloads the plugin and verifies its SHA-256. No PC Manager service or startup entry is installed.
2. When you see Ready, open **Portable → OpenLogo.exe**. Review the source before approving elevation for this locally compiled, unsigned launcher. The plugin may temporarily mount the EFI System Partition when opened. Stop if firmware support or partition access fails.
3. Choose **自定义添加** (Add image), select a PNG or BMP, inspect the preview and click **确定** (Apply). Save your work and select **Restart** in Windows. Verify the actual boot screen.

**Before applying** — Connect AC power, keep a copy of the old artwork and make sure you can access your BitLocker recovery key if encryption is enabled. The plugin changes firmware settings and may clear existing images in Lenovo’s dedicated EFI logo directory. Keep unrelated files out of it. Leave Secure Boot and firmware protections in place. Avoid BIOS downgrades and manual EFI edits.

## Layout

Try a black canvas at the maximum size shown by the plugin. Start with artwork spanning 18–22% of the width. Place the visual center near 50% across and 42% down. Keep the lower area clear for the Windows spinner. Align the visible subject and lettering if the margins are uneven. Actual placement varies by device.

## Recovery and troubleshooting

| Symptom | Action |
| --- | --- |
| Restore the factory logo | Select **恢复默认画面** (Restore default) if available, confirm and restart manually. Removing the folder alone leaves firmware settings unchanged. |
| Download or digest failure | Stop on a mismatch. For offline setup, obtain the pinned [Lenovo ZIP](https://ldc-fast.lenovo.com.cn/tools_upgrade/3rd/20250626/20250626_160693_yoga_20241018.zip) and run `Prepare.cmd "D:\Downloads\yoga.zip"` from the project folder. The same digest check applies. |
| Disabled controls | Launch OpenLogo.exe with administrator approval. Check reported dimensions and formats. Apply becomes available after image selection. Stop if controls stay disabled. |
| Success message but factory image on restart | Avoid repeated writes. Report model, BIOS, Windows version, format and dimensions in [Issues](https://github.com/yhlapple15/Lenovo-LogoDiy-Portable/issues). Omit serial numbers, keys and personal paths. |

## Evidence and provenance

The older LogoDiy 0.3 failed to persist on the test system. The newer Lenovo plugin 5.1.90.10181 uses `SetLogDIYCheck`. Its standalone window reported PNG and BMP support at up to 2560 × 1600. A PNG applied through the newer component API was visible after restart. The complete Apply-and-reboot sequence through the packaged GUI has yet to be independently verified.

[Lenovo PC Manager](https://guanjia.lenovo.com.cn/) · [Lenovo on BIOS support](https://club.lenovo.com.cn/thread-7883309-1-1.html) · [Lenovo advisory LEN-145284](https://support.lenovo.com/gb/en/product_security/len-145284)

Independent community project. Third-party software remains subject to its owners’ terms. The repository contains no Lenovo binaries, firmware or personal artwork.
