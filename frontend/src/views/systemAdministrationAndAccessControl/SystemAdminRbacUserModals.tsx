import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexValidatedInput,
  VortexCheckbox,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type {
  SystemUserSummaryDto,
  SecurityRoleDto,
  CreateSystemUserCommand,
  UpdateSystemUserCommand,
} from '../../types/rbac';

interface SystemAdminRbacUserModalsProps {
  isCreateModalOpen: boolean;
  setIsCreateModalOpen: (open: boolean) => void;
  createForm: CreateSystemUserCommand;
  setCreateForm: React.Dispatch<React.SetStateAction<CreateSystemUserCommand>>;
  handleCreateUser: (e: React.FormEvent) => Promise<void>;

  isEditModalOpen: boolean;
  setIsEditModalOpen: (open: boolean) => void;
  editForm: UpdateSystemUserCommand;
  setEditForm: React.Dispatch<React.SetStateAction<UpdateSystemUserCommand>>;
  handleUpdateUser: (e: React.FormEvent) => Promise<void>;

  isCompaniesModalOpen: boolean;
  setIsCompaniesModalOpen: (open: boolean) => void;
  selectedCompanyIds: number[];
  setSelectedCompanyIds: React.Dispatch<React.SetStateAction<number[]>>;
  handleSaveCompanies: () => Promise<void>;

  isRolesModalOpen: boolean;
  setIsRolesModalOpen: (open: boolean) => void;
  roles: SecurityRoleDto[];
  selectedRoleIds: number[];
  setSelectedRoleIds: React.Dispatch<React.SetStateAction<number[]>>;
  handleSaveRoles: () => Promise<void>;

  isPasswordModalOpen: boolean;
  setIsPasswordModalOpen: (open: boolean) => void;
  newPassword: string;
  setNewPassword: (pwd: string) => void;
  handleResetPassword: (e: React.FormEvent) => Promise<void>;

  selectedUser: SystemUserSummaryDto | null;
  availableCompanies: Array<{ id: number; name: string; taxId?: string }>;
}

