import React, { useState } from 'react';
import { LogIn, Sun, Moon, Shield, User, Lock } from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { useVortexTheme, useVortexI18n, VortexLanguageSelector } from '../vortex';
import {
  VortexButton,
  VortexErrorState,
} from '../vortex/VortexCoreComponents';
import { VortexInput } from '../vortex/VortexFormPrimitives';

export const LoginView: React.FC = () => {
  const { login } = useAuth();
  const { tokens, colorMode, toggleColorMode } = useVortexTheme();
  const { t } = useVortexI18n();

  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [errorCode, setErrorCode] = useState<string>('AUTH-401');

  const handleSubmit = async (e?: React.FormEvent) => {
    if (e) e.preventDefault();
    if (!username.trim() || !password.trim()) {
      setErrorCode('AUTH-400');
      setErrorMessage(t('login.provideCredentials', 'Por favor ingrese usuario y contraseña.'));
      return;
    }

    setIsSubmitting(true);
    setErrorMessage(null);

    try {
      // Login seamlessly resolves the user's default company automatically
      await login(username.trim(), password);
    } catch (err: unknown) {
      const rawMsg = err instanceof Error ? err.message : 'Invalid username or password.';
      const isLocked = rawMsg.includes('locked');
      setErrorCode(isLocked ? 'AUTH-423' : 'AUTH-401');
      setErrorMessage(
        isLocked
          ? t('login.accountLocked', 'La cuenta está bloqueada temporalmente por intentos fallidos. Contacte a soporte.')
          : t('login.invalidCredentials', 'Usuario o contraseña inválidos.')
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div
      className="min-h-screen w-full flex flex-col justify-center items-center px-4 py-12 relative transition-colors duration-200"
      style={{ backgroundColor: tokens.bgCanvas, color: tokens.textPrimary }}
    >
      {/* Top right language selector and theme toggle */}
      <div className="absolute top-6 right-6 flex items-center gap-2">
        <VortexLanguageSelector tokens={tokens} />
        <VortexButton
          variant="secondary"
          size="sm"
          icon={colorMode === 'light' ? Moon : Sun}
          onClick={toggleColorMode}
          tokens={tokens}
          title={colorMode === 'light' ? t('navbar.darkMode', 'Modo Oscuro') : t('navbar.lightMode', 'Modo Claro')}
        >
          {colorMode === 'light' ? t('navbar.dark', 'Oscuro') : t('navbar.light', 'Claro')}
        </VortexButton>
      </div>

      <div className="w-full max-w-md mx-auto space-y-6">
        {/* Header / Brand */}
        <div className="text-center space-y-2">
          <div
            className="inline-flex items-center justify-center w-12 h-12 rounded-xl shadow-md mb-2"
            style={{ backgroundColor: tokens.accentPrimary, color: tokens.accentPrimaryFg }}
          >
            <Shield className="w-6 h-6" />
          </div>
          <h1 className="text-2xl font-bold tracking-tight font-sans" style={{ color: tokens.textPrimary }}>
            Vortex Logistics ERP
          </h1>
          <p className="text-xs font-mono uppercase tracking-wider" style={{ color: tokens.textSecondary }}>
            {t('login.enterpriseAuth', 'Autenticación Empresarial')}
          </p>
          <p className="text-xs max-w-xs mx-auto mt-1" style={{ color: tokens.textMuted }}>
            {t('login.enterCredentials', 'Ingrese sus credenciales corporativas para acceder a los espacios operativos.')}
          </p>
        </div>

        {/* Error notification */}
        {errorMessage && (
          <div className="vortex-view-enter">
            <VortexErrorState
              code={errorCode}
              title={errorCode === 'AUTH-423' ? t('login.accountLockedTitle', 'Cuenta Bloqueada') : t('login.authFailedTitle', 'Error de Autenticación')}
              message={errorMessage}
              tokens={tokens}
            />
          </div>
        )}

        {/* Login Form Container */}
        <div
          className="p-6 rounded-[8px] border shadow-xl space-y-5 vortex-smooth-card"
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.borderDefault,
          }}
        >
          <form onSubmit={handleSubmit} className="space-y-4">
            <div className="space-y-1.5">
              <label
                htmlFor="login-username"
                className="text-xs font-semibold uppercase tracking-wider font-mono flex items-center gap-1.5"
                style={{ color: tokens.textPrimary }}
              >
                <User className="w-3.5 h-3.5" style={{ color: tokens.accentPrimary }} />
                <span>{t('login.username', 'Usuario')}</span>
              </label>
              <VortexInput
                id="login-username"
                type="text"
                autoComplete="username"
                value={username}
                onChange={setUsername}
                placeholder={t('login.usernamePlaceholder', 'usuario.corporativo')}
                disabled={isSubmitting}
                size="lg"
                tokens={tokens}
              />
            </div>

            <div className="space-y-1.5">
              <label
                htmlFor="login-password"
                className="text-xs font-semibold uppercase tracking-wider font-mono flex items-center gap-1.5"
                style={{ color: tokens.textPrimary }}
              >
                <Lock className="w-3.5 h-3.5" style={{ color: tokens.accentPrimary }} />
                <span>{t('login.password', 'Contraseña')}</span>
              </label>
              <VortexInput
                id="login-password"
                type="password"
                autoComplete="current-password"
                value={password}
                onChange={setPassword}
                placeholder={t('login.passwordPlaceholder', '••••••••••••')}
                disabled={isSubmitting}
                size="lg"
                tokens={tokens}
              />
            </div>

            <div className="pt-2">
              <VortexButton
                type="submit"
                variant="primary"
                size="md"
                icon={LogIn}
                loading={isSubmitting}
                className="w-full justify-center"
                tokens={tokens}
              >
                {t('login.signIn', 'Iniciar Sesión')}
              </VortexButton>
            </div>
          </form>
        </div>

        {/* Footer info */}
        <div className="text-center text-[11px] font-mono" style={{ color: tokens.textMuted }}>
          <span>{t('login.footer', 'Vortex Enterprise Architecture · Protección de Sesión RBAC')}</span>
        </div>
      </div>
    </div>
  );
};
