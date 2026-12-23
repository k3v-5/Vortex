import React from 'react';
import { api } from '../../api/client';
import {
  UserProfilePreferenceDto,
  ChangePasswordRequest,
  AdminResetPasswordRequest,
  UpdateUserProfilePreferenceRequest,
  SendEmailNotificationRequest,
  RegisterFileRepositoryItemRequest,
  CreateShareholderRecordRequest,
  CreateCorporateBranchBaseLocationRequest,
} from '../../types/modular-engine';
import {
  initialPasswordForm,
  initialEmailForm,
  initialUploadForm,
  initialShareholderForm,
  initialBranchForm,
} from './corporateSecurityTypes';

export interface UseCorporateSecurityOperationsParams {
  selectedCompanyId: number;
  userId: number;
  userEmail: string;
  loadData: () => Promise<void>;
  passwordForm: ChangePasswordRequest;
  setPasswordForm: React.Dispatch<React.SetStateAction<ChangePasswordRequest>>;
  setShowPasswordModal: (show: boolean) => void;
  resetForm: AdminResetPasswordRequest;
  setShowResetModal: (show: boolean) => void;
  tokenInput: string;
  setTokenInput: (val: string) => void;
  setGeneratedToken: (val: string) => void;
  setTokenValidationMessage: (val: string) => void;
  profileForm: UpdateUserProfilePreferenceRequest;
  setProfile: (p: UserProfilePreferenceDto) => void;
  setProfileSuccessMessage: (msg: string) => void;
  emailForm: SendEmailNotificationRequest;
  setEmailForm: React.Dispatch<React.SetStateAction<SendEmailNotificationRequest>>;
  setShowEmailModal: (show: boolean) => void;
  uploadForm: RegisterFileRepositoryItemRequest;
  setUploadForm: React.Dispatch<React.SetStateAction<RegisterFileRepositoryItemRequest>>;
  setShowUploadModal: (show: boolean) => void;
  shareholderForm: CreateShareholderRecordRequest;
  setShareholderForm: React.Dispatch<React.SetStateAction<CreateShareholderRecordRequest>>;
  setShowShareholderModal: (show: boolean) => void;
  branchForm: CreateCorporateBranchBaseLocationRequest;
  setBranchForm: React.Dispatch<React.SetStateAction<CreateCorporateBranchBaseLocationRequest>>;
  setShowBranchModal: (show: boolean) => void;
}

