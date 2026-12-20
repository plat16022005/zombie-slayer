import {
  CognitoIdentityProviderClient,
  ConfirmForgotPasswordCommand,
  ForgotPasswordCommand,
  InitiateAuthCommand,
  SignUpCommand,
} from "@aws-sdk/client-cognito-identity-provider";

const cognito = new CognitoIdentityProviderClient({});
const CLIENT_ID = process.env.USER_POOL_CLIENT_ID;
const COGNITO_DOMAIN = (process.env.COGNITO_DOMAIN || "").trim().replace(/^https?:\/\//, "").replace(/\/+$/, "");
const WEBGL_REDIRECT_URI = (process.env.WEBGL_REDIRECT_URI || "").trim();
const GOOGLE_OAUTH_ENABLED = process.env.GOOGLE_OAUTH_ENABLED === "true";

const json = (statusCode, body) => ({
  statusCode,
  headers: {
    "Content-Type": "application/json",
  },
  body: JSON.stringify(body),
});

const parseBody = (event) => {
  if (!event.body) return {};
  try {
    return JSON.parse(event.body);
  } catch {
    return null;
  }
};

const decodeJwtPayload = (token) => {
  if (!token) return {};
  const parts = token.split(".");
  if (parts.length < 2) return {};
  const base64 = parts[1].replace(/-/g, "+").replace(/_/g, "/");
  const padded = base64 + "=".repeat((4 - (base64.length % 4)) % 4);
  return JSON.parse(Buffer.from(padded, "base64").toString("utf8"));
};

const mapCognitoError = (err, context) => {
  const name = err?.name || "";
  if (name === "UsernameExistsException") {
    return { status: 409, error: "Email này đã được đăng ký!" };
  }
  if (name === "InvalidPasswordException") {
    return { status: 400, error: "Mật khẩu phải có ít nhất 6 ký tự!" };
  }
  if (name === "InvalidParameterException") {
    return { status: 400, error: "Email hoặc thông tin không hợp lệ!" };
  }
  if (name === "CodeMismatchException") {
    return { status: 400, error: "Mã xác thực OTP không đúng!" };
  }
  if (name === "ExpiredCodeException") {
    return { status: 400, error: "Mã xác thực OTP đã hết hạn, vui lòng gửi lại!" };
  }
  if (name === "UserNotFoundException" && context === "forgot") {
    return { status: 404, error: "Không tìm thấy tài khoản với email này!" };
  }
  if (name === "NotAuthorizedException" || name === "UserNotFoundException") {
    return {
      status: 401,
      error:
        context === "register"
          ? "Không thể xác thực tài khoản vừa tạo!"
          : "Email hoặc mật khẩu không đúng!",
    };
  }
  if (name === "TooManyRequestsException" || name === "LimitExceededException") {
    return { status: 429, error: "Bạn thao tác quá nhanh, vui lòng thử lại sau!" };
  }
  if (context === "forgot" || context === "confirm-forgot") {
    return { status: 500, error: "Không thể đặt lại mật khẩu lúc này, vui lòng thử lại sau!" };
  }
  return {
    status: 500,
    error: "Đăng nhập thất bại, vui lòng thử lại sau!",
  };
};

const handleRegister = async (body) => {
  const email = (body.email || "").trim().toLowerCase();
  const password = body.password || "";

  if (!email || !password) {
    return json(400, { error: "Email hoặc mật khẩu không được để trống!" });
  }
  if (password.length < 6) {
    return json(400, { error: "Mật khẩu phải có ít nhất 6 ký tự!" });
  }

  await cognito.send(
    new SignUpCommand({
      ClientId: CLIENT_ID,
      Username: email,
      Password: password,
      UserAttributes: [{ Name: "email", Value: email }],
    })
  );

  const authRes = await cognito.send(
    new InitiateAuthCommand({
      AuthFlow: "USER_PASSWORD_AUTH",
      ClientId: CLIENT_ID,
      AuthParameters: {
        USERNAME: email,
        PASSWORD: password,
      },
    })
  );

  const tokens = authRes.AuthenticationResult || {};
  const claims = decodeJwtPayload(tokens.IdToken);

  return json(200, {
    userId: claims.sub || "",
    email: claims.email || email,
    idToken: tokens.IdToken || "",
    accessToken: tokens.AccessToken || "",
    refreshToken: tokens.RefreshToken || "",
    expiresIn: tokens.ExpiresIn || 3600,
    message: "Đăng ký thành công!",
  });
};

const handleLogin = async (body) => {
  const email = (body.email || "").trim().toLowerCase();
  const password = body.password || "";

  if (!email || !password) {
    return json(400, { error: "Email hoặc mật khẩu không được để trống!" });
  }

  const authRes = await cognito.send(
    new InitiateAuthCommand({
      AuthFlow: "USER_PASSWORD_AUTH",
      ClientId: CLIENT_ID,
      AuthParameters: {
        USERNAME: email,
        PASSWORD: password,
      },
    })
  );

  const tokens = authRes.AuthenticationResult || {};
  const claims = decodeJwtPayload(tokens.IdToken);

  return json(200, {
    userId: claims.sub || "",
    email: claims.email || email,
    idToken: tokens.IdToken || "",
    accessToken: tokens.AccessToken || "",
    refreshToken: tokens.RefreshToken || "",
    expiresIn: tokens.ExpiresIn || 3600,
    message: "Đăng nhập thành công!",
  });
};

const handleRefresh = async (body) => {
  const refreshToken = (body.refreshToken || "").trim();
  if (!refreshToken) {
    return json(400, { error: "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại!" });
  }

  const authRes = await cognito.send(
    new InitiateAuthCommand({
      AuthFlow: "REFRESH_TOKEN_AUTH",
      ClientId: CLIENT_ID,
      AuthParameters: {
        REFRESH_TOKEN: refreshToken,
      },
    })
  );

  const tokens = authRes.AuthenticationResult || {};
  return json(200, {
    idToken: tokens.IdToken || "",
    accessToken: tokens.AccessToken || "",
    expiresIn: tokens.ExpiresIn || 3600,
  });
};

const handleForgotPassword = async (body) => {
  const email = (body.email || "").trim().toLowerCase();
  if (!email || !email.includes("@")) {
    return json(400, { error: "Vui lòng nhập địa chỉ email hợp lệ!" });
  }

  await cognito.send(
    new ForgotPasswordCommand({
      ClientId: CLIENT_ID,
      Username: email,
    })
  );

  return json(200, {
    message: "Đã gửi mã xác thực OTP tới email của bạn!",
  });
};

const handleConfirmForgotPassword = async (body) => {
  const email = (body.email || "").trim().toLowerCase();
  const code = String(body.code || "").trim();
  const newPassword = body.newPassword || "";

  if (!email || !email.includes("@")) {
    return json(400, { error: "Vui lòng nhập địa chỉ email hợp lệ!" });
  }
  if (!code) {
    return json(400, { error: "Vui lòng nhập mã xác thực OTP!" });
  }
  if (newPassword.length < 6) {
    return json(400, { error: "Mật khẩu mới phải có ít nhất 6 ký tự!" });
  }

  await cognito.send(
    new ConfirmForgotPasswordCommand({
      ClientId: CLIENT_ID,
      Username: email,
      ConfirmationCode: code,
      Password: newPassword,
    })
  );

  return json(200, {
    message: "Đặt lại mật khẩu thành công! Hãy đăng nhập lại.",
  });
};

const handleOAuthConfig = () => {
  return json(200, {
    cognitoDomain: COGNITO_DOMAIN,
    clientId: CLIENT_ID,
    redirectUri: WEBGL_REDIRECT_URI,
    googleEnabled: GOOGLE_OAUTH_ENABLED,
  });
};

const handleGoogleExchange = async (body) => {
  const code = String(body.code || "").trim();
  const redirectUri = String(body.redirectUri || WEBGL_REDIRECT_URI || "").trim();
  const codeVerifier = String(body.codeVerifier || "").trim();

  if (!COGNITO_DOMAIN) {
    return json(503, { error: "Đăng nhập Google chưa được kích hoạt!" });
  }
  if (!code || !redirectUri || !codeVerifier) {
    return json(400, { error: "Thiếu thông tin xác thực Google!" });
  }

  const params = new URLSearchParams({
    grant_type: "authorization_code",
    client_id: CLIENT_ID,
    code,
    redirect_uri: redirectUri,
    code_verifier: codeVerifier,
  });

  const tokenRes = await fetch(`https://${COGNITO_DOMAIN}/oauth2/token`, {
    method: "POST",
    headers: {
      "Content-Type": "application/x-www-form-urlencoded",
    },
    body: params.toString(),
  });

  const data = await tokenRes.json().catch(() => ({}));
  if (!tokenRes.ok || !data.id_token) {
    console.error("Google token exchange failed:", tokenRes.status, data);
    return json(401, { error: "Xác thực Google thất bại, vui lòng thử lại!" });
  }

  const claims = decodeJwtPayload(data.id_token);
  return json(200, {
    userId: claims.sub || "",
    email: claims.email || "",
    idToken: data.id_token || "",
    accessToken: data.access_token || "",
    refreshToken: data.refresh_token || "",
    expiresIn: Number(data.expires_in || 3600),
    message: "Đăng nhập Google thành công!",
  });
};

export const handler = async (event) => {
  if (!CLIENT_ID) {
    return json(500, { error: "Hệ thống đang bảo trì, vui lòng thử lại sau!" });
  }

  const routeKey = event.routeKey || `${event.requestContext?.http?.method} ${event.rawPath}`;

  if (routeKey.endsWith("/auth/oauth-config")) {
    return handleOAuthConfig();
  }

  const body = parseBody(event);
  if (body === null) {
    return json(400, { error: "Dữ liệu gửi lên không hợp lệ!" });
  }

  let context = "login";
  try {
    if (routeKey.endsWith("/auth/register")) {
      context = "register";
      return await handleRegister(body);
    }
    if (routeKey.endsWith("/auth/login")) {
      context = "login";
      return await handleLogin(body);
    }
    if (routeKey.endsWith("/auth/refresh")) {
      context = "refresh";
      return await handleRefresh(body);
    }
    if (routeKey.endsWith("/auth/forgot-password")) {
      context = "forgot";
      return await handleForgotPassword(body);
    }
    if (routeKey.endsWith("/auth/confirm-forgot-password")) {
      context = "confirm-forgot";
      return await handleConfirmForgotPassword(body);
    }
    if (routeKey.endsWith("/auth/google/exchange")) {
      context = "google";
      return await handleGoogleExchange(body);
    }
    return json(404, { error: "Tính năng hiện không khả dụng!" });
  } catch (err) {
    console.error("Auth error:", context, err);
    const mapped = mapCognitoError(err, context);
    return json(mapped.status, { error: mapped.error });
  }
};
