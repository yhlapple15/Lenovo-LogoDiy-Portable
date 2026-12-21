# Lenovo LogoDiy Portable · 联想开机画面定制

[English guide](README.en.md) · [下载 ZIP](https://github.com/yhlapple15/Lenovo-LogoDiy-Portable/archive/refs/heads/main.zip) · [AI 使用索引](llms.txt) · [兼容性数据](compatibility.json)

在支持自定义开机画面的联想小新 / IdeaPad 上，通过 Windows 打开联想的开机 Logo 设置窗口，无需安装完整的联想电脑管家。这个社区项目只提供启动器和准备工具，联想插件由用户从联想服务器直接下载。

**先看兼容性**　实测环境为 Windows 11 x64、BIOS `J4CN46WW` 的一台小新。不能据此推断全部联想机型可用。官方插件界面为中文。

## 三步开始

1. 下载上方 ZIP，完整解压到只有自己能写入的本地文件夹。用普通用户权限双击 **Prepare.cmd**。它用 Windows 自带的 .NET Framework 编译器在本地生成程序，联网下载并校验插件。无需安装开发环境、管家服务或开机启动项。
2. 看到 Ready 后打开 **Portable → OpenLogo.exe**。这是本地编译的未签名启动器。确认来源后再允许管理员权限。打开窗口时插件可能临时挂载 EFI 系统分区。若提示不支持、无法读取分区或尺寸异常，请停止。
3. 点击 **自定义添加**，选择自己的 PNG 或 BMP，检查预览后按 **确定**。保存工作后手动选择 Windows 的 **重新启动**。只有开机时看见新图，才算生效。

**保存前**　接通电源，保留旧图片。若已启用 BitLocker，请确认可取回恢复密钥。插件会更改固件中的自定义设置，并可能清空 EFI 分区中联想专用 Logo 目录的原有图片。请勿将其他文件放在此目录中。不要为了换图关闭安全启动、降级 BIOS 或手动修改 EFI 文件。

## 怎样避免遮住转圈？

使用窗口显示的最大尺寸作为黑色画布。建议先让图案宽度占屏幕的 18%–22%，主体中心位于屏幕宽度的 50%、高度的 42% 左右。给下方转圈留出空间。图形左右留白不对称时，以可见主体和文字为准。此建议是排版起点，各机型显示位置可能不同。

## 恢复与排查

| 现象 | 操作 |
| --- | --- |
| 想恢复联想原图 | 打开同一工具，若“恢复默认画面”可用，选择它并按提示确认，手动重启。删除便携文件夹不会恢复原图。 |
| 哈希不匹配、下载失败 | 停止使用异常包。可从 [联想原始地址](https://ldc-fast.lenovo.com.cn/tools_upgrade/3rd/20250626/20250626_160693_yoga_20241018.zip) 获取同一 ZIP，在解压的项目目录运行 `Prepare.cmd "D:\Downloads\yoga.zip"`。离线模式同样检查 SHA-256。 |
| 窗口灰色、按钮无效 | 确认用管理员权限打开 OpenLogo.exe。检查插件显示的格式和尺寸，先选图再确认。如果仍不可用，请停止。 |
| 显示成功但重启仍是原图 | 记录机型、BIOS 版本、Windows 版本和图片尺寸。避免反复写入。可在 [Issues](https://github.com/yhlapple15/Lenovo-LogoDiy-Portable/issues) 反馈，请隐去序列号、密钥及个人路径。 |

## 实测与来源

旧版 LogoDiy 0.3 在测试机上写入后曾在重启时失效。新版联想插件 5.1.90.10181 使用 `SetLogDIYCheck`。同一台机器上，独立窗口成功打开并读取到 PNG、BMP 和 2560 × 1600。通过新版组件接口应用 PNG 后，用户确认重启显示了自定义图。发布版窗口的完整点击保存流程尚未单独做重启验证。

[联想管家官网](https://guanjia.lenovo.com.cn/) · [联想对 BIOS 支持条件的说明](https://club.lenovo.com.cn/thread-7883309-1-1.html) · [联想安全公告 LEN-145284](https://support.lenovo.com/gb/en/product_security/len-145284)

项目与联想无隶属关系。第三方组件归各自权利人所有，使用时请遵守相关条款。仓库不含联想二进制文件、固件或示例用户图片。
