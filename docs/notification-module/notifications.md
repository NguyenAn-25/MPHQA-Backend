# Quáº£n lÃ½ thÃ´ng bÃ¡o

`NotificationModule` cung cáº¥p API quáº£n trá»‹ thÃ´ng bÃ¡o Ä‘Ã£ gá»­i. CÃ¡c route yÃªu cáº§u role `ADMIN` cÃ¹ng permission tÆ°Æ¡ng á»©ng trong function `NOTIFICATIONS`.

NgÆ°á»i dÃ¹ng Ä‘Ã£ Ä‘Äƒng nháº­p cÃ³ thá»ƒ xem vÃ  cáº­p nháº­t tráº¡ng thÃ¡i Ä‘á»c cá»§a thÃ´ng bÃ¡o nháº­n Ä‘Æ°á»£c:

| Method vÃ  route | TÃ¡c dá»¥ng |
|---|---|
| `GET /api/v1/notifications/me` | Láº¥y thÃ´ng bÃ¡o cá»§a tÃ i khoáº£n hiá»‡n táº¡i, gá»“m `readAt`, tiÃªu Ä‘á», ná»™i dung vÃ  thá»i gian gá»­i (`createdAt`) |
| `PATCH /api/v1/notifications/{id}/read` | ÄÃ¡nh dáº¥u thÃ´ng bÃ¡o Ä‘Ã£ Ä‘á»c; chá»‰ cáº­p nháº­t notification detail thuá»™c tÃ i khoáº£n hiá»‡n táº¡i |

Danh sÃ¡ch sáº¯p xáº¿p má»›i nháº¥t trÆ°á»›c vÃ  há»— trá»£ phÃ¢n trang tÃ¹y chá»n. Náº¿u thÃ´ng bÃ¡o khÃ´ng thuá»™c ngÆ°á»i dÃ¹ng hiá»‡n táº¡i hoáº·c khÃ´ng tá»“n táº¡i, API cáº­p nháº­t tráº£ `404`. Gá»i cáº­p nháº­t nhiá»u láº§n giá»¯ nguyÃªn thá»i Ä‘iá»ƒm Ä‘á»c Ä‘áº§u tiÃªn.

| Method vÃ  route | Permission | TÃ¡c dá»¥ng |
|---|---|---|
| `GET /api/v1/notifications?search=...&sendTo=...` | `notifications:read` | Láº¥y danh sÃ¡ch thÃ´ng bÃ¡o gá»“m ná»™i dung, nhÃ³m nháº­n, sá»‘ ngÆ°á»i nháº­n, sá»‘ Ä‘Ã£ Ä‘á»c vÃ  ngÆ°á»i táº¡o |
| `GET /api/v1/notifications/{id}?page=1&pageSize=20` | `notifications:read` | Xem ná»™i dung vÃ  danh sÃ¡ch ngÆ°á»i nháº­n cÃ³ phÃ¢n trang |
| `POST /api/v1/notifications` | `notifications:create` | Táº¡o thÃ´ng bÃ¡o vÃ  sinh danh sÃ¡ch ngÆ°á»i nháº­n |

Danh sÃ¡ch máº·c Ä‘á»‹nh tráº£ toÃ n bá»™ káº¿t quáº£, sáº¯p theo `id` tÄƒng dáº§n. Truyá»n `page` hoáº·c `pageSize` má»›i báº­t phÃ¢n trang; náº¿u thiáº¿u má»™t tham sá»‘ thÃ¬ máº·c Ä‘á»‹nh `page = 1`, `pageSize = 20`, tá»‘i Ä‘a 100 dÃ²ng/trang. `search` tÃ¬m theo tiÃªu Ä‘á» hoáº·c ná»™i dung. `sendTo` lÃ  bá»™ lá»c tÃ¹y chá»n, nháº­n mÃ£ enum tiáº¿ng Anh hoáº·c nhÃ£n tiáº¿ng Viá»‡t tÆ°Æ¡ng á»©ng.

