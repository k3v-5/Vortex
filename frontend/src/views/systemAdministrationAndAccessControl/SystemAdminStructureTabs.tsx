import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import {
  SystemModuleItemDto,
  SecurityProfileRoleDto,
  ScreenPonderationWeightDto,
} from './types';

interface SystemAdminStructureTabsProps {
  activeTab: string;
  isDark: boolean;
  modules: SystemModuleItemDto[];
  securityProfiles: SecurityProfileRoleDto[];
  screenPonderations: ScreenPonderationWeightDto[];
  onOpenModuleModal: () => void;
  onOpenProfileModal: () => void;
  onOpenPonderationModal: () => void;
}

export const SystemAdminStructureTabs: React.FC<SystemAdminStructureTabsProps> = ({
  activeTab,
  isDark,
  modules,
  securityProfiles,
  screenPonderations,
  onOpenModuleModal,
  onOpenProfileModal,
  onOpenPonderationModal,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'jerarquia_modulos') {
    return (
      <div className="space-y-6">
        <div className="flex justify-between items-center">
          <div>
            <h2 className="text-lg font-semibold">Estructura y Árbol de Navegación de Módulos</h2>
            <p className={`text-xs ${isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textMuted)]'}`}>
              Catálogo jerárquico de módulos, submódulos, niveles de ponderación de pantallas y estados de implementación.
            </p>
          </div>
          <VortexButton
            variant="primary"
            size="sm"
            icon={Plus}
            onClick={onOpenModuleModal}
          >
            Registrar Módulo
          </VortexButton>
        </div>

        <VortexBlockShell title={t('Módulos Registrados en el Sistema')} code="MOD-CAT">
          <VortexDataTable>
            <thead className={`border-b ${isDark ? 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]' : 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]'}`}>
              <tr>
                <th className="py-2 px-3">{t('Código')}</th>
                <th className="py-2 px-3">Nombre del Módulo</th>
                <th className="py-2 px-3">{t('Clasificación')}</th>
                <th className="py-2 px-3">Ruta Relativa</th>
                <th className="py-2 px-3">Ponderación</th>
                <th className="py-2 px-3">Módulo Superior</th>
                <th className="py-2 px-3">{t('Estado')}</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-[var(--vtx-borderDefault)]">
              {modules.map((m) => (
                <tr key={m.id} className="hover:bg-[var(--vtx-bgElevated)] hover:bg-[var(--vtx-bgSubtle)]">
                  <td className="py-2 px-3 font-mono text-xs font-semibold">{m.moduleCode}</td>
                  <td className="py-2 px-3 font-medium">{m.displayName}</td>
                  <td className="py-2 px-3">
                    <VortexStatusBadge status={m.classification} labelOverride={m.classification} />
                  </td>
                  <td className="py-2 px-3 font-mono text-xs text-[var(--vtx-textMuted)]">{m.navigationPath || '-'}</td>
                  <td className="py-2 px-3 font-semibold">{m.ponderationPoints} pts</td>
                  <td className="py-2 px-3 text-xs text-[var(--vtx-textMuted)]">{m.parentModuleName || 'Raíz Principal'}</td>
                  <td className="py-2 px-3">
                    <VortexStatusBadge status={m.implementationStatus} labelOverride={m.implementationStatus} />
                  </td>
                </tr>
              ))}
              {modules.length === 0 && (
                <tr>
                  <td colSpan={7} className="text-center py-6 text-[var(--vtx-textMuted)]">
                    Cargando catálogo modular...
                  </td>
                </tr>
              )}
            </tbody>
          </VortexDataTable>
        </VortexBlockShell>

        <VortexBlockShell title={t('Navegador Avanzado de Módulos')} code="BRW-MOD">
          <DynamicBrowserGrid browserKey="listado-modulos-grid" />
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'perfiles_seguridad') {
    return (
      <div className="space-y-6">
        <div className="flex justify-between items-center">
          <div>
            <h2 className="text-lg font-semibold">Matriz de Roles y Perfiles de Acceso (RBAC)</h2>
            <p className={`text-xs ${isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textMuted)]'}`}>
              Definición de privilegios, aprobaciones de gasto, restricciones de sucursal y autorización de convenios.
            </p>
          </div>
          <VortexButton
            variant="primary"
            size="sm"
            icon={Plus}
            onClick={onOpenProfileModal}
          >
            Nuevo Perfil de Seguridad
          </VortexButton>
        </div>

        <VortexBlockShell title="Perfiles de Seguridad Configurados" code="SEC-PROF">
          <VortexDataTable>
            <thead className={`border-b ${isDark ? 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]' : 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]'}`}>
              <tr>
                <th className="py-2 px-3">{t('Código')}</th>
                <th className="py-2 px-3">Perfil / Rol</th>
                <th className="py-2 px-3">Nivel de Seguridad</th>
                <th className="py-2 px-3">Autoriza Gastos</th>
                <th className="py-2 px-3">Modifica Convenios</th>
                <th className="py-2 px-3">Cancela Facturas</th>
                <th className="py-2 px-3">Restringido a Sucursal</th>
                <th className="py-2 px-3">Usuarios Asignados</th>
                <th className="py-2 px-3">{t('Estado')}</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-[var(--vtx-borderDefault)]">
              {securityProfiles.map((p) => (
                <tr key={p.id} className="hover:bg-[var(--vtx-bgElevated)] hover:bg-[var(--vtx-bgSubtle)]">
                  <td className="py-2 px-3 font-mono text-xs font-semibold">{p.profileCode}</td>
                  <td className="py-2 px-3 font-medium">
                    <div>{p.profileName}</div>
                    {p.description && <div className="text-xs text-[var(--vtx-textMuted)]">{p.description}</div>}
                  </td>
                  <td className="py-2 px-3">
                    <VortexStatusBadge status={p.securityLevel} labelOverride={p.securityLevel} />
                  </td>
                  <td className="py-2 px-3 text-center">
                    {p.canAuthorizeExpenses ? (
                      <span className="text-[var(--vtx-semanticOkText)] font-bold">✓</span>
                    ) : (
                      <span className="text-[var(--vtx-textMuted)]">-</span>
                    )}
                  </td>
                  <td className="py-2 px-3 text-center">
                    {p.canModifyAgreements ? (
                      <span className="text-[var(--vtx-semanticOkText)] font-bold">✓</span>
                    ) : (
                      <span className="text-[var(--vtx-textMuted)]">-</span>
                    )}
                  </td>
                  <td className="py-2 px-3 text-center">
                    {p.canCancelInvoices ? (
                      <span className="text-[var(--vtx-semanticOkText)] font-bold">✓</span>
                    ) : (
                      <span className="text-[var(--vtx-textMuted)]">-</span>
                    )}
                  </td>
                  <td className="py-2 px-3 text-center">
                    {p.isRestrictedToAssignedBranch ? (
                      <VortexStatusBadge status="WARN" labelOverride="Sí" />
                    ) : (
                      <VortexStatusBadge status="OK" labelOverride="No" />
                    )}
                  </td>
                  <td className="py-2 px-3 font-semibold">{p.assignedUsersCount}</td>
                  <td className="py-2 px-3">
                    <VortexStatusBadge
                      status={p.isActive ? 'ACTIVO' : 'INACTIVO'}
                      labelOverride={p.isActive ? 'ACTIVO' : 'INACTIVO'}
                    />
                  </td>
                </tr>
              ))}
              {securityProfiles.length === 0 && (
                <tr>
                  <td colSpan={9} className="text-center py-6 text-[var(--vtx-textMuted)]">
                    Cargando perfiles de seguridad...
                  </td>
                </tr>
              )}
            </tbody>
          </VortexDataTable>
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'ponderacion_pantallas') {
    return (
      <div className="space-y-6">
        <div className="flex justify-between items-center">
          <div>
            <h2 className="text-lg font-semibold">Ponderación de Criticidad Operativa y Riesgo de Pantallas</h2>
            <p className={`text-xs ${isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textMuted)]'}`}>
              Asignación de puntajes por criticidad funcional, nivel de riesgo y responsabilidad operativa por área.
            </p>
          </div>
          <VortexButton
            variant="primary"
            size="sm"
            icon={Plus}
            onClick={onOpenPonderationModal}
          >
            Asignar Ponderación
          </VortexButton>
        </div>

        <VortexBlockShell title={t('Matriz de Ponderación Operativa')} code="POND-GRID">
          <VortexDataTable>
            <thead className={`border-b ${isDark ? 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]' : 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]'}`}>
              <tr>
                <th className="py-2 px-3">Referencia Pantalla</th>
                <th className="py-2 px-3">Opción de Menú</th>
                <th className="py-2 px-3">Nivel Jerárquico</th>
                <th className="py-2 px-3">Puntos</th>
                <th className="py-2 px-3">Riesgo Operativo</th>
                <th className="py-2 px-3">Área Funcional</th>
                <th className="py-2 px-3">Responsable</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-[var(--vtx-borderDefault)]">
              {screenPonderations.map((sp) => (
                <tr key={sp.id} className="hover:bg-[var(--vtx-bgElevated)] hover:bg-[var(--vtx-bgSubtle)]">
                  <td className="py-2 px-3 font-mono text-xs font-semibold">{sp.screenReference}</td>
                  <td className="py-2 px-3 font-medium">{sp.menuOptionName}</td>
                  <td className="py-2 px-3 text-xs text-[var(--vtx-textMuted)]">
                    {sp.menuGrandparentName} &gt; {sp.menuParentName}
                  </td>
                  <td className="py-2 px-3 font-bold text-[var(--vtx-semanticCryoText)]">
                    {sp.ponderationPoints} pts
                  </td>
                  <td className="py-2 px-3">
                    <VortexStatusBadge
                      status={sp.operationalRiskLevel}
                      labelOverride={sp.operationalRiskLevel}
                    />
                  </td>
                  <td className="py-2 px-3 text-xs">{sp.functionalArea}</td>
                  <td className="py-2 px-3 text-xs text-[var(--vtx-textMuted)]">{sp.responsiblePerson}</td>
                </tr>
              ))}
              {screenPonderations.length === 0 && (
                <tr>
                  <td colSpan={7} className="text-center py-6 text-[var(--vtx-textMuted)]">
                    Cargando ponderaciones de pantallas...
                  </td>
                </tr>
              )}
            </tbody>
          </VortexDataTable>
        </VortexBlockShell>

        <VortexBlockShell title={t('Navegador de Ponderaciones y Accesos')} code="BRW-POND">
          <DynamicBrowserGrid browserKey="ponderacion-pantallas-grid" />
        </VortexBlockShell>
      </div>
    );
  }

  return null;
};
