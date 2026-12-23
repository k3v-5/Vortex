import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton, useVortexI18n } from '../../components/vortex';
import {
  PettyCashFundDto,
  RegisterExtraordinaryExpensePayload,
  InterFundTransferPayload,
  AuthTargetInfo
} from './types';

interface PettyCashApprovalAndTransferModalsProps {
  showExpenseModal: boolean;
  setShowExpenseModal: (show: boolean) => void;
  expenseForm: RegisterExtraordinaryExpensePayload;
  setExpenseForm: (form: RegisterExtraordinaryExpensePayload) => void;
  handleSaveExpense: (e: React.FormEvent) => void;

  showTransferModal: boolean;
  setShowTransferModal: (show: boolean) => void;
  transferForm: InterFundTransferPayload;
  setTransferForm: (form: InterFundTransferPayload) => void;
  handleSaveTransfer: (e: React.FormEvent) => void;
  funds: PettyCashFundDto[];

  showAuthModal: boolean;
  setShowAuthModal: (show: boolean) => void;
  authTarget: AuthTargetInfo | null;
  authApproved: boolean;
  authNotes: string;
  setAuthNotes: (notes: string) => void;
  handleExecuteAuthorization: (e: React.FormEvent) => void;
}

export const PettyCashApprovalAndTransferModals: React.FC<PettyCashApprovalAndTransferModalsProps> = ({
  showExpenseModal,
  setShowExpenseModal,
  expenseForm,
  setExpenseForm,
  handleSaveExpense,
  showTransferModal,
  setShowTransferModal,
  transferForm,
  setTransferForm,
  handleSaveTransfer,
  funds,
  showAuthModal,
  setShowAuthModal,
  authTarget,
  authApproved,
  authNotes,
  setAuthNotes,
  handleExecuteAuthorization
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showExpenseModal}
        onClose={() => setShowExpenseModal(false)}
        title="Reportar Gasto por Incidencia en Carretera"
      >
        <form onSubmit={handleSaveExpense} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Folio de Viaje / Bitácora *"
              required
              value={expenseForm.tripFolio || ''}
              onChange={val => setExpenseForm({ ...expenseForm, tripFolio: val })}
              placeholder="Ej. VIAJE-2026-802"
            />
            <VortexInput
              label="Número Económico de Unidad *"
              required
              value={expenseForm.vehicleEconomicNumber}
              onChange={val => setExpenseForm({ ...expenseForm, vehicleEconomicNumber: val })}
              placeholder="Ej. TR-450"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Operador Asignado *"
              required
              value={expenseForm.driverName}
              onChange={val => setExpenseForm({ ...expenseForm, driverName: val })}
              placeholder="Ej. Raúl Gómez Sánchez"
            />
            <VortexSelect
              label="Categoría de Incidencia *"
              value={expenseForm.expenseCategory}
              onChange={val => setExpenseForm({ ...expenseForm, expenseCategory: String(val) })}
              options={[
                { value: 'MANIOBRA', label: 'Maniobra / Carga y Descarga' },
                { value: 'BASCULA', label: 'Pesaje en Báscula Carretera' },
                { value: 'GARITA', label: 'Revisión Aduanal / Cruce Fronterizo' },
                { value: 'MULTA', label: 'Multa / Infracción Vial' },
                { value: 'CORRALON', label: 'Corralón / Arrastre de Grúa' },
                { value: 'REPARACION', label: 'Auxilio Vial de Emergencia' }
              ]}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Monto del Gasto (MXN) *"
              type="number"
              step={0.01}
              required
              value={expenseForm.amount}
              onChange={val => setExpenseForm({ ...expenseForm, amount: Number(val) })}
            />
            <VortexInput
              label="Ubicación / Kilómetro en Carretera"
              value={expenseForm.highwayLocationOrZone || ''}
              onChange={val => setExpenseForm({ ...expenseForm, highwayLocationOrZone: val })}
              placeholder={t('Ej. Autopista México-QRO Km 140')}
            />
          </div>

          <VortexTextarea
            label="Justificación Operativa *"
            required
            rows={3}
            value={expenseForm.justification}
            onChange={val => setExpenseForm({ ...expenseForm, justification: val })}
            placeholder={t('Explique detalladamente el motivo de la contingencia en carretera...')}
          />

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowExpenseModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="cryo" type="submit">Registrar Gasto</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showTransferModal}
        onClose={() => setShowTransferModal(false)}
        title="Traspaso de Saldo entre Fondos"
      >
        <form onSubmit={handleSaveTransfer} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label="Fondo Origen *"
              required
              value={transferForm.sourceFundId}
              onChange={val => setTransferForm({ ...transferForm, sourceFundId: Number(val) })}
              options={funds.map(f => ({
                value: f.id,
                label: `${f.fundCode} ($${f.currentBalance.toLocaleString('es-MX')} disp.)`
              }))}
            />
            <VortexSelect
              label="Fondo Destino *"
              required
              value={transferForm.targetFundId}
              onChange={val => setTransferForm({ ...transferForm, targetFundId: Number(val) })}
              options={funds.map(f => ({
                value: f.id,
                label: `${f.fundCode} ($${f.currentBalance.toLocaleString('es-MX')} disp.)`
              }))}
            />
          </div>

          <VortexInput
            label="Monto a Traspasar (MXN) *"
            type="number"
            step={0.01}
            required
            min={1}
            value={transferForm.transferAmount}
            onChange={val => setTransferForm({ ...transferForm, transferAmount: Number(val) })}
          />

          <VortexInput
            label="Motivo del Traspaso *"
            required
            value={transferForm.reason}
            onChange={val => setTransferForm({ ...transferForm, reason: val })}
            placeholder={t('Ej. Apoyo extraordinario por incremento de cruces aduanales')}
          />

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowTransferModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Ejecutar Traspaso</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showAuthModal}
        onClose={() => setShowAuthModal(false)}
        title={authApproved ? 'Autorizar Movimiento' : 'Rechazar Movimiento'}
      >
        <form onSubmit={handleExecuteAuthorization} className="space-y-4">
          <p className="text-sm text-[var(--vtx-textPrimary)]">
            ¿Confirma que desea <strong>{authApproved ? 'APROBAR' : 'RECHAZAR'}</strong> la siguiente transacción?
          </p>
          <div className="p-3 rounded-lg bg-[var(--vtx-bgSubtle)] text-xs text-[var(--vtx-textSecondary)]">
            {authTarget?.description}
          </div>

          <VortexTextarea
            label="Notas y Justificación Operativa del Dictamen"
            rows={3}
            value={authNotes}
            onChange={val => setAuthNotes(val)}
            placeholder="Observaciones adicionales de auditoría..."
          />

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowAuthModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton
              variant={authApproved ? 'primary' : 'danger'}
              type="submit"
            >
              {authApproved ? 'Confirmar Aprobación' : 'Confirmar Rechazo'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
