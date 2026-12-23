import React from 'react';
import {
  Truck,
  Eye,
  UserCheck,
  CreditCard,
  Receipt,
  FileCheck,
  Layers,
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexSelect,
  VortexButton,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTable,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import { DriverTravelAdvanceDto } from '../../types/modular-engine';

interface DriverTravelExpensesAdvancesTabProps {
  statusFilter: string;
  setStatusFilter: (v: string) => void;
  loading: boolean;
  advances: DriverTravelAdvanceDto[];
  onOpenCreateAdvance: () => void;
  onOpenConsolidate: () => void;
  onViewAdvanceDetail: (id: number) => void;
  onOpenAuthorize: (adv: DriverTravelAdvanceDto) => void;
  onOpenDisburse: (adv: DriverTravelAdvanceDto) => void;
  onOpenAddProof: (advId: number) => void;
  onOpenLiquidate: (advId: number) => void;
}

export const DriverTravelExpensesAdvancesTab: React.FC<DriverTravelExpensesAdvancesTabProps> = ({
  statusFilter,
  setStatusFilter,
  loading,
  advances,
  onOpenCreateAdvance,
  onOpenConsolidate,
  onViewAdvanceDetail,
  onOpenAuthorize,
  onOpenDisburse,
  onOpenAddProof,
  onOpenLiquidate,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      businessRulesKey="fleet"
      title={t('Directorio Operativo de Anticipos y Viáticos')}
      subtitle={t('Monitoreo de solicitudes, autorizaciones, dispersión bancaria y liquidación de saldos de viaje')}
      headerExtra={
        <div className="flex items-center gap-3">
          <div className="w-52">
            <VortexSelect
              size="sm"
              value={statusFilter}
              onChange={(val) => setStatusFilter(val)}
              options={[
                { value: 'TODOS', label: 'Todos los Estatus' },
                { value: 'SOLICITADO', label: 'SOLICITADO' },
                { value: 'AUTORIZADO', label: 'AUTORIZADO' },
                { value: 'DISPERSADO', label: 'DISPERSADO' },
                { value: 'EN_COMPROBACION', label: 'EN COMPROBACIÓN' },
                { value: 'LIQUIDADO', label: 'LIQUIDADO' },
                { value: 'CANCELADO', label: 'CANCELADO' },
              ]}
            />
          </div>
          <VortexButton
            variant="secondary"
            size="sm"
            icon={Layers}
            onClick={onOpenConsolidate}
          >
            Consolidar Tramos
          </VortexButton>
        </div>
      }
    >
      {loading ? (
        <div className="flex justify-center p-12">
          <VortexSpinner size="lg" />
        </div>
      ) : advances.length === 0 ? (
        <VortexEmptyState
          title="No se encontraron anticipos de viáticos"
          description="No hay registros de viáticos que coincidan con el filtro seleccionado."
          actionLabel="Registrar Anticipo"
          onAction={onOpenCreateAdvance}
        />
      ) : (
        <VortexDataTable<DriverTravelAdvanceDto>
          data={advances}
          keyExtractor={(adv) => adv.id.toString()}
          emptyMessage="No se encontraron anticipos de viáticos."
          columns={[
            {
              key: 'folio',
              header: 'Folio',
              render: (adv) => (
                <span className="font-mono font-medium text-[var(--vtx-accentPrimary)]">
                  {adv.folio}
                  {adv.isConsolidated && (
                    <span className="ml-1 text-xs px-1.5 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
                      Fusión
                    </span>
                  )}
                </span>
              ),
            },
            {
              key: 'operator',
              header: 'Operador',
              render: (adv) => (
                <span className="font-medium text-[var(--vtx-textPrimary)]">
                  {adv.operatorName}
                </span>
              ),
            },
            {
              key: 'unit',
              header: 'Unidad',
              render: (adv) => (
                <span className="flex items-center gap-1 text-[var(--vtx-textSecondary)]">
                  <Truck className="w-3.5 h-3.5" />
                  {adv.unitEconomicNumber}
                </span>
              ),
            },
            {
              key: 'route',
              header: 'Ruta / Trayecto',
              render: (adv) => (
                <span className="text-[var(--vtx-textSecondary)]">
                  {adv.routeName || `${adv.originCity} -> ${adv.destinationCity}`}
                </span>
              ),
            },
            {
              key: 'requested',
              header: 'Solicitado',
              align: 'right',
              render: (adv) => (
                <span className="font-medium text-[var(--vtx-textPrimary)]">
                  ${adv.requestedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              ),
            },
            {
              key: 'disbursed',
              header: 'Dispersado',
              align: 'right',
              render: (adv) => (
                <span className="font-medium text-[var(--vtx-semanticCryoText)]">
                  ${adv.disbursedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              ),
            },
            {
              key: 'verified',
              header: 'Comprobado',
              align: 'right',
              render: (adv) => (
                <span className="font-medium text-[var(--vtx-semanticOkText)]">
                  ${adv.verifiedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              ),
            },
            {
              key: 'balance',
              header: 'Saldo',
              align: 'right',
              render: (adv) => (
                <span className="font-medium text-[var(--vtx-semanticWarnText)]">
                  ${adv.balanceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              ),
            },
            {
              key: 'status',
              header: 'Estatus',
              align: 'center',
              render: (adv) => <VortexStatusBadge status={adv.status} />,
            },
            {
              key: 'actions',
              header: 'Acciones',
              align: 'center',
              render: (adv) => (
                <div className="flex items-center justify-center gap-1.5">
                  <VortexButton
                    size="sm"
                    variant="ghost"
                    icon={Eye}
                    onClick={() => onViewAdvanceDetail(adv.id)}
                  >
                    Ver
                  </VortexButton>
                  {adv.status === 'SOLICITADO' && (
                    <VortexButton
                      size="sm"
                      variant="secondary"
                      icon={UserCheck}
                      onClick={() => onOpenAuthorize(adv)}
                    >
                      
                      {t('Autorizar')}
                    </VortexButton>
                  )}
                  {adv.status === 'AUTORIZADO' && (
                    <VortexButton
                      size="sm"
                      variant="secondary"
                      icon={CreditCard}
                      onClick={() => onOpenDisburse(adv)}
                    >
                      
                      {t('Dispersar')}
                    </VortexButton>
                  )}
                  {(adv.status === 'DISPERSADO' || adv.status === 'EN_COMPROBACION') && (
                    <>
                      <VortexButton
                        size="sm"
                        variant="secondary"
                        icon={Receipt}
                        onClick={() => onOpenAddProof(adv.id)}
                      >
                        Comprobar
                      </VortexButton>
                      <VortexButton
                        size="sm"
                        variant="primary"
                        icon={FileCheck}
                        onClick={() => onOpenLiquidate(adv.id)}
                      >
                        Liquidar
                      </VortexButton>
                    </>
                  )}
                </div>
              ),
            },
          ]}
        />
      )}
    </VortexBlockShell>
  );
};