Summary tráº£ `id`, `title`, `content`, `sendTo`, `totalRecipients`, `readCount`, `createdAt` vÃ  `creator` (`id`, `publicId`, `fullname`). `readCount` lÃ  sá»‘ ngÆ°á»i nháº­n Ä‘Ã£ Ä‘á»c thÃ´ng bÃ¡o. Náº¿u creator chÆ°a cÃ³ profile, `fullname` tráº£ `Quáº£n trá»‹ viÃªn`. Detail tráº£ thÃ´ng tin creator (`id`, `fullname`) vÃ  `recipients`; má»—i recipient gá»“m ID cá»§a notification detail, `readAt` vÃ  thÃ´ng tin user (`id`, `publicId`, `phone`, `fullname`, `avatar`). Náº¿u user chÆ°a cÃ³ profile thÃ¬ `fullname` tráº£ chuá»—i rá»—ng, cÃ²n `avatar` lÃ  `null`.

Vá»›i API xem chi tiáº¿t, `page` vÃ  `pageSize` chá»‰ Ã¡p dá»¥ng cho danh sÃ¡ch `recipients`. KhÃ´ng truyá»n hai tham sá»‘ thÃ¬ tráº£ toÃ n bá»™ ngÆ°á»i nháº­n. Muá»‘n phÃ¢n trang, truyá»n `pageSize` (tá»« 1 Ä‘áº¿n 100); `page` lÃ  tÃ¹y chá»n vÃ  máº·c Ä‘á»‹nh báº±ng 1. Náº¿u truyá»n `page` thÃ¬ pháº£i truyá»n cáº£ `pageSize`. `recipients.totalCount` vÃ  `recipients.readCount` luÃ´n lÃ  tá»•ng cá»§a toÃ n bá»™ ngÆ°á»i nháº­n, khÃ´ng chá»‰ trang hiá»‡n táº¡i. Response khi táº¡o notification cÅ©ng tráº£ toÃ n bá»™ recipients.

Response danh sÃ¡ch:

```json
{
  "success": true,
  "message": null,
  "data": {
    "items": [
      {
        "id": 12,
        "title": "Cáº­p nháº­t lá»‹ch lÃ m viá»‡c",
        "content": "Lá»‹ch nháº­n viá»‡c tuáº§n nÃ y Ä‘Ã£ Ä‘Æ°á»£c cáº­p nháº­t.",
        "sendTo": "NgÆ°á»i dÃ¹ng Ä‘Ã£ xÃ¡c thá»±c",
        "totalRecipients": 35,
        "readCount": 18,
        "createdAt": "2026-11-16T08:00:00Z",
        "creator": {
          "id": 1,
          "publicId": "00000000-0000-0000-0000-000000000001",
          "fullname": "Quáº£n trá»‹ viÃªn"
        }
      }
    ],
    "page": 1,
    "pageSize": 1,
    "totalCount": 1
  },
  "errors": null,
  "code": null,
  "traceId": "string"
}
```

## Thông báo realtime

Client kết nối SignalR đã xác thực tại `/hubs/connection` sẽ nhận event `ReceiveNotification` nếu user đó đang có kết nối hoạt động. Payload có cùng cấu trúc với item từ `GET /api/v1/notifications/me`:

```json
{
  "id": 42,
  "title": "Thông báo",
  "content": "Nội dung thông báo",
  "createdAt": "2026-12-17T10:00:00Z",
  "readAt": null
}
```

Event được phát sau khi thông báo và recipient detail đã được lưu thành công. User offline không nhận event, nhưng vẫn lấy được thông báo qua API khi kết nối lại.

## Táº¡o vÃ  gá»­i thÃ´ng bÃ¡o

`sendTo` lÃ  enum. JSON body vÃ  query nháº­n mÃ£ tiáº¿ng Anh hoáº·c nhÃ£n tiáº¿ng Viá»‡t; response tráº£ nhÃ£n tiáº¿ng Viá»‡t:

| MÃ£ tiáº¿ng Anh | NhÃ£n tiáº¿ng Viá»‡t trong request/response | NgÆ°á»i nháº­n | TrÆ°á»ng bá»• sung |
|---|---|---|---|
| `ALL` | `Táº¥t cáº£ ngÆ°á»i dÃ¹ng` | Táº¥t cáº£ tÃ i khoáº£n role `USER` | KhÃ´ng gá»­i `userId` |
| `VERIFIED_USERS` | `NgÆ°á»i dÃ¹ng Ä‘Ã£ xÃ¡c thá»±c` | TÃ i khoáº£n role `USER` Ä‘Ã£ xÃ¡c thá»±c danh tÃ­nh (`identity_verified_at` cÃ³ giÃ¡ trá»‹) | KhÃ´ng gá»­i `userId` |
| `SPECIFIC_USER` | `NgÆ°á»i dÃ¹ng cá»¥ thá»ƒ` | Má»™t tÃ i khoáº£n role `USER` | Báº¯t buá»™c `userId` |

