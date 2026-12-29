import { useEffect, useState, type FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { Eye, EyeOff, X } from 'lucide-react';
import { useAuth } from '@/features/auth/model/useAuth';
import {
  getGoogleAccessTokenPopup,
  getFacebookAccessTokenPopup,
} from '@/features/auth/lib/externalAuth';
import { useTranslation } from '@/shared/i18n/useTranslation';
import styles from './AuthPage.module.css';

type AuthMode = 'register' | 'login';
type RegisterStep = 1 | 2 | 3;

interface FieldErrors {
  phone?: string;
  email?: string;
  password?: string;
  confirmPassword?: string;
  firstName?: string;
  lastName?: string;
}

function isValidUaPhone(value: string): boolean {
  const digits = value.replace(/\D/g, '');
  return digits.length === 12 && digits.startsWith('380');
}

export function AuthPage() {
  const { login, register, externalLogin, isAuthenticated } = useAuth();
  const { language } = useTranslation();
  const navigate = useNavigate();

  const [mode, setMode] = useState<AuthMode>('register');
  const [step, setStep] = useState<RegisterStep>(1);

  const [phoneNumber, setPhoneNumber] = useState('+380 ');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [firstName, setFirstName] = useState('');
  const [lastName, setLastName] = useState('');

  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [rememberMe, setRememberMe] = useState(true);

  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({});
  const [serverError, setServerError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    if (isAuthenticated) {
      navigate('/profile', { replace: true });
    }
  }, [isAuthenticated, navigate]);

  if (isAuthenticated) {
    return null;
  }

  const requiredMsg =
    language === 'ua' ? "Це обов'язкове поле" : 'This field is required';

  const switchMode = (nextMode: AuthMode) => {
    setMode(nextMode);
    setStep(1);
    setFieldErrors({});
    setServerError(null);
  };

  const handleGoogleAuth = async () => {
    setServerError(null);
    setIsSubmitting(true);
    try {
      const token = await getGoogleAccessTokenPopup();
      await externalLogin({ provider: 'Google', token });
      navigate('/profile');
    } catch (err) {
      setServerError(
        err instanceof Error
          ? err.message
          : language === 'ua'
            ? 'Не вдалося увійти через Google.'
            : 'Could not sign in with Google.'
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleFacebookAuth = async () => {
    setServerError(null);
    setIsSubmitting(true);
    try {
      const token = await getFacebookAccessTokenPopup();
      await externalLogin({ provider: 'Facebook', token });
      navigate('/profile');
    } catch (err) {
      setServerError(
        err instanceof Error
          ? err.message
          : language === 'ua'
            ? 'Не вдалося увійти через Facebook.'
            : 'Could not sign in with Facebook.'
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleLoginSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setServerError(null);

    const errors: FieldErrors = {};
    if (!email.trim()) errors.email = requiredMsg;
    if (!password) errors.password = requiredMsg;

    setFieldErrors(errors);
    if (Object.keys(errors).length > 0) return;

    setIsSubmitting(true);
    try {
      await login({ email: email.trim(), password });
      navigate('/profile');
    } catch (err) {
      setServerError(
        err instanceof Error
          ? err.message
          : language === 'ua'
            ? 'Невірний e-mail або пароль'
            : 'Invalid email or password'
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRegisterSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setServerError(null);

    if (step === 1) {
      if (!isValidUaPhone(phoneNumber)) {
        setFieldErrors({
          phone: language === 'ua' ? 'Некоректний номер' : 'Invalid number',
        });
        return;
      }
      setFieldErrors({});
      setStep(2);
      return;
    }

    if (step === 2) {
      const errors: FieldErrors = {};
      if (!email.trim()) errors.email = requiredMsg;
      if (!password) {
        errors.password = requiredMsg;
      } else if (
        password.length < 6 ||
        !/[A-Z]/.test(password) ||
        !/[a-z]/.test(password) ||
        !/\d/.test(password)
      ) {
        errors.password =
          language === 'ua'
            ? 'Мін. 6 символів, велика, мала літера та цифра'
            : 'Min 6 chars, upper, lower letter & digit';
      }
      if (!confirmPassword) {
        errors.confirmPassword = requiredMsg;
      } else if (password && confirmPassword !== password) {
        errors.confirmPassword =
          language === 'ua' ? 'Паролі не збігаються' : 'Passwords do not match';
      }

      setFieldErrors(errors);
      if (Object.keys(errors).length > 0) return;

      setStep(3);
      return;
    }

    const errors: FieldErrors = {};
    if (!firstName.trim()) errors.firstName = requiredMsg;
    if (!lastName.trim()) errors.lastName = requiredMsg;

    setFieldErrors(errors);
    if (Object.keys(errors).length > 0) return;

    setIsSubmitting(true);
    try {
      await register({
        email: email.trim(),
        password,
        firstName: firstName.trim(),
        lastName: lastName.trim(),
        phoneNumber: phoneNumber.replace(/\s+/g, '') || undefined,
      });
      navigate('/profile');
    } catch (err) {
      setServerError(
        err instanceof Error
          ? err.message
          : language === 'ua'
            ? 'Помилка реєстрації'
            : 'Registration error'
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className={styles.overlay}>
      <div className={styles.modal}>
        <div className={styles.header}>
          <h1 className={styles.title}>
            {mode === 'register'
              ? language === 'ua'
                ? 'Реєстрація'
                : 'Sign up'
              : language === 'ua'
                ? 'Вхід'
                : 'Sign in'}
          </h1>
          <button
            type="button"
            className={styles.closeBtn}
            onClick={() => navigate(-1)}
            aria-label="Close"
          >
            <X size={20} />
          </button>
        </div>

        {mode === 'login' && (
          <p className={styles.subtitle}>
            {language === 'ua'
              ? 'Раді бачити Вас знову!'
              : 'Glad to see you again!'}
          </p>
        )}

        <div className={styles.body}>
          {serverError && <div className={styles.serverError}>{serverError}</div>}

          <form
            className={styles.form}
            onSubmit={mode === 'login' ? handleLoginSubmit : handleRegisterSubmit}
            noValidate
          >
            {mode === 'register' && step === 1 && (
              <div className={styles.field}>
                <div className={styles.labelRow}>
                  <label htmlFor="auth-phone">
                    {language === 'ua' ? 'Номер телефону' : 'Phone number'}
                  </label>
                  {fieldErrors.phone && (
                    <span className={styles.errorText}>{fieldErrors.phone}</span>
                  )}
                </div>
                <input
                  id="auth-phone"
                  type="tel"
                  className={`${styles.input} ${fieldErrors.phone ? styles.inputError : ''}`}
                  value={phoneNumber}
                  onChange={(e) => {
                    setPhoneNumber(e.target.value);
                    if (fieldErrors.phone) setFieldErrors({});
                  }}
                  placeholder="+380 0577106180"
                />
              </div>
            )}

            {(mode === 'login' || (mode === 'register' && step === 2)) && (
              <>
                <div className={styles.field}>
                  <div className={styles.labelRow}>
                    <label htmlFor="auth-email">E-mail</label>
                    {fieldErrors.email && (
                      <span className={styles.errorText}>{fieldErrors.email}</span>
                    )}
                  </div>
                  <input
                    id="auth-email"
                    type="email"
                    className={`${styles.input} ${fieldErrors.email ? styles.inputError : ''}`}
                    value={email}
                    onChange={(e) => {
                      setEmail(e.target.value);
                      if (fieldErrors.email) {
                        setFieldErrors((prev) => ({ ...prev, email: undefined }));
                      }
                    }}
                    placeholder={
                      language === 'ua'
                        ? 'Введіть ваш E-mail...'
                        : 'Enter your E-mail...'
                    }
                  />
                </div>

                <div className={styles.field}>
                  <div className={styles.labelRow}>
                    <label htmlFor="auth-password">
                      {language === 'ua' ? 'Пароль' : 'Password'}
                    </label>
                    {fieldErrors.password && (
                      <span className={styles.errorText}>
                        {fieldErrors.password}
                      </span>
                    )}
                  </div>
                  <div className={styles.passwordWrap}>
                    <input
                      id="auth-password"
                      type={showPassword ? 'text' : 'password'}
                      className={`${styles.input} ${styles.passwordInput} ${
                        fieldErrors.password ? styles.inputError : ''
                      }`}
                      value={password}
                      onChange={(e) => {
                        setPassword(e.target.value);
                        if (fieldErrors.password) {
                          setFieldErrors((prev) => ({
                            ...prev,
                            password: undefined,
                          }));
                        }
                      }}
                      placeholder={
                        language === 'ua'
                          ? 'Введіть Ваш пароль...'
                          : 'Enter your password...'
                      }
                    />
                    <button
                      type="button"
                      className={styles.eyeBtn}
                      onClick={() => setShowPassword((prev) => !prev)}
                      aria-label={showPassword ? 'Hide password' : 'Show password'}
                    >
                      {showPassword ? <EyeOff size={18} /> : <Eye size={18} />}
                    </button>
                  </div>
                </div>

                {mode === 'login' && (
                  <div className={styles.rememberRow}>
                    <label className={styles.checkboxLabel}>
                      <input
                        type="checkbox"
                        checked={rememberMe}
                        onChange={(e) => setRememberMe(e.target.checked)}
                      />
                      <span>
                        {language === 'ua' ? "Запам'ятати мене" : 'Remember me'}
                      </span>
                    </label>
                    <button
                      type="button"
                      className={styles.forgotBtn}
                      onClick={() =>
                        setServerError(
                          language === 'ua'
                            ? 'Відновлення пароля додамо наступним кроком.'
                            : 'Password reset will be added next.'
                        )
                      }
                    >
                      {language === 'ua' ? 'Забули пароль?' : 'Forgot password?'}
                    </button>
                  </div>
                )}

                {mode === 'register' && (
                  <div className={styles.field}>
                    <div className={styles.labelRow}>
                      <label htmlFor="auth-confirm-password">
                        {language === 'ua' ? 'Пароль' : 'Confirm password'}
                      </label>
                      {fieldErrors.confirmPassword && (
                        <span className={styles.errorText}>
                          {fieldErrors.confirmPassword}
                        </span>
                      )}
                    </div>
                    <div className={styles.passwordWrap}>
                      <input
                        id="auth-confirm-password"
                        type={showConfirmPassword ? 'text' : 'password'}
                        className={`${styles.input} ${styles.passwordInput} ${
                          fieldErrors.confirmPassword ? styles.inputError : ''
                        }`}
                        value={confirmPassword}
                        onChange={(e) => {
                          setConfirmPassword(e.target.value);
                          if (fieldErrors.confirmPassword) {
                            setFieldErrors((prev) => ({
                              ...prev,
                              confirmPassword: undefined,
                            }));
                          }
                        }}
                        placeholder={
                          language === 'ua'
                            ? 'Повторіть Ваш пароль...'
                            : 'Repeat your password...'
                        }
                      />
                      <button
                        type="button"
                        className={styles.eyeBtn}
                        onClick={() => setShowConfirmPassword((prev) => !prev)}
                        aria-label={
                          showConfirmPassword ? 'Hide password' : 'Show password'
                        }
                      >
                        {showConfirmPassword ? (
                          <EyeOff size={18} />
                        ) : (
                          <Eye size={18} />
                        )}
                      </button>
                    </div>
                  </div>
                )}
              </>
            )}

            {mode === 'register' && step === 3 && (
              <>
                <div className={styles.field}>
                  <div className={styles.labelRow}>
                    <label htmlFor="auth-first-name">
                      {language === 'ua' ? "Ім'я" : 'First name'}
                    </label>
                    {fieldErrors.firstName && (
                      <span className={styles.errorText}>
                        {fieldErrors.firstName}
                      </span>
                    )}
                  </div>
                  <input
                    id="auth-first-name"
                    type="text"
                    className={`${styles.input} ${
                      fieldErrors.firstName ? styles.inputError : ''
                    }`}
                    value={firstName}
                    onChange={(e) => {
                      setFirstName(e.target.value);
                      if (fieldErrors.firstName) {
                        setFieldErrors((prev) => ({
                          ...prev,
                          firstName: undefined,
                        }));
                      }
                    }}
                    placeholder={
                      language === 'ua'
                        ? "Введіть своє ім'я..."
                        : 'Enter your first name...'
                    }
                  />
                </div>

                <div className={styles.field}>
                  <div className={styles.labelRow}>
                    <label htmlFor="auth-last-name">
                      {language === 'ua' ? 'Прізвище' : 'Last name'}
                    </label>
                    {fieldErrors.lastName && (
                      <span className={styles.errorText}>
                        {fieldErrors.lastName}
                      </span>
                    )}
                  </div>
                  <input
                    id="auth-last-name"
                    type="text"
                    className={`${styles.input} ${
                      fieldErrors.lastName ? styles.inputError : ''
                    }`}
                    value={lastName}
                    onChange={(e) => {
                      setLastName(e.target.value);
                      if (fieldErrors.lastName) {
                        setFieldErrors((prev) => ({
                          ...prev,
                          lastName: undefined,
                        }));
                      }
                    }}
                    placeholder={
                      language === 'ua'
                        ? 'Введіть своє прізвище...'
                        : 'Enter your last name...'
                    }
                  />
                </div>
              </>
            )}

            <button
              type="submit"
              className={styles.submitBtn}
              disabled={isSubmitting}
            >
              {isSubmitting
                ? language === 'ua'
                  ? 'Зачекайте...'
                  : 'Please wait...'
                : language === 'ua'
                  ? 'Продовжити'
                  : 'Continue'}
            </button>
          </form>

          <p className={styles.legal}>
            {language === 'ua' ? (
              <>
                Продовжуючи, ви підтверджуєте, що згодні увійти до{' '}
                <span>облікового запису Lumo</span> та надаєте згоду на{' '}
                <span>обробку персональних даних</span>
              </>
            ) : (
              <>
                By continuing, you agree to sign in to your{' '}
                <span>Lumo account</span> and consent to{' '}
                <span>personal data processing</span>
              </>
            )}
          </p>

          <div className={styles.orText}>{language === 'ua' ? 'або' : 'or'}</div>

          <div className={styles.socials}>
            <button
              type="button"
              className={styles.socialBtn}
              disabled={isSubmitting}
              onClick={handleGoogleAuth}
            >
              <img src="/icons/google.svg" alt="Google" width={20} height={20} />
              <span>
                {language === 'ua'
                  ? 'Продовжити через Google'
                  : 'Continue with Google'}
              </span>
            </button>

            <button
              type="button"
              className={styles.socialBtn}
              disabled={isSubmitting}
              onClick={handleFacebookAuth}
            >
              <img src="/icons/facebook.svg" alt="Facebook" width={20} height={20} />
              <span>
                {language === 'ua'
                  ? 'Продовжити через Facebook'
                  : 'Continue with Facebook'}
              </span>
            </button>
          </div>

          <div className={styles.switchModeWrap}>
            {mode === 'register' ? (
              <button
                type="button"
                className={styles.switchModeBtn}
                onClick={() => switchMode('login')}
              >
                {language === 'ua'
                  ? 'Вже маєте акаунт? Увійти'
                  : 'Already have an account? Sign in'}
              </button>
            ) : (
              <button
                type="button"
                className={styles.switchModeBtn}
                onClick={() => switchMode('register')}
              >
                {language === 'ua'
                  ? 'Немає акаунту? Зареєструватися'
                  : 'No account yet? Sign up'}
              </button>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}