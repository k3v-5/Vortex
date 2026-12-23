import React from 'react';
import { Plus, UserCheck, Palette, FileText } from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { api } from '../../api/client';
import {
  SystemBroadcastNoticeDto,
  TechnicalDocumentationDto,
  PageVisitAuditLogDto,
  CompanyConfigurationParameterDto,
  WorkflowActiveValidationRuleDto,
  StatusColorPaletteSchemeDto,
} from './types';

interface SystemAdminGovernanceTabsProps {
  activeTab: string;
  isDark: boolean;
  selectedCompanyId: number;
  notices: SystemBroadcastNoticeDto[];
  technicalDocs: TechnicalDocumentationDto[];
  pageVisits: PageVisitAuditLogDto[];
  parameters: CompanyConfigurationParameterDto[];
  validationRules: WorkflowActiveValidationRuleDto[];
  statusColors: StatusColorPaletteSchemeDto[];
  onOpenNoticeModal: () => void;
  onOpenTechnicalDocModal: () => void;
  onOpenColorModal: () => void;
  onAcknowledgeNotice: (noticeId: number) => Promise<void>;
  onToggleValidationRule: (code: string, currentStatus: boolean) => Promise<void>;
  onReloadData: () => Promise<void>;
}

export const SystemAdminGovernanceTabs: React.FC<SystemAdminGovernanceTabsProps> = ({
  activeTab,
  isDark,
  selectedCompanyId,
  notices,
  technicalDocs,
  pageVisits,
  parameters,
  validationRules,
  statusColors,
  onOpenNoticeModal,
  onOpenTechnicalDocModal,
  onOpenColorModal,
  onAcknowledgeNotice,
  onToggleValidationRule,
  onReloadData,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'avisos_inicio') {
    return (
      <div className="space-y-6">
        <div className="flex justify-between items-center">
          <div>
            <h2 className="text-lg font-semibold">Comunicados y Mensajes de Inicio del Sistema</h2>
            <p className={`text-xs ${isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textMuted)]'}`}>
              Avisos institucionales, boletines operativos, alertas de seguridad y confirmación obligatoria de lectura.
            </p>
          </div>
          <VortexButton
            variant="primary"
            size="sm"
            icon={Plus}
            onClick={onOpenNoticeModal}
          >
            Publicar Comunicado
          </VortexButton>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {notices.map((n) => (
            <div
              key={n.id}
              className={`p-4 rounded-lg border ${
                isDark ? 'border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]' : 'border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]'
              } shadow-sm space-y-3`}
            >
              <div className="flex justify-between items-start">
                <div>
                  <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{n.noticeCode}</span>
                  <h3 className="font-semibold text-base">{n.title}</h3>
                </div>
                <VortexStatusBadge
                  status={n.severity}
                  labelOverride={n.severity}
                />
              </div>
              <p className={`text-sm ${isDark ? 'text-[var(--vtx-textSecondary)]' : 'text-[var(--vtx-textSecondary)]'}`}>
                {n.messageBody}
              </p>
              <div className="flex flex-wrap items-center justify-between gap-2 pt-2 border-t border-[var(--vtx-borderDefault)] text-xs text-[var(--vtx-textMuted)]">
                <div>Audiencia: <span className="font-medium text-[var(--vtx-textSecondary)]">{n.targetAudience}</span></div>
                <div>Lecturas: <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{n.acknowledgmentsCount}</span></div>
                <VortexButton
                  variant="secondary"
                  size="sm"
                  icon={UserCheck}
                  onClick={() => onAcknowledgeNotice(n.id)}
                >
                  Confirmar Lectura
                </VortexButton>
              </div>
            </div>
          ))}
          {notices.length === 0 && (
            <div className="col-span-2 text-center py-8 text-[var(--vtx-textMuted)]">
              No hay comunicados activos en este momento.
            </div>
          )}
        </div>

        <VortexBlockShell title={t('Histórico de Mensajes de Inicio')} code="BRW-NOTICES">
          <DynamicBrowserGrid browserKey="lista-mensajes-inicio-grid" />
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'auditoria_visitas') {
    return (
      <div className="space-y-6">
        <div className="flex justify-between items-center">
          <div>
            <h2 className="text-lg font-semibold">Bitácora Forense y Auditoría de Páginas Visitadas</h2>
            <p className={`text-xs ${isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textMuted)]'}`}>
              Registro de accesos por usuario, dirección IP, tiempo de permanencia y códigos de respuesta HTTP.
            </p>
          </div>
          <div className="flex items-center gap-2">
            <VortexButton
              variant="secondary"
              size="sm"
              icon={Plus}
              onClick={async () => {
                await api.systemAdministration.recordPageVisit({
                  companyId: selectedCompanyId,
                  screenReference: 'Gobernanza_Administracion',
                  menuOptionName: 'Administración Central y Seguridad',
                  username: 'USUARIO_ACTIVO',
                  userIpAddress: '192.168.1.100',
                  userAgent: 'Vortex SPA Client',
                  durationSeconds: 15,
                });
                onReloadData();
              }}
            >
              Registrar Telemetría Test
            </VortexButton>
          </div>
        </div>

        <VortexBlockShell title="Últimos Eventos de Navegación Registrados" code="VISIT-LOG">
          <VortexDataTable>
            <thead className={`border-b ${isDark ? 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]' : 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]'}`}>
              <tr>
                <th className="py-2 px-3">{t('Fecha / Hora')}</th>
                <th className="py-2 px-3">Pantalla</th>
                <th className="py-2 px-3">Opción de Menú</th>
                <th className="py-2 px-3">{t('Usuario')}</th>
                <th className="py-2 px-3">IP Origen</th>
                <th className="py-2 px-3">Duración (seg)</th>
                <th className="py-2 px-3">HTTP Status</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-[var(--vtx-borderDefault)]">
              {pageVisits.map((v) => (
                <tr key={v.id} className="hover:bg-[var(--vtx-bgElevated)] hover:bg-[var(--vtx-bgSubtle)]">
                  <td className="py-2 px-3 text-xs font-mono text-[var(--vtx-textMuted)]">
                    {new Date(v.accessTimestampUtc).toLocaleString()}
                  </td>
                  <td className="py-2 px-3 font-mono text-xs font-semibold">{v.screenReference}</td>
                  <td className="py-2 px-3 font-medium">{v.menuOptionName}</td>
                  <td className="py-2 px-3 text-xs">{v.username}</td>
                  <td className="py-2 px-3 font-mono text-xs text-[var(--vtx-textMuted)]">{v.userIpAddress}</td>
                  <td className="py-2 px-3 text-center">{v.durationSeconds} s</td>
                  <td className="py-2 px-3">
                    <VortexStatusBadge
                      status={v.responseStatusCode === 200 ? 'OK' : 'ERROR'}
                      labelOverride={v.responseStatusCode.toString()}
                    />
                  </td>
                </tr>
              ))}
              {pageVisits.length === 0 && (
                <tr>
                  <td colSpan={7} className="text-center py-6 text-[var(--vtx-textMuted)]">
                    Cargando registros forenses de visitas...
                  </td>
                </tr>
              )}
            </tbody>
          </VortexDataTable>
        </VortexBlockShell>

        <VortexBlockShell title={t('Consulta Forense de Navegación por Rangos de Fecha')} code="BRW-VISITS">
          <DynamicBrowserGrid browserKey="log-paginas-visitadas-grid" />
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'configuracion_reglas') {
    return (
      <div className="space-y-6">
        <div className="flex justify-between items-center">
          <div>
            <h2 className="text-lg font-semibold">Parámetros Globales, Reglas de Workflow y Esquema de Colores</h2>
            <p className={`text-xs ${isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textMuted)]'}`}>
              Configuración institucional de empresa, conmutación de validaciones activas y normalización de estatus.
            </p>
          </div>
          <div className="flex gap-2">
            <VortexButton
              variant="secondary"
              size="sm"
              icon={Palette}
              onClick={onOpenColorModal}
            >
              Nuevo Estatus / Color
            </VortexButton>
            <VortexButton
              variant="primary"
              size="sm"
              icon={FileText}
              onClick={onOpenTechnicalDocModal}
            >
              Ficha Técnica de Módulo
            </VortexButton>
          </div>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <VortexBlockShell title="Reglas Activas de Workflow y Negocio" code="VAL-RULES">
            <div className="space-y-3">
              {validationRules.map((r) => (
                <div
                  key={r.id}
                  className={`p-3 rounded-lg border ${
                    isDark ? 'border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]' : 'border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)]'
                  } flex items-center justify-between gap-4`}
                >
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="font-mono text-xs font-semibold">{r.validationRuleCode}</span>
                      <VortexStatusBadge
                        status={r.validationBehavior === 'BLOQUEANTE' ? 'ERROR' : 'WARN'}
                        labelOverride={r.validationBehavior}
                      />
                    </div>
                    <h4 className="text-sm font-medium mt-1">{r.validationRuleName}</h4>
                    <p className="text-xs text-[var(--vtx-textMuted)]">{r.errorMessageText}</p>
                  </div>
                  <VortexButton
                    variant={r.isActiveForCompany ? 'primary' : 'secondary'}
                    size="sm"
                    onClick={() => onToggleValidationRule(r.validationRuleCode, r.isActiveForCompany)}
                  >
                    {r.isActiveForCompany ? 'ACTIVA' : 'INACTIVA'}
                  </VortexButton>
                </div>
              ))}
              {validationRules.length === 0 && (
                <div className="text-center py-4 text-[var(--vtx-textMuted)] text-sm">
                  Cargando reglas de validación...
                </div>
              )}
            </div>
          </VortexBlockShell>

          <VortexBlockShell title="Paleta Oficial de Colores para Estatus" code="STATUS-COLORS">
            <VortexDataTable>
              <thead className={`border-b ${isDark ? 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]' : 'border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]'}`}>
                <tr>
                  <th className="py-2 px-3">Contexto</th>
                  <th className="py-2 px-3">{t('Código')}</th>
                  <th className="py-2 px-3">Etiqueta</th>
                  <th className="py-2 px-3">Muestra Color</th>
                  <th className="py-2 px-3">Badge</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-[var(--vtx-borderDefault)]">
                {statusColors.map((c) => (
                  <tr key={c.id} className="hover:bg-[var(--vtx-bgElevated)] hover:bg-[var(--vtx-bgSubtle)]">
                    <td className="py-2 px-3 text-xs text-[var(--vtx-textMuted)]">{c.contextCategory}</td>
                    <td className="py-2 px-3 font-mono text-xs font-semibold">{c.statusCode}</td>
                    <td className="py-2 px-3 font-medium">{c.statusLabel}</td>
                    <td className="py-2 px-3">
                      <div className="flex items-center gap-2">
                        <span
                          className="inline-block w-4 h-4 rounded-full border border-[var(--vtx-borderDefault)]"
                          style={{ backgroundColor: c.hexColorCode }}
                        />
                        <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{c.hexColorCode}</span>
                      </div>
                    </td>
                    <td className="py-2 px-3">
                      <VortexStatusBadge status={c.statusCode} labelOverride={c.statusLabel} />
                    </td>
                  </tr>
                ))}
                {statusColors.length === 0 && (
                  <tr>
                    <td colSpan={5} className="text-center py-4 text-[var(--vtx-textMuted)] text-sm">
                      Cargando catálogo de colores...
                    </td>
                  </tr>
                )}
              </tbody>
            </VortexDataTable>
          </VortexBlockShell>
        </div>

        <VortexBlockShell title={`Navegador de Parámetros Globales de Empresa (${parameters.length} definidos)`} code="BRW-PARAMS">
          <DynamicBrowserGrid browserKey="configuracion-empresa-grid" />
        </VortexBlockShell>

        <VortexBlockShell title="Parámetros de Compatibilidad y Sistema" code="SYS-PARAMS">
          <DynamicBrowserGrid browserKey="parametrizacion-compatibilidad-grid" />
        </VortexBlockShell>

        <VortexBlockShell title={t('Documentación Técnica y Arquitectura de Módulos')} code="TECH-DOCS">
          <div className="space-y-3">
            {technicalDocs.map((d) => (
              <div
                key={d.id}
                className={`p-4 rounded-lg border ${
                  isDark ? 'border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]' : 'border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]'
                } space-y-2`}
              >
                <div className="flex justify-between items-start">
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="font-mono text-xs font-semibold text-[var(--vtx-semanticCryoText)]">{d.moduleCode}</span>
                      <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
                        v{d.versionNumber}
                      </span>
                    </div>
                    <h4 className="font-semibold text-base mt-1">{d.documentTitle}</h4>
                  </div>
                  <div className="text-xs text-[var(--vtx-textMuted)]">
                    Autor: {d.authorEngineer}
                  </div>
                </div>
                <p className="text-sm text-[var(--vtx-textSecondary)]">{d.documentSummary}</p>
                <div className="pt-2 border-t border-[var(--vtx-borderDefault)] text-xs text-[var(--vtx-textMuted)]">
                  <span className="font-semibold">Stored Procedures Principales: </span>
                  <span className="font-mono">{d.primaryStoredProceduresList || 'Consultas LINQ / EF Core nativas'}</span>
                </div>
              </div>
            ))}
            {technicalDocs.length === 0 && (
              <div className="text-center py-4 text-[var(--vtx-textMuted)] text-sm">
                No hay fichas técnicas registradas aún.
              </div>
            )}
          </div>
        </VortexBlockShell>
      </div>
    );
  }

  return null;
};
