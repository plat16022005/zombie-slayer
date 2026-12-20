# Zombie Slayer — AWS Serverless Backend (Group 1 Full Suite)

Hệ thống backend Serverless trên AWS cho **Zombie Slayer**, gồm đầy đủ 5 tính năng Nhóm 1:
- **Amazon Cognito User Pool**: Đăng ký, đăng nhập Email/Password và cấp JWT (`IdToken`, `AccessToken`, `RefreshToken`).
- **Amazon API Gateway (HTTP API)**: Định tuyến REST API và xác thực JWT bằng `CognitoAuthorizer`.
- **AWS Lambda (Node.js 20)**:
  - `AuthFunction`: Đăng ký / đăng nhập / làm mới token.
  - `ProfileFunction`: Tạo tên, tải hồ sơ, nâng cấp chỉ số, cộng vàng, mở khóa màn.
  - `LeaderboardFunction`: Bảng xếp hạng Toàn server & Tuần (Top 20 + hạng cá nhân).
  - `ShopFunction`: Cửa hàng 9 nhân vật (passive + skin) & nâng cấp 3 vũ khí (`Pistol`, `Rifle`, `Shotgun`).
  - `QuestsFunction`: Điểm danh 7 ngày & 3 nhiệm vụ ngày tự reset theo múi giờ Việt Nam (UTC+7).
  - `ConfigFunction`: Đọc cấu hình động (`game-config.json`) từ S3 với fallback mặc định.
  - `SchedulerFunction`: Tự chạy theo lịch **EventBridge Scheduler** (reset hàng ngày 00:00 UTC+7 và trao thưởng Top 3 tuần mỗi Thứ Hai 00:00 UTC+7).
- **Amazon DynamoDB**: `UsersTable`, `UsernamesTable`, `LeaderboardTable` (kèm `GlobalScoreIndex` & `WeeklyScoreIndex`), `QuestsTable`.
- **Amazon S3 + CloudFront (OAC)**:
  - Remote Config CDN (`game-config.json`).
  - WebGL Hosting CDN (chơi trực tiếp trên trình duyệt).

## Deploy / Cập nhật Backend
```powershell
cd aws-backend
npm install
sam build
sam deploy --no-confirm-changeset
```

## Cập nhật Remote Config (không cần build lại game)
1. Sửa file `aws-backend/remote-config/game-config.json` (ví dụ đổi `eventBannerText`, `goldMultiplier`, sát thương súng, máu Zombie...).
2. Chạy script upload + xóa cache CloudFront:
```powershell
.\deploy-remote-config.ps1
```

## Build & Host WebGL lên S3 + CloudFront
1. Trong Unity Editor, chọn menu **`Tools -> Zombie Slayer -> Build WebGL for AWS`** (xuất ra `Build/WebGL/`).
2. Upload lên AWS:
```powershell
.\deploy-webgl.ps1
```
3. Mở đường dẫn **`WebGLGameUrl`** trong CloudFormation Outputs để chơi trực tiếp trên trình duyệt!

## Danh sách Endpoint
### Công khai (không cần token)
- `POST /auth/register` `{ email, password }`
- `POST /auth/login` `{ email, password }`
- `POST /auth/refresh` `{ refreshToken }`
- `GET /config`

### Bảo vệ bằng JWT (`Authorization: Bearer <idToken>`)
- `GET /profile`
- `POST /profile` `{ username }`
- `POST /profile/upgrade` `{ attackPoints, hpPoints, defendPoints }`
- `POST /profile/gold` `{ amount }`
- `PATCH /profile/level` `{ currentLevel }`
- `GET /leaderboard`
- `POST /leaderboard/submit` `{ score, zombiesKilled, survivalSeconds, level, isWin }`
- `GET /shop/catalog`
- `POST /shop/buy-character` `{ characterIndex }`
- `POST /shop/select-character` `{ characterIndex }`
- `POST /shop/upgrade-weapon` `{ weaponId }`
- `GET /quests`
- `POST /quests/checkin`
- `POST /quests/progress` `{ killsDelta, winsDelta, upgradesDelta }`
- `POST /quests/claim` `{ questId }`
