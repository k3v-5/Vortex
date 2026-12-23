// Vortex ERP - Modular Engine Types Part 170
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TripProofOfDeliveryDocumentDto {
  id: number;
  companyId: number;
  tripFolio: string;
  assignmentOrderId: number;
  waybillFolio: string;
  documentType: string;
  receivedByName: string;
  receivedDateUtc: string;
  fileStorageUri: string;
  fileSizeBytes: number;
  isSignedPod: boolean;
  hasStamp: boolean;
  validationStatus: string;
  auditedBy?: string;
  auditedAtUtc?: string;
  auditNotes?: string;
}

export interface SubmitTripProofOfDeliveryRequest {
  companyId: number;
  tripFolio: string;
  assignmentOrderId: number;
  waybillFolio: string;
  documentType: string;
  receivedByName: string;
  receivedDateUtc: string;
  fileStorageUri: string;
  fileSizeBytes: number;
  isSignedPod: boolean;
  hasStamp: boolean;
}

export interface AuditProofOfDeliveryRequest {
  id: number;
  companyId: number;
  validationStatus: string;
  auditedBy: string;
  auditNotes: string;
}

export interface TripTrackingFilterDto {
  companyId: number;
  tripFolio?: string;
  unitCode?: string;
  eventType?: string;
  fromDate?: string;
  toDate?: string;
}

export interface TrafficControlTowerFilterDto {
  companyId: number;
  status?: string;
  customerName?: string;
  onlyLate?: boolean;
  onlyAlerts?: boolean;
}

export interface OperationalAlertFilterDto {
  companyId: number;
  alertCategory?: string;
  alertSeverity?: string;
  onlyUnresolved?: boolean;
}

export interface CorporateSecurityKpiDto {
  totalActiveUsers: number;
  lockedOutAccountsCount: number;
  pendingPasswordRotationsCount: number;
  emailsSentTodayCount: number;
  totalRepositoryFilesCount: number;
  totalShareholdersCount: number;
  activeBranchesCount: number;
  storageUsedMb: number;
}

export interface UserSecurityCredentialDto {
  id: number;
  companyId: number;
  userId: number;
  username: string;
  lastPasswordChangedUtc: string;
  passwordExpiresAtUtc: string;
  failedLoginAttempts: number;
  isLockedOut: boolean;
  lockoutEndUtc?: string;
  mustChangePasswordOnLogin: boolean;
  isEmailConfirmed: boolean;
  status: string;
  createdAtUtc: string;
}

export interface ChangePasswordRequest {
  userId: number;
  currentPassword: string;
  newPassword: string;
  confirmPassword: string;
  companyId: number;
}

export interface AdminResetPasswordRequest {
  userId: number;
  temporaryPassword: string;
  requireChangeOnNextLogin: boolean;
  companyId: number;
}

export interface GenerateSingleUseTokenRequest {
  userId: number;
  tokenType: string;
  email: string;
  companyId: number;
}

export interface ValidateSingleUseTokenRequest {
  userId: number;
  token: string;
  tokenType: string;
  companyId: number;
}

export interface TokenValidationResultDto {
  isValid: boolean;
  message: string;
  userId?: number;
  username?: string;
  email?: string;
}

export interface ConfirmEmailRequest {
  userId: number;
  email: string;
  confirmationToken: string;
  companyId: number;
}

export interface UnlockAccountRequest {
  userId: number;
  companyId: number;
  reason: string;
}

export interface UserProfilePreferenceDto {
  id: number;
  companyId: number;
  userId: number;
  username: string;
  fullName: string;
  email: string;
  phoneNumber: string;
  mobileNumber: string;
  extension: string;
  baseLocation: string;
  jobTitle: string;
  avatarUrl: string;
  themePalette: string;
  statusColorPreset: string;
  timeZoneId: string;
  preferredLanguage: string;
  notifyEmail: boolean;
  notifySms: boolean;
  minPurchaseApprovalLimit: number;
  maxPurchaseApprovalLimit: number;
  canModifyProfiles: boolean;
  canModifyOrderAmounts: boolean;
  workshopWarehouseAccess: boolean;
  observations: string;
  status: string;
  createdAtUtc: string;
}

export interface UpdateUserProfilePreferenceRequest {
  userId: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  mobileNumber: string;
  extension: string;
  baseLocation: string;
  jobTitle: string;
  avatarUrl: string;
  themePalette: string;
  statusColorPreset: string;
  timeZoneId: string;
  preferredLanguage: string;
  notifyEmail: boolean;
  notifySms: boolean;
  minPurchaseApprovalLimit: number;
  maxPurchaseApprovalLimit: number;
  observations: string;
  companyId: number;
}

export interface SystemEmailNotificationMessageDto {
  id: number;
  companyId: number;
  messageTrackingId: string;
  senderEmail: string;
  recipientEmails: string;
  ccEmails: string;
  bccEmails: string;
  subject: string;
  bodyHtml: string;
  hasAttachments: boolean;
  attachmentFileNames: string;
  deliveryStatus: string;
  sentAtUtc?: string;
  smtpResponseCode: string;
  errorMessage: string;
  sourceScreen: string;
  createdAtUtc: string;
}

export interface SendEmailNotificationRequest {
  companyId: number;
  senderEmail: string;
  recipientEmails: string;
  ccEmails?: string;
  bccEmails?: string;
  subject: string;
  bodyHtml: string;
  hasAttachments: boolean;
  attachmentFileNames?: string;
  sourceScreen?: string;
}

export interface EmailNotificationFilterRequest {
  companyId: number;
  searchText?: string;
  deliveryStatus?: string;
  startDateUtc?: string;
  endDateUtc?: string;
}
