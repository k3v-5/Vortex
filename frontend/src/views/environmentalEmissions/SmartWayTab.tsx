import React from 'react';
import { Plus, Truck } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
 useVortexI18n, } from '../../components/vortex';
import type { CleanTransportationSmartWayAssessmentDto } from '../../types/modular-engine';

interface SmartWayTabProps {
  smartWayList: CleanTransportationSmartWayAssessmentDto[];
  filter: string;
  setFilter: (val: string) => void;
  onOpenModal: () => void;
}

export const SmartWayTab: React.FC<SmartWayTabProps> = ({
  smartWayList,
  filter,
  setFilter,
  onOpenModal,
}) => {
  const { t } = useVortexI18n();
  const filteredSmartWay = smartWayList.filter(
    (s) =>
      s.economicNumber.toLowerCase().includes(filter.toLowerCase()) ||
      s.assessmentNotes.toLowerCase().includes(filter.toLowerCase())
  );

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
        <div className="w-full sm:w-80">
          <VortexInput
            placeholder={t('Buscar por unidad o notas...')}
            value={filter}
            onChange={(val) => setFilter(val)}
          />
        </div>

        <VortexButton
          variant="primary"
          onClick={onOpenModal}
          icon={Plus}
        >
          Nueva Evaluación SmartWay
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {filteredSmartWay.map((s) => (
          <div key={s.id} className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-5 rounded-2xl space-y-4">
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2">
                <Truck className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                <span className="text-lg font-bold text-[var(--vtx-textPrimary)]">{s.economicNumber}</span>
              </div>
              <span className={`px-3 py-1 rounded-full text-xs font-semibold ${
                s.awardLevel === 'Excelente' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]' :
                s.awardLevel === 'Bueno' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]' :
                'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]'
              }`}>
                {s.awardLevel} ({s.awardScore} pts)
              </span>
            </div>

            <div className="grid grid-cols-2 gap-3 text-xs bg-[var(--vtx-bgCanvas)] p-3 rounded-xl border border-[var(--vtx-borderDefault)]">
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Año Evaluación</span>
                <strong className="text-[var(--vtx-textPrimary)] text-sm">{s.assessmentYear}</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Rendimiento</span>
                <strong className="text-[var(--vtx-semanticOkText)] text-sm">{s.averageFuelEfficiencyKmPerLiter.toFixed(2)} km/L</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Intensidad Carbono</span>
                <strong className="text-[var(--vtx-semanticCryoText)] text-sm">{s.carbonIntensityGramsCo2PerTonKm.toFixed(1)} g/t-km</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Programa</span>
                <strong className="text-[var(--vtx-textSecondary)] text-xs">{s.programType}</strong>
              </div>
            </div>

            <div className="space-y-1.5 text-xs text-[var(--vtx-textMuted)]">
              <div className="font-semibold text-[var(--vtx-textSecondary)]">Tecnologías de Eficiencia Adoptadas:</div>
              <div className="flex flex-wrap gap-1.5">
                {s.hasSpeedGovernor && <span className="px-2 py-0.5 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-md">Gobernador 95 km/h</span>}
                {s.hasTrailerSideSkirts && <span className="px-2 py-0.5 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-md">Faldones Laterales</span>}
                {s.hasCabAeroRoofFairing && <span className="px-2 py-0.5 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-md">Deflector Cabina</span>}
                {s.hasLowRollingResistanceTires && <span className="px-2 py-0.5 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-md">Llantas SmartWay</span>}
                {s.hasAuxiliaryPowerUnitOrIdleReduction && <span className="px-2 py-0.5 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-md">APU / Paro Ralentí</span>}
                {s.hasTelematicsEcoDriving && <span className="px-2 py-0.5 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-md">Telemetría Eco</span>}
              </div>
            </div>

            {s.assessmentNotes && (
              <p className="text-xs text-[var(--vtx-textMuted)] italic bg-[var(--vtx-bgCanvas)] p-2.5 rounded-lg border border-[var(--vtx-borderDefault)]">
                "{s.assessmentNotes}"
              </p>
            )}
          </div>
        ))}
      </div>
    </div>
  );
};
