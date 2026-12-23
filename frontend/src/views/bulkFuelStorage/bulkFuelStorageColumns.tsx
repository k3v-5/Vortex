import { CheckCircle2 } from 'lucide-react';
import { VortexButton, VortexDataTableColumn } from '../../components/vortex';
import {
  BulkFuelReceptionDto,
  YardFuelDispensationDto,
  BulkFuelTransferDto,
  VeederRootAnnex30ReconciliationDto,
} from '../../types/modular-engine';

export function getReceptionsColumns(): VortexDataTableColumn<BulkFuelReceptionDto>[] {
  return [
    {
      header: 'Folio / Fecha',
      render: (r) => (
        <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
          {r.receptionFolio}
          <div className="text-[10px] text-[color:var(--vtx-textMuted)] font-normal">{r.createdAtUtc.substring(0, 10)}</div>
        </span>
      ),
    },
    {
      header: 'Tanque / Proveedor',
      render: (r) => (
        <div>
          <div className="font-bold text-[color:var(--vtx-textPrimary)]">{r.tankCode}</div>
          <div className="text-[10px] text-[color:var(--vtx-textMuted)]">{r.vendorName}</div>
        </div>
      ),
    },
    {
      header: 'Remisión / Pipa',
      render: (r) => (
        <div>
          <span className="font-semibold text-[var(--vtx-textPrimary)]">{r.remisionFolio || 'S/F'}</span>
          <div className="text-[10px] text-[color:var(--vtx-textMuted)]">Pipa: {r.pipaEconomicNumber || r.carrierTruckPlates}</div>
        </div>
      ),
    },
    {
      header: 'Lts Facturados',
      align: 'right',
      render: (r) => <span className="font-mono">{r.invoicedLiters.toLocaleString()} L</span>,
    },
    {
      header: 'Lts Recibidos',
      align: 'right',
      render: (r) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{r.physicalLitersReceived.toLocaleString()} L</span>,
    },
    {
      header: 'Discrepancia',
      align: 'right',
      render: (r) => (
        <div className={`font-mono font-semibold ${r.volumeDiscrepancyLiters < 0 ? 'text-[color:var(--vtx-semanticCritText)]' : 'text-[color:var(--vtx-semanticOkText)]'}`}>
          {r.volumeDiscrepancyLiters > 0 ? `+${r.volumeDiscrepancyLiters}` : r.volumeDiscrepancyLiters} L
          <div className="text-[10px]">{r.discrepancyPercentage.toFixed(2)}%</div>
        </div>
      ),
    },
    {
      header: 'Agua (Kolor Kut)',
      align: 'center',
      render: (r) => (
        <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${
          r.waterContaminationTestPassed
            ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] border border-[color:var(--vtx-semanticOkBorder)]'
            : 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)] border border-[color:var(--vtx-semanticCritBorder)] font-extrabold'
        }`}>
          {r.measuredWaterMm} mm {r.waterContaminationTestPassed ? '✓' : '⚠️'}
        </span>
      ),
    },
    {
      header: 'Sello Digital',
      align: 'center',
      render: (r) => (
        <span className="font-mono text-[10px] text-[color:var(--vtx-textMuted)]">
          {r.digitalSealSha256 ? `${r.digitalSealSha256.substring(0, 14)}...` : '-'}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (r) => (
        <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${
          r.status === 'Approved' ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] border border-[color:var(--vtx-semanticOkBorder)]' :
          r.status === 'DiscrepancyFlagged' ? 'bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)] border border-[color:var(--vtx-semanticWarnBorder)]' :
          'bg-[color:var(--vtx-bgElevated)] text-[color:var(--vtx-textPrimary)]'
        }`}>
          {r.status}
        </span>
      ),
    },
  ];
}

