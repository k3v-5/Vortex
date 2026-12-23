import { Truck } from 'lucide-react';
import {
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import type {
  VehicleEnvironmentalVerificationDto,
  TripCarbonFootprintEmissionDto,
} from '../../types/modular-engine';

export const verificationsColumns: VortexDataTableColumn<VehicleEnvironmentalVerificationDto>[] = [
  {
    header: 'Folio Certificado',
    render: (v) => <span className="font-mono text-[var(--vtx-semanticOkText)] font-medium">{v.verificationCertificateFolio}</span>,
  },
  {
    header: 'Unidad',
    render: (v) => (
      <span className="font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
        <Truck className="w-4 h-4 text-[var(--vtx-textMuted)]" />
        {v.economicNumber}
      </span>
    ),
  },
  {
    header: 'Periodo',
    render: (v) => <span className="text-[var(--vtx-textSecondary)]">{v.verificationPeriod}</span>,
  },
  {
    header: 'Holograma',
    render: (v) => {
      const statusMap: Record<string, string> = {
        DobleCero_00: 'cryo',
        Cero_0: 'success',
        Uno_1: 'warning',
      };
      return <VortexStatusBadge status={statusMap[v.hologramType] || 'neutral'} labelOverride={v.hologramType} />;
    },
  },
  {
    header: 'Coef. k (m⁻¹)',
    align: 'right',
    render: (v) => <span className="font-mono text-[var(--vtx-textPrimary)]">{v.smokeAbsorptionCoefficientK.toFixed(2)}</span>,
  },
  {
    header: 'Opacidad (%)',
    align: 'right',
    render: (v) => <span className="font-mono text-[var(--vtx-textPrimary)]">{v.smokeOpacityPercentage.toFixed(1)}%</span>,
  },
  {
    header: 'Fecha Prueba',
    render: (v) => <span className="text-[var(--vtx-textMuted)]">{v.testDateUtc ? new Date(v.testDateUtc).toLocaleDateString() : '-'}</span>,
  },
  {
    header: 'Vigencia Hasta',
    render: (v) => <span className="text-[var(--vtx-textMuted)]">{v.validToUtc ? new Date(v.validToUtc).toLocaleDateString() : '-'}</span>,
  },
  {
    header: 'Dictamen',
    align: 'center',
    render: (v) => (
      <VortexStatusBadge
        status={v.status === 'Aprobado' ? 'success' : v.status === 'Condicionado' ? 'warning' : 'danger'}
        labelOverride={v.status}
      />
    ),
  },
];

export const carbonColumns: VortexDataTableColumn<TripCarbonFootprintEmissionDto>[] = [
  {
    header: 'Folio Viaje',
    render: (c) => <span className="font-mono text-[var(--vtx-semanticOkText)] font-medium">{c.tripFolio}</span>,
  },
  {
    header: 'Unidad',
    render: (c) => <span className="font-bold text-[var(--vtx-textPrimary)]">{c.economicNumber}</span>,
  },
  {
    header: 'Ruta (Origen → Destino)',
    render: (c) => <span className="text-[var(--vtx-textSecondary)]">{c.originLocation} → {c.destinationLocation}</span>,
  },
  {
    header: 'Distancia (km)',
    align: 'right',
    render: (c) => <span className="font-mono text-[var(--vtx-textPrimary)]">{c.distanceKm.toFixed(1)}</span>,
  },
  {
    header: 'Carga (Ton)',
    align: 'right',
    render: (c) => <span className="font-mono text-[var(--vtx-textPrimary)]">{c.cargoWeightTons.toFixed(1)}</span>,
  },
  {
    header: 'Diésel (L)',
    align: 'right',
    render: (c) => <span className="font-mono text-[var(--vtx-textPrimary)]">{c.dieselConsumedLiters.toFixed(1)}</span>,
  },
  {
    header: 'Emisión CO2e (kg)',
    align: 'right',
    render: (c) => <span className="font-mono text-[var(--vtx-semanticCritText)] font-bold">{c.totalCo2eEmissionsKg.toFixed(2)}</span>,
  },
  {
    header: 'Intensidad (g/t-km)',
    align: 'right',
    render: (c) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{c.carbonIntensityGramsCo2ePerTonKm.toFixed(1)}</span>,
  },
  {
    header: 'Ahorro CO2e (kg)',
    align: 'right',
    render: (c) => <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">+{c.emissionsSavedKg.toFixed(2)}</span>,
  },
];
