import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CorporateSecurityKpiDto,
  UserProfilePreferenceDto,
  UpdateUserProfilePreferenceRequest,
  ChangePasswordRequest,
  AdminResetPasswordRequest,
  SystemEmailNotificationMessageDto,
  SendEmailNotificationRequest,
  CorporateFileRepositoryItemDto,
  RegisterFileRepositoryItemRequest,
  CompanyShareholderRecordDto,
  CreateShareholderRecordRequest,
  CorporateBranchBaseLocationDto,
  CreateCorporateBranchBaseLocationRequest,
} from '../../types/modular-engine';
import {
  CorporateSecurityTab,
  initialPasswordForm,
  initialResetForm,
  initialProfileForm,
  initialEmailForm,
  initialUploadForm,
  initialShareholderForm,
  initialBranchForm,
} from './corporateSecurityTypes';
import { useCorporateSecurityOperations } from './useCorporateSecurityOperations';

export function useCorporateSecurity(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1
  );

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId, selectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<CorporateSecurityTab>('seguridad_contrasenas');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<CorporateSecurityKpiDto | null>(null);

  const [showPasswordModal, setShowPasswordModal] = useState<boolean>(false);
  const [passwordForm, setPasswordForm] = useState<ChangePasswordRequest>(
    initialPasswordForm(user?.id || 1, selectedCompanyId)
  );

  const [showResetModal, setShowResetModal] = useState<boolean>(false);
  const [resetForm, setResetForm] = useState<AdminResetPasswordRequest>(
    initialResetForm(selectedCompanyId)
  );

  const [tokenInput, setTokenInput] = useState<string>('');
  const [generatedToken, setGeneratedToken] = useState<string>('');
  const [tokenValidationMessage, setTokenValidationMessage] = useState<string>('');

  const [profile, setProfile] = useState<UserProfilePreferenceDto | null>(null);
  const [profileForm, setProfileForm] = useState<UpdateUserProfilePreferenceRequest>(
    initialProfileForm(user?.id || 1, selectedCompanyId)
  );
  const [profileSuccessMessage, setProfileSuccessMessage] = useState<string>('');

  const [emails, setEmails] = useState<SystemEmailNotificationMessageDto[]>([]);
  const [showEmailModal, setShowEmailModal] = useState<boolean>(false);
  const [emailForm, setEmailForm] = useState<SendEmailNotificationRequest>(
    initialEmailForm(selectedCompanyId)
  );

  const [files, setFiles] = useState<CorporateFileRepositoryItemDto[]>([]);
  const [showUploadModal, setShowUploadModal] = useState<boolean>(false);
  const [selectedFilePreview, setSelectedFilePreview] = useState<CorporateFileRepositoryItemDto | null>(null);
  const [uploadForm, setUploadForm] = useState<RegisterFileRepositoryItemRequest>(
    initialUploadForm(selectedCompanyId)
  );

  const [shareholders, setShareholders] = useState<CompanyShareholderRecordDto[]>([]);
  const [showShareholderModal, setShowShareholderModal] = useState<boolean>(false);
  const [shareholderForm, setShareholderForm] = useState<CreateShareholderRecordRequest>(
    initialShareholderForm(selectedCompanyId)
  );

  const [branches, setBranches] = useState<CorporateBranchBaseLocationDto[]>([]);
  const [showBranchModal, setShowBranchModal] = useState<boolean>(false);
  const [branchForm, setBranchForm] = useState<CreateCorporateBranchBaseLocationRequest>(
    initialBranchForm(selectedCompanyId)
  );

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const targetCompanyId = selectedCompanyId || getActiveCompanyId();
      const targetUserId = user?.id || 1;
      const [kpiRes, profileRes, emailList, fileList, shareholderList, branchList] = await Promise.all([
        api.corporateSecurity.getKpis(targetCompanyId),
        api.corporateSecurity.getUserProfile(targetUserId, targetCompanyId),
        api.corporateSecurity.getEmails({ companyId: targetCompanyId }),
        api.corporateSecurity.getFiles({ companyId: targetCompanyId }),
        api.corporateSecurity.getShareholders(targetCompanyId),
        api.corporateSecurity.getBranches(targetCompanyId),
      ]);

      setKpis(kpiRes);
      setProfile(profileRes);
      if (profileRes) {
        setProfileForm({
          userId: profileRes.userId,
          fullName: profileRes.fullName,
          email: profileRes.email,
          phoneNumber: profileRes.phoneNumber,
          mobileNumber: profileRes.mobileNumber,
          extension: profileRes.extension,
          baseLocation: profileRes.baseLocation || 'TERMINAL_MATRIZ_CDMX',
          jobTitle: profileRes.jobTitle,
          avatarUrl: profileRes.avatarUrl,
          themePalette: profileRes.themePalette,
          statusColorPreset: profileRes.statusColorPreset,
          timeZoneId: profileRes.timeZoneId,
          preferredLanguage: profileRes.preferredLanguage,
          notifyEmail: profileRes.notifyEmail,
          notifySms: profileRes.notifySms,
          minPurchaseApprovalLimit: profileRes.minPurchaseApprovalLimit,
          maxPurchaseApprovalLimit: profileRes.maxPurchaseApprovalLimit,
          observations: profileRes.observations,
          companyId: targetCompanyId,
        });
      }
      setEmails(emailList);
      setFiles(fileList);
      setShareholders(shareholderList);
      setBranches(branchList);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de seguridad corporativa');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, user?.id]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const operations = useCorporateSecurityOperations({
    selectedCompanyId,
    userId: user?.id || 1,
    userEmail: profile?.email || user?.email || '',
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
  });

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name || `Empresa ${c.id}`}`,
      }));
    }
    return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
  }, [availableCompanies, selectedCompanyId]);

  const currentCompanyName = useMemo(() => {
    const found = companyOptions.find((c) => c.value === String(selectedCompanyId));
    return found?.label || `Empresa ${selectedCompanyId}`;
  }, [companyOptions, selectedCompanyId]);

  return {
    isPlatformOwner,
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    currentCompanyName,
    activeTab,
    setActiveTab,
    loading,
    error,
    setError,
    kpis,
    loadData,
    profile,
    profileForm,
    setProfileForm,
    profileSuccessMessage,
    emails,
    files,
    selectedFilePreview,
    setSelectedFilePreview,
    shareholders,
    branches,
    showPasswordModal,
    setShowPasswordModal,
    passwordForm,
    setPasswordForm,
    showResetModal,
    setShowResetModal,
    resetForm,
    setResetForm,
    tokenInput,
    setTokenInput,
    generatedToken,
    tokenValidationMessage,
    showEmailModal,
    setShowEmailModal,
    emailForm,
    setEmailForm,
    showUploadModal,
    setShowUploadModal,
    uploadForm,
    setUploadForm,
    showShareholderModal,
    setShowShareholderModal,
    shareholderForm,
    setShareholderForm,
    showBranchModal,
    setShowBranchModal,
    branchForm,
    setBranchForm,
    ...operations,
  };
}
