// Vortex ERP - RBAC & Multitenant Identity Administration API Client
import { request } from '../baseClient';
import type {
  SystemUserSummaryDto,
  SystemUserDetailDto,
  UserCompanyAccessItemDto,
  UserRoleAssignmentDto,
  CreateSystemUserCommand,
  UpdateSystemUserCommand,
  AdminResetUserPasswordCommand,
  AssignUserCompaniesCommand,
  AssignUserRolesCommand,
  SecurityRoleDto,
  CreateSecurityRoleCommand,
  RolePermissionDto,
  UpdateRolePermissionsCommand,
  NavigationNodeHierarchyDto,
} from '../../types/rbac';

export const rbacDomain = {
  rbac: {
    getUsers: async (companyId?: number): Promise<SystemUserSummaryDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<SystemUserSummaryDto[]>(`/system-administration/users${q}`);
    },
    getUserById: async (id: number): Promise<SystemUserDetailDto> => {
      return request<SystemUserDetailDto>(`/system-administration/users/${id}`);
    },
    createUser: async (payload: CreateSystemUserCommand): Promise<SystemUserDetailDto> => {
      return request<SystemUserDetailDto>('/system-administration/users', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateUser: async (id: number, payload: UpdateSystemUserCommand): Promise<SystemUserDetailDto> => {
      return request<SystemUserDetailDto>(`/system-administration/users/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    deleteUser: async (id: number): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>(`/system-administration/users/${id}`, {
        method: 'DELETE',
      });
    },
    resetPassword: async (id: number, payload: AdminResetUserPasswordCommand): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>(`/system-administration/users/${id}/reset-password`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getUserCompanies: async (id: number): Promise<UserCompanyAccessItemDto[]> => {
      return request<UserCompanyAccessItemDto[]>(`/system-administration/users/${id}/companies`);
    },
    assignUserCompanies: async (id: number, payload: AssignUserCompaniesCommand): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>(`/system-administration/users/${id}/companies`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getUserRoles: async (id: number, companyId?: number): Promise<UserRoleAssignmentDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<UserRoleAssignmentDto[]>(`/system-administration/users/${id}/roles${q}`);
    },
    assignUserRoles: async (id: number, payload: AssignUserRolesCommand): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>(`/system-administration/users/${id}/roles`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getRoles: async (): Promise<SecurityRoleDto[]> => {
      return request<SecurityRoleDto[]>('/system-administration/roles');
    },
    createRole: async (payload: CreateSecurityRoleCommand): Promise<SecurityRoleDto> => {
      return request<SecurityRoleDto>('/system-administration/roles', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRolePermissions: async (roleId: number, companyId?: number): Promise<RolePermissionDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<RolePermissionDto[]>(`/system-administration/roles/${roleId}/permissions${q}`);
    },
    updateRolePermissions: async (roleId: number, payload: UpdateRolePermissionsCommand): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>(`/system-administration/roles/${roleId}/permissions`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getNavigationNodes: async (): Promise<NavigationNodeHierarchyDto[]> => {
      return request<NavigationNodeHierarchyDto[]>('/system-administration/navigation-nodes');
    },
  },
};
