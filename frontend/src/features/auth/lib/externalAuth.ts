export interface GoogleTokenResponse {
  access_token?: string;
  error?: string;
}

interface FacebookLoginResponse {
  authResponse?: {
    accessToken: string;
    userID: string;
  } | null;
  status?: string;
}

declare global {
  interface Window {
    google?: {
      accounts: {
        oauth2: {
          initTokenClient: (config: {
            client_id: string;
            scope: string;
            callback: (resp: GoogleTokenResponse) => void;
          }) => { requestAccessToken: () => void };
        };
      };
    };
    FB?: {
      init: (config: {
        appId: string;
        cookie?: boolean;
        xfbml?: boolean;
        version: string;
      }) => void;
      login: (
        callback: (response: FacebookLoginResponse) => void,
        options?: { scope: string }
      ) => void;
    };
    fbAsyncInit?: () => void;
  }
}

export function getGoogleAccessTokenPopup(): Promise<string> {
  return new Promise((resolve, reject) => {
    const clientId = import.meta.env.VITE_GOOGLE_CLIENT_ID;
    const oauth2 = window.google?.accounts?.oauth2;

    if (!clientId) {
      reject(new Error('Не вказано VITE_GOOGLE_CLIENT_ID у файлі .env'));
      return;
    }

    if (!oauth2?.initTokenClient) {
      reject(new Error('Google OAuth2 SDK ще не завантажився. Спробуйте ще раз.'));
      return;
    }

    const client = oauth2.initTokenClient({
      client_id: clientId,
      scope: 'openid email profile',
      callback: (response) => {
        if (response.error || !response.access_token) {
          reject(new Error(response.error || 'Вхід через Google скасовано.'));
          return;
        }
        resolve(response.access_token);
      },
    });

    client.requestAccessToken();
  });
}

let fbSdkPromise: Promise<void> | null = null;

function loadFacebookSdk(appId: string): Promise<void> {
  if (window.FB) return Promise.resolve();
  if (fbSdkPromise) return fbSdkPromise;

  fbSdkPromise = new Promise((resolve, reject) => {
    window.fbAsyncInit = () => {
      window.FB?.init({
        appId,
        cookie: true,
        xfbml: false,
        version: 'v21.0',
      });
      resolve();
    };

    const existingScript = document.getElementById('facebook-jssdk');
    if (existingScript) return;

    const script = document.createElement('script');
    script.id = 'facebook-jssdk';
    script.src = 'https://connect.facebook.net/en_US/sdk.js';
    script.async = true;
    script.defer = true;
    script.onerror = () => {
      fbSdkPromise = null;
      reject(new Error('Не вдалося завантажити Facebook SDK. Перевірте інтернет або AdBlock.'));
    };
    document.body.appendChild(script);
  });

  return fbSdkPromise;
}

export async function getFacebookAccessTokenPopup(): Promise<string> {
  const appId = import.meta.env.VITE_FACEBOOK_APP_ID;
  if (!appId) {
    throw new Error('Не вказано VITE_FACEBOOK_APP_ID у файлі .env');
  }

  await loadFacebookSdk(appId);

  return new Promise((resolve, reject) => {
    if (!window.FB) {
      reject(new Error('Facebook SDK не ініціалізовано.'));
      return;
    }

    window.FB.login(
      (response) => {
        const token = response.authResponse?.accessToken;
        if (!token) {
          reject(new Error('Вхід через Facebook скасовано.'));
          return;
        }
        resolve(token);
      },
      { scope: 'email,public_profile' }
    );
  });
}