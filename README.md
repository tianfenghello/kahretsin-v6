# KAHRETSIN V6 — GitHub Actions 打包

## 你只需要做四步

### 1. 建空仓库
手机浏览器打开 github.com，登录你的账号：
- New repository，名字随便（例如 `kahretsin-v6`）
- 保持空仓库，不要勾选 “Add a README file”
- Create

### 2. 上传工程
进仓库 → Add file → Upload files：
- 先把下载的 zip 在手机上解压
- 把里面的 `Assets`、`Packages`、`ProjectSettings`、`.github` 四个文件夹一起拖进去
- Commit changes

### 3. 填 Unity 账号
仓库 → Settings → Secrets and variables → Actions → New repository secret，依次加：

| Secret 名 | 填什么 |
| --- | --- |
| `UNITY_EMAIL` | Unity 账号邮箱（或手机号） |
| `UNITY_PASSWORD` | Unity 账号密码 |
| `UNITY_SERIAL` | 留空（Personal 不用序列号） |

### 4. 触发构建
Actions 标签 → Build APK → Run workflow。
等 20–40 分钟，点进那次构建，在 Artifacts 里下载 `KAHRETSIN_V6_APK`。

## 说明
- 工程已经配好：Mono 后端、ARMv7、摇杆、shader 替换、菜单按钮图改纹理。
- 如果 Unity 账号是中国站手机号注册，CI 用国际编辑器登录可能失败；失败时改走 Unity Cloud Build。
- 打包产物是调试签名 APK，直接安装即可，不能上 Google Play。
