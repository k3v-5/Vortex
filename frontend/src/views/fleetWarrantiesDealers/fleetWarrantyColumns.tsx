import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
  VortexDataTableColumn,
} from '../../components/vortex';
import type {
  FleetOemWarrantyPolicyDto,
  FleetWarrantyClaimDto,
  DealerServiceAgreementDto,
  RecoveredWorkshopPartDto,
  VehicleVinWarrantyAssignmentDto,
} from '../../types/modular-engine';

export const policiesColumns: VortexDataTableColumn<FleetOemWarrantyPolicyDto>[] = [
  {
    id: 'policyFolio',
    header: 'Folio Póliza OEM',
    accessor: (p) => <VortexCopyChip value={p.policyFolio} />,
    sortable: true,
  },
  {
    id: 'oemManufacturer',
    header: 'Fabricante OEM',
    accessor: (p) => <span className="font-bold text-[var(--vtx-textPrimary)]">{p.oemManufacturer}</span>,
    sortable: true,
  },
  {
    id: 'coverageName',
    header: 'Nombre de Cobertura',
    accessor: 'coverageName',
    sortable: true,
  },
  {
    id: 'equipmentType',
    header: 'Tipo Equipo',
    accessor: 'equipmentType',
    sortable: true,
  },
  {
    id: 'limits',
    header: 'Límites Cobertura',
    accessor: (p) => `${p.maxKilometers.toLocaleString('es-MX')} Km / ${p.maxEngineHours.toLocaleString('es-MX')} Hrs`,
  },
  {
    id: 'coverage',
    header: 'M.O. / Refacciones',
    accessor: (p) => `${Math.round(p.laborCoveragePercent * 100)}% M.O. / ${Math.round(p.partsCoveragePercent * 100)}% Ref.`,
    align: 'center',
  },
  {
    id: 'validity',
    header: 'Vigencia Póliza',
    accessor: (p) => `${new Date(p.startDateUtc).toLocaleDateString('es-MX')} al ${new Date(p.expirationDateUtc).toLocaleDateString('es-MX')}`,
    align: 'center',
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (p) => (
      <VortexStatusBadge
        status={p.status === 'ACTIVE' ? 'ok' : 'info'}
        labelOverride={p.status}
      />
    ),
    align: 'center',
    sortable: true,
  },
];

export const getClaimsColumns = (
  onSettle: (claim: FleetWarrantyClaimDto) => void
): VortexDataTableColumn<FleetWarrantyClaimDto>[] => [
  {
    id: 'claimFolio',
    header: 'Folio Reclamo',
    accessor: (c) => <VortexCopyChip value={c.claimFolio} />,
    sortable: true,
  },
  {
    id: 'unitVin',
    header: 'Unidad / VIN',
    accessor: (c) => (
      <div>
        <div className="font-bold text-[var(--vtx-textPrimary)]">{c.unitNumber}</div>
        <div className="font-mono text-[10px] text-[var(--vtx-textMuted)]">{c.vehicleVin}</div>
      </div>
    ),
    sortable: true,
  },
  {
    id: 'failureDateUtc',
    header: 'Fecha Falla',
    accessor: (c) => new Date(c.failureDateUtc).toLocaleDateString('es-MX'),
    align: 'center',
    sortable: true,
  },
  {
    id: 'technicalDiagnosis',
    header: 'Diagnóstico Técnico',
    accessor: (c) => (
      <div className="max-w-xs truncate" title={c.technicalDiagnosis}>
        {c.technicalDiagnosis}
      </div>
    ),
  },
  {
    id: 'totalClaimedMxn',
    header: 'Monto Reclamado',
    accessor: (c) => `$${c.totalClaimedMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    align: 'right',
    sortable: true,
  },
  {
    id: 'approvedAmountMxn',
    header: 'Monto Aprobado',
    accessor: (c) => `$${c.approvedAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    align: 'right',
    sortable: true,
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (c) => (
      <VortexStatusBadge
        status={
          c.status === 'APPROVED_CREDITED'
            ? 'ok'
            : c.status === 'SUBMITTED_TO_OEM'
            ? 'warn'
            : c.status === 'REJECTED'
            ? 'err'
            : 'info'
        }
        labelOverride={c.status}
      />
    ),
    align: 'center',
    sortable: true,
  },
  {
    id: 'actions',
    header: 'Acciones',
    accessor: (c) =>
      c.status !== 'APPROVED_CREDITED' ? (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onSettle(c)}
        >
          Dictaminar
        </VortexButton>
      ) : null,
    align: 'center',
  },
];

