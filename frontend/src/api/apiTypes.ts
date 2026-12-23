// Vortex ERP - Unified API DTOs and Interfaces
// Clean Code & SOLID modularity (< 400 lines)

export interface AreaTrabajo {
  id: number;
  nombre: string;
  descripcion?: string;
  orden: number;
  estatus: string;
  esParaVentas: boolean;
  idEmpresa: number;
}

export interface ApiResponse<T> {
  isSuccess: boolean;
  isFailure: boolean;
  value?: T;
  error?: string;
  errorCode?: string;
}

export interface ScreenViewDto {
  id: number;
  companyId: number;
  screenKey: string;
  viewName: string;
  layoutJson: string;
  isDefault: boolean;
}

export interface SaveScreenViewPayload {
  companyId: number;
  screenKey: string;
  viewName: string;
  layoutJson: string;
  isDefault?: boolean;
}

export interface MenuNodeDto {
  id: number;
  code: string;
  parentId?: number;
  title: string;
  titleEn: string;
  titleEs: string;
  icon: string;
  canonicalScreenKey?: string;
  routePath?: string;
  displayOrder: number;
  domain: string;
  children: MenuNodeDto[];
}

export interface UserAccessibleCompanyDto {
  companyId: number;
  businessName: string;
  tradeName: string;
  companyCode: string;
  isCurrent: boolean;
}

export interface CurrentUserContextDto {
  userId: number;
  username: string;
  fullName: string;
  email: string;
  currentCompanyId: number;
  currentCompanyName: string;
  isSuperAdmin: boolean;
  roles: string[];
  accessibleCompanies: UserAccessibleCompanyDto[];
}

export interface LoginRequestDto {
  username: string;
  password: string;
  companyId?: number;
}

export interface RefreshTokenRequestDto {
  refreshToken: string;
}

export interface UserInfoResponseDto {
  id: number;
  username: string;
  email: string;
  fullName: string;
  activeCompanyId: number;
  isSuperAdmin: boolean;
  isPlatformOwner?: boolean;
  roles: string[];
}

export interface AuthTokenResponseDto {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  tokenType: string;
  refreshStrategy?: 'body' | 'cookie' | 'dual' | string;
  user: UserInfoResponseDto;
}

export interface CompanyDto {
  id: number;
  name: string;
  taxId?: string;
  isDemo?: boolean;
  environmentType?: string;
}

export interface PermissionMatrixDto {
  canView: boolean;
  canCreate: boolean;
  canUpdate: boolean;
  canDelete: boolean;
  canExport: boolean;
  canExecute: boolean;
  isSuperAdmin?: boolean;
}

export interface CurrentAuthContextDto {
  user: UserInfoResponseDto;
  activeCompany: CompanyDto;
  availableCompanies: CompanyDto[];
  roles: string[];
  permissions: Record<string, PermissionMatrixDto>;
}
