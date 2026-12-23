import React from 'react';
import type {
  CreateManeuverVoucherDto,
  ExtraordinaryExpenseDto,
} from './types';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';

interface NewVoucherModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateManeuverVoucherDto;
  setForm: React.Dispatch<React.SetStateAction<CreateManeuverVoucherDto>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const NewVoucherModal: React.FC<NewVoucherModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Emitir Vale de Maniobra</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <VortexInput
          label="Proveedor de Maniobras"
          required
          value={form.vendorName}
          onChange={(val) => setForm({ ...form, vendorName: val })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Importe ($ MXN)"
            type="number"
            step="0.01"
            required
            value={String(form.amount)}
            onChange={(val) => setForm({ ...form, amount: Number(val) || 0 })}
          />
          <VortexInput
            label="Patio Base"
            value={form.baseLocationCode}
            onChange={(val) => setForm({ ...form, baseLocationCode: val })}
          />
        </div>

        <VortexInput
          label={t('Operador Asignado')}
          required
          value={form.driverFullName}
          onChange={(val) => setForm({ ...form, driverFullName: val })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Tractor / Unidad"
            required
            value={form.tractorUnitCode}
            onChange={(val) => setForm({ ...form, tractorUnitCode: val })}
          />
          <VortexInput
            label={t('Folio de Viaje')}
            value={form.tripFolio}
            onChange={(val) => setForm({ ...form, tripFolio: val })}
          />
        </div>

        <VortexTextarea
          label="Justificación de la Maniobra"
          rows={2}
          required
          value={form.comments}
          onChange={(val) => setForm({ ...form, comments: val })}
        />

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            
            {t('Emitir Vale')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface GenerateReceiptModalProps {
  isOpen: boolean;
  onClose: () => void;
  expenses: ExtraordinaryExpenseDto[];
  selectedDriver: string;
  setSelectedDriver: (driver: string) => void;
  receiptNotes: string;
  setReceiptNotes: (notes: string) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const GenerateReceiptModal: React.FC<GenerateReceiptModalProps> = ({
  isOpen,
  onClose,
  expenses,
  selectedDriver,
  setSelectedDriver,
  receiptNotes,
  setReceiptNotes,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  const driversList = Array.from(new Set(expenses.map((x) => x.driverFullName)));
  const authorizedCount = expenses.filter(
    (x) => x.driverFullName === selectedDriver && x.status === 2 && !x.receiptGenerated
  ).length;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Generar Recibo de Liquidación</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <VortexSelect
          label="Operador a Liquidar"
          value={selectedDriver}
          onChange={(val) => setSelectedDriver(val)}
          options={driversList.map((driver) => ({
            value: driver,
            label: driver,
          }))}
        />

        <div className="p-3 bg-[var(--vtx-bgSubtle)] rounded-lg text-xs space-y-1 border border-[var(--vtx-borderDefault)]">
          <div className="text-[var(--vtx-textSecondary)]">Gastos autorizados listos para incluir:</div>
          <div className="font-bold text-[var(--vtx-textPrimary)]">
            {authorizedCount} movimientos
          </div>
        </div>

        <VortexTextarea
          label={t('Comentarios')}
          rows={2}
          value={receiptNotes}
          onChange={(val) => setReceiptNotes(val)}
        />

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Generar y Firmar Recibo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
