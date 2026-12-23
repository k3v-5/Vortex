import React from 'react';
import { CheckCircle } from 'lucide-react';
import { ClientBillingRequirementDto, CommercialStatementItemDto } from '../../types/modular-engine';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexDataTable,
  VortexDataTableColumn,
  VortexEmptyState,
 useVortexI18n, } from '../../components/vortex';

interface CommercialPortalBillingTabProps {
  billingRequirement: ClientBillingRequirementDto | null;
  statements: CommercialStatementItemDto[];
  columns: VortexDataTableColumn<CommercialStatementItemDto>[];
}

export const CommercialPortalBillingTab: React.FC<CommercialPortalBillingTabProps> = ({
  billingRequirement,
  statements,
  columns,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div className="space-y-6">
      <div
        className="p-6 rounded-2xl"
        style={{
          background: tokens.bgElevated,
          border: `1px solid ${tokens.borderDefault}`,
        }}
      >
        <h3 className="text-lg font-bold mb-1" style={{ color: tokens.textPrimary }}>
          Requisitos de Timbrado Fiscal SAT CFDI 4.0
        </h3>
        <p className="text-sm mb-6" style={{ color: tokens.textMuted }}>
          Validaciones previas mandatorias antes de permitir la emisión de CFDI de ingreso para este cliente.
        </p>

        {billingRequirement ? (
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div
              className="p-4 rounded-xl"
              style={{
                background: tokens.bgSurface,
                border: `1px solid ${tokens.borderDefault}`,
              }}
            >
              <div className="text-xs font-semibold uppercase" style={{ color: tokens.textMuted }}>
                Orden de Compra (OC)
              </div>
              <div className="mt-2 flex items-center gap-2">
                {billingRequirement.requiresPurchaseOrderRef ? (
                  <span className="inline-flex items-center text-sm font-semibold" style={{ color: tokens.semanticOkText }}>
                    <CheckCircle className="w-4 h-4 mr-1" /> Requerida Obligatoria
                  </span>
                ) : (
                  <span className="text-sm" style={{ color: tokens.textMuted }}>{t('Opcional')}</span>
                )}
              </div>
            </div>

            <div
              className="p-4 rounded-xl"
              style={{
                background: tokens.bgSurface,
                border: `1px solid ${tokens.borderDefault}`,
              }}
            >
              <div className="text-xs font-semibold uppercase" style={{ color: tokens.textMuted }}>
                Acuse de Entrega (e-POD)
              </div>
              <div className="mt-2 flex items-center gap-2">
                {billingRequirement.requiresDeliveryProofPod ? (
                  <span className="inline-flex items-center text-sm font-semibold" style={{ color: tokens.semanticOkText }}>
                    <CheckCircle className="w-4 h-4 mr-1" /> Bloquear si no hay acuse
                  </span>
                ) : (
                  <span className="text-sm" style={{ color: tokens.textMuted }}>No requerido</span>
                )}
              </div>
            </div>

            <div
              className="p-4 rounded-xl"
              style={{
                background: tokens.bgSurface,
                border: `1px solid ${tokens.borderDefault}`,
              }}
            >
              <div className="text-xs font-semibold uppercase" style={{ color: tokens.textMuted }}>
                Addenda Fiscal SAT
              </div>
              <div className="mt-2">
                {billingRequirement.requiresXmlAddenda ? (
                  <div className="text-sm font-semibold" style={{ color: tokens.accentPrimary }}>
                    {billingRequirement.addendaIdentifier || 'Addenda XML Requerida'}
                  </div>
                ) : (
                  <span className="text-sm" style={{ color: tokens.textMuted }}>Sin Addenda</span>
                )}
              </div>
            </div>
          </div>
        ) : (
          <div className="text-sm" style={{ color: tokens.textMuted }}>
            Seleccione una cuenta para ver o configurar los requisitos fiscales de facturación.
          </div>
        )}
      </div>

      <VortexBlockShell
        title={t('Estado de Cuenta y Facturas Emitidas')}
        subtitle={t('Detalle de facturación CFDI 4.0, complementos de pago y saldos insolutos')}
      >
        {statements.length === 0 ? (
          <VortexEmptyState
            title="Sin facturas pendientes"
            description="Esta cuenta comercial no tiene facturas registradas en su estado de cuenta."
          />
        ) : (
          <VortexDataTable
            columns={columns}
            data={statements}
            emptyMessage="Esta cuenta comercial no tiene facturas registradas."
          />
        )}
      </VortexBlockShell>
    </div>
  );
};
