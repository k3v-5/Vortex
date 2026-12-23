import {
  Truck,
  Clock,
  AlertTriangle,
  CheckCircle,
  XCircle,
  Phone,
  Eye,
  FileCheck2,
  Barcode,
  X,
} from 'lucide-react';
import {
  VortexButton,
  VortexDataTableColumn,
} from '../../components/vortex';
import type {
  FirstMilePickupOrderDto,
  FirstMilePickupStatus,
  CrossDockStatus,
  AddPackageToPickupDto,
} from '../../types/modular-engine';

export const getStatusBadge = (status: FirstMilePickupStatus) => {
  switch (status) {
    case 'Completed':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]"><CheckCircle className="w-3 h-3 mr-1" /> Completada</span>;
    case 'AtOriginLoading':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]"><Clock className="w-3 h-3 mr-1" /> En Carga (Origen)</span>;
    case 'EnRouteToOrigin':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]"><Truck className="w-3 h-3 mr-1" /> En Ruta</span>;
    case 'IncidentDelayed':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]"><AlertTriangle className="w-3 h-3 mr-1" /> Demora / Incidencia</span>;
    case 'Cancelled':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]"><XCircle className="w-3 h-3 mr-1" /> Cancelada</span>;
    default:
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]"><Clock className="w-3 h-3 mr-1" /> Programada</span>;
  }
};

export const getCrossDockBadge = (status: CrossDockStatus) => {
  switch (status) {
    case 'Consolidated':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">Consolidado</span>;
    case 'LoadedOnTrunk':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">Cargado en Troncal</span>;
    case 'DispatchedInTransit':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">En Ruta Troncal</span>;
    case 'ReceivedAtDestHub':
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">Recibido en Destino</span>;
    default:
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">En Clasificación</span>;
  }
};

export function getOrdersColumns(
  onViewDetail: (ord: FirstMilePickupOrderDto) => void,
  onComplete: (ord: FirstMilePickupOrderDto) => void,
  onIncident: (ord: FirstMilePickupOrderDto) => void,
): VortexDataTableColumn<FirstMilePickupOrderDto>[] {
  return [
    {
      header: 'Folio & Fecha',
      key: 'pickupFolio',
      render: (ord) => (
        <div>
          <div className="font-semibold text-[var(--vtx-semanticCryoText)]">{ord.pickupFolio}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)]">{new Date(ord.scheduledPickupDateUtc).toLocaleDateString()}</div>
        </div>
      ),
    },
    {
      header: 'Cliente & RFC',
      key: 'customerBusinessName',
      render: (ord) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{ord.customerBusinessName}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)] font-mono">{ord.customerRfc}</div>
        </div>
      ),
    },
    {
      header: 'Origen & Contacto',
      key: 'originAddress',
      render: (ord) => (
        <div>
          <div className="text-xs text-[var(--vtx-textPrimary)] truncate max-w-xs">{ord.originAddress}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)] flex items-center gap-1 mt-0.5">
            <Phone className="w-3 h-3 text-[var(--vtx-textMuted)]" /> {ord.contactPerson} ({ord.contactPhone})
          </div>
        </div>
      ),
    },
    {
      header: 'Operador / Unidad',
      key: 'assignedDriverName',
      render: (ord) => (
        <div>
          <div className="text-xs font-medium text-[var(--vtx-textPrimary)]">{ord.assignedDriverName || 'Sin Asignar'}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)]">{ord.assignedTractorEconomicNumber || 'Sin Unidad'}</div>
        </div>
      ),
    },
    {
      header: 'Bultos / Escaneados',
      key: 'packagesCount',
      align: 'center',
      render: (ord) => {
        const scannedCount = ord.packages.filter((p) => p.isScannedAtPickup).length;
        return (
          <span
            className={`inline-block px-2 py-0.5 rounded text-xs font-semibold ${
              scannedCount === ord.packages.length
                ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
            }`}
          >
            {scannedCount} / {ord.packages.length} escaneados
          </span>
        );
      },
    },
    {
      header: 'Peso Bruto / Vol.',
      key: 'totalGrossWeightKg',
      align: 'right',
      render: (ord) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{ord.totalGrossWeightKg} kg bruto</div>
          <div className="text-xs text-[var(--vtx-semanticCryoText)] font-mono">{ord.totalVolumetricWeightKg} kg vol.</div>
        </div>
      ),
    },
    {
      header: 'Estatus',
      key: 'status',
      align: 'center',
      render: (ord) => getStatusBadge(ord.status),
    },
    {
      header: 'Acciones',
      key: 'actions',
      align: 'center',
      render: (ord) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            variant="ghost"
            size="xs"
            icon={Eye}
            onClick={() => onViewDetail(ord)}
          />
          {ord.status !== 'Completed' && ord.status !== 'Cancelled' && (
            <>
              <VortexButton
                variant="success"
                size="xs"
                icon={FileCheck2}
                onClick={() => onComplete(ord)}
              />
              <VortexButton
                variant="secondary"
                size="xs"
                icon={AlertTriangle}
                onClick={() => onIncident(ord)}
              />
            </>
          )}
        </div>
      ),
    },
  ];
}

