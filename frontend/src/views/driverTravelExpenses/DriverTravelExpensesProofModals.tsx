import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexSpinner,
  VortexDataTable,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import {
  RegisterExpenseProofPayload,
  AuditExpenseProofPayload,
  DriverTravelAdvanceDetailDto,
  TravelExpenseProofDto,
} from '../../types/modular-engine';

interface DriverTravelExpensesProofModalsProps {
  isAddProofModalOpen: boolean;
  setIsAddProofModalOpen: (v: boolean) => void;
  onRegisterProof: (e: React.FormEvent) => void;
  proofForm: RegisterExpenseProofPayload;
  setProofForm: React.Dispatch<React.SetStateAction<RegisterExpenseProofPayload>>;

  isAuditProofModalOpen: boolean;
  setIsAuditProofModalOpen: (v: boolean) => void;
  onAuditProof: (e: React.FormEvent) => void;
  auditForm: AuditExpenseProofPayload;
  setAuditForm: React.Dispatch<React.SetStateAction<AuditExpenseProofPayload>>;

  isDetailModalOpen: boolean;
  setIsDetailModalOpen: (v: boolean) => void;
  loadingDetail: boolean;
  selectedDetail: DriverTravelAdvanceDetailDto | null;
}

export const DriverTravelExpensesProofModals: React.FC<DriverTravelExpensesProofModalsProps> = ({
  isAddProofModalOpen,
  setIsAddProofModalOpen,
  onRegisterProof,
  proofForm,
  setProofForm,
  isAuditProofModalOpen,
  setIsAuditProofModalOpen,
  onAuditProof,
  auditForm,
  setAuditForm,
  isDetailModalOpen,
  setIsDetailModalOpen,
  loadingDetail,
  selectedDetail,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isAddProofModalOpen}
        onClose={() => setIsAddProofModalOpen(false)}
        title="Registrar Comprobante de Gasto (CFDI / Ticket)"
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={onRegisterProof} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexSelect
              label={t('Categoría')}
              value={proofForm.category}
              onChange={(val) => setProofForm({ ...proofForm, category: val })}
              options={[
                { value: 'COMBUSTIBLE_DIESEL', label: 'Combustible Diésel' },
                { value: 'CASETAS_PEAJE', label: 'Casetas y Peajes' },
                { value: 'ALIMENTOS', label: 'Alimentos' },
                { value: 'HOSPEDAJE', label: 'Hospedaje' },
                { value: 'MANIOBRAS', label: 'Maniobras de Carga' },
                { value: 'TAXIS_TRANSPORTE', label: 'Taxis / Traslados' },
                { value: 'REPARACION_EMERGENCIA', label: 'Reparación Menor en Ruta' },
                { value: 'OTRO', label: 'Otros Gastos' },
              ]}
            />
            <VortexSelect
              label={t('Tipo de Documento')}
              value={proofForm.documentType}
              onChange={(val) => setProofForm({ ...proofForm, documentType: val })}
              options={[
                { value: 'CFDI_FACTURA', label: 'Factura CFDI 4.0 (Deducible)' },
                { value: 'TICKET_SIMPLIFICADO', label: 'Ticket de Cobro / TPV' },
                { value: 'VALE_EFECTIVO', label: 'Vale Interno de Efectivo' },
              ]}
            />
            <VortexInput
              label="Folio / Serie"
              type="text"
              value={proofForm.documentFolio}
              onChange={(val) => setProofForm({ ...proofForm, documentFolio: val })}
              required
            />
            <VortexInput
              label={t('RFC Proveedor')}
              type="text"
              value={proofForm.supplierRfc || ''}
              onChange={(val) => setProofForm({ ...proofForm, supplierRfc: val })}
            />
            <div className="sm:col-span-2">
              <VortexInput
                label={t('UUID Fiscal SAT')}
                type="text"
                value={proofForm.fiscalUuid || ''}
                onChange={(val) => setProofForm({ ...proofForm, fiscalUuid: val })}
                placeholder="4B752000-85A1-4F23-9D11-A5BC4B892111"
              />
            </div>
            <VortexInput
              label={t('Subtotal ($)')}
              type="number"
              step="0.01"
              value={proofForm.subtotal}
              onChange={(val) => setProofForm({ ...proofForm, subtotal: Number(val) })}
            />
            <VortexInput
              label="Total ($ MXN)"
              type="number"
              step="0.01"
              value={proofForm.totalAmount}
              onChange={(val) => setProofForm({ ...proofForm, totalAmount: Number(val) })}
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsAddProofModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">Guardar Comprobante</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isAuditProofModalOpen}
        onClose={() => setIsAuditProofModalOpen(false)}
        title={t('Auditoría Fiscal y Visto Bueno CxP')}
        maxWidthClass="max-w-md"
      >
        <form onSubmit={onAuditProof} className="space-y-4">
          <VortexInput
            label="Importe Aprobado ($ MXN)"
            type="number"
            step="0.01"
            value={auditForm.authorizedAmount}
            onChange={(val) => setAuditForm({ ...auditForm, authorizedAmount: Number(val) })}
            required
          />
          <VortexCheckbox
            label="Aprobar deducción fiscal e integrar a póliza CxP"
            checked={auditForm.approveAccounting}
            onChange={(checked) => setAuditForm({ ...auditForm, approveAccounting: checked })}
          />
          <VortexInput
            label={t('Auditor Responsable')}
            type="text"
            value={auditForm.user}
            onChange={(val) => setAuditForm({ ...auditForm, user: val })}
            required
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsAuditProofModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">Emitir Visto Bueno</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isDetailModalOpen}
        onClose={() => setIsDetailModalOpen(false)}
        title={`Expediente de Viático: ${selectedDetail?.advance.folio || ''}`}
        maxWidthClass="max-w-4xl"
      >
        {loadingDetail ? (
          <div className="flex justify-center p-8">
            <VortexSpinner size="lg" />
          </div>
        ) : selectedDetail ? (
          <div className="space-y-5">
            <div className="grid grid-cols-2 sm:grid-cols-4 gap-3 p-4 rounded-lg bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] text-xs">
              <div>
                <span className="text-[var(--vtx-textSecondary)] block">{t('Operador:')}</span>
                <strong className="text-[var(--vtx-textPrimary)]">{selectedDetail.advance.operatorName}</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textSecondary)] block">{t('Unidad:')}</span>
                <strong className="text-[var(--vtx-textPrimary)]">{selectedDetail.advance.unitEconomicNumber}</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textSecondary)] block">Monto Dispersado:</span>
                <strong className="text-[var(--vtx-semanticCryoText)] font-semibold">${selectedDetail.advance.disbursedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textSecondary)] block">Saldo Pendiente:</span>
                <strong className="text-[var(--vtx-semanticWarnText)] font-semibold">${selectedDetail.advance.balanceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</strong>
              </div>
            </div>

            <div>
              <div className="flex justify-between items-center mb-2">
                <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
                  Comprobantes Asociados ({selectedDetail.proofs.length})
                </h4>
                <VortexButton
                  size="sm"
                  variant="secondary"
                  icon={Plus}
                  onClick={() => setIsAddProofModalOpen(true)}
                >
                  Agregar Comprobante
                </VortexButton>
              </div>

              <VortexDataTable<TravelExpenseProofDto>
                data={selectedDetail.proofs}
                keyExtractor={(p) => p.id}
                emptyText="No se han registrado comprobantes para este viático."
                columns={[
                  {
                    key: 'docType',
                    header: 'Tipo',
                    render: (p: TravelExpenseProofDto) => p.documentType,
                  },
                  {
                    key: 'folio',
                    header: 'Folio',
                    render: (p: TravelExpenseProofDto) => <span className="font-mono text-[var(--vtx-accentPrimary)]">{p.documentFolio}</span>,
                  },
                  {
                    key: 'category',
                    header: 'Categoría',
                    render: (p: TravelExpenseProofDto) => p.category,
                  },
                  {
                    key: 'supplier',
                    header: 'Proveedor',
                    render: (p: TravelExpenseProofDto) => p.supplierName || p.supplierRfc || 'N/A',
                  },
                  {
                    key: 'total',
                    header: 'Monto',
                    align: 'right',
                    render: (p: TravelExpenseProofDto) => (
                      <span className="font-medium">
                        ${p.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                      </span>
                    ),
                  },
                  {
                    key: 'status',
                    header: 'Estatus',
                    align: 'center',
                    render: (p: TravelExpenseProofDto) => <VortexStatusBadge status={p.status} />,
                  },
                ]}
              />
            </div>
          </div>
        ) : null}
      </VortexModal>
    </>
  );
};
