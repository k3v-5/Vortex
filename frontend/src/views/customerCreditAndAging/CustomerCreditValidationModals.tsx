import React from 'react';
import { Ban, CheckCircle2, ShieldCheck } from 'lucide-react';
import {
  useVortexTheme,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexStatusBadge,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { CustomerCreditState, CustomerCreditOperations } from './customerCreditTypes';
import { PendingCustomerInvoice } from '../../types/modular-engine';

interface CustomerCreditValidationModalsProps {
  state: CustomerCreditState;
  operations: CustomerCreditOperations;
}

export const CustomerCreditValidationModals: React.FC<CustomerCreditValidationModalsProps> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { customers, loading } = state;
  const {
    showInvoicesModal,
    setShowInvoicesModal,
    selectedCustomerInvoices,
    selectedCustomerName,
    showValidateModal,
    setShowValidateModal,
    validateCustomerId,
    setValidateCustomerId,
    validateAmount,
    setValidateAmount,
    validationResult,
    setValidationResult,
    handleValidateCredit,
  } = operations;

  return (
    <>
      {/* Modal: Facturas Pendientes */}
      {showInvoicesModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowInvoicesModal(false)}
          title={t('Facturas Pendientes por Cobrar')}
          subtitle={selectedCustomerName}
          maxWidthClass="max-w-lg"
          footer={
            <div className="flex justify-end">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowInvoicesModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          }
        >
          <VortexDataTable<PendingCustomerInvoice>
            data={selectedCustomerInvoices}
            rowKey="invoiceId"
            emptyMessage="El cliente no cuenta con facturas pendientes por cobrar."
            columns={[
              {
                key: 'folio',
                header: 'Folio',
                render: (inv) => (
                  <span className="font-mono font-semibold" style={{ color: tokens.textPrimary }}>
                    {inv.folio}
                  </span>
                ),
              },
              {
                key: 'issueDateUtc',
                header: 'Fecha de Emisión',
                render: (inv) => (
                  <span style={{ color: tokens.textSecondary }}>
                    {new Date(inv.issueDateUtc).toLocaleDateString()}
                  </span>
                ),
              },
              {
                key: 'total',
                header: 'Total Factura',
                align: 'right',
                render: (inv) => (
                  <span className="font-medium" style={{ color: tokens.textPrimary }}>
                    ${inv.total.toLocaleString('en-US', { minimumFractionDigits: 2 })}
                  </span>
                ),
              },
              {
                key: 'pendingBalance',
                header: 'Saldo Pendiente',
                align: 'right',
                render: (inv) => (
                  <span className="font-bold" style={{ color: tokens.semanticCritText }}>
                    ${inv.pendingBalance.toLocaleString('en-US', { minimumFractionDigits: 2 })}
                  </span>
                ),
              },
              {
                key: 'daysOverdue',
                header: 'Días de Vencimiento',
                align: 'center',
                render: (inv) =>
                  inv.isOverdue ? (
                    <span style={{ color: tokens.semanticCritText }} className="font-bold font-mono text-xs">
                      +{inv.daysOverdue} días
                    </span>
                  ) : (
                    <span style={{ color: tokens.semanticOkText }} className="font-mono text-xs">
                      Al Corriente
                    </span>
                  ),
              },
              {
                key: 'status',
                header: 'Estatus',
                align: 'center',
                render: (inv) => <VortexStatusBadge status={inv.status} size="sm" />,
              },
            ]}
          />
        </VortexModal>
      )}

      {/* Modal: Simulación de Crédito */}
      {showValidateModal && (
        <VortexModal
          isOpen={true}
          onClose={() => {
            setShowValidateModal(false);
            setValidationResult(null);
          }}
          title="Simulación de Reglas de Crédito Previa a Despacho"
          subtitle="Verificar disponibilidad de crédito del cliente frente a las políticas de la empresa"
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => {
                  setShowValidateModal(false);
                  setValidationResult(null);
                }}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                Cliente Solicitante
              </label>
              <VortexSelect
                value={validateCustomerId.toString()}
                onChange={(val) => setValidateCustomerId(Number(val))}
                options={[
                  { value: '0', label: 'Seleccione un cliente...' },
                  ...customers.map((c) => ({
                    value: c.id.toString(),
                    label: `${c.customerCode} - ${c.legalName}`,
                  })),
                ]}
              />
            </div>

            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                Monto del Pedido / Flete (MXN)
              </label>
              <VortexInput
                type="number"
                step="1000"
                min="1"
                value={validateAmount.toString()}
                onChange={(val) => setValidateAmount(parseFloat(val) || 0)}
                className="font-bold font-mono"
              />
            </div>

            <VortexButton
              variant="primary"
              size="md"
              icon={ShieldCheck}
              onClick={handleValidateCredit}
              loading={loading} disabled={loading || !validateCustomerId}
            >
              Evaluar Regla de Crédito
            </VortexButton>

            {validationResult && (
              <div
                className="p-4 rounded-[6px] border mt-3 space-y-2"
                style={{
                  backgroundColor: validationResult.isApproved ? tokens.semanticOkBg : tokens.semanticCritBg,
                  borderColor: validationResult.isApproved ? tokens.semanticOkBorder : tokens.semanticCritBorder,
                  color: validationResult.isApproved ? tokens.semanticOkText : tokens.semanticCritText,
                }}
              >
                <div className="flex items-center gap-2 font-bold text-sm">
                  {validationResult.isApproved ? (
                    <CheckCircle2 className="h-5 w-5" />
                  ) : (
                    <Ban className="h-5 w-5" />
                  )}
                  <span>Determinación de Política: {validationResult.decision}</span>
                </div>
                <p className="text-xs">{validationResult.message}</p>

                <div
                  className="grid grid-cols-2 gap-2 text-xs pt-2 border-t"
                  style={{ borderColor: tokens.borderDefault }}
                >
                  <div>
                    Saldo Actual: <strong>${validationResult.currentBalance.toLocaleString('en-US')}</strong>
                  </div>
                  <div>
                    Límite Autorizado: <strong>${validationResult.creditLimit.toLocaleString('en-US')}</strong>
                  </div>
                  <div>
                    Disponible: <strong>${validationResult.availableCredit.toLocaleString('en-US')}</strong>
                  </div>
                  <div>
                    Vencido Detectado: <strong>${validationResult.overdueAmount.toLocaleString('en-US')}</strong>
                  </div>
                </div>

                {validationResult.blockingReasons.length > 0 && (
                  <div className="pt-2 text-xs">
                    <span className="font-semibold">Criterios de Bloqueo:</span>
                    <ul className="list-disc pl-4 space-y-0.5 mt-1">
                      {validationResult.blockingReasons.map((r, i) => (
                        <li key={i}>{r}</li>
                      ))}
                    </ul>
                  </div>
                )}
              </div>
            )}
          </div>
        </VortexModal>
      )}
    </>
  );
};