export function useCorporateSecurityOperations(params: UseCorporateSecurityOperationsParams) {
  const {
    selectedCompanyId,
    userId,
    userEmail,
    loadData,
    passwordForm,
    setPasswordForm,
    setShowPasswordModal,
    resetForm,
    setShowResetModal,
    tokenInput,
    setTokenInput,
    setGeneratedToken,
    setTokenValidationMessage,
    profileForm,
    setProfile,
    setProfileSuccessMessage,
    emailForm,
    setEmailForm,
    setShowEmailModal,
    uploadForm,
    setUploadForm,
    setShowUploadModal,
    shareholderForm,
    setShareholderForm,
    setShowShareholderModal,
    branchForm,
    setBranchForm,
    setShowBranchModal,
  } = params;

  const [actionError, setActionError] = React.useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = React.useState<string | null>(null);

  const handleChangePassword = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    setActionSuccess(null);
    try {
      await api.corporateSecurity.changePassword(
        { ...passwordForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      setShowPasswordModal(false);
      setPasswordForm(initialPasswordForm(userId, selectedCompanyId));
      setActionSuccess('Contraseña actualizada con éxito conforme a los protocolos de seguridad.');
      loadData();
    } catch (err: unknown) {
      setActionError((err as Error).message || 'Error al actualizar contraseña.');
    }
  };

  const handleAdminResetPassword = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    setActionSuccess(null);
    try {
      await api.corporateSecurity.adminResetPassword(
        { ...resetForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      setShowResetModal(false);
      setActionSuccess('Contraseña temporal asignada correctamente.');
      loadData();
    } catch (err: unknown) {
      setActionError((err as Error).message || 'Error al restablecer contraseña.');
    }
  };

  const handleGenerateToken = async () => {
    setActionError(null);
    setActionSuccess(null);
    try {
      const res = await api.corporateSecurity.generateToken(
        {
          userId,
          tokenType: 'RESET_PASSWORD',
          email: userEmail || 'admin@vortex-logistics.com',
          companyId: selectedCompanyId,
        },
        selectedCompanyId
      );
      setGeneratedToken(res.token);
      setTokenInput(res.token);
    } catch (err: unknown) {
      setActionError((err as Error).message || 'Error al generar token.');
    }
  };

  const handleValidateToken = async () => {
    if (!tokenInput.trim()) return;
    setActionError(null);
    try {
      const res = await api.corporateSecurity.validateToken(
        {
          userId,
          token: tokenInput.trim(),
          tokenType: 'RESET_PASSWORD',
          companyId: selectedCompanyId,
        },
        selectedCompanyId
      );
      setTokenValidationMessage(res.message);
    } catch (err: unknown) {
      setTokenValidationMessage('Fallo al validar token: ' + (err as Error).message);
    }
  };

  const handleUnlockUser = async (targetUserId: number) => {
    setActionError(null);
    setActionSuccess(null);
    try {
      await api.corporateSecurity.unlockAccount(
        {
          userId: targetUserId,
          companyId: selectedCompanyId,
          reason: 'Desbloqueo administrativo autorizado por consola',
        },
        selectedCompanyId
      );
      setActionSuccess('Cuenta de usuario desbloqueada con éxito.');
      loadData();
    } catch (err: unknown) {
      setActionError((err as Error).message || 'Error al desbloquear cuenta.');
    }
  };

  const handleUpdateProfile = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      const updated = await api.corporateSecurity.updateUserProfile(
        profileForm.userId,
        { ...profileForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      setProfile(updated);
      setProfileSuccessMessage('Preferencias y perfil corporativo guardados satisfactoriamente.');
      setTimeout(() => setProfileSuccessMessage(''), 4000);
      loadData();
    } catch (err: unknown) {
      setActionError((err as Error).message || 'Error al actualizar perfil.');
    }
  };

  const handleSendEmail = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    setActionSuccess(null);
    try {
      await api.corporateSecurity.sendEmail(
        { ...emailForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      setShowEmailModal(false);
      setEmailForm(initialEmailForm(selectedCompanyId));
      setActionSuccess('Mensaje de correo despachado a la cola SMTP.');
      loadData();
    } catch (err: unknown) {
      setActionError((err as Error).message || 'Error al enviar correo.');
    }
  };

  const handleRegisterFile = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    setActionSuccess(null);
    try {
      await api.corporateSecurity.registerFile(
        { ...uploadForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      setShowUploadModal(false);
      setUploadForm(initialUploadForm(selectedCompanyId));
      setActionSuccess('Archivo registrado en el repositorio institucional.');
      loadData();
    } catch (err: unknown) {
      setActionError((err as Error).message || 'Error al registrar archivo.');
    }
  };

  const handleCreateShareholder = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    setActionSuccess(null);
    try {
      await api.corporateSecurity.createShareholder(
        { ...shareholderForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      setShowShareholderModal(false);
      setShareholderForm(initialShareholderForm(selectedCompanyId));
      setActionSuccess('Socio / Accionista agregado al registro corporativo.');
      loadData();
    } catch (err: unknown) {
      setActionError((err as Error).message || 'Error al crear accionista.');
    }
  };

  const handleCreateBranch = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    setActionSuccess(null);
    try {
      await api.corporateSecurity.createBranch(
        { ...branchForm, companyId: selectedCompanyId },
        selectedCompanyId
      );
      setShowBranchModal(false);
      setBranchForm(initialBranchForm(selectedCompanyId));
      setActionSuccess('Base operativa registrada exitosamente.');
      loadData();
    } catch (err: unknown) {
      setActionError((err as Error).message || 'Error al crear base.');
    }
  };

  return {
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
    handleChangePassword,
    handleAdminResetPassword,
    handleGenerateToken,
    handleValidateToken,
    handleUnlockUser,
    handleUpdateProfile,
    handleSendEmail,
    handleRegisterFile,
    handleCreateShareholder,
    handleCreateBranch,
  };
}
