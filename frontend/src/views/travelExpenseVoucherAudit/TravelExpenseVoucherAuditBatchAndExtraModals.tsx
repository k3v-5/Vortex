import React from 'react';
import { Paperclip } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexRadio,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { TravelExpenseVoucherAuditState } from './useTravelExpenseVoucherAuditState';

interface TravelExpenseVoucherAuditBatchAndExtraModalsProps {
  state: TravelExpenseVoucherAuditState;
  onUploadAttachment: (e: React.FormEvent) => Promise<void>;
  onConsolidateBatch: (e: React.FormEvent) => Promise<void>;
  onCreateExtraordinary: (e: React.FormEvent) => Promise<void>;
  onAuthorizeExtraordinarySubmit: (e: React.FormEvent) => Promise<void>;
}

export const TravelExpenseVoucherAuditBatchAndExtraModals: React.FC<TravelExpenseVoucherAuditBatchAndExtraModalsProps> = ({
  state,
  onUploadAttachment,
  onConsolidateBatch,
  onCreateExtraordinary,
  onAuthorizeExtraordinarySubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={state.isUploadAttachmentModalOpen}
        onClose={() => state.setIsUploadAttachmentModalOpen(false)}
        title={t('Anexar Comprobante Digital CFDI / Evidencia')}
      >
        <form onSubmit={onUploadAttachment} className="space-y-4">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Categoría de Anexo
            </label>
            <VortexSelect
              value={state.attachmentForm.attachmentCategory}
              onChange={(val) =>
                state.setAttachmentForm({ ...state.attachmentForm, attachmentCategory: val })
              }
              options={[
                { value: 'CFDI_XML', label: 'Comprobante Fiscal CFDI XML' },
                { value: 'CFDI_PDF', label: 'Representación Impresa PDF' },
                { value: 'CASETA_PEAJE', label: 'Ticket de Caseta de Peaje' },
                { value: 'VALE_COMBUSTIBLE', label: 'Ticket o Vale de Combustible' },
                { value: 'EVIDENCIA_FOTOGRAFICA', label: 'Fotografía / Maniobra en Ruta' },
              ]}
            />
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Nombre del Archivo
            </label>
            <VortexInput
              required
              value={state.attachmentForm.fileName}
              onChange={(val) =>
                state.setAttachmentForm({ ...state.attachmentForm, fileName: val })
              }
            />
          </div>

          <div className="p-4 border-2 border-dashed border-[var(--vtx-borderDefault)] rounded-lg text-center bg-[var(--vtx-bgCanvas)]">
            <Paperclip className="w-8 h-8 text-[var(--vtx-accentPrimary)] mx-auto mb-2 opacity-80" />
            <div className="text-xs font-semibold text-[var(--vtx-textPrimary)]">
              Arrastre y suelte el XML / PDF o haga clic para examinar
            </div>
            <div className="text-[10px] text-[var(--vtx-textMuted)] mt-1">
              Formatos aceptados: XML, PDF, PNG, JPG (Hasta 15 MB con folio de control)
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              onClick={() => state.setIsUploadAttachmentModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Vincular Anexo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={state.isConsolidateModalOpen}
        onClose={() => state.setIsConsolidateModalOpen(false)}
        title={t('Consolidar y Fusionar Folios de Viáticos')}
      >
        <form onSubmit={onConsolidateBatch} className="space-y-4">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Operador Seleccionado
            </label>
            <VortexSelect
              value={String(state.consolidationForm.employeeId)}
              onChange={(val) =>
                state.setConsolidationForm({
                  ...state.consolidationForm,
                  employeeId: parseInt(val) || 101,
                })
              }
              options={[
                { value: '101', label: 'OP-042 - Jorge Alberto Vargas Morales' },
                { value: '102', label: 'OP-055 - Martín Hernández Valero' },
                { value: '103', label: 'OP-089 - Raúl Santana Esparza' },
              ]}
            />
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Folios a Consolidar (Selección Múltiple)
            </label>
            <div className="space-y-1.5 max-h-36 overflow-y-auto p-2 bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] rounded">
              {state.headers.map((h) => (
                <div key={h.id}>
                  <VortexCheckbox
                    label={`${h.folio} - ${h.tripFolio} ($${h.requestedAmount.toLocaleString('es-MX')})`}
                    checked={state.consolidationForm.expenseHeaderIds.includes(h.id)}
                    onChange={(checked) => {
                      if (checked) {
                        state.setConsolidationForm({
                          ...state.consolidationForm,
                          expenseHeaderIds: [...state.consolidationForm.expenseHeaderIds, h.id],
                        });
                      } else {
                        state.setConsolidationForm({
                          ...state.consolidationForm,
                          expenseHeaderIds: state.consolidationForm.expenseHeaderIds.filter(
                            (id) => id !== h.id
                          ),
                        });
                      }
                    }}
                  />
                </div>
              ))}
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Motivo de Consolidación
            </label>
            <VortexTextarea
              rows={2}
              required
              value={state.consolidationForm.consolidationReason}
              onChange={(val) =>
                state.setConsolidationForm({
                  ...state.consolidationForm,
                  consolidationReason: val,
                })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              onClick={() => state.setIsConsolidateModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Crear Lote Consolidado
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={state.isExtraordinaryModalOpen}
        onClose={() => state.setIsExtraordinaryModalOpen(false)}
        title="Registrar Solicitud de Gasto Extraordinario"
      >
        <form onSubmit={onCreateExtraordinary} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Folio de Viaje')}
              </label>
              <VortexInput
                required
                value={state.extraordinaryForm.tripFolio}
                onChange={(val) =>
                  state.setExtraordinaryForm({ ...state.extraordinaryForm, tripFolio: val })
                }
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Operador / Empleado
              </label>
              <VortexInput
                required
                value={state.extraordinaryForm.employeeFullName}
                onChange={(val) =>
                  state.setExtraordinaryForm({ ...state.extraordinaryForm, employeeFullName: val })
                }
              />
            </div>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Concepto de Contingencia
              </label>
              <VortexSelect
                value={state.extraordinaryForm.expenseConcept}
                onChange={(val) =>
                  state.setExtraordinaryForm({ ...state.extraordinaryForm, expenseConcept: val })
                }
                options={[
                  { value: 'MANIOBRA_ESPECIAL', label: 'Maniobra Especial / Desenganche' },
                  { value: 'GRUA_RESCATE', label: 'Grúa / Rescate Carretero' },
                  { value: 'PENSION_SEGURA', label: 'Pensión Segura por Pernocta' },
                  { value: 'PONCHADURA_EMERGENCIA', label: 'Ponchadura / Vulcanizadora' },
                  { value: 'MULTA_TRANSITO', label: 'Infracción / Multa Municipal' },
                ]}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Importe Requerido ($ MXN)
              </label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={String(state.extraordinaryForm.amountRequested)}
                onChange={(val) =>
                  state.setExtraordinaryForm({
                    ...state.extraordinaryForm,
                    amountRequested: parseFloat(val) || 0,
                  })
                }
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Ubicación / Carretera / Tramo
            </label>
            <VortexInput
              value={state.extraordinaryForm.locationHighway}
              onChange={(val) =>
                state.setExtraordinaryForm({ ...state.extraordinaryForm, locationHighway: val })
              }
            />
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Justificación de la Incidencia
            </label>
            <VortexTextarea
              rows={2}
              required
              value={state.extraordinaryForm.justification}
              onChange={(val) =>
                state.setExtraordinaryForm({ ...state.extraordinaryForm, justification: val })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              onClick={() => state.setIsExtraordinaryModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Solicitar Autorización
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={state.isAuthorizeExtraModalOpen}
        onClose={() => state.setIsAuthorizeExtraModalOpen(false)}
        title={t('Dictamen Gerencial de Gasto Extraordinario')}
      >
        <form onSubmit={onAuthorizeExtraordinarySubmit} className="space-y-4">
          {state.selectedExtraordinaryForAuth && (
            <div className="p-3 bg-[var(--vtx-bgCanvas)] rounded-lg border border-[var(--vtx-borderDefault)] text-xs space-y-1">
              <div>
                Incidencia: <strong>{state.selectedExtraordinaryForAuth.incidentFolio}</strong> - Viaje: <strong>{state.selectedExtraordinaryForAuth.tripFolio}</strong>
              </div>
              <div>{t('Operador:')} <strong>{state.selectedExtraordinaryForAuth.employeeFullName}</strong></div>
              <div>{t('Concepto:')} <strong>{state.selectedExtraordinaryForAuth.expenseConcept.replace(/_/g, ' ')}</strong></div>
              <div>Monto Solicitado: <strong>${state.selectedExtraordinaryForAuth.amountRequested.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</strong></div>
            </div>
          )}

          <div className="flex items-center gap-4">
            <VortexRadio
              name="authStatus"
              value="approved"
              label="Aprobar Gasto Extraordinario"
              checked={state.authExtraForm.isApproved}
              onChange={() =>
                state.setAuthExtraForm({ ...state.authExtraForm, isApproved: true })
              }
            />
            <VortexRadio
              name="authStatus"
              value="rejected"
              label="Rechazar Solicitud"
              checked={!state.authExtraForm.isApproved}
              onChange={() =>
                state.setAuthExtraForm({ ...state.authExtraForm, isApproved: false })
              }
            />
          </div>

          {state.authExtraForm.isApproved && (
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Monto Aprobado ($ MXN)
              </label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={String(state.authExtraForm.approvedAmount)}
                onChange={(val) =>
                  state.setAuthExtraForm({
                    ...state.authExtraForm,
                    approvedAmount: parseFloat(val) || 0,
                  })
                }
              />
            </div>
          )}

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Autorizador
            </label>
            <VortexInput
              required
              value={state.authExtraForm.authorizedBy}
              onChange={(val) =>
                state.setAuthExtraForm({ ...state.authExtraForm, authorizedBy: val })
              }
            />
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Observaciones Gerenciales
            </label>
            <VortexTextarea
              rows={2}
              value={state.authExtraForm.notes}
              onChange={(val) =>
                state.setAuthExtraForm({ ...state.authExtraForm, notes: val })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton
              variant="secondary"
              onClick={() => state.setIsAuthorizeExtraModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Resolución
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
