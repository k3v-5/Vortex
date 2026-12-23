import { CustomerSummary } from '../../types/modular-engine';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';

interface CustomerCreditColumnParams {
  tokens: any;
  setSelectedCustomerForBlock: (c: CustomerSummary) => void;
  setShowBlockModal: (show: boolean) => void;
  handleViewCustomerInvoices: (customerId: number, legalName: string) => void;
}

export const getCustomerCreditColumns = ({
  tokens,
  setSelectedCustomerForBlock,
  setShowBlockModal,
  handleViewCustomerInvoices,
}: CustomerCreditColumnParams) => [
  {
    key: 'customer',
    header: 'Código / Razón Social',
    render: (c: CustomerSummary) => (
      <div>
        <div className="font-semibold" style={{ color: tokens.textPrimary }}>
          {c.legalName}
        </div>
        <div className="text-[11px] flex items-center gap-2 mt-0.5" style={{ color: tokens.textSecondary }}>
          <span
            className="font-mono px-1 py-0.5 rounded-[3px]"
            style={{ backgroundColor: tokens.bgElevated }}
          >
            {c.customerCode}
          </span>
          <span>{c.tradeName}</span>
        </div>
      </div>
    ),
  },
  {
    key: 'taxProfile',
    header: 'Perfil Fiscal / RFC',
    render: (c: CustomerSummary) => (
      <div>
        <div className="font-mono text-xs font-semibold" style={{ color: tokens.textPrimary }}>
          {c.taxProfile?.rfc || 'SIN RFC'}
        </div>
        <div className="text-[11px]" style={{ color: tokens.textSecondary }}>
          Régimen {c.taxProfile?.fiscalRegime || '601'} • C.P. {c.taxProfile?.fiscalPostalCode || '01000'}
        </div>
      </div>
    ),
  },
  {
    key: 'creditLimit',
    header: 'Límite Autorizado',
    align: 'right' as const,
    render: (c: CustomerSummary) => (
      <span className="font-medium" style={{ color: tokens.textPrimary }}>
        ${(c.creditProfile?.creditLimit || 0).toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'currentBalance',
    header: 'Saldo Pendiente',
    align: 'right' as const,
    render: (c: CustomerSummary) => {
      const limit = c.creditProfile?.creditLimit || 0;
      const balance = c.creditProfile?.currentBalance || 0;
      const utilizationPct = limit > 0 ? Math.min(100, Math.round((balance / limit) * 100)) : 0;
      return (
        <div>
          <div className="font-bold" style={{ color: tokens.semanticCritText }}>
            ${balance.toLocaleString('en-US', { minimumFractionDigits: 2 })}
          </div>
          <div
            className="w-full rounded-full h-1 mt-1 overflow-hidden"
            style={{ backgroundColor: tokens.bgElevated }}
          >
            <div
              className="h-1 rounded-full"
              style={{
                width: `${utilizationPct}%`,
                backgroundColor:
                  utilizationPct > 90
                    ? tokens.semanticCritText
                    : utilizationPct > 70
                    ? tokens.semanticWarnText
                    : tokens.semanticOkText,
              }}
            />
          </div>
        </div>
      );
    },
  },
  {
    key: 'availableCredit',
    header: 'Crédito Disponible',
    align: 'right' as const,
    render: (c: CustomerSummary) => (
      <span className="font-bold" style={{ color: tokens.semanticOkText }}>
        ${(c.creditProfile?.availableCredit || 0).toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'creditDays',
    header: 'Plazo (Días)',
    align: 'center' as const,
    render: (c: CustomerSummary) => (
      <span
        className="px-2 py-0.5 rounded-[4px] font-mono text-[11px]"
        style={{
          backgroundColor: tokens.bgElevated,
          color: tokens.textPrimary,
        }}
      >
        {c.creditProfile?.creditDays || 30} días
      </span>
    ),
  },
  {
    key: 'isBlocked',
    header: 'Estatus de Crédito',
    align: 'center' as const,
    render: (c: CustomerSummary) =>
      c.creditProfile?.isCreditBlocked ? (
        <VortexStatusBadge status="PARADA ACTIVA" size="sm" />
      ) : (
        <VortexStatusBadge status="AUTORIZADO" size="sm" />
      ),
  },
  {
    key: 'actions',
    header: 'Acciones',
    align: 'center' as const,
    render: (c: CustomerSummary) => {
      const isBlocked = c.creditProfile?.isCreditBlocked || false;
      return (
        <div className="space-x-1.5 whitespace-nowrap">
          <VortexButton
            variant={isBlocked ? 'success' : 'danger'}
            size="xs"
            onClick={() => {
              setSelectedCustomerForBlock(c);
              setShowBlockModal(true);
            }}
          >
            {isBlocked ? 'Reactivar' : 'Bloquear (Stop)'}
          </VortexButton>
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => handleViewCustomerInvoices(c.id, c.legalName)}
          >
            Facturas
          </VortexButton>
        </div>
      );
    },
  },
];
