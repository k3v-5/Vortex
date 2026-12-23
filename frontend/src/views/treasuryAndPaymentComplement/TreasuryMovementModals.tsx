import React from 'react';
import { CheckCircle2 } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import {
  CreateBankMovementPayload,
  ReconcileBankMovementPayload,
  BankMovementDetails,
  BankMovementSummary,
  BankAccountSummary,
} from './types';

interface CreateBankMovementModalProps {
  isOpen: boolean;
  onClose: () => void;
  newMovement: CreateBankMovementPayload;
  setNewMovement: React.Dispatch<React.SetStateAction<CreateBankMovementPayload>>;
  accounts: BankAccountSummary[];
  onSubmit: (e?: React.FormEvent | React.MouseEvent) => void;
  loading: boolean;
}

export const CreateBankMovementModal: React.FC<CreateBankMovementModalProps> = ({
  isOpen,
  onClose,
  newMovement,
  setNewMovement,
  accounts,
  onSubmit,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Registrar Movimiento Bancario"
      subtitle="Transacción contable en tesorería y ajuste de saldo"
      maxWidthClass="max-w-md"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={onSubmit}
            loading={loading} disabled={loading}
          >
            Aplicar Movimiento
          </VortexButton>
        </div>
      }
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <VortexSelect
            label="Cuenta Origen / Destino"
            value={newMovement.bankAccountId.toString()}
            onChange={(val) => setNewMovement({ ...newMovement, bankAccountId: parseInt(val) || 1 })}
            required
            options={accounts.map((a) => ({
              label: `${a.bankName} - ${a.alias}`,
              value: a.id.toString(),
            }))}
          />
          <VortexSelect
            label={t('Tipo de Movimiento')}
            value={newMovement.movementType}
            onChange={(val) =>
              setNewMovement({
                ...newMovement,
                movementType: val as 'INGRESO' | 'EGRESO',
                category: val === 'INGRESO' ? 'COBRO_CLIENTE' : 'PAGO_LIQUIDACION',
              })
            }
            options={[
              { label: 'Ingreso (Abono a Cuenta)', value: 'INGRESO' },
              { label: 'Egreso (Cargo a Cuenta)', value: 'EGRESO' },
            ]}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexSelect
            label={t('Categoría')}
            value={newMovement.category}
            onChange={(val) => setNewMovement({ ...newMovement, category: val })}
            options={
              newMovement.movementType === 'INGRESO'
                ? [
                    { label: 'Cobro de Factura / Cliente', value: 'COBRO_CLIENTE' },
                    { label: 'Anticipo de Cliente', value: 'ANTICIPO_CLIENTE' },
                    { label: 'Traspaso entre Cuentas', value: 'TRANSFERENCIA_ENTRANTE' },
                  ]
                : [
                    { label: 'Pago de Liquidación', value: 'PAGO_LIQUIDACION' },
                    { label: 'Dispersión de Nómina', value: 'DISPERSION_NOMINA' },
                    { label: 'Pago a Proveedores', value: 'PAGO_PROVEEDOR' },
                    { label: 'Comisiones Bancarias / Impuestos', value: 'COMISION_BANCARIA' },
                  ]
            }
          />
          <VortexInput
            label="Importe (MXN)"
            type="number"
            step="0.01"
            placeholder="0.00"
            value={newMovement.amount ? newMovement.amount.toString() : ''}
            onChange={(val) => setNewMovement({ ...newMovement, amount: parseFloat(val) || 0 })}
            className="font-mono font-bold"
            required
          />
        </div>

        <VortexInput
          label="Concepto Operativo"
          type="text"
          placeholder={t('Ej. Cobro de flete Mty-Laredo factura A-101')}
          value={newMovement.concept}
          onChange={(val) => setNewMovement({ ...newMovement, concept: val })}
          required
        />

        <VortexInput
          label="Referencia Bancaria / Rastreo SPEI"
          type="text"
          placeholder="SPEI-771239841"
          value={newMovement.referenceNumber}
          onChange={(val) => setNewMovement({ ...newMovement, referenceNumber: val })}
          className="font-mono"
          required
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Tercero / Beneficiario"
            type="text"
            placeholder="Nombre de cliente o proveedor"
            value={newMovement.beneficiaryOrClientName || ''}
            onChange={(val) => setNewMovement({ ...newMovement, beneficiaryOrClientName: val })}
          />
          <VortexInput
            label={t('RFC')}
            type="text"
            placeholder="RFC oficial"
            value={newMovement.beneficiaryRfc || ''}
            onChange={(val) => setNewMovement({ ...newMovement, beneficiaryRfc: val.toUpperCase() })}
            className="font-mono uppercase"
          />
        </div>
      </form>
    </VortexModal>
  );
};

interface ReconcileBankMovementModalProps {
  isOpen: boolean;
  onClose: () => void;
  movement: BankMovementSummary | null;
  reconcileData: ReconcileBankMovementPayload;
  setReconcileData: React.Dispatch<React.SetStateAction<ReconcileBankMovementPayload>>;
  onSubmit: (e?: React.FormEvent | React.MouseEvent) => void;
  loading: boolean;
  tokens: any;
}

