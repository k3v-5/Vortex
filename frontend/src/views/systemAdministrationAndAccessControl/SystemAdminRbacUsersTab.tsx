import React, { useState, useEffect, useCallback } from 'react';
import { UserPlus, Shield, Building, Key, Edit2, Trash2, RefreshCw } from 'lucide-react';
import {
  VortexButton,
  VortexIconButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexDataTable,
  VortexErrorState,
  vortexConfirm,
 useVortexI18n, } from '../../components/vortex';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  SystemUserSummaryDto,
  SecurityRoleDto,
  UserRoleAssignmentDto,
  CreateSystemUserCommand,
  UpdateSystemUserCommand,
} from '../../types/rbac';
import { SystemAdminRbacUserModals } from './SystemAdminRbacUserModals';

interface SystemAdminRbacUsersTabProps {
  selectedCompanyId: number;
  isDark: boolean;
}

export const SystemAdminRbacUsersTab: React.FC<SystemAdminRbacUsersTabProps> = ({
  selectedCompanyId,
  isDark,
}) => {
  const { t } = useVortexI18n();
  const { availableCompanies } = useAuth();
  const [users, setUsers] = useState<SystemUserSummaryDto[]>([]);
  const [roles, setRoles] = useState<SecurityRoleDto[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // Modals state
  const [isCreateModalOpen, setIsCreateModalOpen] = useState(false);
  const [isEditModalOpen, setIsEditModalOpen] = useState(false);
  const [isCompaniesModalOpen, setIsCompaniesModalOpen] = useState(false);
  const [isRolesModalOpen, setIsRolesModalOpen] = useState(false);
  const [isPasswordModalOpen, setIsPasswordModalOpen] = useState(false);

  const [selectedUser, setSelectedUser] = useState<SystemUserSummaryDto | null>(null);

  // Forms
  const [createForm, setCreateForm] = useState<CreateSystemUserCommand>({
    username: '',
    email: '',
    fullName: '',
    password: '',
    defaultCompanyId: selectedCompanyId || 1,
    isSuperAdmin: false,
    companyIds: [selectedCompanyId || 1],
  });

  const [editForm, setEditForm] = useState<UpdateSystemUserCommand>({
    email: '',
    fullName: '',
    defaultCompanyId: 1,
    isSuperAdmin: false,
    isActive: true,
  });

  const [selectedCompanyIds, setSelectedCompanyIds] = useState<number[]>([]);
  const [selectedRoleIds, setSelectedRoleIds] = useState<number[]>([]);
  const [newPassword, setNewPassword] = useState('');

  const loadUsersAndRoles = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const [usersRes, rolesRes] = await Promise.all([
        api.rbac.getUsers(selectedCompanyId),
        api.rbac.getRoles(),
      ]);
      setUsers(usersRes);
      setRoles(rolesRes);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar usuarios y roles RBAC');
    } finally {
      setIsLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    loadUsersAndRoles();
  }, [loadUsersAndRoles]);

  const handleCreateUser = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.rbac.createUser(createForm);
      setIsCreateModalOpen(false);
      setCreateForm({
        username: '',
        email: '',
        fullName: '',
        password: '',
        defaultCompanyId: selectedCompanyId || 1,
        isSuperAdmin: false,
        companyIds: [selectedCompanyId || 1],
      });
      await loadUsersAndRoles();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al crear usuario');
    }
  };

  const handleUpdateUser = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedUser) return;
    try {
      await api.rbac.updateUser(selectedUser.id, editForm);
      setIsEditModalOpen(false);
      await loadUsersAndRoles();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al actualizar usuario');
    }
  };

  const handleSaveCompanies = async () => {
    if (!selectedUser) return;
    try {
      await api.rbac.assignUserCompanies(selectedUser.id, { companyIds: selectedCompanyIds });
      setIsCompaniesModalOpen(false);
      await loadUsersAndRoles();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al asignar empresas');
    }
  };

  const handleSaveRoles = async () => {
    if (!selectedUser) return;
    try {
      await api.rbac.assignUserRoles(selectedUser.id, {
        roles: selectedRoleIds.map((rId) => ({ roleId: rId, companyId: null })),
      });
      setIsRolesModalOpen(false);
      await loadUsersAndRoles();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al asignar roles');
    }
  };

  const handleResetPassword = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedUser) return;
    try {
      await api.rbac.resetPassword(selectedUser.id, { newPassword });
      setIsPasswordModalOpen(false);
      setNewPassword('');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al restablecer contraseña');
    }
  };

  const handleDeleteUser = async (user: SystemUserSummaryDto) => {
    if (!(await vortexConfirm(`¿Está seguro de eliminar al usuario '${user.username}'?`, { tone: 'danger' }))) return;
    try {
      await api.rbac.deleteUser(user.id);
      await loadUsersAndRoles();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al eliminar usuario');
    }
  };

  return (
    <div className="space-y-6">
      {error && <VortexErrorState title={t('Error en Usuarios RBAC')} message={error} onRetry={loadUsersAndRoles} />}

      <div className="flex justify-between items-center">
        <div>
          <h2 className="text-lg font-semibold">Padrón Corporativo de Usuarios & Acceso Multiempresa</h2>
          <p className={`text-xs ${isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textMuted)]'}`}>
            Gestión centralizada de identidades, membresías por empresa y asignaciones globales de roles.
          </p>
        </div>
        <div className="flex gap-2">
          <VortexButton variant="secondary" size="sm" icon={RefreshCw} onClick={loadUsersAndRoles}>
            
            {t('Actualizar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" icon={UserPlus} onClick={() => setIsCreateModalOpen(true)}>
            Nuevo Usuario
          </VortexButton>
        </div>
      </div>

      <VortexBlockShell title="Usuarios del Sistema" code="RBAC-USERS">
        <VortexDataTable>
          <thead className={`border-b ${isDark ? 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]' : 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]'}`}>
            <tr>
              <th className="py-2 px-3">{t('Usuario')}</th>
              <th className="py-2 px-3">{t('Nombre Completo')}</th>
              <th className="py-2 px-3">Correo</th>
              <th className="py-2 px-3">Empresa Default</th>
              <th className="py-2 px-3">Roles Asignados</th>
              <th className="py-2 px-3">Empresas</th>
              <th className="py-2 px-3">{t('Estado')}</th>
              <th className="py-2 px-3 text-right">{t('Acciones')}</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-[var(--vtx-borderDefault)]">
            {users.map((u) => (
              <tr key={u.id} className="hover:bg-[var(--vtx-bgElevated)] hover:bg-[var(--vtx-bgSubtle)]">
                <td className="py-2 px-3 font-mono font-bold text-[var(--vtx-semanticCryoText)]">{u.username}</td>
                <td className="py-2 px-3 font-medium">{u.fullName}</td>
                <td className="py-2 px-3 text-xs text-[var(--vtx-textMuted)]">{u.email}</td>
                <td className="py-2 px-3 text-xs">{u.defaultCompanyName}</td>
                <td className="py-2 px-3">
                  <div className="flex flex-wrap gap-1">
                    {u.assignedRoles.map((r) => (
                      <span key={r} className="px-1.5 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
                        {r}
                      </span>
                    ))}
                  </div>
                </td>
                <td className="py-2 px-3 font-semibold text-center">{u.assignedCompanyIds.length}</td>
                <td className="py-2 px-3">
                  {u.isSuperAdmin ? (
                    <VortexStatusBadge status="OK" labelOverride="SUPERADMIN" />
                  ) : u.isLockedOut ? (
                    <VortexStatusBadge status="CRITICAL" labelOverride="BLOQUEADO" />
                  ) : (
                    <VortexStatusBadge status={u.isActive ? 'ACTIVO' : 'INACTIVO'} labelOverride={u.isActive ? 'ACTIVO' : 'INACTIVO'} />
                  )}
                </td>
                <td className="py-2 px-3 text-right">
                  <div className="flex justify-end gap-1">
                    <VortexIconButton
                      icon={Building}
                      size="xs"
                      variant="ghost"
                      ariaLabel="Asignar Empresas"
                      title={t('Asignar Empresas')}
                      onClick={() => {
                        setSelectedUser(u);
                        setSelectedCompanyIds(u.assignedCompanyIds);
                        setIsCompaniesModalOpen(true);
                      }}
                    />
                    <VortexIconButton
                      icon={Shield}
                      size="xs"
                      variant="ghost"
                      ariaLabel="Asignar Roles"
                      title={t('Asignar Roles')}
                      onClick={async () => {
                        setSelectedUser(u);
                        const assigned = await api.rbac.getUserRoles(u.id);
                        setSelectedRoleIds(assigned.map((a: UserRoleAssignmentDto) => a.roleId));
                        setIsRolesModalOpen(true);
                      }}
                    />
                    <VortexIconButton
                      icon={Edit2}
                      size="xs"
                      variant="ghost"
                      ariaLabel="Editar Usuario"
                      title={t('Editar Usuario')}
                      onClick={() => {
                        setSelectedUser(u);
                        setEditForm({
                          email: u.email,
                          fullName: u.fullName,
                          defaultCompanyId: u.defaultCompanyId,
                          isSuperAdmin: u.isSuperAdmin,
                          isActive: u.isActive,
                        });
                        setIsEditModalOpen(true);
                      }}
                    />
                    <VortexIconButton
                      icon={Key}
                      size="xs"
                      variant="ghost"
                      ariaLabel="Cambiar Contraseña"
                      title={t('Cambiar Contraseña')}
                      onClick={() => {
                        setSelectedUser(u);
                        setNewPassword('');
                        setIsPasswordModalOpen(true);
                      }}
                    />
                    <VortexIconButton
                      icon={Trash2}
                      size="xs"
                      variant="danger"
                      ariaLabel="Eliminar Usuario"
                      title={t('Eliminar Usuario')}
                      onClick={() => handleDeleteUser(u)}
                    />
                  </div>
                </td>
              </tr>
            ))}
            {users.length === 0 && !isLoading && (
              <tr>
                <td colSpan={8} className="text-center py-6 text-[var(--vtx-textMuted)]">
                  No se encontraron usuarios registrados.
                </td>
              </tr>
            )}
          </tbody>
        </VortexDataTable>
      </VortexBlockShell>

      <SystemAdminRbacUserModals
        isCreateModalOpen={isCreateModalOpen}
        setIsCreateModalOpen={setIsCreateModalOpen}
        createForm={createForm}
        setCreateForm={setCreateForm}
        handleCreateUser={handleCreateUser}
        isEditModalOpen={isEditModalOpen}
        setIsEditModalOpen={setIsEditModalOpen}
        editForm={editForm}
        setEditForm={setEditForm}
        handleUpdateUser={handleUpdateUser}
        isCompaniesModalOpen={isCompaniesModalOpen}
        setIsCompaniesModalOpen={setIsCompaniesModalOpen}
        selectedCompanyIds={selectedCompanyIds}
        setSelectedCompanyIds={setSelectedCompanyIds}
        handleSaveCompanies={handleSaveCompanies}
        isRolesModalOpen={isRolesModalOpen}
        setIsRolesModalOpen={setIsRolesModalOpen}
        roles={roles}
        selectedRoleIds={selectedRoleIds}
        setSelectedRoleIds={setSelectedRoleIds}
        handleSaveRoles={handleSaveRoles}
        isPasswordModalOpen={isPasswordModalOpen}
        setIsPasswordModalOpen={setIsPasswordModalOpen}
        newPassword={newPassword}
        setNewPassword={setNewPassword}
        handleResetPassword={handleResetPassword}
        selectedUser={selectedUser}
        availableCompanies={availableCompanies}
      />
    </div>
  );
};
