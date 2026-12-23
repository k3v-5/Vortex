import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import { CalendarCheck2 } from 'lucide-react';
import {
  useVortexTheme,
  useVortexI18n,
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
} from '../../components/vortex';
import { VendorContraReciboDto } from '../../types/modular-engine';
import { AccountsPayableState } from './useAccountsPayableState';
import { AccountsPayableOperations } from './useAccountsPayableOperations';

export interface AccountsPayableScheduleModalProps {
  state: AccountsPayableState;
  operations: AccountsPayableOperations;
}

export const AccountsPayableScheduleModal: React.FC<AccountsPayableScheduleModalProps> = ({
  state,
  operations,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();

  const {
    showScheduleModal,
    setShowScheduleModal,
    newSchedule,
    setNewSchedule,
    bankAccounts,
    availableCRForSchedule,
    loading,
  } = state;

  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && newSchedule.authorizedBy !== sessionAuthorizer) {
      setNewSchedule({ ...newSchedule, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, newSchedule.authorizedBy]);

  if (!showScheduleModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => setShowScheduleModal(false)}
      title={t('accountsPayable.modal.speiTitle', 'Programación de Lote de Dispersión SPEI')}
      subtitle={t('accountsPayable.modal.speiSubtitle', 'Consolidación de contra-recibos autorizados para transferencia bancaria masiva')}
      maxWidthClass="max-w-md"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => setShowScheduleModal(false)}
          >
            {t('common.cancel', 'Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            icon={CalendarCheck2}
            onClick={operations.handleCreateSchedule}
            loading={loading} disabled={loading}
          >
            {t('accountsPayable.confirmSchedule', 'Confirmar Programación SPEI')}
          </VortexButton>
        </div>
      }
    >
      <form onSubmit={operations.handleCreateSchedule} className="space-y-4 text-xs">
        <div>
          <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
            {t('accountsPayable.originBankAccount', 'Cuenta Bancaria de Origen')}
          </label>
          <VortexSelect
            value={newSchedule.bankAccountId.toString()}
            onChange={(val) => {
              const id = Number(val);
              const account = bankAccounts.find((a) => a.id === id);
              setNewSchedule({
                ...newSchedule,
                bankAccountId: id,
                bankAccountAlias: account ? `${account.bankName} ${account.alias} (${account.accountNumber})` : '',
              });
            }}
            options={[
              { value: '0', label: 'Seleccione cuenta bancaria...' },
              ...bankAccounts.filter((a) => a.isActive).map((a) => ({
                value: String(a.id),
                label: `${a.bankName} ${a.alias} (${a.accountNumber})`,
              })),
            ]}
          />
        </div>

        <div>
          <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
            {t('accountsPayable.scheduledDisbursementDate', 'Fecha de Dispersión Programada')}
          </label>
          <VortexInput
            type="date"
            required
            value={newSchedule.scheduledDateUtc}
            onChange={(val) => setNewSchedule({ ...newSchedule, scheduledDateUtc: val })}
          />
        </div>

        <div>
          <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
            {t('accountsPayable.authorizedBy', 'Autorizado Por')}
          </label>
          <VortexInput
            required
            readOnly
            disabled
            value={sessionAuthorizer}
          />
        </div>

        <div>
          <label className="block font-semibold mb-2" style={{ color: tokens.textPrimary }}>
            {t('accountsPayable.selectContrarecibos', 'Seleccionar Contra-Recibos para Dispersión:')}
          </label>
          <div
            className="max-h-48 overflow-y-auto space-y-2 p-2 rounded-[6px] border"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
          >
            {availableCRForSchedule.length === 0 ? (
              <div className="text-center py-4" style={{ color: tokens.textSecondary }}>
                {t('accountsPayable.noCrReady', 'No hay contra-recibos autorizados listos para dispersión.')}
              </div>
            ) : (
              availableCRForSchedule.map((cr: VendorContraReciboDto) => {
                const isSelected = newSchedule.contraReciboIds.includes(cr.id);
                return (
                  <div
                    key={cr.id}
                    className="flex items-center justify-between p-2 rounded-[4px] border transition"
                    style={{
                      backgroundColor: isSelected ? tokens.bgElevated : tokens.bgSurface,
                      borderColor: isSelected ? tokens.accentPrimary : tokens.borderDefault,
                    }}
                  >
                    <div className="flex items-center gap-2">
                      <VortexCheckbox
                        checked={isSelected}
                        onChange={(checked) => {
                          const ids = checked
                            ? [...newSchedule.contraReciboIds, cr.id]
                            : newSchedule.contraReciboIds.filter((id) => id !== cr.id);
                          setNewSchedule({ ...newSchedule, contraReciboIds: ids });
                        }}
                        label={
                          <div>
                            <strong style={{ color: tokens.textPrimary }}>{cr.folio}</strong> - {cr.vendorLegalName}
                          </div>
                        }
                      />
                    </div>
                    <span className="font-mono font-bold" style={{ color: tokens.semanticOkText }}>
                      ${cr.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  </div>
                );
              })
            )}
          </div>
        </div>
      </form>
    </VortexModal>
  );
};
