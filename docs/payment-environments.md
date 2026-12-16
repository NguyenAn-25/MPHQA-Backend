# Payment URLs by environment

The payment flow uses the same code in local and deployed environments. ASP.NET Core selects `appsettings.Development.json` when `ASPNETCORE_ENVIRONMENT=Development` and `appsettings.Production.json` when it is `Production`. Environment variables override values in those files.

## Local development

`appsettings.Development.json` contains the local frontend URL and the public ngrok URL for the backend. Keep `Payments:PublicBaseUrl` set to the currently active HTTPS ngrok origin. Set `Payments:FrontendReturnUrl` to the frontend origin or its payment-result route, such as `http://localhost:5173/payment-result`.

ZaloPay needs the backend `PublicBaseUrl` to reach its callback endpoint. It also returns the user's browser to the backend first; the backend then redirects to `FrontendReturnUrl`.

## Production deployment

`appsettings.Production.json` does not contain payment URLs or merchant credentials. Configure them in the hosting platform's environment/secrets settings:

```text
ASPNETCORE_ENVIRONMENT=Production
Payments__PublicBaseUrl=https://api.example.com
Payments__FrontendReturnUrl=https://app.example.com/payment-result
Payments__ZaloPay__AppId=<production-app-id>
Payments__ZaloPay__Key1=<production-key1>
Payments__ZaloPay__Key2=<production-key2>
Payments__ZaloPay__CreateOrderUrl=<zalopay-create-order-endpoint>
Payments__ZaloPay__QueryOrderUrl=<zalopay-query-order-endpoint>
Payments__ZaloPay__CallbackUrl=/api/v1/payments/zalopay/callback
Payments__ZaloPay__RedirectUrl=/api/v1/payments/zalopay/return
Cors__AllowedOrigins__0=https://app.example.com
```

Replace the example domains with the deployed backend and frontend domains. `PublicBaseUrl` must be the public HTTPS backend origin, reachable by ZaloPay. ZaloPay callback and browser-return paths are configured separately as `Payments:ZaloPay:CallbackUrl` and `Payments:ZaloPay:RedirectUrl`; the application appends these paths to `PublicBaseUrl`. `FrontendReturnUrl` is the frontend destination after the backend has handled the redirect.

The create/query endpoint values must match the ZaloPay environment for the merchant credentials. Callback and redirect values are backend-relative paths; the service combines them with `PublicBaseUrl`. Use sandbox credentials and gateway endpoints for demo/testing. Use production credentials and gateway endpoints only after the ZaloPay merchant account is enabled for production. Restart/redeploy the backend after changing settings and create a new top-up order, because ZaloPay receives the redirect URL when that order is created.
