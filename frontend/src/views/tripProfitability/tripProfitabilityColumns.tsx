import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  TripOperationalClosureStatus,
  TripProfitabilityRating,
  TripProfitabilityAnalysisDto,
  CalculateTripProfitabilityRequestDto,
  RegisterTripClosureRequestDto,
  AuditTripFinancialsRequestDto,
} from '../../types/modular-engine';

export const getRatingBadge = (rating: TripProfitabilityRating) => {
  switch (rating) {
    case 'ExcelenteMargen':
      return <VortexStatusBadge status="ACTIVE" labelOverride="Excelente Margen" />;
    case 'Aceptable':
      return <VortexStatusBadge status="INFO" labelOverride="Aceptable" />;
    case 'BajoMargen':
      return <VortexStatusBadge status="WARNING" labelOverride="Bajo Margen" />;
    case 'EnPerdida':
      return <VortexStatusBadge status="ERROR" labelOverride="En Pérdida" />;
    default:
      return <VortexStatusBadge status="INFO" labelOverride={rating} />;
  }
};

export const getStatusBadge = (status: TripOperationalClosureStatus) => {
  switch (status) {
    case 'AbiertoEnRuta':
      return <VortexStatusBadge status="INFO" labelOverride="Abierto en Ruta" />;
    case 'CompletadoPendienteTarifa':
      return <VortexStatusBadge status="WARNING" labelOverride="Pendiente Tarifa" />;
    case 'CerradoOperativamente':
      return <VortexStatusBadge status="ACTIVE" labelOverride="Cerrado Operativo" />;
    case 'AuditadoFinanciero':
      return <VortexStatusBadge status="ACTIVE" labelOverride="Auditado Financiero" />;
    case 'CanceladoRuta':
      return <VortexStatusBadge status="CANCELLED" labelOverride="Cancelado" />;
    default:
      return <VortexStatusBadge status="INFO" labelOverride={status} />;
  }
};

interface TripsColumnsProps {
  onSelectTrip: (t: TripProfitabilityAnalysisDto) => void;
  onOpenClosureModal: (form: RegisterTripClosureRequestDto) => void;
  onOpenAuditModal: (form: AuditTripFinancialsRequestDto) => void;
}

export function getTripsColumns({
  onSelectTrip,
  onOpenClosureModal,
  onOpenAuditModal,
}: TripsColumnsProps): VortexDataTableColumn<TripProfitabilityAnalysisDto>[] {
  return [
    {
      header: 'Folio',
      render: (t) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{t.tripFolio}</span>,
    },
    {
      header: 'Cliente',
      render: (t) => <span className="font-medium text-[var(--vtx-textPrimary)]">{t.customerName}</span>,
    },
    {
      header: 'Origen / Destino',
      render: (t) => <span className="text-[var(--vtx-textSecondary)]">{t.origin} → {t.destination}</span>,
    },
    {
      header: 'Unidad / Operador',
      render: (t) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)] font-medium">{t.tractorUnitCode}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{t.driverFullName}</div>
        </div>
      ),
    },
    {
      header: 'Distancia',
      render: (t) => <span>{t.totalDistanceKm} km</span>,
    },
    {
      header: 'Ingreso',
      align: 'right',
      render: (t) => <span className="font-semibold text-[var(--vtx-textPrimary)]">${t.freightRevenue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      header: 'Costo Operativo',
      align: 'right',
      render: (t) => <span className="font-semibold text-[var(--vtx-semanticCritText)]">${t.totalOperatingCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      header: 'Utilidad Neta',
      align: 'right',
      render: (t) => (
        <span className={`font-bold ${t.contributionMargin >= 0 ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'}`}>
          ${t.contributionMargin.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Margen %',
      align: 'right',
      render: (t) => (
        <span className={`font-bold ${t.netProfitMarginPercentage >= 0 ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'}`}>
          {t.netProfitMarginPercentage.toFixed(1)}%
        </span>
      ),
    },
    {
      header: 'Rating',
      align: 'center',
      render: (t) => getRatingBadge(t.profitabilityStatus),
    },
    {
      header: 'Estatus Cierre',
      align: 'center',
      render: (t) => getStatusBadge(t.closureStatus),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (t) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            size="xs"
            variant="secondary"
            onClick={() => onSelectTrip(t)}
            title="Ver desglose completo de costos"
          >
            Detalle
          </VortexButton>
          {t.closureStatus !== 'CerradoOperativamente' && t.closureStatus !== 'AuditadoFinanciero' && (
            <VortexButton
              size="xs"
              variant="primary"
              onClick={() => {
                onOpenClosureModal({
                  tripProfitabilityId: t.id,
                  closureTypeId: 1,
                  closureNotes: 'Cierre de viaje validado con telemetría de ruta.',
                  supervisorAuthorized: true,
                });
              }}
              title="Formalizar Cierre Operativo"
            >
              Cerrar
            </VortexButton>
          )}
          {t.closureStatus === 'CerradoOperativamente' && (
            <VortexButton
              size="xs"
              variant="success"
              onClick={() => {
                onOpenAuditModal({
                  tripProfitabilityId: t.id,
                  auditorNotes: 'Auditoría financiera aprobada.',
                  approved: true,
                });
              }}
              title="Auditar Financieramente"
            >
              Auditar
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

interface PendingTariffColumnsProps {
  onAssignTariff: (form: CalculateTripProfitabilityRequestDto) => void;
}

export function getPendingTariffColumns({
  onAssignTariff,
}: PendingTariffColumnsProps): VortexDataTableColumn<TripProfitabilityAnalysisDto>[] {
  return [
    {
      header: 'Folio',
      render: (p) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{p.tripFolio}</span>,
    },
    {
      header: 'Cliente',
      render: (p) => <span className="font-medium text-[var(--vtx-textPrimary)]">{p.customerName}</span>,
    },
    {
      header: 'Ruta',
      render: (p) => <span className="text-[var(--vtx-textSecondary)]">{p.origin} → {p.destination}</span>,
    },
    {
      header: 'Equipo',
      render: (p) => <span className="text-[var(--vtx-textSecondary)]">{p.tractorUnitCode} - {p.driverFullName}</span>,
    },
    {
      header: 'Distancia',
      align: 'right',
      render: (p) => <span>{p.totalDistanceKm} km</span>,
    },
    {
      header: 'Costo Acumulado',
      align: 'right',
      render: (p) => (
        <span className="font-bold text-[var(--vtx-semanticCritText)]">
          ${p.totalOperatingCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (p) => getStatusBadge(p.closureStatus),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (p) => (
        <VortexButton
          size="xs"
          variant="primary"
          onClick={() => {
            onAssignTariff({
              tripFolio: p.tripFolio,
              assignmentOrderId: p.assignmentOrderId || 0,
              freightOrderId: p.freightOrderId || 0,
              customerName: p.customerName,
              origin: p.origin,
              destination: p.destination,
              tractorUnitCode: p.tractorUnitCode,
              driverFullName: p.driverFullName,
              totalDistanceKm: p.totalDistanceKm,
              freightRevenue: 35000,
              dieselFuelCost: p.dieselFuelCost || 12000,
              tollCost: p.tollCost || 3200,
              driverPayrollCost: p.driverPayrollCost || 4500,
            });
          }}
        >
          Asignar Tarifa
        </VortexButton>
      ),
    },
  ];
}
