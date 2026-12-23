import React from 'react';
import { ShieldCheck } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexEmptyState,
  VortexDataTable,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import { TravelExpenseProofDto } from '../../types/modular-engine';

interface DriverTravelExpensesProofsTabProps {
  pendingProofs: TravelExpenseProofDto[];
  onOpenAuditProof: (prf: TravelExpenseProofDto) => void;
}

export const DriverTravelExpensesProofsTab: React.FC<DriverTravelExpensesProofsTabProps> = ({
  pendingProofs,
  onOpenAuditProof,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Mesa de Auditoría Operativa y Validación Fiscal CxP')}
      subtitle={t('Comprobantes registrados por operadores en ruta pendientes de validación CFDI 4.0 y autorización contable')}
    >
      {pendingProofs.length === 0 ? (
        <VortexEmptyState
          title={t('No hay comprobantes pendientes de auditar')}
          description="Todos los comprobantes de gastos de viaje han sido revisados y autorizados fiscalmente."
        />
      ) : (
        <VortexDataTable<TravelExpenseProofDto>
          data={pendingProofs}
          keyExtractor={(prf) => prf.id.toString()}
          emptyMessage="No hay comprobantes pendientes de auditar."
          columns={[
            {
              key: 'id',
              header: 'ID',
              render: (prf) => (
                <span className="font-mono font-medium text-[var(--vtx-textSecondary)]">
                  #{prf.id}
                </span>
              ),
            },
            {
              key: 'type',
              header: 'Tipo Docto',
              render: (prf) => (
                <span className="font-medium text-[var(--vtx-textPrimary)]">
                  {prf.documentType}
                </span>
              ),
            },
            {
              key: 'folio',
              header: 'Folio / Ticket',
              render: (prf) => (
                <span className="font-mono text-[var(--vtx-accentPrimary)]">
                  {prf.documentFolio}
                </span>
              ),
            },
            {
              key: 'category',
              header: 'Categoría',
              render: (prf) => (
                <span className="text-[var(--vtx-textSecondary)]">
                  {prf.category}
                </span>
              ),
            },
            {
              key: 'supplier',
              header: 'Proveedor / Emisor',
              render: (prf) => (
                <div>
                  <div className="text-[var(--vtx-textPrimary)]">{prf.supplierName || 'Sin especificar'}</div>
                  <div className="text-xs text-[var(--vtx-textSecondary)] font-mono">{prf.supplierRfc}</div>
                </div>
              ),
            },
            {
              key: 'uuid',
              header: 'UUID Fiscal SAT',
              render: (prf) => (
                <span className="text-xs font-mono text-[var(--vtx-textSecondary)]">
                  {prf.fiscalUuid ? `${prf.fiscalUuid.substring(0, 18)}...` : 'N/A (Ticket)'}
                </span>
              ),
            },
            {
              key: 'subtotal',
              header: 'Subtotal',
              align: 'right',
              render: (prf) => (
                <span className="font-medium text-[var(--vtx-textSecondary)]">
                  ${prf.subtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              ),
            },
            {
              key: 'total',
              header: 'Total',
              align: 'right',
              render: (prf) => (
                <span className="font-medium text-[var(--vtx-textPrimary)]">
                  ${prf.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              ),
            },
            {
              key: 'status',
              header: 'Estatus',
              align: 'center',
              render: (prf) => <VortexStatusBadge status={prf.status} />,
            },
            {
              key: 'actions',
              header: 'Acciones',
              align: 'center',
              render: (prf) => (
                <VortexButton
                  size="sm"
                  variant="primary"
                  icon={ShieldCheck}
                  onClick={() => onOpenAuditProof(prf)}
                >
                  
                  {t('Auditar')}
                </VortexButton>
              ),
            },
          ]}
        />
      )}
    </VortexBlockShell>
  );
};