export const ReconcileBankMovementModal: React.FC<ReconcileBankMovementModalProps> = ({
  isOpen,
  onClose,
  movement,
  reconcileData,
  setReconcileData,
  onSubmit,
  loading,
  tokens,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !movement) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Conciliar Movimiento Bancario')}
      subtitle={`Folio: ${movement.movementFolio}`}
      maxWidthClass="max-w-sm"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={onSubmit}
            loading={loading} disabled={loading}
          >
            Confirmar Conciliación
          </VortexButton>
        </div>
      }
    >
      <div
        className="p-3 rounded-[6px] border text-xs space-y-1 mb-4"
        style={{
          backgroundColor: tokens.bgElevated,
          borderColor: tokens.borderDefault,
        }}
      >
        <div className="flex justify-between">
          <span style={{ color: tokens.textSecondary }}>Importe:</span>
          <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
            ${movement.amount.toLocaleString('en-US', { minimumFractionDigits: 2 })}
          </span>
        </div>
        <div className="flex justify-between">
          <span style={{ color: tokens.textSecondary }}>Referencia:</span>
          <span className="font-mono" style={{ color: tokens.textPrimary }}>
            {movement.referenceNumber}
          </span>
        </div>
      </div>

      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <VortexInput
          label="Folio de Estado de Cuenta Bancario"
          type="text"
          placeholder="Ej. STMT-BBVA-2026-02"
          value={reconcileData.bankStatementFolio}
          onChange={(val) => setReconcileData({ ...reconcileData, bankStatementFolio: val })}
          className="font-mono"
          required
        />

        <VortexInput
          label="Fecha del Extracto Bancario"
          type="date"
          value={reconcileData.bankStatementDateUtc}
          onChange={(val) => setReconcileData({ ...reconcileData, bankStatementDateUtc: val })}
          required
        />

        <VortexTextarea
          label="Notas de Auditoría de Conciliación"
          placeholder="Observaciones de auditoría o confirmación contable..."
          value={reconcileData.notes || ''}
          onChange={(val) => setReconcileData({ ...reconcileData, notes: val })}
          rows={2}
        />
      </form>
    </VortexModal>
  );
};

interface BankMovementDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  movement: BankMovementDetails | null;
  tokens: any;
}

export const BankMovementDetailModal: React.FC<BankMovementDetailModalProps> = ({
  isOpen,
  onClose,
  movement,
  tokens,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !movement) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={`Detalle del Movimiento: ${movement.movementFolio}`}
      subtitle={`Referencia: ${movement.referenceNumber}`}
      maxWidthClass="max-w-md"
      footer={
        <div className="flex justify-end">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cerrar')}
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-3 text-xs">
        <div className="grid grid-cols-2 gap-2">
          <div className="p-2 rounded-[4px]" style={{ backgroundColor: tokens.bgElevated }}>
            <span style={{ color: tokens.textSecondary }}>{t('Tipo:')}</span>
            <div className="font-bold" style={{ color: tokens.textPrimary }}>{movement.movementType}</div>
          </div>
          <div className="p-2 rounded-[4px]" style={{ backgroundColor: tokens.bgElevated }}>
            <span style={{ color: tokens.textSecondary }}>{t('Categoría:')}</span>
            <div className="font-bold" style={{ color: tokens.textPrimary }}>{movement.category}</div>
          </div>
          <div className="p-2 rounded-[4px]" style={{ backgroundColor: tokens.bgElevated }}>
            <span style={{ color: tokens.textSecondary }}>Importe:</span>
            <div className="font-mono font-bold text-sm" style={{ color: tokens.accentPrimary }}>
              ${movement.amount.toLocaleString('en-US', { minimumFractionDigits: 2 })} {movement.currency}
            </div>
          </div>
          <div className="p-2 rounded-[4px]" style={{ backgroundColor: tokens.bgElevated }}>
            <span style={{ color: tokens.textSecondary }}>Referencia / Rastreo SPEI:</span>
            <div className="font-mono font-bold" style={{ color: tokens.textPrimary }}>{movement.referenceNumber}</div>
          </div>
          <div className="col-span-2 p-2 rounded-[4px]" style={{ backgroundColor: tokens.bgElevated }}>
            <span style={{ color: tokens.textSecondary }}>{t('Concepto:')}</span>
            <div className="font-medium" style={{ color: tokens.textPrimary }}>{movement.concept}</div>
          </div>
          {movement.beneficiaryOrClientName && (
            <div className="col-span-2 p-2 rounded-[4px]" style={{ backgroundColor: tokens.bgElevated }}>
              <span style={{ color: tokens.textSecondary }}>Beneficiario / Tercero:</span>
              <div className="font-medium" style={{ color: tokens.textPrimary }}>
                {movement.beneficiaryOrClientName} ({movement.beneficiaryRfc || 'Sin RFC'})
              </div>
            </div>
          )}
        </div>

        {movement.isReconciled && (
          <div
            className="p-3 border rounded-[6px] space-y-1"
            style={{
              backgroundColor: tokens.semanticOkBg,
              borderColor: tokens.semanticOkBorder,
              color: tokens.semanticOkText,
            }}
          >
            <p className="font-bold flex items-center gap-1">
              <CheckCircle2 className="w-3.5 h-3.5" />
              Movimiento Conciliado
            </p>
            <p>Folio Estado de Cuenta: {movement.bankStatementFolio}</p>
            <p>Auditado por: {movement.reconciledBy || 'AUDITOR'}</p>
          </div>
        )}
      </div>
    </VortexModal>
  );
};
