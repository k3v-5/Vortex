import {
  VortexDataTableColumn,
  VortexStatusBadge,
} from '../../components/vortex';
import {
  TireRoadsideEmergencyServiceDto,
  TireRetreadBatchItemDto,
} from '../../types/modular-engine';
import { QrCode } from 'lucide-react';

export function createRoadsideColumns(): VortexDataTableColumn<TireRoadsideEmergencyServiceDto>[] {
  return [
    {
      id: 'serviceFolio',
      header: 'Folio Servicio',
      render: (r) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{r.serviceFolio}</span>,
    },
    {
      id: 'unitPlate',
      header: 'Unidad / Llanta',
      render: (r) => (
        <div>
          <span className="font-semibold block">{r.unitPlate} ({r.positionCode})</span>
          <span className="text-[10px] font-mono text-[var(--vtx-semanticCryoText)]">{r.tireCode}</span>
        </div>
      ),
    },
    {
      id: 'routeLocation',
      header: 'Ubicación Carretera',
      render: (r) => <span className="text-[var(--vtx-textSecondary)] font-medium">{r.routeLocation}</span>,
    },
    {
      id: 'repairType',
      header: 'Tipo Reparación',
      render: (r) => (
        <VortexStatusBadge status="warning" labelOverride={r.repairType} />
      ),
    },
    {
      id: 'serviceProviderName',
      header: 'Proveedor / Talachera',
      render: (r) => (
        <div>
          <span className="font-semibold text-[var(--vtx-textPrimary)] block">{r.serviceProviderName}</span>
          <span className="text-[10px] text-[var(--vtx-textMuted)]">{r.providerInvoiceOrTicket || 'Comprobante s/n'}</span>
        </div>
      ),
    },
    {
      id: 'pressures',
      header: 'Presión Antes/Desp',
      align: 'center',
      render: (r) => (
        <span className="font-mono text-xs">
          <span className="text-[var(--vtx-semanticCritText)] font-semibold">{r.pressureBeforePsi} PSI</span>
          {' → '}
          <span className="text-[var(--vtx-semanticOkText)] font-bold">{r.pressureAfterPsi} PSI</span>
        </span>
      ),
    },
    {
      id: 'serviceCost',
      header: 'Costo MXN',
      align: 'right',
      render: (r) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          ${r.serviceCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'driverLicenseNumber',
      header: 'Operador / Licencia',
      render: (r) => (
        <div className="text-[11px]">
          <span className="block font-mono">{r.driverLicenseNumber}</span>
          <span className="text-[10px] text-[var(--vtx-textMuted)]">Autorizó: {r.authorizedByUsername}</span>
        </div>
      ),
    },
    {
      id: 'selloDigital',
      header: 'Sello Digital',
      align: 'center',
      render: (r) =>
        r.selloDigitalSha256 ? (
          <span
            title={`Control: ${r.selloDigitalSha256}`}
            className="inline-flex items-center gap-1 font-mono text-[9px] text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-1.5 py-0.5 rounded"
          >
            <QrCode className="w-3 h-3" />
            {r.selloDigitalSha256.substring(0, 8)}...
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-[10px]">N/D</span>
        ),
    },
  ];
}

export function createRetreadColumns(): VortexDataTableColumn<TireRetreadBatchItemDto>[] {
  return [
    {
      id: 'batchFolio',
      header: 'Folio Lote',
      render: (b) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{b.batchFolio}</span>,
    },
    {
      id: 'tireCode',
      header: 'Neumático',
      render: (b) => <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{b.tireCode}</span>,
    },
    {
      id: 'retreadPlantName',
      header: 'Planta de Renovado',
      render: (b) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{b.retreadPlantName}</span>,
    },
    {
      id: 'appliedTreadPattern',
      header: 'Diseño Aplicado',
      render: (b) => <span className="text-[var(--vtx-textSecondary)] font-medium">{b.appliedTreadPattern}</span>,
    },
    {
      id: 'retreadCycleNumber',
      header: 'Ciclo',
      align: 'center',
      render: (b) => <span className="font-bold font-mono">R{b.retreadCycleNumber}</span>,
    },
    {
      id: 'appliedTreadDepthMm',
      header: 'Milímetros',
      align: 'center',
      render: (b) => <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">{b.appliedTreadDepthMm.toFixed(1)} mm</span>,
    },
    {
      id: 'retreadUnitCost',
      header: 'Costo Renovado',
      align: 'right',
      render: (b) => (
        <span className="font-mono font-semibold">
          ${b.retreadUnitCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'casingAcceptanceVerdict',
      header: 'Veredicto Shearography',
      render: (b) => (
        <VortexStatusBadge
          status={b.casingAcceptanceVerdict.includes('APROBADO') ? 'success' : 'danger'}
          labelOverride={b.casingAcceptanceVerdict}
        />
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      render: (b) => <span className="font-semibold text-xs text-[var(--vtx-textSecondary)]">{b.status}</span>,
    },
  ];
}