VÃ­ dá»¥ gá»­i cho nhÃ³m ngÆ°á»i dÃ¹ng Ä‘Ã£ xÃ¡c thá»±c:

```json
{
  "title": "Cáº­p nháº­t lá»‹ch lÃ m viá»‡c",
  "content": "Lá»‹ch nháº­n viá»‡c tuáº§n nÃ y Ä‘Ã£ Ä‘Æ°á»£c cáº­p nháº­t.",
  "sendTo": "NgÆ°á»i dÃ¹ng Ä‘Ã£ xÃ¡c thá»±c"
}
```

VÃ­ dá»¥ gá»­i cho má»™t ngÆ°á»i:

```json
{
  "title": "Nháº¯c bá»• sung há»“ sÆ¡",
  "content": "Vui lÃ²ng cáº­p nháº­t thÃ´ng tin há»“ sÆ¡ cá»§a báº¡n.",
  "sendTo": "NgÆ°á»i dÃ¹ng cá»¥ thá»ƒ",
  "userId": 24
}
```

Khi gá»­i theo nhÃ³m khÃ´ng cÃ³ ngÆ°á»i nháº­n phÃ¹ há»£p, API tráº£ lá»—i thay vÃ¬ táº¡o thÃ´ng bÃ¡o rá»—ng. Táº¡o thÃ nh cÃ´ng tráº£ HTTP `201 Created` cÃ¹ng detail vÃ  danh sÃ¡ch notification detail vá»«a Ä‘Æ°á»£c táº¡o; táº¥t cáº£ ngÆ°á»i nháº­n má»›i cÃ³ `readAt = null`.

Profile `ADMIN_DEFAULT` cÃ³ `notifications:read` vÃ  `notifications:create`. Migration `AddNotificationFunctionCatalog` thÃªm function/grant nÃ y vÃ o database Ä‘Ã£ cÃ³; seeder Ä‘á»“ng bá»™ catalog trong Development. EF converter lÆ°u `send_to` dÆ°á»›i dáº¡ng mÃ£ tÆ°Æ¡ng thÃ­ch `ALL_USERS`, `VERIFIED_USERS` hoáº·c `USER` Ä‘á»ƒ Ä‘á»c vÃ  lá»c Ä‘Æ°á»£c dá»¯ liá»‡u hiá»‡n cÃ³.

Trong mÃ´i trÆ°á»ng Development, `NotificationDevelopmentSampleDataSeeder` táº¡o 30 thÃ´ng bÃ¡o máº«u cÃ¹ng notification detail cho cÃ¡c nhÃ³m `ALL`, `VERIFIED_USERS` vÃ  `SPECIFIC_USER`. Dá»¯ liá»‡u cÃ³ cáº£ ngÆ°á»i nháº­n Ä‘Ã£ Ä‘á»c vÃ  chÆ°a Ä‘á»c; seeder cÃ³ thá»ƒ cháº¡y láº¡i mÃ  khÃ´ng táº¡o trÃ¹ng thÃ´ng bÃ¡o hoáº·c recipient.

VÃ­ dá»¥ response chi tiáº¿t notification:

```json
{
  "success": true,
  "message": null,
  "data": {
    "id": 12,
    "title": "Cáº­p nháº­t lá»‹ch lÃ m viá»‡c",
    "content": "Lá»‹ch nháº­n viá»‡c tuáº§n nÃ y Ä‘Ã£ Ä‘Æ°á»£c cáº­p nháº­t.",
    "sendTo": "NgÆ°á»i dÃ¹ng Ä‘Ã£ xÃ¡c thá»±c",
    "createdAt": "2026-11-16T08:00:00Z",
    "creator": {
      "id": 1,
      "fullname": "Quáº£n trá»‹ viÃªn"
    },
    "recipients": {
      "items": [
        {
          "id": 501,
          "readAt": null,
          "user": {
            "id": 24,
            "publicId": "00000000-0000-0000-0000-000000000024",
            "phone": "+12025550123",
            "fullname": "Nguyá»…n VÄƒn A",
            "avatar": null
          }
        }
      ],
      "page": 1,
      "pageSize": 20,
      "totalCount": 35,
      "readCount": 18
    }
  },
  "errors": null,
  "code": null,
  "traceId": "string"
}
```

