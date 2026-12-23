import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  ChangePasswordRequest,
  AdminResetPasswordRequest,
  SendEmailNotificationRequest,
} from '../../types/modular-engine';
import { Send } from 'lucide-react';

export interface CorporateSecurityModalsPart1Props {
  showPasswordModal: boolean;
  setShowPasswordModal: (show: boolean) => void;
  passwordForm: ChangePasswordRequest;
  setPasswordForm: React.Dispatch<React.SetStateAction<ChangePasswordRequest>>;
  handleChangePassword: (e: React.FormEvent) => Promise<void>;

  showResetModal: boolean;
  setShowResetModal: (show: boolean) => void;
  resetForm: AdminResetPasswordRequest;
  setResetForm: React.Dispatch<React.SetStateAction<AdminResetPasswordRequest>>;
  handleAdminResetPassword: (e: React.FormEvent) => Promise<void>;

  showEmailModal: boolean;
  setShowEmailModal: (show: boolean) => void;
  emailForm: SendEmailNotificationRequest;
  setEmailForm: React.Dispatch<React.SetStateAction<SendEmailNotificationRequest>>;
  handleSendEmail: (e: React.FormEvent) => Promise<void>;
}

export const CorporateSecurityModalsPart1: React.FC<CorporateSecurityModalsPart1Props> = ({
  showPasswordModal,
  setShowPasswordModal,
  passwordForm,
  setPasswordForm,
  handleChangePassword,
  showResetModal,
  setShowResetModal,
  resetForm,
  setResetForm,
  handleAdminResetPassword,
  showEmailModal,
  setShowEmailModal,
  emailForm,
  setEmailForm,
  handleSendEmail,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showPasswordModal}
        onClose={() => setShowPasswordModal(false)}
        title={t('Actualizar Contraseña de Usuario')}
      >
        <form onSubmit={handleChangePassword} className="space-y-4">
          <VortexInput
            type="password"
            label="Contraseña Actual"
            required
            value={passwordForm.currentPassword}
            onChange={(val) => setPasswordForm({ ...passwordForm, currentPassword: val })}
          />
          <VortexInput
            type="password"
            label="Nueva Contraseña"
            required
            value={passwordForm.newPassword}
            onChange={(val) => setPasswordForm({ ...passwordForm, newPassword: val })}
          />
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Mínimo 8 caracteres, alfanumérico y al menos un símbolo especial.
          </p>
          <VortexInput
            type="password"
            label="Confirmar Nueva Contraseña"
            required
            value={passwordForm.confirmPassword}
            onChange={(val) => setPasswordForm({ ...passwordForm, confirmPassword: val })}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton
              type="button"
              variant="secondary"
              onClick={() => setShowPasswordModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              type="submit"
              variant="primary"
            >
              Guardar Contraseña
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showResetModal}
        onClose={() => setShowResetModal(false)}
        title="Restablecer Contraseña Temporal por Administrador"
      >
        <form onSubmit={handleAdminResetPassword} className="space-y-4">
          <VortexInput
            type="number"
            label="ID Usuario Destino"
            required
            value={resetForm.userId.toString()}
            onChange={(val) => setResetForm({ ...resetForm, userId: parseInt(val) || 0 })}
          />
          <VortexInput
            type="text"
            label="Contraseña Temporal Generada"
            required
            value={resetForm.temporaryPassword}
            onChange={(val) => setResetForm({ ...resetForm, temporaryPassword: val })}
          />
          <div className="pt-1">
            <VortexCheckbox
              label="Forzar cambio de contraseña en el próximo inicio de sesión"
              checked={resetForm.requireChangeOnNextLogin}
              onChange={(checked) => setResetForm({ ...resetForm, requireChangeOnNextLogin: checked })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton
              type="button"
              variant="secondary"
              onClick={() => setShowResetModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              type="submit"
              variant="cryo"
            >
              Asignar Contraseña
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showEmailModal}
        onClose={() => setShowEmailModal(false)}
        title="Redactar Notificación Institucional por Correo"
      >
        <form onSubmit={handleSendEmail} className="space-y-4">
          <VortexInput
            label="Destinatarios (Separar por comas o punto y coma)"
            required
            placeholder="cliente@empresa.com; despachos@vortex.com"
            value={emailForm.recipientEmails}
            onChange={(val) => setEmailForm({ ...emailForm, recipientEmails: val })}
          />
          <VortexInput
            label="Asunto del Correo"
            required
            placeholder={t('Confirmación de Embarque Folio VTX-...')}
            value={emailForm.subject}
            onChange={(val) => setEmailForm({ ...emailForm, subject: val })}
          />
          <VortexTextarea
            label="Cuerpo del Mensaje (HTML)"
            rows={4}
            required
            placeholder={t('<p>Estimado cliente: se adjunta comprobante de viaje...</p>')}
            value={emailForm.bodyHtml}
            onChange={(val) => setEmailForm({ ...emailForm, bodyHtml: val })}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton
              type="button"
              variant="secondary"
              onClick={() => setShowEmailModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              type="submit"
              variant="primary"
              icon={Send}
            >
              Enviar Mensaje
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
