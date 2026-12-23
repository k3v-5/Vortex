import React from 'react';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  TireTechnicalSpecificationDto,
  TireDamageDiagnosisDto,
  MountTireRequestDto,
  DismountTireRequestDto,
  CreateTireDamageDiagnosisDto,
} from '../../types/modular-engine';
import {
  ArrowUpRight,
  ArrowDownRight,
  QrCode,
  ShieldCheck,
} from 'lucide-react';

interface CreateSpecificationColumnsParams {
  mountForm: MountTireRequestDto;
  setMountForm: React.Dispatch<React.SetStateAction<MountTireRequestDto>>;
  dismountForm: DismountTireRequestDto;
  setDismountForm: React.Dispatch<React.SetStateAction<DismountTireRequestDto>>;
  damageForm: CreateTireDamageDiagnosisDto;
  setDamageForm: React.Dispatch<React.SetStateAction<CreateTireDamageDiagnosisDto>>;
  setSelectedTire: (tire: TireTechnicalSpecificationDto | null) => void;
  setShowMountModal: (show: boolean) => void;
  setShowDismountModal: (show: boolean) => void;
  setShowDamageModal: (show: boolean) => void;
}

export function createSpecificationColumns({
  mountForm,
  setMountForm,
  dismountForm,
  setDismountForm,
  damageForm,
  setDamageForm,
  setSelectedTire,
  setShowMountModal,
  setShowDismountModal,
  setShowDamageModal,
}: CreateSpecificationColumnsParams): VortexDataTableColumn<TireTechnicalSpecificationDto>[] {
  return [
    {
      id: 'tireCode',
      header: 'Código Llanta',
      accessor: 'tireCode',
      render: (s) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{s.tireCode}</span>,
    },
    {
      id: 'serialNumber',
      header: 'Serie / DOT',
      render: (s) => (
        <div>
          <span className="font-mono block">{s.serialNumber}</span>
          <span className="text-[10px] text-[var(--vtx-textMuted)]">{s.dotCode}</span>
        </div>
      ),
    },
    {
      id: 'brand',
      header: 'Marca / Medida',
      render: (s) => (
        <div>
          <span className="font-semibold text-[var(--vtx-textPrimary)] block">{s.brand}</span>
          <span className="text-[10px] text-[var(--vtx-textMuted)]">{s.size} ({s.model})</span>
        </div>
      ),
    },
    {
      id: 'conditionStatus',
      header: 'Condición',
      render: (s) => (
        <VortexStatusBadge
          status={
            s.conditionStatus.includes('NUEVA')
              ? 'success'
              : s.conditionStatus.includes('RENOVADA')
              ? 'info'
              : s.conditionStatus.includes('SCRAP')
              ? 'danger'
              : 'neutral'
          }
          labelOverride={s.conditionStatus}
        />
      ),
    },
    {
      id: 'currentTreadDepthMm',
      header: 'Milímetros',
      align: 'center',
      render: (s) => {
        const isCritical = s.currentTreadDepthMm < 3.0;
        const isWarning = s.currentTreadDepthMm >= 3.0 && s.currentTreadDepthMm < 4.5;
        return (
          <span
            className={`font-bold font-mono px-2 py-0.5 rounded ${
              isCritical
                ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] font-extrabold animate-pulse'
                : isWarning
                ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] font-semibold'
                : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
            }`}
          >
            {s.currentTreadDepthMm.toFixed(1)} mm
          </span>
        );
      },
    },
    {
      id: 'totalAccumulatedKm',
      header: 'Km Acumulados',
      align: 'right',
      render: (s) => <span className="font-mono font-medium">{s.totalAccumulatedKm.toLocaleString()} km</span>,
    },
    {
      id: 'costPerKm',
      header: 'CPK ($/km)',
      align: 'right',
      render: (s) => (
        <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">
          ${s.costPerKm.toFixed(4)}
        </span>
      ),
    },
    {
      id: 'unitPosition',
      header: 'Unidad / Posición',
      render: (s) =>
        s.isCurrentlyMounted ? (
          <div>
            <span className="font-semibold text-[var(--vtx-textPrimary)] block">
              {s.currentUnitPlate}
            </span>
            <span className="text-[10px] font-mono text-[var(--vtx-semanticCryoText)]">
              {s.currentPositionCode}
            </span>
          </div>
        ) : (
          <span className="text-[var(--vtx-textMuted)] italic">En Inventario</span>
        ),
    },
    {
      id: 'ctpat',
      header: 'Seguridad',
      align: 'center',
      render: (s) =>
        s.isCtpatInspected ? (
          <span className="inline-flex items-center gap-1 text-[var(--vtx-semanticOkText)] font-semibold text-[10px]">
            <ShieldCheck className="w-3.5 h-3.5" />
            Aprobada
          </span>
        ) : (
          <span className="text-[var(--vtx-semanticWarnText)] text-[10px]">Pendiente</span>
        ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (s) => (
        <div className="flex items-center justify-center gap-1">
          {!s.isCurrentlyMounted ? (
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => {
                setSelectedTire(s);
                setMountForm({ ...mountForm, tireCode: s.tireCode, mountingTreadDepthMm: s.currentTreadDepthMm });
                setShowMountModal(true);
              }}
              icon={ArrowUpRight}
              title="Montar en eje vehicular"
            >
              Montar
            </VortexButton>
          ) : (
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => {
                setSelectedTire(s);
                setDismountForm({
                  ...dismountForm,
                  tireCode: s.tireCode,
                  dismountOdometer: (s.currentMountingOdometer ?? 0) + 15000,
                  currentTreadDepthMm: Math.max(1.5, s.currentTreadDepthMm - 2.5),
                });
                setShowDismountModal(true);
              }}
              icon={ArrowDownRight}
              title="Desmontar neumático"
            >
              Desmontar
            </VortexButton>
          )}

          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => {
              setSelectedTire(s);
              setDamageForm({
                ...damageForm,
                tireCode: s.tireCode,
                unitPlate: s.currentUnitPlate || '55-AA-1A',
                positionCode: s.currentPositionCode || 'POS-01-DIR-IZQ',
                treadDepthAtDiagnosisMm: s.currentTreadDepthMm,
              });
              setShowDamageModal(true);
            }}
            title="Dictaminar daño / chatarrizar"
          >
            Dictamen
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function createDamageColumns(): VortexDataTableColumn<TireDamageDiagnosisDto>[] {
  return [
    {
      id: 'diagnosisFolio',
      header: 'Folio Dictamen',
      render: (d) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{d.diagnosisFolio}</span>,
    },
    {
      id: 'tireCode',
      header: 'Neumático',
      render: (d) => <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{d.tireCode}</span>,
    },
    {
      id: 'unitPlate',
      header: 'Unidad / Posición',
      render: (d) => (
        <div>
          <span className="font-semibold block">{d.unitPlate}</span>
          <span className="text-[10px] text-[var(--vtx-textMuted)]">{d.positionCode}</span>
        </div>
      ),
    },
    {
      id: 'damageType',
      header: 'Zona / Tipo Daño',
      render: (d) => (
        <div>
          <span className="font-semibold block text-[var(--vtx-textPrimary)]">{d.damageType}</span>
          <span className="text-[10px] text-[var(--vtx-textMuted)]">{d.affectedZone}</span>
        </div>
      ),
    },
    {
      id: 'rootCause',
      header: 'Causa Raíz',
      render: (d) => <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] max-w-xs truncate block">{d.rootCause}</span>,
    },
    {
      id: 'technicalVerdict',
      header: 'Veredicto Pericial',
      render: (d) => (
        <VortexStatusBadge
          status={
            d.technicalVerdict.includes('SCRAP')
              ? 'danger'
              : d.technicalVerdict.includes('REPARABLE')
              ? 'warning'
              : 'info'
          }
          labelOverride={d.technicalVerdict}
        />
      ),
    },
    {
      id: 'residualCasqueValue',
      header: 'Valor Casco',
      align: 'right',
      render: (d) => (
        <span className="font-mono font-semibold">
          ${d.residualCasqueValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'technicianUsername',
      header: 'Perito',
      render: (d) => <span className="font-medium text-[var(--vtx-textSecondary)]">{d.technicianUsername}</span>,
    },
    {
      id: 'selloDigital',
      header: 'Sello Digital',
      align: 'center',
      render: (d) =>
        d.selloDigitalSha256 ? (
          <span
            title={`Control: ${d.selloDigitalSha256}`}
            className="inline-flex items-center gap-1 font-mono text-[9px] text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-1.5 py-0.5 rounded"
          >
            <QrCode className="w-3 h-3" />
            {d.selloDigitalSha256.substring(0, 8)}...
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-[10px]">N/D</span>
        ),
    },
  ];
}
