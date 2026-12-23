import { useState, useEffect } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CreateSystemModuleCommand,
  CreateSecurityProfileCommand,
  CreateScreenPonderationCommand,
  CreateBroadcastNoticeCommand,
  CreateTechnicalDocumentationCommand,
  CreateStatusColorCommand,
  PasswordRecoveryRequestCommand,
} from './types';

export const useSystemAdminOperations = (
  selectedCompanyId: number,
  reloadData: () => Promise<void>,
  setError?: (err: string | null) => void,
) => {
  const { user } = useAuth();

  const [isModuleModalOpen, setIsModuleModalOpen] = useState<boolean>(false);
  const [isProfileModalOpen, setIsProfileModalOpen] = useState<boolean>(false);
  const [isPonderationModalOpen, setIsPonderationModalOpen] = useState<boolean>(false);
  const [isNoticeModalOpen, setIsNoticeModalOpen] = useState<boolean>(false);
  const [isTechnicalDocModalOpen, setIsTechnicalDocModalOpen] = useState<boolean>(false);
  const [isColorModalOpen, setIsColorModalOpen] = useState<boolean>(false);
  const [isPasswordRecoveryModalOpen, setIsPasswordRecoveryModalOpen] = useState<boolean>(false);

  const [moduleForm, setModuleForm] = useState<CreateSystemModuleCommand>({
    companyId: selectedCompanyId,
    moduleCode: '',
    displayName: '',
    description: '',
    navigationPath: '',
    targetFrame: '_self',
    parentModuleId: undefined,
    displayOrder: 10,
    classification: 'CORE_OPERATIVO',
    ponderationPoints: 10,
    iconName: '',
  });

  const [profileForm, setProfileForm] = useState<CreateSecurityProfileCommand>({
    companyId: selectedCompanyId,
    profileCode: '',
    profileName: '',
    description: '',
    securityLevel: '',
    canAuthorizeExpenses: false,
    canModifyAgreements: false,
    canCancelInvoices: false,
    isRestrictedToAssignedBranch: true,
  });

  const [ponderationForm, setPonderationForm] = useState<CreateScreenPonderationCommand>({
    companyId: selectedCompanyId,
    systemModuleId: 0,
    screenReference: '',
    menuOptionName: '',
    menuParentName: '',
    menuGrandparentName: '',
    ponderationPoints: 15,
    operationalRiskLevel: 'MEDIO',
    functionalArea: '',
    responsiblePerson: '',
  });

  const [noticeForm, setNoticeForm] = useState<CreateBroadcastNoticeCommand>({
    companyId: selectedCompanyId,
    title: '',
    messageBody: '',
    severity: 'INFORMATIVO',
    validityDays: 0,
    requiresAcknowledgment: true,
    targetAudience: '',
  });

  const [technicalDocForm, setTechnicalDocForm] = useState<CreateTechnicalDocumentationCommand>({
    companyId: selectedCompanyId,
    systemModuleId: 0,
    moduleCode: '',
    documentTitle: '',
    documentSummary: '',
    technicalArchitectureNotes: '',
    primaryStoredProceduresList: '',
    versionNumber: '',
    authorEngineer: '',
  });

  const [colorForm, setColorForm] = useState<CreateStatusColorCommand>({
    companyId: selectedCompanyId,
    contextCategory: 'EXPEDIENTES',
    statusCode: '',
    statusLabel: '',
    hexColorCode: '',
    hexBackgroundCode: '',
    badgeVariant: 'primary',
    priorityOrder: 1,
  });

  const [passwordRecoveryForm, setPasswordRecoveryForm] = useState<PasswordRecoveryRequestCommand>({
    companyId: selectedCompanyId,
    username: '',
    email: '',
    clientIp: '',
  });

  const [passwordRecoveryResult, setPasswordRecoveryResult] = useState<string | null>(null);

  useEffect(() => {
    setModuleForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setProfileForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setPonderationForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setNoticeForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setTechnicalDocForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setColorForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setPasswordRecoveryForm(prev => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  const handleCreateModule = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      await api.systemAdministration.createModule(moduleForm);
      setIsModuleModalOpen(false);
      await reloadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar módulo');
    }
  };

  const handleCreateProfile = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      await api.systemAdministration.createSecurityProfile(profileForm);
      setIsProfileModalOpen(false);
      await reloadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar perfil de seguridad');
    }
  };

  const handleCreatePonderation = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      await api.systemAdministration.createScreenPonderation(ponderationForm);
      setIsPonderationModalOpen(false);
      await reloadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar ponderación de pantalla');
    }
  };

  const handleCreateNotice = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      await api.systemAdministration.createNotice(noticeForm);
      setIsNoticeModalOpen(false);
      await reloadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar comunicado');
    }
  };

  const handleAcknowledgeNotice = async (noticeId: number) => {
    setError?.(null);
    try {
      await api.systemAdministration.acknowledgeNotice(noticeId, user?.fullName || user?.username || '');
      await reloadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al confirmar lectura de aviso');
    }
  };

  const handleCreateTechnicalDoc = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      await api.systemAdministration.createTechnicalDocumentation(technicalDocForm);
      setIsTechnicalDocModalOpen(false);
      await reloadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar documentación técnica');
    }
  };

  const handleToggleValidationRule = async (code: string, currentStatus: boolean) => {
    setError?.(null);
    try {
      await api.systemAdministration.toggleValidationRule({
        companyId: selectedCompanyId,
        validationRuleCode: code,
        isActive: !currentStatus,
      });
      await reloadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al alternar regla de validación');
    }
  };

  const handleCreateColor = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      await api.systemAdministration.createStatusColor(colorForm);
      setIsColorModalOpen(false);
      await reloadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar color de estatus');
    }
  };

  const handlePasswordRecovery = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      const res = await api.systemAdministration.requestPasswordRecovery(passwordRecoveryForm);
      setPasswordRecoveryResult(res.message);
      await reloadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al procesar la solicitud de recuperación.';
      setPasswordRecoveryResult(msg);
      setError?.(msg);
    }
  };

  return {
    isModuleModalOpen,
    setIsModuleModalOpen,
    moduleForm,
    setModuleForm,
    handleCreateModule,

    isProfileModalOpen,
    setIsProfileModalOpen,
    profileForm,
    setProfileForm,
    handleCreateProfile,

    isPonderationModalOpen,
    setIsPonderationModalOpen,
    ponderationForm,
    setPonderationForm,
    handleCreatePonderation,

    isNoticeModalOpen,
    setIsNoticeModalOpen,
    noticeForm,
    setNoticeForm,
    handleCreateNotice,
    handleAcknowledgeNotice,

    isTechnicalDocModalOpen,
    setIsTechnicalDocModalOpen,
    technicalDocForm,
    setTechnicalDocForm,
    handleCreateTechnicalDoc,

    handleToggleValidationRule,

    isColorModalOpen,
    setIsColorModalOpen,
    colorForm,
    setColorForm,
    handleCreateColor,

    isPasswordRecoveryModalOpen,
    setIsPasswordRecoveryModalOpen,
    passwordRecoveryForm,
    setPasswordRecoveryForm,
    passwordRecoveryResult,
    setPasswordRecoveryResult,
    handlePasswordRecovery,
  };
};
