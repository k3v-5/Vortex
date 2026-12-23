import { CheckCircle2 } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
  VortexThemeTokens,
} from '../../components/vortex';
import {
  CommercialCustomerAgreementDto,
  CommercialPricingParameterDto,
  CommercialPricingRateMatrixDto,
  CommercialCustomerIncidentDto,
  CommercialPricingAuthorizationDto,
} from '../../types/modular-engine';

export function getAgreementsColumns(
  tokens: VortexThemeTokens,
  onAddVehicleRate: (agr: CommercialCustomerAgreementDto) => void
): VortexDataTableColumn<CommercialCustomerAgreementDto>[] {
  return [
    {
      header: 'Folio',
      render: (agr) => (
        <span className="font-semibold" style={{ color: tokens.textPrimary }}>
          {agr.folio}
        </span>
      ),
    },
    {
      header: 'Cliente',
      render: (agr) => <span style={{ color: tokens.textPrimary }}>{agr.customerName}</span>,
    },
    {
      header: 'Categoría',
      render: (agr) => agr.agreementCategory,
    },
    {
      header: 'Vigencia',
      render: (agr) => (
        <span className="text-xs" style={{ color: tokens.textMuted }}>
          {agr.effectiveFrom.split('T')[0]} al {agr.effectiveTo.split('T')[0]}
        </span>
      ),
    },
    {
      header: 'Crédito',
      render: (agr) => `${agr.paymentCreditDays} días`,
    },
    {
      header: 'Tarifa Base',
      render: (agr) => (
        <span className="font-mono">
          ${agr.baseTariffAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'FSC %',
      render: (agr) => `${agr.fuelSurchargePercentage}%`,
    },
    {
      header: 'Desc. %',
      render: (agr) => `${agr.volumeDiscountPercentage}%`,
    },
    {
      header: 'Categorías Unidad',
      render: (agr) => (
        <span
          className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium border"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textPrimary,
          }}
        >
          {agr.vehicleCategoryRates?.length || 0} configuradas
        </span>
      ),
    },
    {
      header: 'Estado',
      render: (agr) => (
        <VortexStatusBadge
          status={agr.status === 'VIGENTE' ? 'OK' : agr.status === 'REVISION' ? 'WARN' : 'CRIT'}
          labelOverride={agr.status}
        />
      ),
    },
    {
      header: 'Acciones',
      align: 'right',
      render: (agr) => (
        <VortexButton size="sm" variant="secondary" onClick={() => onAddVehicleRate(agr)}>
          + Tarifa Unidad
        </VortexButton>
      ),
    },
  ];
}

export function getParametersColumns(
  tokens: VortexThemeTokens
): VortexDataTableColumn<CommercialPricingParameterDto>[] {
  return [
    {
      header: 'Clave',
      render: (p) => (
        <span className="font-mono font-semibold" style={{ color: tokens.textPrimary }}>
          {p.code}
        </span>
      ),
    },
    {
      header: 'Nombre',
      render: (p) => <span style={{ color: tokens.textPrimary }}>{p.name}</span>,
    },
    {
      header: 'UOM',
      render: (p) => p.unitOfMeasure,
    },
    {
      header: 'Regla Cálculo',
      render: (p) => p.calculationRule,
    },
    {
      header: 'Valor Actual',
      render: (p) => (
        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
          ${p.currentValue.toFixed(2)}
        </span>
      ),
    },
    {
      header: 'Costo Carga',
      render: (p) => <span className="font-mono">${p.addLoadingCost.toFixed(2)}</span>,
    },
    {
      header: 'Costo Descarga',
      render: (p) => <span className="font-mono">${p.addUnloadingCost.toFixed(2)}</span>,
    },
    {
      header: 'Divisor Km',
      render: (p) => (p.divideRouteKm > 0 ? p.divideRouteKm : '-'),
    },
    {
      header: 'Divisor Horas',
      render: (p) => (p.divideRouteHours > 0 ? p.divideRouteHours : '-'),
    },
    {
      header: 'Estado',
      render: (p) => (
        <VortexStatusBadge
          status={p.isActive ? 'OK' : 'CRIT'}
          labelOverride={p.isActive ? 'Activo' : 'Inactivo'}
        />
      ),
    },
  ];
}

