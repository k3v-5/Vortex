import {
  UpdateUserProfilePreferenceRequest,
  ChangePasswordRequest,
  AdminResetPasswordRequest,
  SendEmailNotificationRequest,
  RegisterFileRepositoryItemRequest,
  CreateShareholderRecordRequest,
  CreateCorporateBranchBaseLocationRequest,
} from '../../types/modular-engine';

export type CorporateSecurityTab =
  | 'seguridad_contrasenas'
  | 'mi_perfil'
  | 'mensajeria_correos'
  | 'repositorio_archivos'
  | 'accionistas_gobierno'
  | 'bases_sucursales';

export interface CorporateSecurityAndUserCredentialsViewProps {
  companyId?: number;
}

export const initialPasswordForm = (userId: number, companyId: number): ChangePasswordRequest => ({
  userId,
  currentPassword: '',
  newPassword: '',
  confirmPassword: '',
  companyId,
});

export const initialResetForm = (companyId: number): AdminResetPasswordRequest => ({
  userId: 0,
  temporaryPassword: '',
  requireChangeOnNextLogin: true,
  companyId,
});

export const initialProfileForm = (userId: number, companyId: number): UpdateUserProfilePreferenceRequest => ({
  userId,
  fullName: '',
  email: '',
  phoneNumber: '',
  mobileNumber: '',
  extension: '',
  baseLocation: 'TERMINAL_MATRIZ_CDMX',
  jobTitle: '',
  avatarUrl: '',
  themePalette: 'VTX-SYS-06-GLACIER',
  statusColorPreset: 'ESTANDAR',
  timeZoneId: 'America/Mexico_City',
  preferredLanguage: 'es-MX',
  notifyEmail: true,
  notifySms: false,
  minPurchaseApprovalLimit: 0,
  maxPurchaseApprovalLimit: 0,
  observations: '',
  companyId,
});

export const initialEmailForm = (companyId: number): SendEmailNotificationRequest => ({
  companyId,
  senderEmail: 'seguridad@vortex-logistics.com',
  recipientEmails: '',
  ccEmails: '',
  bccEmails: '',
  subject: '',
  bodyHtml: '',
  hasAttachments: false,
  attachmentFileNames: '',
  sourceScreen: 'EnviaCorreo',
});

export const initialUploadForm = (companyId: number): RegisterFileRepositoryItemRequest => ({
  companyId,
  fileCode: `DOC-${Date.now().toString().slice(-6)}`,
  fileName: '',
  originalFileName: '',
  contentType: 'application/pdf',
  fileSizeBytes: 256000,
  storagePathUri: 'https://storage.vortex.com/corporate/docs/archivo.pdf',
  sha256Checksum: '',
  destinationEntity: 'Empresas',
  destinationEntityId: companyId,
  category: 'DOCUMENTO_FTP',
  isCompanyLogo: false,
});

export const initialShareholderForm = (companyId: number): CreateShareholderRecordRequest => ({
  companyId,
  shareholderName: '',
  taxIdRfc: '',
  postalCode: '06600',
  nationality: 'MEXICANA',
  participationPercentage: 10,
  sharesCount: 10000,
  capitalContribution: 5000000,
  isLegalRepresentative: false,
});

export const initialBranchForm = (companyId: number): CreateCorporateBranchBaseLocationRequest => ({
  companyId,
  baseCode: '',
  baseName: '',
  operationalZone: 'CENTRO',
  streetAddress: '',
  city: '',
  state: '',
  country: 'MEXICO',
  postalCode: '',
  contactPhone: '',
  coordinatorName: '',
  displayOrder: 1,
});
