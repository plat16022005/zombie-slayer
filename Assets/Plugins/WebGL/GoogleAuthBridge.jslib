mergeInto(LibraryManager.library, {
  ZS_StartOAuthPopup: function (targetGoPtr, urlPtr, statePtr, verifierPtr, redirectUriPtr) {
    var targetGo = UTF8ToString(targetGoPtr);
    var url = UTF8ToString(urlPtr);
    var state = UTF8ToString(statePtr);
    var verifier = UTF8ToString(verifierPtr);
    var redirectUri = UTF8ToString(redirectUriPtr);
    if (typeof window.__zsOpenGooglePopup === "function") {
      window.__zsOpenGooglePopup(targetGo, url, state, verifier, redirectUri);
    } else {
      try {
        sessionStorage.setItem("zs_oauth_state", state);
        sessionStorage.setItem("zs_oauth_verifier", verifier);
        sessionStorage.setItem("zs_oauth_redirect_uri", redirectUri);
      } catch (e) {}
      window.location.assign(url);
    }
  },

  ZS_ConsumePendingOAuth: function () {
    var payload = "";
    try {
      if (window.__zsPendingOAuth) {
        payload = String(window.__zsPendingOAuth);
        window.__zsPendingOAuth = "";
      }
    } catch (e) {
      payload = "";
    }
    var bufferSize = lengthBytesUTF8(payload) + 1;
    var buffer = _malloc(bufferSize);
    stringToUTF8(payload, buffer, bufferSize);
    return buffer;
  },

  ZS_SilentCognitoLogout: function (logoutUrlPtr) {
    var logoutUrl = UTF8ToString(logoutUrlPtr);
    if (typeof window.__zsSilentCognitoLogout === "function") {
      window.__zsSilentCognitoLogout(logoutUrl);
    }
  },

  ZS_IsMobileDevice: function () {
    try {
      var ua = navigator.userAgent || "";
      var isMobileUA = /Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini/i.test(ua);
      var isIPadDesktopUA = navigator.platform === "MacIntel" && navigator.maxTouchPoints > 1;
      var hasUnityMobileClass = !!(document.body && document.body.classList && document.body.classList.contains("unity-mobile"));
      return (isMobileUA || isIPadDesktopUA || hasUnityMobileClass) ? 1 : 0;
    } catch (e) {
      return 0;
    }
  }
});