export function getPackagesColumns(
  onScanPackage: (packageId: number) => void,
): VortexDataTableColumn<any>[] {
  return [
    {
      header: 'Tracking / Guía',
      key: 'waybillTrackingCode',
      render: (pkg) => (
        <div>
          <div className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{pkg.waybillTrackingCode}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)] font-mono">{pkg.barcodeToken}</div>
        </div>
      ),
    },
    {
      header: 'Descripción de Mercancía',
      key: 'productDescription',
      render: (pkg) => (
        <div>
          <span className="font-medium text-[var(--vtx-textPrimary)]">{pkg.productDescription}</span>
          <div className="text-xs text-[var(--vtx-textSecondary)]">Embalaje: {pkg.packagingTypeCode} | Cant: {pkg.quantityPieces} pza(s)</div>
        </div>
      ),
    },
    {
      header: 'Orden Folio & Cliente',
      key: 'orderFolio',
      render: (pkg) => (
        <div className="text-xs">
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{pkg.orderFolio}</div>
          <div className="text-[var(--vtx-textSecondary)]">{pkg.customerName}</div>
        </div>
      ),
    },
    {
      header: 'Dimensiones (L x W x H)',
      key: 'dimensions',
      align: 'center',
      render: (pkg) => (
        <span className="text-xs font-mono text-[var(--vtx-textSecondary)]">
          {pkg.lengthCm} × {pkg.widthCm} × {pkg.heightCm} cm
        </span>
      ),
    },
    {
      header: 'Peso Bruto',
      key: 'grossWeightKg',
      align: 'right',
      render: (pkg) => <span className="font-medium text-[var(--vtx-textPrimary)]">{pkg.grossWeightKg} kg</span>,
    },
    {
      header: 'Peso Volumétrico',
      key: 'volumetricWeightKg',
      align: 'right',
      render: (pkg) => <span className="text-[var(--vtx-semanticCryoText)] font-mono">{pkg.volumetricWeightKg} kg</span>,
    },
    {
      header: 'Peso Facturable',
      key: 'billableWeightKg',
      align: 'right',
      render: (pkg) => <span className="font-bold text-[var(--vtx-textPrimary)]">{pkg.billableWeightKg} kg</span>,
    },
    {
      header: 'Escaneo en Sitio',
      key: 'isScannedAtPickup',
      align: 'center',
      render: (pkg) =>
        pkg.isScannedAtPickup ? (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
            <CheckCircle className="w-3 h-3 mr-1" /> Escaneado
          </span>
        ) : (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textMuted)]">
            Pendiente
          </span>
        ),
    },
    {
      header: 'Acción',
      key: 'actions',
      align: 'center',
      render: (pkg) =>
        !pkg.isScannedAtPickup ? (
          <VortexButton
            variant="primary"
            size="xs"
            icon={Barcode}
            onClick={() => onScanPackage(pkg.id)}
          >
            Escanear
          </VortexButton>
        ) : null,
    },
  ];
}

export function getModalPackagesColumns(
  onRemovePackage: (idx: number) => void,
): VortexDataTableColumn<AddPackageToPickupDto>[] {
  return [
    {
      header: 'Guía',
      key: 'waybillTrackingCode',
      render: (p) => <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{p.waybillTrackingCode}</span>,
    },
    {
      header: 'Descripción',
      key: 'productDescription',
      render: (p) => <span className="text-[var(--vtx-textPrimary)]">{p.productDescription}</span>,
    },
    {
      header: 'Peso Bruto',
      key: 'grossWeightKg',
      align: 'right',
      render: (p) => <span className="font-bold text-[var(--vtx-textPrimary)]">{p.grossWeightKg} kg</span>,
    },
    {
      header: 'Dims (L×W×H)',
      key: 'dimensions',
      align: 'right',
      render: (p) => <span className="font-mono text-[var(--vtx-textSecondary)]">{p.lengthCm}×{p.widthCm}×{p.heightCm}</span>,
    },
    {
      header: 'Quitar',
      key: 'actions',
      align: 'center',
      render: (_, idx) => (
        <VortexButton
          variant="danger"
          size="xs"
          icon={X}
          onClick={() => onRemovePackage(idx)}
        />
      ),
    },
  ];
}