export const SystemAdminRbacUserModals: React.FC<SystemAdminRbacUserModalsProps> = ({
  isCreateModalOpen,
  setIsCreateModalOpen,
  createForm,
  setCreateForm,
  handleCreateUser,
  isEditModalOpen,
  setIsEditModalOpen,
  editForm,
  setEditForm,
  handleUpdateUser,
  isCompaniesModalOpen,
  setIsCompaniesModalOpen,
  selectedCompanyIds,
  setSelectedCompanyIds,
  handleSaveCompanies,
  isRolesModalOpen,
  setIsRolesModalOpen,
  roles,
  selectedRoleIds,
  setSelectedRoleIds,
  handleSaveRoles,
  isPasswordModalOpen,
  setIsPasswordModalOpen,
  newPassword,
  setNewPassword,
  handleResetPassword,
  selectedUser,
  availableCompanies,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Modal: Crear Usuario */}
      <VortexModal
        isOpen={isCreateModalOpen}
        onClose={() => setIsCreateModalOpen(false)}
        title="Registrar Nuevo Usuario"
      >
        <form onSubmit={handleCreateUser} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Nombre de Usuario (Login)"
              value={createForm.username}
              onChange={(val) => setCreateForm((prev) => ({ ...prev, username: val }))}
              placeholder="j.perez"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Contraseña Inicial"
              value={createForm.password}
              onChange={(val) => setCreateForm((prev) => ({ ...prev, password: val }))}
              placeholder="••••••••"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label={t('Nombre Completo')}
              value={createForm.fullName}
              onChange={(val) => setCreateForm((prev) => ({ ...prev, fullName: val }))}
              placeholder="Juan Pérez"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Correo Electrónico')}
              value={createForm.email}
              onChange={(val) => setCreateForm((prev) => ({ ...prev, email: val }))}
              placeholder="juan.perez@vortex.local"
              ruleType="REQUIRED"
            />
          </div>
          <div>
            <label className="block text-xs font-medium mb-1">Empresa Predeterminada</label>
            <VortexSelect
              size="sm"
              className="w-full"
              value={String(createForm.defaultCompanyId)}
              onChange={(val) => setCreateForm((prev) => ({ ...prev, defaultCompanyId: Number(val) }))}
            >
              {(availableCompanies || []).map((c) => (
                <option key={c.id} value={String(c.id)}>
                  {c.id} - {c.name}
                </option>
              ))}
            </VortexSelect>
          </div>
          <VortexCheckbox
            checked={Boolean(createForm.isSuperAdmin)}
            onChange={(checked) => setCreateForm((prev) => ({ ...prev, isSuperAdmin: checked }))}
            label="Super Administrador (Acceso Total Irrestricto)"
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsCreateModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Usuario
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Editar Usuario */}
      <VortexModal
        isOpen={isEditModalOpen}
        onClose={() => setIsEditModalOpen(false)}
        title={`Editar Usuario: ${selectedUser?.username}`}
      >
        <form onSubmit={handleUpdateUser} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexValidatedInput
              label={t('Nombre Completo')}
              value={editForm.fullName}
              onChange={(val) => setEditForm((prev) => ({ ...prev, fullName: val }))}
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Correo Electrónico')}
              value={editForm.email}
              onChange={(val) => setEditForm((prev) => ({ ...prev, email: val }))}
              ruleType="REQUIRED"
            />
          </div>
          <div>
            <label className="block text-xs font-medium mb-1">Empresa Predeterminada</label>
            <VortexSelect
              size="sm"
              className="w-full"
              value={String(editForm.defaultCompanyId)}
              onChange={(val) => setEditForm((prev) => ({ ...prev, defaultCompanyId: Number(val) }))}
            >
              {(availableCompanies || []).map((c) => (
                <option key={c.id} value={String(c.id)}>
                  {c.id} - {c.name}
                </option>
              ))}
            </VortexSelect>
          </div>
          <div className="space-y-2">
            <VortexCheckbox
              checked={editForm.isSuperAdmin}
              onChange={(checked) => setEditForm((prev) => ({ ...prev, isSuperAdmin: checked }))}
              label="Super Administrador"
            />
            <VortexCheckbox
              checked={editForm.isActive}
              onChange={(checked) => setEditForm((prev) => ({ ...prev, isActive: checked }))}
              label="Cuenta Activa"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsEditModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Asignar Empresas */}
      <VortexModal
        isOpen={isCompaniesModalOpen}
        onClose={() => setIsCompaniesModalOpen(false)}
        title={`Empresas Autorizadas: ${selectedUser?.username}`}
      >
        <div className="space-y-4">
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Seleccione las empresas a las que este usuario tendrá acceso multi-tenant:
          </p>
          <div className="space-y-2 max-h-60 overflow-y-auto">
            {(availableCompanies || []).map((c) => (
              <div
                key={c.id}
                className="p-2 rounded border border-[var(--vtx-borderDefault)] flex items-center justify-between"
              >
                <span className="text-sm font-medium">
                  {c.id} - {c.name} {c.taxId ? `(${c.taxId})` : ''}
                </span>
                <VortexCheckbox
                  checked={selectedCompanyIds.includes(c.id)}
                  onChange={(checked) => {
                    if (checked) setSelectedCompanyIds((prev) => [...prev, c.id]);
                    else setSelectedCompanyIds((prev) => prev.filter((id) => id !== c.id));
                  }}
                />
              </div>
            ))}
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsCompaniesModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleSaveCompanies}>
              Guardar Empresas
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      {/* Modal: Asignar Roles */}
      <VortexModal
        isOpen={isRolesModalOpen}
        onClose={() => setIsRolesModalOpen(false)}
        title={`Roles Asignados: ${selectedUser?.username}`}
      >
        <div className="space-y-4">
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Seleccione los roles del sistema que corresponden a las responsabilidades de este usuario:
          </p>
          <div className="space-y-2 max-h-60 overflow-y-auto">
            {roles.map((r) => (
              <div
                key={r.id}
                className="p-2 rounded border border-[var(--vtx-borderDefault)] flex items-center justify-between"
              >
                <div>
                  <div className="text-sm font-semibold text-[var(--vtx-semanticCryoText)]">{r.code}</div>
                  <div className="text-xs text-[var(--vtx-textMuted)]">{r.nameEs} - {r.description}</div>
                </div>
                <VortexCheckbox
                  checked={selectedRoleIds.includes(r.id)}
                  onChange={(checked) => {
                    if (checked) setSelectedRoleIds((prev) => [...prev, r.id]);
                    else setSelectedRoleIds((prev) => prev.filter((id) => id !== r.id));
                  }}
                />
              </div>
            ))}
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsRolesModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleSaveRoles}>
              Guardar Roles
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      {/* Modal: Restablecer Contraseña */}
      <VortexModal
        isOpen={isPasswordModalOpen}
        onClose={() => setIsPasswordModalOpen(false)}
        title={`Restablecer Contraseña: ${selectedUser?.username}`}
      >
        <form onSubmit={handleResetPassword} className="space-y-4">
          <VortexValidatedInput
            label="Nueva Contraseña"
            value={newPassword}
            onChange={(val) => setNewPassword(val)}
            placeholder={t('Mínimo 6 caracteres')}
            ruleType="REQUIRED"
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsPasswordModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Actualizar Contraseña
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
