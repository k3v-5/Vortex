export interface SystemUserSummaryDto {
  id: number;
  username: string;
  email: string;
  fullName: string;
  defaultCompanyId: number;
  defaultCompanyName: string;
  isSuperAdmin: boolean;
  isActive: boolean;
  isLockedOut: boolean;
  lastLoginAtUtc?: string | null;
  assignedRoles: string[];
  assignedCompanyIds: number[];
}

export interface UserCompanyAccessItemDto {
  id: number;
  userId: number;
  companyId: number;
  companyName: string;
  companyTaxId: string;
  isActive: boolean;
}

export interface UserRoleAssignmentDto {
  id: number;
  userId: number;
  roleId: number;
  roleCode: string;
  roleName: string;
  companyId?: number | null;
  companyName?: string | null;
}

export interface SystemUserDetailDto {
  id: number;
  username: string;
  email: string;
  fullName: string;
  defaultCompanyId: number;
  defaultCompanyName: string;
  isSuperAdmin: boolean;
  isActive: boolean;
  isLockedOut: boolean;
  lockoutEndUtc?: string | null;
  lastLoginAtUtc?: string | null;
  createdAtUtc: string;
  companyAccesses: UserCompanyAccessItemDto[];
  roleAssignments: UserRoleAssignmentDto[];
}

export interface UserRoleAssignmentInputDto {
  roleId: number;
  companyId?: number | null;
}

export interface CreateSystemUserCommand {
  username: string;
  email: string;
  fullName: string;
  password: string;
  defaultCompanyId: number;
  isSuperAdmin?: boolean;
  companyIds?: number[];
  roles?: UserRoleAssignmentInputDto[];
}

export interface UpdateSystemUserCommand {
  email: string;
  fullName: string;
  defaultCompanyId: number;
  isSuperAdmin: boolean;
  isActive: boolean;
}

export interface AdminResetUserPasswordCommand {
  newPassword: string;
}

export interface AssignUserCompaniesCommand {
  companyIds: number[];
}

export interface AssignUserRolesCommand {
  roles: UserRoleAssignmentInputDto[];
}

export interface SecurityRoleDto {
  id: number;
  code: string;
  nameEn: string;
  nameEs: string;
  description?: string | null;
  isActive: boolean;
  permissionsCount: number;
  assignedUsersCount: number;
}

export interface CreateSecurityRoleCommand {
  code: string;
  nameEn: string;
  nameEs: string;
  description?: string;
}

export interface RolePermissionDto {
  id: number;
  roleId: number;
  menuNodeId: number;
  menuNodeCode: string;
  menuNodeTitle: string;
  domain: string;
  canonicalScreenKey?: string | null;
  companyId?: number | null;
  canView: boolean;
  canCreate: boolean;
  canUpdate: boolean;
  canDelete: boolean;
  canExport: boolean;
  canExecute: boolean;
}

export interface RolePermissionUpdateItemDto {
  menuNodeId: number;
  companyId?: number | null;
  canView: boolean;
  canCreate: boolean;
  canUpdate: boolean;
  canDelete: boolean;
  canExport: boolean;
  canExecute: boolean;
}

export interface UpdateRolePermissionsCommand {
  permissions: RolePermissionUpdateItemDto[];
}

export interface NavigationNodeHierarchyDto {
  id: number;
  code: string;
  parentId?: number | null;
  titleEn: string;
  titleEs: string;
  icon: string;
  canonicalScreenKey?: string | null;
  routePath?: string | null;
  displayOrder: number;
  domain: string;
  isActive: boolean;
}