export function getRateMatricesColumns(
  tokens: VortexThemeTokens
): VortexDataTableColumn<CommercialPricingRateMatrixDto>[] {
  return [
    {
      header: 'Tipo Viaje',
      render: (rm) => (
        <span className="font-semibold" style={{ color: tokens.textPrimary }}>
          {rm.travelType}
        </span>
      ),
    },
    {
      header: 'Tipo Carga',
      render: (rm) => rm.cargoType,
    },
    {
      header: 'Modalidad',
      render: (rm) => rm.tripModality,
    },
    {
      header: 'Precio / Km',
      render: (rm) => (
        <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>
          ${rm.pricePerKm.toFixed(2)}
        </span>
      ),
    },
    {
      header: 'Salario Operador / Km',
      render: (rm) => <span className="font-mono">${rm.driverSalaryPerKm.toFixed(2)}</span>,
    },
    {
      header: 'Cuota Fija Base',
      render: (rm) => (
        <span className="font-mono">
          ${rm.fixedBaseRate.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Margen Meta %',
      render: (rm) => <span className="font-semibold">{rm.targetProfitMarginPercentage}%</span>,
    },
    {
      header: 'Cargo Mín. Km',
      render: (rm) => `${rm.minimumKmCharge} km`,
    },
    {
      header: 'Moneda',
      render: (rm) => <span className="font-mono">{rm.currency}</span>,
    },
    {
      header: 'Estado',
      render: (rm) => (
        <VortexStatusBadge
          status={rm.isActive ? 'OK' : 'CRIT'}
          labelOverride={rm.isActive ? 'Vigente' : 'Inactivo'}
        />
      ),
    },
  ];
}

export function getIncidentsColumns(
  tokens: VortexThemeTokens,
  onResolveIncident: (inc: CommercialCustomerIncidentDto) => void
): VortexDataTableColumn<CommercialCustomerIncidentDto>[] {
  return [
    {
      header: 'Folio Incidencia',
      render: (inc) => (
        <span className="font-semibold" style={{ color: tokens.textPrimary }}>
          {inc.incidentFolio}
        </span>
      ),
    },
    {
      header: 'Cliente',
      render: (inc) => <span style={{ color: tokens.textPrimary }}>{inc.customerName}</span>,
    },
    {
      header: 'Folio Viaje',
      render: (inc) => <span className="font-mono">{inc.travelFolio}</span>,
    },
    {
      header: 'Tipo Incidencia',
      render: (inc) => inc.incidentType,
    },
    {
      header: 'Severidad',
      render: (inc) => (
        <VortexStatusBadge
          status={inc.severity === 'ALTA' ? 'CRIT' : inc.severity === 'MEDIA' ? 'WARN' : 'OK'}
          labelOverride={inc.severity}
        />
      ),
    },
    {
      header: 'Monto Reclamado',
      render: (inc) => (
        <span className="font-mono font-bold" style={{ color: tokens.semanticCritText }}>
          ${inc.claimAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Indemnización Acordada',
      render: (inc) => (
        <span className="font-mono">
          ${inc.indemnificationAgreedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estado',
      render: (inc) => (
        <VortexStatusBadge
          status={inc.status === 'CONCILIADO' ? 'OK' : inc.status === 'RECHAZADO' ? 'CRIT' : 'WARN'}
          labelOverride={inc.status}
        />
      ),
    },
    {
      header: 'Acciones',
      align: 'right',
      render: (inc) =>
        inc.status !== 'CONCILIADO' ? (
          <VortexButton size="sm" variant="secondary" onClick={() => onResolveIncident(inc)}>
            Resolver
          </VortexButton>
        ) : null,
    },
  ];
}

export function getAuthorizationsColumns(
  tokens: VortexThemeTokens
): VortexDataTableColumn<CommercialPricingAuthorizationDto>[] {
  return [
    {
      header: 'Usuario',
      render: (auth) => (
        <span className="font-semibold" style={{ color: tokens.textPrimary }}>
          {auth.userName}
        </span>
      ),
    },
    {
      header: 'Rol Corporativo',
      render: (auth) => auth.userRole,
    },
    {
      header: 'Desc. Máx %',
      render: (auth) => (
        <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>
          {auth.maxDiscountPercentageAllowed}%
        </span>
      ),
    },
    {
      header: 'Margen Mín Requerido %',
      render: (auth) => (
        <span className="font-mono font-bold">{auth.minProfitMarginPercentageRequired}%</span>
      ),
    },
    {
      header: 'Crédito Máx (Días)',
      render: (auth) => `${auth.maxCreditDaysAllowed} días`,
    },
    {
      header: 'Doble Aprobación',
      render: (auth) =>
        auth.requiresDualApproval ? (
          <span
            className="font-semibold flex items-center gap-1 text-xs"
            style={{ color: tokens.semanticWarnText }}
          >
            <CheckCircle2 className="h-3.5 w-3.5" /> Requerida
          </span>
        ) : (
          <span className="text-xs" style={{ color: tokens.textMuted }}>
            No Requerida
          </span>
        ),
    },
    {
      header: 'Observaciones',
      render: (auth) => (
        <span className="text-xs" style={{ color: tokens.textMuted }}>
          {auth.observations || '-'}
        </span>
      ),
    },
    {
      header: 'Estado',
      render: (auth) => (
        <VortexStatusBadge
          status={auth.isActive ? 'OK' : 'CRIT'}
          labelOverride={auth.isActive ? 'Vigente' : 'Inactivo'}
        />
      ),
    },
  ];
}
