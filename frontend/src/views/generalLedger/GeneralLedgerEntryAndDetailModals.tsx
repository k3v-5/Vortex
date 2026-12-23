import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import type {
  JournalEntryDetailDto,
  JournalEntryType,
} from '../../types/modular-engine';
import type { NewEntryFormState } from './types';
import { detailItemColumns } from './generalLedgerColumns';

interface GeneralLedgerEntryAndDetailModalsProps {
  newEntryModalOpen: boolean;
  setNewEntryModalOpen: (open: boolean) => void;
  newEntryForm: NewEntryFormState;
  setNewEntryForm: React.Dispatch<React.SetStateAction<NewEntryFormState>>;
  handleCreateEntry: (e: React.FormEvent) => Promise<void>;
  detailEntryModal: JournalEntryDetailDto | null;
  setDetailEntryModal: (detail: JournalEntryDetailDto | null) => void;
}

export const GeneralLedgerEntryAndDetailModals: React.FC<GeneralLedgerEntryAndDetailModalsProps> = ({
  newEntryModalOpen,
  setNewEntryModalOpen,
  newEntryForm,
  setNewEntryForm,
  handleCreateEntry,
  detailEntryModal,
  setDetailEntryModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {newEntryModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setNewEntryModalOpen(false)}
          title={<>Captura de Póliza Contable (Partida Doble)</>}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateEntry} className="space-y-4 text-sm">
            <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
              <div>
                <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">{t('Serie')}</label>
                <VortexInput
                  value={newEntryForm.series}
                  onChange={(val) => setNewEntryForm((prev) => ({ ...prev, series: val }))}
                  required
                />
              </div>
              <div>
                <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">Tipo de Póliza</label>
                <VortexSelect
                  value={String(newEntryForm.entryType)}
                  onChange={(val) =>
                    setNewEntryForm((prev) => ({
                      ...prev,
                      entryType: Number(val) as JournalEntryType,
                    }))
                  }
                  options={[
                    { value: '1', label: '1 - Póliza de Ingreso' },
                    { value: '2', label: '2 - Póliza de Egreso' },
                    { value: '3', label: '3 - Póliza de Diario' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">{t('Fecha')}</label>
                <VortexInput
                  type="date"
                  value={newEntryForm.entryDateUtc}
                  onChange={(val) => setNewEntryForm((prev) => ({ ...prev, entryDateUtc: val }))}
                  required
                />
              </div>
            </div>

            <div>
              <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">Concepto General</label>
              <VortexInput
                value={newEntryForm.concept}
                onChange={(val) => setNewEntryForm((prev) => ({ ...prev, concept: val }))}
                required
              />
            </div>

            <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderStrong)] space-y-3">
              <h4 className="text-xs font-bold text-[var(--vtx-semanticCryoText)] uppercase">Partida 1 (Cargo / Debe)</h4>
              <div className="grid grid-cols-1 sm:grid-cols-3 gap-2">
                <VortexInput
                  placeholder={t('Cuenta (ej. 601.01.001)')}
                  value={newEntryForm.itemAccount1}
                  onChange={(val) => setNewEntryForm((prev) => ({ ...prev, itemAccount1: val }))}
                  required
                />
                <VortexInput
                  placeholder="Nombre Cuenta"
                  value={newEntryForm.itemName1}
                  onChange={(val) => setNewEntryForm((prev) => ({ ...prev, itemName1: val }))}
                  required
                />
                <VortexInput
                  type="number"
                  step="0.01"
                  placeholder={t('Importe Cargo')}
                  value={String(newEntryForm.itemDebit1)}
                  onChange={(val) =>
                    setNewEntryForm((prev) => ({
                      ...prev,
                      itemDebit1: Number(val) || 0,
                    }))
                  }
                  required
                />
              </div>

              <h4 className="text-xs font-bold text-[var(--vtx-semanticCryoText)] uppercase pt-2">Partida 2 (Abono / Haber)</h4>
              <div className="grid grid-cols-1 sm:grid-cols-3 gap-2">
                <VortexInput
                  placeholder={t('Cuenta (ej. 102.01.001)')}
                  value={newEntryForm.itemAccount2}
                  onChange={(val) => setNewEntryForm((prev) => ({ ...prev, itemAccount2: val }))}
                  required
                />
                <VortexInput
                  placeholder="Nombre Cuenta"
                  value={newEntryForm.itemName2}
                  onChange={(val) => setNewEntryForm((prev) => ({ ...prev, itemName2: val }))}
                  required
                />
                <VortexInput
                  type="number"
                  step="0.01"
                  placeholder={t('Importe Abono')}
                  value={String(newEntryForm.itemCredit2)}
                  onChange={(val) =>
                    setNewEntryForm((prev) => ({
                      ...prev,
                      itemCredit2: Number(val) || 0,
                    }))
                  }
                  required
                />
              </div>
            </div>

            <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderStrong)] space-y-2">
              <div className="flex items-center justify-between">
                <h4 className="text-xs font-bold text-[var(--vtx-semanticWarnText)] uppercase">
                  Cruce Fiscal SAT (CFDI UUID 36 caracteres)
                </h4>
              </div>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-2">
                <VortexInput
                  placeholder="UUID Fiscal (ej. E5A34491-098F-4B1A-932F-55AA98007788)"
                  value={newEntryForm.fiscalUuid}
                  onChange={(val) => setNewEntryForm((prev) => ({ ...prev, fiscalUuid: val }))}
                />
                <VortexInput
                  placeholder={t('RFC Emisor')}
                  value={newEntryForm.issuerRfc}
                  onChange={(val) => setNewEntryForm((prev) => ({ ...prev, issuerRfc: val }))}
                />
              </div>
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setNewEntryModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Póliza Contable
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {detailEntryModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setDetailEntryModal(null)}
          title={<>Detalle de Póliza: {detailEntryModal.summary.folio}</>}
          maxWidthClass="max-w-3xl"
        >
          <div className="space-y-3">
            <div className="bg-[var(--vtx-bgSurface)] p-3 rounded-lg border border-[var(--vtx-borderStrong)] text-xs space-y-1">
              <p>
                <span className="text-[var(--vtx-textMuted)]">{t('Concepto:')}</span>{' '}
                <span className="text-[var(--vtx-textPrimary)] font-medium">{detailEntryModal.summary.concept}</span>
              </p>
              <p>
                <span className="text-[var(--vtx-textMuted)]">Sello Criptográfico Control:</span>{' '}
                <code className="text-[var(--vtx-semanticCryoText)] font-mono break-all">
                  {detailEntryModal.summary.cryptographicHash}
                </code>
              </p>
            </div>

            <h4 className="font-bold text-[var(--vtx-textPrimary)] text-sm">Partidas Contables (Asientos)</h4>
            <VortexDataTable
              columns={detailItemColumns}
              data={detailEntryModal.items}
              emptyMessage="Sin partidas contables"
            />
            <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-2.5 rounded border border-[var(--vtx-borderStrong)] font-mono font-bold text-xs">
              <span className="text-[var(--vtx-textSecondary)]">TOTALES:</span>
              <div className="space-x-4">
                <span className="text-[var(--vtx-semanticOkText)]">
                  Debe: ${detailEntryModal.summary.totalDebits.toFixed(2)}
                </span>
                <span className="text-[var(--vtx-semanticCryoText)]">
                  Haber: ${detailEntryModal.summary.totalCredits.toFixed(2)}
                </span>
              </div>
            </div>

            {detailEntryModal.vouchers.length > 0 && (
              <>
                <h4 className="font-bold text-[var(--vtx-textPrimary)] text-sm pt-2">
                  Comprobantes Fiscales Digitales Asociados (SAT Anexo 24)
                </h4>
                <div className="bg-[var(--vtx-bgSurface)] p-3 rounded-lg border border-[var(--vtx-borderStrong)] text-xs space-y-2">
                  {detailEntryModal.vouchers.map((v) => (
                    <div
                      key={v.id}
                      className="flex justify-between items-center border-b border-[var(--vtx-borderDefault)] pb-1.5 last:border-0 last:pb-0"
                    >
                      <div>
                        <p className="font-mono text-[var(--vtx-semanticCryoText)] font-bold">UUID: {v.fiscalUuid}</p>
                        <p className="text-[var(--vtx-textMuted)] text-[11px]">
                          Emisor: {v.issuerRfc} | Receptor: {v.receiverRfc}
                        </p>
                      </div>
                      <div className="text-right">
                        <p className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
                          ${v.amount.toFixed(2)}
                        </p>
                        <p className="text-[var(--vtx-textMuted)] text-[10px]">
                          {new Date(v.voucherDateUtc).toLocaleDateString('es-MX')}
                        </p>
                      </div>
                    </div>
                  ))}
                </div>
              </>
            )}
          </div>
        </VortexModal>
      )}
    </>
  );
};
