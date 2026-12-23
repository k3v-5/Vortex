import React from 'react';
import {
  CommercialIncidentDto,
  ReportCommercialIncidentRequest,
  ResolveCommercialIncidentRequest,
} from '../../types/modular-engine';
import {
  useVortexTheme,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';

interface CommercialPortalIncidentModalsProps {
  showIncidentModal: boolean;
  onCloseIncidentModal: () => void;
  incidentForm: ReportCommercialIncidentRequest;
  setIncidentForm: (form: ReportCommercialIncidentRequest) => void;
  onReportIncident: (e?: React.FormEvent) => void;

  showResolveModal: boolean;
  onCloseResolveModal: () => void;
  selectedIncidentForResolve: CommercialIncidentDto | null;
  resolveForm: ResolveCommercialIncidentRequest;
  setResolveForm: (form: ResolveCommercialIncidentRequest) => void;
  onResolveIncident: (e?: React.FormEvent) => void;
}

export const CommercialPortalIncidentModals: React.FC<CommercialPortalIncidentModalsProps> = ({
  showIncidentModal,
  onCloseIncidentModal,
  incidentForm,
  setIncidentForm,
  onReportIncident,
  showResolveModal,
  onCloseResolveModal,
  selectedIncidentForResolve,
  resolveForm,
  setResolveForm,
  onResolveIncident,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      {/* Modal: Reportar Incidencia */}
      {showIncidentModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseIncidentModal}
          title="Reporte de Incidencia o Reclamación B2B"
        >
          <div className="space-y-4 text-xs">
            <div>
              <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                Título de la Incidencia *
              </label>
              <VortexInput
                size="sm"
                placeholder={t('Faltante de tarima o retraso en andén de descarga')}
                value={incidentForm.title}
                onChange={val => setIncidentForm({ ...incidentForm, title: val })}
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Categoría *
                </label>
                <VortexSelect
                  size="sm"
                  value={incidentForm.incidentCategory}
                  onChange={val => setIncidentForm({ ...incidentForm, incidentCategory: val })}
                  options={[
                    { value: 'LOGISTICA', label: 'Logística / Demora' },
                    { value: 'CALIDAD', label: 'Calidad / Mercancía' },
                    { value: 'FACTURACION', label: 'Facturación / Tarifas' },
                    { value: 'DOCUMENTAL', label: 'Documental / Acuses' },
                  ]}
                />
              </div>

              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Severidad *
                </label>
                <VortexSelect
                  size="sm"
                  value={incidentForm.severity.toString()}
                  onChange={val => setIncidentForm({ ...incidentForm, severity: val as any })}
                  options={[
                    { value: 'Low', label: 'Baja' },
                    { value: 'Medium', label: 'Media' },
                    { value: 'High', label: 'Alta' },
                    { value: 'Critical', label: 'Crítica' },
                  ]}
                />
              </div>

              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Impacto Estimado ($)
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(incidentForm.financialImpactAmount || 0)}
                  onChange={val => setIncidentForm({ ...incidentForm, financialImpactAmount: Number(val) })}
                />
              </div>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Folio de Orden o Factura
                </label>
                <VortexInput
                  size="sm"
                  placeholder="ORD-2026-8800 o FAC-1234"
                  value={incidentForm.associatedOrderOrInvoiceFolio || ''}
                  onChange={val => setIncidentForm({ ...incidentForm, associatedOrderOrInvoiceFolio: val })}
                />
              </div>

              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Reportado Por *
                </label>
                <VortexInput
                  size="sm"
                  placeholder="Operador o Ejecutivo"
                  value={incidentForm.reportedBy}
                  onChange={val => setIncidentForm({ ...incidentForm, reportedBy: val })}
                />
              </div>
            </div>

            <div>
              <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                Descripción Detallada *
              </label>
              <VortexTextarea
                rows={3}
                placeholder={t('Describa claramente la anomalía reportada y las partes involucradas...')}
                value={incidentForm.incidentDescription}
                onChange={val => setIncidentForm({ ...incidentForm, incidentDescription: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4" style={{ borderTop: `1px solid ${tokens.borderDefault}` }}>
              <VortexButton variant="secondary" onClick={onCloseIncidentModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" onClick={onReportIncident}>
                
                {t('Registrar Incidencia')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal: Resolver Incidencia */}
      {showResolveModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseResolveModal}
          title={t('Dictamen y Resolución de Incidencia Comercial')}
        >
          <div className="space-y-4 text-xs">
            <div
              className="p-3 rounded text-sm"
              style={{
                background: tokens.bgSurface,
                border: `1px solid ${tokens.borderDefault}`,
              }}
            >
              <div className="font-bold" style={{ color: tokens.textPrimary }}>
                {selectedIncidentForResolve?.folio}: {selectedIncidentForResolve?.title}
              </div>
              <div className="text-xs mt-1" style={{ color: tokens.textMuted }}>
                {selectedIncidentForResolve?.incidentDescription}
              </div>
            </div>

            <div>
              <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                Resolución Final *
              </label>
              <VortexSelect
                size="sm"
                value={resolveForm.finalStatus.toString()}
                onChange={val => setResolveForm({ ...resolveForm, finalStatus: val as any })}
                options={[
                  { value: 'Resolved', label: 'Resuelta (Acuerdo Aceptado)' },
                  { value: 'Rejected', label: 'Rechazada (No Procedente)' },
                ]}
              />
            </div>

            <div>
              <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                Notas de Resolución y Acuerdo *
              </label>
              <VortexTextarea
                rows={4}
                placeholder={t('Detalle el dictamen técnico, notas de crédito pactadas o medidas correctivas...')}
                value={resolveForm.resolutionNotes}
                onChange={val => setResolveForm({ ...resolveForm, resolutionNotes: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4" style={{ borderTop: `1px solid ${tokens.borderDefault}` }}>
              <VortexButton variant="secondary" onClick={onCloseResolveModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" onClick={onResolveIncident}>
                Guardar Resolución
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