export const agreementsColumns: VortexDataTableColumn<DealerServiceAgreementDto>[] = [
  {
    id: 'agreementFolio',
    header: 'Folio Convenio',
    accessor: (a) => <VortexCopyChip value={a.agreementFolio} />,
    sortable: true,
  },
  {
    id: 'brandOem',
    header: 'Marca OEM',
    accessor: 'brandOem',
    sortable: true,
  },
  {
    id: 'agreedLaborHourlyRateMxn',
    header: 'M.O. / Hora MXN',
    accessor: (a) => `$${a.agreedLaborHourlyRateMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    align: 'right',
    sortable: true,
  },
  {
    id: 'originalPartsDiscountPercent',
    header: 'Desc. Refacciones',
    accessor: (a) => `${Math.round(a.originalPartsDiscountPercent * 100)}%`,
    align: 'center',
    sortable: true,
  },
  {
    id: 'roadsideAssistanceSlaHours',
    header: 'SLA Auxilio Vial',
    accessor: (a) => `${a.roadsideAssistanceSlaHours} hrs`,
    align: 'center',
    sortable: true,
  },
  {
    id: 'validity',
    header: 'Vigencia Convenio',
    accessor: (a) => `${new Date(a.effectiveStartDateUtc).toLocaleDateString('es-MX')} al ${new Date(a.effectiveEndDateUtc).toLocaleDateString('es-MX')}`,
    align: 'center',
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (a) => (
      <VortexStatusBadge
        status={a.status === 'ACTIVE' ? 'ok' : 'info'}
        labelOverride={a.status}
      />
    ),
    align: 'center',
    sortable: true,
  },
];

export const getRecoveredPartsColumns = (
  onInspect: (part: RecoveredWorkshopPartDto) => void
): VortexDataTableColumn<RecoveredWorkshopPartDto>[] => [
  {
    id: 'recoveryFolio',
    header: 'Folio Recuperación',
    accessor: (r) => <VortexCopyChip value={r.recoveryFolio} />,
    sortable: true,
  },
  {
    id: 'partNumber',
    header: 'No. Parte',
    accessor: (r) => <span className="font-mono font-bold">{r.partNumber}</span>,
    sortable: true,
  },
  {
    id: 'partDescription',
    header: 'Descripción',
    accessor: 'partDescription',
  },
  {
    id: 'sourceUnitNumber',
    header: 'Unidad Origen',
    accessor: (r) => <span className="font-bold text-[var(--vtx-accentPrimary)]">{r.sourceUnitNumber}</span>,
    sortable: true,
  },
  {
    id: 'physicalCondition',
    header: 'Condición Física',
    accessor: 'physicalCondition',
    sortable: true,
  },
  {
    id: 'estimatedRefurbishedValueMxn',
    header: 'Valor Estimado',
    accessor: (r) => `$${r.estimatedRefurbishedValueMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    align: 'right',
    sortable: true,
  },
  {
    id: 'warehouseBinLocation',
    header: 'Ubicación Almacén',
    accessor: (r) => r.warehouseBinLocation || 'POR ASIGNAR',
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (r) => (
      <VortexStatusBadge
        status={
          r.status === 'REPAIRED_READY' || r.status === 'CORE_RETURNED'
            ? 'ok'
            : r.status === 'UNDER_INSPECTION'
            ? 'warn'
            : 'info'
        }
        labelOverride={r.status}
      />
    ),
    align: 'center',
    sortable: true,
  },
  {
    id: 'actions',
    header: 'Acciones',
    accessor: (r) =>
      r.status !== 'REPAIRED_READY' ? (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onInspect(r)}
        >
          Inspeccionar
        </VortexButton>
      ) : null,
    align: 'center',
  },
];

export const vinAssignmentsColumns: VortexDataTableColumn<VehicleVinWarrantyAssignmentDto>[] = [
  {
    id: 'vehicleVin',
    header: 'Número de Serie (VIN)',
    accessor: (v) => <VortexCopyChip value={v.vehicleVin} />,
    sortable: true,
  },
  {
    id: 'unitNumber',
    header: 'Económico',
    accessor: (v) => <span className="font-bold text-[var(--vtx-accentPrimary)]">{v.unitNumber}</span>,
    sortable: true,
  },
  {
    id: 'brandModel',
    header: 'Tipo & Modelo',
    accessor: (v) => `${v.brandModel} (${v.unitType})`,
    sortable: true,
  },
  {
    id: 'deliveryDateUtc',
    header: 'Entrega Unidad',
    accessor: (v) => new Date(v.deliveryDateUtc).toLocaleDateString('es-MX'),
    align: 'center',
    sortable: true,
  },
  {
    id: 'warrantyEndDateUtc',
    header: 'Fin Garantía',
    accessor: (v) => new Date(v.warrantyEndDateUtc).toLocaleDateString('es-MX'),
    align: 'center',
    sortable: true,
  },
  {
    id: 'extendedWarrantyCovered',
    header: 'Extendida',
    accessor: (v) =>
      v.extendedWarrantyCovered ? (
        <span className="text-[var(--vtx-semanticOkText)] font-bold">SÍ</span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] font-bold">NO</span>
      ),
    align: 'center',
    sortable: true,
  },
  {
    id: 'activeClaimsCount',
    header: 'Reclamos Activos',
    accessor: 'activeClaimsCount',
    align: 'right',
    sortable: true,
  },
  {
    id: 'totalRecoveredAmountMxn',
    header: 'Total Recuperado',
    accessor: (v) => `$${v.totalRecoveredAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    align: 'right',
    sortable: true,
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (v) => (
      <VortexStatusBadge
        status={v.status === 'IN_WARRANTY' ? 'ok' : 'info'}
        labelOverride={v.status}
      />
    ),
    align: 'center',
    sortable: true,
  },
];
