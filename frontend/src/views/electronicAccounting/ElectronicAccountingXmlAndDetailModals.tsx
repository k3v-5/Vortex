import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import {
  ElectronicJournalVoucherDto,
  GenerateElectronicSatXmlPayload,
} from './types';

interface VoucherDetailModalProps {
  selectedVoucherDetail: ElectronicJournalVoucherDto | null;
  onClose: () => void;
}

export const ElectronicAccountingVoucherDetailModal: React.FC<VoucherDetailModalProps> = ({
  selectedVoucherDetail,
  onClose,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={selectedVoucherDetail !== null}
      onClose={onClose}
      title={`Detalle de Póliza: ${selectedVoucherDetail?.series}-${String(selectedVoucherDetail?.folio).padStart(5, '0')}`}
      maxWidthClass="max-w-3xl"
    >
      {selectedVoucherDetail && (
        <div className="space-y-4 text-xs">
          <div className="grid grid-cols-2 sm:grid-cols-4 gap-2 p-3 bg-[var(--vtx-bgSurface)] rounded-lg">
            <div>
              Fecha:{' '}
              <strong className="block text-sm text-[var(--vtx-textPrimary)]">
                {new Date(selectedVoucherDetail.voucherDateUtc).toLocaleDateString('es-MX')}
              </strong>
            </div>
            <div>
              
              {t('Tipo:')}{' '}
              <strong className="block text-sm text-[var(--vtx-textPrimary)]">
                {selectedVoucherDetail.voucherType}
              </strong>
            </div>
            <div>
              Cargos:{' '}
              <strong className="block text-sm text-[var(--vtx-semanticOkText)] font-mono">
                ${Number(selectedVoucherDetail.totalDebits).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </strong>
            </div>
            <div>
              Abonos:{' '}
              <strong className="block text-sm text-[var(--vtx-semanticWarnText)] font-mono">
                ${Number(selectedVoucherDetail.totalCredits).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </strong>
            </div>
          </div>

          <p className="text-[var(--vtx-textSecondary)] italic">
            
            {t('Concepto:')} {selectedVoucherDetail.concept}
          </p>

          <VortexDataTable
            data={selectedVoucherDetail.items}
            rowKey={(it) => it.id || it.lineNumber}
            emptyMessage="No hay renglones en la póliza."
            columns={[
              {
                key: 'lineNumber',
                header: '#',
                render: (it) => <span className="font-mono">{it.lineNumber}</span>,
                width: '50px',
              },
              {
                key: 'accountNumber',
                header: 'Cuenta',
                render: (it) => <span className="font-mono text-[var(--vtx-accentPrimary)]">{it.accountNumber}</span>,
              },
              { key: 'accountName', header: 'Descripción', render: (it) => it.accountName },
              {
                key: 'debitAmount',
                header: 'Cargo (Debe)',
                align: 'right',
                render: (it) => (
                  <span className="font-mono text-[var(--vtx-semanticOkText)] font-medium">
                    {it.debitAmount > 0 ? `$${Number(it.debitAmount).toFixed(2)}` : '-'}
                  </span>
                ),
              },
              {
                key: 'creditAmount',
                header: 'Abono (Haber)',
                align: 'right',
                render: (it) => (
                  <span className="font-mono text-[var(--vtx-semanticWarnText)] font-medium">
                    {it.creditAmount > 0 ? `$${Number(it.creditAmount).toFixed(2)}` : '-'}
                  </span>
                ),
              },
              {
                key: 'fiscalUuid',
                header: 'UUID SAT',
                render: (it) => <span className="font-mono text-[10px] text-[var(--vtx-textMuted)]">{it.fiscalUuid || '-'}</span>,
              },
            ]}
          />

          <div className="flex justify-end pt-2">
            <VortexButton variant="secondary" onClick={onClose}>
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        </div>
      )}
    </VortexModal>
  );
};

interface SatXmlModalProps {
  isOpen: boolean;
  onClose: () => void;
  xmlForm: GenerateElectronicSatXmlPayload;
  setXmlForm: React.Dispatch<React.SetStateAction<GenerateElectronicSatXmlPayload>>;
  fiscalYear: number;
  periodNumber: number;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const ElectronicAccountingSatXmlModal: React.FC<SatXmlModalProps> = ({
  isOpen,
  onClose,
  xmlForm,
  setXmlForm,
  fiscalYear,
  periodNumber,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Generador de XML SAT Anexo 24 (Contabilidad Electrónica)')}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
            Tipo de Archivo SAT
          </label>
          <VortexSelect
            value={xmlForm.xmlType}
            onChange={(val) => setXmlForm({ ...xmlForm, xmlType: val })}
            size="sm"
            options={[
              { value: 'BALANZA_COMPROBACION', label: 'Balanza de Comprobación (Anexo 24)' },
              { value: 'CATALOGO_CUENTAS', label: 'Catálogo de Cuentas Contables (Anexo 24)' },
              { value: 'POLIZAS_PERIODO', label: 'Pólizas del Periodo con UUIDs (Anexo 24)' },
            ]}
          />
        </div>
        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
            RFC del Contribuyente
          </label>
          <VortexInput
            value={xmlForm.rfc}
            onChange={(val) => setXmlForm({ ...xmlForm, rfc: val })}
            size="sm"
          />
        </div>
        <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg text-xs text-[var(--vtx-textMuted)] space-y-1">
          <div>
            Ejercicio: <strong className="text-[var(--vtx-textPrimary)]">{fiscalYear}</strong>
          </div>
          <div>
            Periodo (Mes):{' '}
            <strong className="text-[var(--vtx-textPrimary)]">
              {periodNumber.toString().padStart(2, '0')}
            </strong>
          </div>
          <div>
            Versión Técnica SAT: <strong className="text-[var(--vtx-textPrimary)]">1.3 Estándar Oficial</strong>
          </div>
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Generar Archivo XML
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
