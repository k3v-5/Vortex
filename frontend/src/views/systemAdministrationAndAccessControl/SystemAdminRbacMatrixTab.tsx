import React, { useState, useEffect, useCallback } from 'react';
import { Plus, Save, RefreshCw, Search, CheckSquare, Square } from 'lucide-react';
import {
  VortexButton,
  VortexIconButton,
  VortexInput,
  VortexCheckbox,
  VortexBlockShell,
  VortexDataTable,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  SecurityRoleDto,
  RolePermissionDto,
  CreateSecurityRoleCommand,
  RolePermissionUpdateItemDto,
} from '../../types/rbac';
import { SystemAdminRbacCreateRoleModal } from './SystemAdminRbacCreateRoleModal';

interface SystemAdminRbacMatrixTabProps {
  selectedCompanyId: number;
  isDark: boolean;
}

export const SystemAdminRbacMatrixTab: React.FC<SystemAdminRbacMatrixTabProps> = ({
  selectedCompanyId,
  isDark,
}) => {
  const { t } = useVortexI18n();
  const { availableCompanies } = useAuth();
  const [roles, setRoles] = useState<SecurityRoleDto[]>([]);
  const [selectedRoleId, setSelectedRoleId] = useState<number | null>(null);
  const [matrixCompanyId, setMatrixCompanyId] = useState<number | null>(selectedCompanyId || null);
  const [permissions, setPermissions] = useState<RolePermissionDto[]>([]);
  const [filterText, setFilterText] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [isSaving, setIsSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  // New Role Modal
  const [isCreateRoleModalOpen, setIsCreateRoleModalOpen] = useState(false);
  const [createRoleForm, setCreateRoleForm] = useState<CreateSecurityRoleCommand>({
    code: '',
    nameEs: '',
    nameEn: '',
    description: '',
  });

  const loadRoles = useCallback(async () => {
    try {
      const data = await api.rbac.getRoles();
      setRoles(data);
      if (data.length > 0 && !selectedRoleId) {
        setSelectedRoleId(data[0].id);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar roles');
    }
  }, [selectedRoleId]);

  const loadPermissions = useCallback(async (roleId: number, compId?: number | null) => {
    setIsLoading(true);
    setError(null);
    try {
      const data = await api.rbac.getRolePermissions(roleId, compId ?? undefined);
      setPermissions(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar permisos del rol');
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    loadRoles();
  }, [loadRoles]);

  useEffect(() => {
    if (selectedRoleId) {
      loadPermissions(selectedRoleId, matrixCompanyId);
    }
  }, [selectedRoleId, matrixCompanyId, loadPermissions]);

  const handleCellChange = (menuNodeId: number, field: keyof RolePermissionDto, value: boolean) => {
    setPermissions((prev) =>
      prev.map((p) => (p.menuNodeId === menuNodeId ? { ...p, [field]: value } : p))
    );
  };

  const handleToggleRow = (menuNodeId: number, selectAll: boolean) => {
    setPermissions((prev) =>
      prev.map((p) =>
        p.menuNodeId === menuNodeId
          ? {
              ...p,
              canView: selectAll,
              canCreate: selectAll,
              canUpdate: selectAll,
              canDelete: selectAll,
              canExport: selectAll,
              canExecute: selectAll,
            }
          : p
      )
    );
  };

  const handleToggleColumn = (field: keyof RolePermissionDto, selectAll: boolean) => {
    setPermissions((prev) =>
      prev.map((p) => ({
        ...p,
        [field]: selectAll,
      }))
    );
  };

  const handleSavePermissions = async () => {
    if (!selectedRoleId) return;
    setIsSaving(true);
    setError(null);
    setSuccessMessage(null);
    try {
      const payload: RolePermissionUpdateItemDto[] = permissions.map((p) => ({
        menuNodeId: p.menuNodeId,
        companyId: matrixCompanyId,
        canView: p.canView,
        canCreate: p.canCreate,
        canUpdate: p.canUpdate,
        canDelete: p.canDelete,
        canExport: p.canExport,
        canExecute: p.canExecute,
      }));

      await api.rbac.updateRolePermissions(selectedRoleId, { permissions: payload });
      setSuccessMessage('Matriz de permisos actualizada correctamente.');
      setTimeout(() => setSuccessMessage(null), 4000);
      await loadRoles();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al guardar matriz de permisos');
    } finally {
      setIsSaving(false);
    }
  };

  const handleCreateRole = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.rbac.createRole(createRoleForm);
      setIsCreateRoleModalOpen(false);
      setCreateRoleForm({ code: '', nameEs: '', nameEn: '', description: '' });
      await loadRoles();
      setSelectedRoleId(created.id);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al crear rol');
    }
  };

  const filteredPermissions = permissions.filter((p) => {
    if (!filterText) return true;
    const lower = filterText.toLowerCase();
    return (
      p.menuNodeCode.toLowerCase().includes(lower) ||
      p.menuNodeTitle.toLowerCase().includes(lower) ||
      p.domain.toLowerCase().includes(lower) ||
      (p.canonicalScreenKey && p.canonicalScreenKey.toLowerCase().includes(lower))
    );
  });

  return (
    <div className="space-y-6">
      {error && <VortexErrorState title={t('Error en Matriz RBAC')} message={error} onRetry={() => selectedRoleId && loadPermissions(selectedRoleId, matrixCompanyId)} />}

      {successMessage && (
        <div className="p-3 text-xs font-semibold rounded border border-[var(--vtx-semanticOkBorder)] bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          {successMessage}
        </div>
      )}

      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-lg font-semibold">Matriz Canónica de Permisos por Rol (RBAC)</h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Asignación granular de los 6 verbos operativos (Ver, Crear, Editar, Eliminar, Exportar, Ejecutar) por pantalla y empresa.
          </p>
        </div>
        <div className="flex gap-2">
          <VortexButton variant="secondary" size="sm" icon={RefreshCw} onClick={() => selectedRoleId && loadPermissions(selectedRoleId, matrixCompanyId)}>
            
            {t('Refrescar')}
          </VortexButton>
          <VortexButton variant="secondary" size="sm" icon={Plus} onClick={() => setIsCreateRoleModalOpen(true)}>
            Nuevo Rol
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            icon={Save}
            onClick={handleSavePermissions}
            loading={isSaving} disabled={isSaving || !selectedRoleId}
          >
            {isSaving ? 'Guardando...' : 'Guardar Matriz'}
          </VortexButton>
        </div>
      </div>

      <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
        <div>
          <label className="block text-xs font-medium mb-1">Rol de Seguridad a Configurar</label>
          <VortexSelect
            size="sm"
            className="w-full"
            value={String(selectedRoleId || '')}
            onChange={(val) => setSelectedRoleId(Number(val))}
          >
            {roles.map((r) => (
              <option key={r.id} value={String(r.id)}>
                {r.code} — {r.nameEs} ({r.permissionsCount} permisos)
              </option>
            ))}
          </VortexSelect>
        </div>

        <div>
          <label className="block text-xs font-medium mb-1">Alcance Multiempresa</label>
          <VortexSelect
            size="sm"
            className="w-full"
            value={matrixCompanyId ? String(matrixCompanyId) : 'ALL'}
            onChange={(val) => setMatrixCompanyId(val === 'ALL' ? null : Number(val))}
          >
            <option value="ALL">Global / Todas las Empresas</option>
            {(availableCompanies || []).map((c) => (
              <option key={c.id} value={String(c.id)}>
                {c.id} - {c.name}
              </option>
            ))}
          </VortexSelect>
        </div>

        <div>
          <label className="block text-xs font-medium mb-1">Buscar Pantalla o Dominio</label>
          <VortexInput
            leadingIcon={Search}
            size="sm"
            placeholder={t('Filtrar por código, título o dominio...')}
            value={filterText}
            onChange={setFilterText}
          />
        </div>
      </div>

      <VortexBlockShell title={t('Matriz de Permisos Pantalla x Verbo')} code="RBAC-MATRIX">
        <VortexDataTable>
          <thead className={`border-b ${isDark ? 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]' : 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]'}`}>
            <tr>
              <th className="py-2 px-3 text-left">Dominio</th>
              <th className="py-2 px-3 text-left">Código / Pantalla</th>
              <th className="py-2 px-2 text-center w-16">
                <div className="flex flex-col items-center">
                  <span>Ver</span>
                  <div className="flex gap-1 mt-0.5">
                    <VortexIconButton icon={CheckSquare} size="xs" variant="ghost" ariaLabel="Marcar todos Ver" title={t('Marcar todos')} onClick={() => handleToggleColumn('canView', true)} />
                    <VortexIconButton icon={Square} size="xs" variant="ghost" ariaLabel="Desmarcar todos Ver" title={t('Desmarcar todos')} onClick={() => handleToggleColumn('canView', false)} />
                  </div>
                </div>
              </th>
              <th className="py-2 px-2 text-center w-16">
                <div className="flex flex-col items-center">
                  <span>{t('Crear')}</span>
                  <div className="flex gap-1 mt-0.5">
                    <VortexIconButton icon={CheckSquare} size="xs" variant="ghost" ariaLabel="Marcar todos Crear" title={t('Marcar todos')} onClick={() => handleToggleColumn('canCreate', true)} />
                    <VortexIconButton icon={Square} size="xs" variant="ghost" ariaLabel="Desmarcar todos Crear" title={t('Desmarcar todos')} onClick={() => handleToggleColumn('canCreate', false)} />
                  </div>
                </div>
              </th>
              <th className="py-2 px-2 text-center w-16">
                <div className="flex flex-col items-center">
                  <span>Modificar</span>
                  <div className="flex gap-1 mt-0.5">
                    <VortexIconButton icon={CheckSquare} size="xs" variant="ghost" ariaLabel="Marcar todos Modificar" title={t('Marcar todos')} onClick={() => handleToggleColumn('canUpdate', true)} />
                    <VortexIconButton icon={Square} size="xs" variant="ghost" ariaLabel="Desmarcar todos Modificar" title={t('Desmarcar todos')} onClick={() => handleToggleColumn('canUpdate', false)} />
                  </div>
                </div>
              </th>
              <th className="py-2 px-2 text-center w-16">
                <div className="flex flex-col items-center">
                  <span>{t('Eliminar')}</span>
                  <div className="flex gap-1 mt-0.5">
                    <VortexIconButton icon={CheckSquare} size="xs" variant="ghost" ariaLabel="Marcar todos Eliminar" title={t('Marcar todos')} onClick={() => handleToggleColumn('canDelete', true)} />
                    <VortexIconButton icon={Square} size="xs" variant="ghost" ariaLabel="Desmarcar todos Eliminar" title={t('Desmarcar todos')} onClick={() => handleToggleColumn('canDelete', false)} />
                  </div>
                </div>
              </th>
              <th className="py-2 px-2 text-center w-16">
                <div className="flex flex-col items-center">
                  <span>Exportar</span>
                  <div className="flex gap-1 mt-0.5">
                    <VortexIconButton icon={CheckSquare} size="xs" variant="ghost" ariaLabel="Marcar todos Exportar" title={t('Marcar todos')} onClick={() => handleToggleColumn('canExport', true)} />
                    <VortexIconButton icon={Square} size="xs" variant="ghost" ariaLabel="Desmarcar todos Exportar" title={t('Desmarcar todos')} onClick={() => handleToggleColumn('canExport', false)} />
                  </div>
                </div>
              </th>
              <th className="py-2 px-2 text-center w-16">
                <div className="flex flex-col items-center">
                  <span>Ejecutar</span>
                  <div className="flex gap-1 mt-0.5">
                    <VortexIconButton icon={CheckSquare} size="xs" variant="ghost" ariaLabel="Marcar todos Ejecutar" title={t('Marcar todos')} onClick={() => handleToggleColumn('canExecute', true)} />
                    <VortexIconButton icon={Square} size="xs" variant="ghost" ariaLabel="Desmarcar todos Ejecutar" title={t('Desmarcar todos')} onClick={() => handleToggleColumn('canExecute', false)} />
                  </div>
                </div>
              </th>
              <th className="py-2 px-2 text-center w-16">Fila</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-[var(--vtx-borderDefault)]">
            {filteredPermissions.map((p) => {
              const allChecked = p.canView && p.canCreate && p.canUpdate && p.canDelete && p.canExport && p.canExecute;
              return (
                <tr key={p.menuNodeId} className="hover:bg-[var(--vtx-bgElevated)]">
                  <td className="py-2 px-3 text-xs font-semibold text-[var(--vtx-textMuted)]">{p.domain}</td>
                  <td className="py-2 px-3">
                    <div className="font-semibold text-xs text-[var(--vtx-semanticCryoText)]">{p.menuNodeCode}</div>
                    <div className="text-xs font-medium">{p.menuNodeTitle}</div>
                  </td>
                  <td className="py-2 px-2 text-center">
                    <VortexCheckbox checked={p.canView} onChange={(val) => handleCellChange(p.menuNodeId, 'canView', val)} />
                  </td>
                  <td className="py-2 px-2 text-center">
                    <VortexCheckbox checked={p.canCreate} onChange={(val) => handleCellChange(p.menuNodeId, 'canCreate', val)} />
                  </td>
                  <td className="py-2 px-2 text-center">
                    <VortexCheckbox checked={p.canUpdate} onChange={(val) => handleCellChange(p.menuNodeId, 'canUpdate', val)} />
                  </td>
                  <td className="py-2 px-2 text-center">
                    <VortexCheckbox checked={p.canDelete} onChange={(val) => handleCellChange(p.menuNodeId, 'canDelete', val)} />
                  </td>
                  <td className="py-2 px-2 text-center">
                    <VortexCheckbox checked={p.canExport} onChange={(val) => handleCellChange(p.menuNodeId, 'canExport', val)} />
                  </td>
                  <td className="py-2 px-2 text-center">
                    <VortexCheckbox checked={p.canExecute} onChange={(val) => handleCellChange(p.menuNodeId, 'canExecute', val)} />
                  </td>
                  <td className="py-2 px-2 text-center">
                    <VortexIconButton
                      icon={allChecked ? CheckSquare : Square}
                      size="xs"
                      variant={allChecked ? 'primary' : 'ghost'}
                      ariaLabel={allChecked ? 'Desmarcar toda la fila' : 'Marcar toda la fila'}
                      title={allChecked ? 'Desmarcar toda la fila' : 'Marcar toda la fila'}
                      onClick={() => handleToggleRow(p.menuNodeId, !allChecked)}
                    />
                  </td>
                </tr>
              );
            })}
            {filteredPermissions.length === 0 && !isLoading && (
              <tr>
                <td colSpan={9} className="text-center py-6 text-[var(--vtx-textMuted)]">
                  No se encontraron nodos de navegación para la selección actual.
                </td>
              </tr>
            )}
          </tbody>
        </VortexDataTable>
      </VortexBlockShell>

      {/* Modal: Crear Rol */}
      <SystemAdminRbacCreateRoleModal
        isOpen={isCreateRoleModalOpen}
        onClose={() => setIsCreateRoleModalOpen(false)}
        form={createRoleForm}
        onChange={setCreateRoleForm}
        onSubmit={handleCreateRole}
      />
    </div>
  );
};