export function getDispensationsColumns(): VortexDataTableColumn<YardFuelDispensationDto>[] {
  return [
    {
      header: 'Folio / Fecha',
      render: (d) => (
        <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
          {d.dispensationFolio}
          <div className="text-[10px] text-[color:var(--vtx-textMuted)] font-normal">{d.dispensationDateUtc.substring(0, 16).replace('T', ' ')}</div>
        </span>
      ),
    },
    {
      header: 'Dispensario / Tanque',
      render: (d) => (
        <div>
          <div className="font-semibold text-[color:var(--vtx-textPrimary)]">{d.dispensaryCode}</div>
          <div className="text-[10px] text-[color:var(--vtx-textMuted)]">{d.tankCode}</div>
        </div>
      ),
    },
    {
      header: 'Tracto / Placas',
      render: (d) => (
        <div>
          <span className="font-bold text-[color:var(--vtx-semanticWarnText)]">{d.tractorCode}</span>
          <div className="text-[10px] text-[color:var(--vtx-textMuted)]">{d.tractorLicensePlate || 'Sin placas'}</div>
        </div>
      ),
    },
    {
      header: 'Operador / RFID',
      render: (d) => (
        <div>
          <div className="font-semibold text-[color:var(--vtx-textPrimary)]">{d.operatorName}</div>
          <div className="text-[10px] text-[color:var(--vtx-textMuted)] font-mono">{d.rfidTagOrVoucherCode || 'Voucher estándar'}</div>
        </div>
      ),
    },
    {
      header: 'Odómetro (Km)',
      align: 'right',
      render: (d) => <span className="font-mono">{d.odometerKm.toLocaleString()} km</span>,
    },
    {
      header: 'Litros Despachados',
      align: 'right',
      render: (d) => <span className="font-mono font-bold text-[color:var(--vtx-semanticOkText)] text-sm">{d.litersDispensed.toLocaleString()} L</span>,
    },
    {
      header: 'Costo Total',
      align: 'right',
      render: (d) => <span className="font-mono text-[color:var(--vtx-textPrimary)]">${d.totalCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      header: 'Firma Digital',
      align: 'center',
      render: (d) => (
        <span className="font-mono text-[10px] text-[color:var(--vtx-textMuted)]">
          {d.digitalSignatureSha256 ? `${d.digitalSignatureSha256.substring(0, 14)}...` : '-'}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (d) => (
        <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] border border-[color:var(--vtx-semanticOkBorder)]">
          {d.status}
        </span>
      ),
    },
  ];
}

export function getTransfersColumns(onConfirmTransfer: (transfer: BulkFuelTransferDto) => void): VortexDataTableColumn<BulkFuelTransferDto>[] {
  return [
    {
      header: 'Folio / Fecha',
      render: (t) => (
        <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
          {t.transferFolio}
          <div className="text-[10px] text-[color:var(--vtx-textMuted)] font-normal">{t.transferDateUtc.substring(0, 10)}</div>
        </span>
      ),
    },
    {
      header: 'Tanque Origen',
      render: (t) => (
        <div>
          <div className="font-semibold text-[color:var(--vtx-textPrimary)]">{t.sourceTankCode}</div>
          <div className="text-[10px] text-[color:var(--vtx-textMuted)]">{t.sourceYardLocation}</div>
        </div>
      ),
    },
    {
      header: 'Tanque Destino',
      render: (t) => (
        <div>
          <div className="font-semibold text-[color:var(--vtx-textPrimary)]">{t.targetTankCode}</div>
          <div className="text-[10px] text-[color:var(--vtx-textMuted)]">{t.targetYardLocation}</div>
        </div>
      ),
    },
    {
      header: 'Chofer / Transporte',
      render: (t) => (
        <div>
          <div className="font-semibold text-[color:var(--vtx-textPrimary)]">{t.driverName}</div>
          <div className="text-[10px] text-[color:var(--vtx-textMuted)]">{t.transportVehiclePlate}</div>
        </div>
      ),
    },
    {
      header: 'Lts Enviados',
      align: 'right',
      render: (t) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{t.transferredLitersSent.toLocaleString()} L</span>,
    },
    {
      header: 'Lts Recibidos',
      align: 'right',
      render: (t) => (
        <span className="font-mono text-[color:var(--vtx-semanticOkText)]">
          {t.transferredLitersReceived > 0 ? `${t.transferredLitersReceived.toLocaleString()} L` : '-'}
        </span>
      ),
    },
    {
      header: 'Merma Tránsito',
      align: 'right',
      render: (t) => (
        <span className="font-mono font-semibold text-[color:var(--vtx-semanticWarnText)]">
          {t.inTransitLossLiters > 0 ? `${t.inTransitLossLiters} L (${t.lossPercentage.toFixed(2)}%)` : '-'}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (t) => (
        <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${
          t.status === 'Confirmed' ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] border border-[color:var(--vtx-semanticOkBorder)]' :
          t.status === 'Requested' ? 'bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)] border border-[color:var(--vtx-semanticWarnBorder)]' :
          'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)] border border-[color:var(--vtx-semanticCritBorder)]'
        }`}>
          {t.status}
        </span>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (t) => t.status === 'Requested' ? (
        <VortexButton
          variant="success"
          size="xs"
          icon={CheckCircle2}
          onClick={() => onConfirmTransfer(t)}
        >
          Confirmar
        </VortexButton>
      ) : null,
    },
  ];
}

export function getReconciliationsColumns(): VortexDataTableColumn<VeederRootAnnex30ReconciliationDto>[] {
  return [
    {
      header: 'Folio / Fecha',
      render: (rec) => (
        <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
          {rec.reconciliationFolio}
          <div className="text-[10px] text-[color:var(--vtx-textMuted)] font-normal">{rec.reconciliationDate.substring(0, 10)}</div>
        </span>
      ),
    },
    {
      header: 'Tanque',
      render: (rec) => <span className="font-bold text-[color:var(--vtx-textPrimary)]">{rec.tankCode}</span>,
    },
    {
      header: 'Inv. Inicial',
      align: 'right',
      render: (rec) => <span className="font-mono">{rec.openingInventoryLiters.toLocaleString()} L</span>,
    },
    {
      header: 'Entradas (Compras+Trf)',
      align: 'right',
      render: (rec) => (
        <span className="font-mono text-[color:var(--vtx-semanticCryoText)]">
          +{(rec.totalReceptionsPurchasedLiters + rec.totalTransfersInLiters).toLocaleString()} L
        </span>
      ),
    },
    {
      header: 'Salidas (Despachos)',
      align: 'right',
      render: (rec) => (
        <span className="font-mono text-[color:var(--vtx-semanticCryoText)]">
          -{(rec.totalDispensedLiters + rec.totalTransfersOutLiters).toLocaleString()} L
        </span>
      ),
    },
    {
      header: 'Cierre Teórico',
      align: 'right',
      render: (rec) => (
        <span className="font-mono text-[color:var(--vtx-textPrimary)] font-semibold">
          {rec.theoreticalClosingInventoryLiters.toLocaleString()} L
        </span>
      ),
    },
    {
      header: 'Cierre Sonda Físico',
      align: 'right',
      render: (rec) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          {rec.physicalVeederRootClosingLiters.toLocaleString()} L
        </span>
      ),
    },
    {
      header: 'Varianza',
      align: 'right',
      render: (rec) => (
        <div className={`font-mono font-bold ${
          !rec.isWithinSatTolerance
            ? 'text-[color:var(--vtx-semanticCritText)]'
            : 'text-[color:var(--vtx-semanticOkText)]'
        }`}>
          {rec.volumeVarianceLiters > 0 ? `+${rec.volumeVarianceLiters}` : rec.volumeVarianceLiters} L
          <div className="text-[10px]">{rec.variancePercentage.toFixed(2)}%</div>
        </div>
      ),
    },
    {
      header: 'Tolerancia SAT',
      align: 'center',
      render: (rec) => (
        <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${
          rec.isWithinSatTolerance
            ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] border border-[color:var(--vtx-semanticOkBorder)]'
            : 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)] border border-[color:var(--vtx-semanticCritBorder)] animate-pulse'
        }`}>
          {rec.isWithinSatTolerance ? 'SAT CUMPLE' : 'AUDITORÍA DISCREPANCIA'}
        </span>
      ),
    },
    {
      header: 'Hash Anexo 30 JSON',
      align: 'center',
      render: (rec) => (
        <span className="font-mono text-[10px] text-[color:var(--vtx-semanticCryoText)]">
          {rec.satAnnex30JsonHash ? `${rec.satAnnex30JsonHash.substring(0, 14)}...` : '-'}
        </span>
      ),
    },
  ];
}
