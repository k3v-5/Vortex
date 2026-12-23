import {
  VortexButton,
  VortexDataTableColumn,
} from '../../components/vortex';
import type {
  TireRfidPairingDto,
  TireDismountRecordDto,
} from '../../types/modular-engine';

export interface RfidColumnProps {
  onSimulateScan: (rfid: TireRfidPairingDto) => void;
}

export const getRfidColumns = ({
  onSimulateScan,
}: RfidColumnProps): VortexDataTableColumn<TireRfidPairingDto>[] => [
  {
    id: 'tireCode',
    header: 'Llanta',
    render: (rfid) => <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{rfid.tireCode}</span>,
  },
  {
    id: 'epc',
    header: 'EPC RFID (Gen2 96-bit)',
    render: (rfid) => (
      <span className="font-mono text-xs text-[color:var(--vtx-semanticCryoText)] bg-[color:var(--vtx-semanticCryoBg)] rounded px-1.5 py-0.5 inline-block">
        {rfid.rfidTagEpcHex}
      </span>
    ),
  },
  {
    id: 'frequency',
    header: 'Frecuencia / Protocolo',
    render: (rfid) => (
      <span className="text-xs text-[color:var(--vtx-textMuted)]">
        {rfid.rfidFrequencyBand} • {rfid.protocolStandard}
      </span>
    ),
  },
  {
    id: 'technician',
    header: 'Técnico / Fecha',
    render: (rfid) => (
      <div className="text-xs">
        <span className="font-medium text-[color:var(--vtx-textPrimary)]">{rfid.pairedByTechnician}</span>
        <div className="text-[color:var(--vtx-textMuted)]">{new Date(rfid.pairingDateUtc).toLocaleDateString()}</div>
      </div>
    ),
  },
  {
    id: 'scanLocation',
    header: 'Última Lectura de Arco',
    render: (rfid) =>
      rfid.lastScannedLocation ? (
        <div>
          <span className="font-semibold text-[color:var(--vtx-textPrimary)] text-xs">{rfid.lastScannedLocation}</span>
          {rfid.lastScannedVehicleEconomicNumber && (
            <span className="ml-1 text-xs bg-[color:var(--vtx-bgSubtle)] text-[color:var(--vtx-textSecondary)] px-1 rounded">
              {rfid.lastScannedVehicleEconomicNumber}
            </span>
          )}
          <div className="text-[color:var(--vtx-textMuted)] text-xs">
            {rfid.lastScannedDateUtc && new Date(rfid.lastScannedDateUtc).toLocaleString()}
          </div>
        </div>
      ) : (
        <span className="text-xs text-[color:var(--vtx-textMuted)] italic">Sin lecturas de arco aún</span>
      ),
  },
  {
    id: 'rssi',
    header: 'RSSI Señal',
    render: (rfid) =>
      rfid.lastScannedRssiSignalDbm ? (
        <span
          className={`font-mono text-xs px-2 py-0.5 rounded ${
            rfid.lastScannedRssiSignalDbm > -60
              ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]'
              : 'bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)]'
          }`}
        >
          {rfid.lastScannedRssiSignalDbm} dBm
        </span>
      ) : (
        '—'
      ),
  },
  {
    id: 'status',
    header: 'Estado',
    render: (rfid) => (
      <span
        className={`px-2 py-0.5 text-xs font-semibold rounded-full ${
          rfid.isActiveTag
            ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]'
            : 'bg-[color:var(--vtx-bgSubtle)] text-[color:var(--vtx-textSecondary)]'
        }`}
      >
        {rfid.isActiveTag ? 'ACTIVO' : 'INACTIVO'}
      </span>
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (rfid) => (
      <VortexButton
        size="xs"
        variant="secondary"
        onClick={() => onSimulateScan(rfid)}
      >
        Simular Lectura Arco
      </VortexButton>
    ),
  },
];

export const dismountColumns: VortexDataTableColumn<TireDismountRecordDto>[] = [
  {
    id: 'folio',
    header: 'Folio',
    render: (d) => <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{d.dismountFolio}</span>,
  },
  {
    id: 'tireCode',
    header: 'Llanta',
    render: (d) => <span className="font-bold text-[color:var(--vtx-semanticCryoText)]">{d.tireCode}</span>,
  },
  {
    id: 'unit',
    header: 'Unidad / Posición',
    render: (d) => (
      <div>
        <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{d.unitEconomicNumber}</span>
        <span className="ml-1 text-xs text-[color:var(--vtx-textMuted)] font-mono">({d.positionCode})</span>
        <div className="text-xs text-[color:var(--vtx-textMuted)]">Eje {d.axleNumber}</div>
      </div>
    ),
  },
  {
    id: 'odometer',
    header: 'Odómetro / Mm Remanente',
    render: (d) => (
      <div>
        <div className="font-medium text-[color:var(--vtx-textPrimary)]">{d.dismountOdometerKm.toLocaleString()} km</div>
        <div className="text-xs font-semibold text-[color:var(--vtx-semanticWarnText)]">{d.dismountTreadDepthMm} mm</div>
      </div>
    ),
  },
  {
    id: 'reason',
    header: 'Motivo Desmonte',
    render: (d) => <span className="text-xs font-medium text-[color:var(--vtx-textSecondary)]">{d.dismountReason}</span>,
  },
  {
    id: 'destination',
    header: 'Destino Dictaminado',
    render: (d) => (
      <span
        className={`px-2 py-0.5 text-xs font-bold rounded-full ${
          d.dispositionDestination === 'ENVIO_A_RENOVADO'
            ? 'bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)]'
            : d.dispositionDestination === 'SCRAP_DESECHO_DEFINITIVO'
            ? 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)]'
            : 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]'
        }`}
      >
        {d.dispositionDestination}
      </span>
    ),
  },
  {
    id: 'technician',
    header: 'Técnico / Fecha',
    render: (d) => (
      <div className="text-xs">
        <div className="font-medium text-[color:var(--vtx-textPrimary)]">{d.dismountedByTechnician}</div>
        <div className="text-[color:var(--vtx-textMuted)]">{new Date(d.dismountDateUtc).toLocaleDateString()}</div>
      </div>
    ),
  },
  {
    id: 'notes',
    header: 'Detalle / Acta',
    render: (d) => (
      <div className="text-xs text-[color:var(--vtx-textMuted)] max-w-xs truncate">
        {d.scrapDisposalCertificateFolio ? (
          <span className="font-mono text-[color:var(--vtx-semanticCritText)] bg-[color:var(--vtx-semanticCritBg)] px-1 py-0.5 rounded">
            {d.scrapDisposalCertificateFolio}
          </span>
        ) : (
          d.diagnosticNotes || '—'
        )}
      </div>
    ),
  },
];
