import React, { useMemo } from 'react';
import {
  Calendar,
  FileText,
  ShieldCheck,
  Users,
  Plus,
  Upload,
  CheckCircle2,
  XCircle,
} from 'lucide-react';
import {
  DockAppointmentDto,
  VendorPreInvoiceSubmissionDto,
} from '../../types/modular-engine';
import {
  VortexTabs,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
} from '../../components/vortex';
import { VendorPortalState } from './useVendorPortalState';

interface VendorPortalTabsProps {
  state: VendorPortalState;
  appointmentsColumns: VortexDataTableColumn<DockAppointmentDto>[];
  preInvoicesColumns: VortexDataTableColumn<VendorPreInvoiceSubmissionDto>[];
}

export const VendorPortalTabs: React.FC<VendorPortalTabsProps> = ({
  state,
  appointmentsColumns,
  preInvoicesColumns,
}) => {
  const tabItems = useMemo(
    () => [
      { id: 'docks', label: 'Citas de Muelle (Dock Scheduling)', icon: Calendar },
      { id: 'preinvoices', label: 'Pre-Facturación XML / PDF (3-Way Match)', icon: FileText },
      { id: 'compliance', label: 'Cumplimiento Fiscal y Legal (32-D / Seguridad)', icon: ShieldCheck },
      { id: 'accounts', label: 'Cuentas de Acceso Portal', icon: Users },
    ],
    []
  );

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabItems}
        activeTab={state.activeTab}
        onChange={(t) => state.setActiveTab(t as any)}
      />

      {state.activeTab === 'docks' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Calendario de Citas de Descarga y Carga en Rampas
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Autogestión para transportistas y proveedores externos enlazado con control de caseta.
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowAppointmentModal(true)}
            >
              Agendar Nueva Cita
            </VortexButton>
          </div>

          <VortexDataTable
            columns={appointmentsColumns}
            data={state.appointments}
            emptyMessage="No hay citas programadas para esta empresa."
          />
        </div>
      )}

      {state.activeTab === 'preinvoices' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Buzón de Facturas Electrónicas XML/PDF y Validación Fiscal
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Pre-validación contra SAT CFDI 4.0, coincidencia Three-Way Match con Órdenes de Compra y evidencias POD.
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Upload}
              onClick={() => state.setShowPreInvoiceModal(true)}
            >
              Cargar Nueva Factura XML/PDF
            </VortexButton>
          </div>

          <VortexDataTable
            columns={preInvoicesColumns}
            data={state.preInvoices}
            emptyMessage="No hay pre-facturas registradas en este periodo."
          />
        </div>
      )}

      {state.activeTab === 'compliance' && (
        <div className="space-y-6">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Expediente Digital de Proveedores y Validación de Cumplimiento
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Auditoría continua de Opinión 32-D, Constancia de Situación Fiscal y Certificaciones Seguridad Operativa / BASC.
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowUploadDocModal(true)}
            >
              Subir Documento de Cumplimiento
            </VortexButton>
          </div>

          {state.complianceStatus && (
            <div
              className={`p-5 rounded-xl border ${
                state.complianceStatus.isCompliant
                  ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)]'
                  : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)]'
              }`}
            >
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-3">
                  {state.complianceStatus.isCompliant ? (
                    <CheckCircle2 className="w-8 h-8 text-[var(--vtx-semanticOkText)]" />
                  ) : (
                    <XCircle className="w-8 h-8 text-[var(--vtx-semanticCritText)]" />
                  )}
                  <div>
                    <h4 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                      Dictamen de Cumplimiento: {state.complianceStatus.complianceLevel}
                    </h4>
                    <p className="text-xs text-[var(--vtx-textSecondary)]">
                      Habilitado para Citas: {state.complianceStatus.canBookAppointments ? 'SÍ' : 'NO'} • Habilitado para Facturar: {state.complianceStatus.canSubmitInvoices ? 'SÍ' : 'NO'}
                    </p>
                  </div>
                </div>
              </div>

              {state.complianceStatus.missingOrExpiredDocuments?.length > 0 && (
                <div className="mt-4 pt-3 border-t border-[var(--vtx-semanticCritBorder)]">
                  <h5 className="text-xs font-bold text-[var(--vtx-semanticCritText)] uppercase tracking-wider">
                    Requerimientos Pendientes / Observaciones Críticas:
                  </h5>
                  <ul className="mt-2 list-disc list-inside text-xs text-[var(--vtx-semanticCritText)] space-y-1">
                    {state.complianceStatus.missingOrExpiredDocuments.map((m, idx) => (
                      <li key={idx}>{m}</li>
                    ))}
                  </ul>
                </div>
              )}
            </div>
          )}
        </div>
      )}

      {state.activeTab === 'accounts' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Cuentas de Acceso al Portal de Proveedores Externos
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Gestión de credenciales seguras, permisos de facturación y autenticación protegida.
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowAccountModal(true)}
            >
              Nueva Cuenta de Proveedor
            </VortexButton>
          </div>

          <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-6 text-center text-sm text-[var(--vtx-textMuted)]">
            Seleccione "Nueva Cuenta de Proveedor" para registrar credenciales externas o consulte el navegador universal para administración masiva.
          </div>
        </div>
      )}
    </div>
  );
};
