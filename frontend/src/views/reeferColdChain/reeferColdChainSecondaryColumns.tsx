import { CheckCircle, X } from 'lucide-react';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
} from '../../components/vortex';
import {
  ReeferFuelVoucherAndEfficiencyDto,
  PreCoolingInspectionCertificateDto,
} from '../../types/modular-engine';

export const fuelColumns: VortexDataTableColumn<ReeferFuelVoucherAndEfficiencyDto>[] = [
  {
    header: 'Folio Vale',
    render: (voucher) => <span className="font-bold text-[var(--vtx-textPrimary)]">{voucher.voucherFolio}</span>,
  },
  {
    header: 'Equipo / Caja',
    render: (voucher) => (
      <div>
        <span className="font-semibold text-[var(--vtx-accentPrimary)]">{voucher.reeferEquipmentCode}</span>
        <span className="text-xs text-[var(--vtx-textMuted)] block">{voucher.trailerEconomicNumber}</span>
      </div>
    ),
  },
  {
    header: 'Operador',
    render: (voucher) => <span>{voucher.operatorName}</span>,
  },
  {
    header: 'Horas Netas',
    align: 'right',
    render: (voucher) => <span className="font-mono font-semibold">{voucher.totalOperatingHours} hrs</span>,
  },
  {
    header: 'Litros Cargados',
    align: 'right',
    render: (voucher) => <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">{voucher.loadedLiters} L</span>,
  },
  {
    header: 'Cuota Meta',
    align: 'right',
    render: (voucher) => <span className="font-mono text-[var(--vtx-textMuted)]">{voucher.standardExpectedRateLitersPerHour} L/hr</span>,
  },
  {
    header: 'Rendimiento Real',
    align: 'right',
    render: (voucher) => <span className="font-mono font-semibold">{voucher.actualRateLitersPerHour} L/hr</span>,
  },
  {
    header: 'Diferencia',
    align: 'right',
    render: (voucher) => (
      <span className={`font-mono ${voucher.differenceLiters > 0 ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-semanticOkText)]'}`}>
        {voucher.differenceLiters > 0 ? `+${voucher.differenceLiters}` : voucher.differenceLiters} L
      </span>
    ),
  },
  {
    header: 'Penalización',
    align: 'right',
    render: (voucher) => (
      <span className="font-mono font-bold">
        {voucher.excessiveConsumptionPenaltyAmount > 0 ? (
          <span className="text-[var(--vtx-semanticCritText)]">${voucher.excessiveConsumptionPenaltyAmount.toFixed(2)}</span>
        ) : (
          <span className="text-[var(--vtx-semanticOkText)]">$0.00</span>
        )}
      </span>
    ),
  },
  {
    header: 'Estatus Liquidación',
    align: 'center',
    render: (voucher) => {
      const statusType = voucher.efficiencyStatus === 'CONSUMO_NORMAL' ? 'success' : 'critical';
      return <VortexStatusBadge status={statusType} labelOverride={voucher.efficiencyStatus} />;
    },
  },
];

export const precoolColumns: VortexDataTableColumn<PreCoolingInspectionCertificateDto>[] = [
  {
    header: 'Folio Certificado',
    render: (cert) => <span className="font-bold text-[var(--vtx-textPrimary)]">{cert.certificateFolio}</span>,
  },
  {
    header: 'Remolque / Termo',
    render: (cert) => (
      <div>
        <span className="font-semibold text-[var(--vtx-accentPrimary)]">{cert.trailerEconomicNumber}</span>
        <span className="text-xs text-[var(--vtx-textMuted)] block">{cert.reeferEquipmentCode}</span>
      </div>
    ),
  },
  {
    header: 'Patio Inspección',
    render: (cert) => <span>{cert.inspectionYardLocation}</span>,
  },
  {
    header: 'Temp. Inicial',
    align: 'center',
    render: (cert) => <span className="font-mono">{cert.initialBoxTemperatureCelsius} °C</span>,
  },
  {
    header: 'Temp. Lograda',
    align: 'center',
    render: (cert) => <span className="font-mono font-bold text-[var(--vtx-accentPrimary)]">{cert.finalPreCoolTemperatureCelsius} °C</span>,
  },
  {
    header: 'Duración',
    align: 'center',
    render: (cert) => <span className="font-semibold">{cert.preCoolingDurationMinutes} min</span>,
  },
  {
    header: 'Sellos Herméticos',
    align: 'center',
    render: (cert) => (
      cert.areDoorSealsIntact ? (
        <CheckCircle className="w-4 h-4 text-[var(--vtx-semanticOkText)] mx-auto" />
      ) : (
        <X className="w-4 h-4 text-[var(--vtx-semanticCritText)] mx-auto" />
      )
    ),
  },
  {
    header: 'Cortinas / Ductos',
    align: 'center',
    render: (cert) => (
      cert.areAirChutesInstalledAndFunctional ? (
        <CheckCircle className="w-4 h-4 text-[var(--vtx-semanticOkText)] mx-auto" />
      ) : (
        <X className="w-4 h-4 text-[var(--vtx-semanticCritText)] mx-auto" />
      )
    ),
  },
  {
    header: 'Dictamen',
    align: 'center',
    render: (cert) => (
      <VortexStatusBadge 
        status={cert.isInspectionApproved ? 'success' : 'critical'} 
        labelOverride={cert.isInspectionApproved ? 'APROBADO' : 'RECHAZADO'} 
      />
    ),
  },
  {
    header: 'Inspector',
    render: (cert) => <span className="font-medium">{cert.inspectorFullName}</span>,
  },
];
