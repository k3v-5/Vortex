import React from 'react';
import { Plus, AlertTriangle } from 'lucide-react';
import { VortexSelect, VortexButton } from '../../components/vortex';
import { DiagnosticTroubleCodeDto } from '../../types/modular-engine';

interface PredictiveMaintenanceDtcTabProps {
  dtcs: DiagnosticTroubleCodeDto[];
  systemFilter: string;
  onSystemFilterChange: (val: string) => void;
  onOpenDtcModal: () => void;
}

export const PredictiveMaintenanceDtcTab: React.FC<PredictiveMaintenanceDtcTabProps> = ({
  dtcs,
  systemFilter,
  onSystemFilterChange,
  onOpenDtcModal,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row justify-between items-center gap-3">
        <div className="w-64">
          <VortexSelect
            label="Sistema:"
            value={systemFilter}
            onChange={onSystemFilterChange}
            options={[
              { value: 'TODOS', label: 'Todos los Sistemas' },
              { value: 'MOTOR', label: 'Motor' },
              { value: 'EMISIONES_AFTERTREATMENT', label: 'Emisiones / Aftertreatment' },
              { value: 'TRANSMISION', label: 'Transmisión' },
              { value: 'FRENOS_ABS', label: 'Frenos ABS' },
              { value: 'SISTEMA_ELECTRICO', label: 'Sistema Eléctrico' },
            ]}
          />
        </div>
        <VortexButton
          onClick={onOpenDtcModal}
          variant="primary"
          icon={Plus}
        >
          Nuevo Código DTC J1939
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {dtcs.map((d) => (
          <div key={d.id} className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-3">
            <div className="flex items-start justify-between">
              <div>
                <span className="text-xs font-bold tracking-wider uppercase text-[var(--vtx-textMuted)]">{d.systemCategory}</span>
                <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)] mt-0.5">{d.dtcFormattedCode}</h3>
              </div>
              <span
                className={`inline-flex items-center px-2 py-0.5 rounded text-xs font-bold ${
                  d.dashLamp === 'RED_STOP_LAMP'
                    ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
                    : d.dashLamp === 'AMBER_WARNING'
                    ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
                    : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
                }`}
              >
                {d.dashLamp}
              </span>
            </div>

            <p className="text-sm text-[var(--vtx-textSecondary)] font-medium">{d.description}</p>

            {d.recommendedAction && (
              <div className="bg-[var(--vtx-bgElevated)] p-2.5 rounded-lg text-xs text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderDefault)]">
                <span className="font-semibold text-[var(--vtx-textPrimary)]">Acción sugerida: </span>
                {d.recommendedAction}
              </div>
            )}

            <div className="pt-2 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between text-xs text-[var(--vtx-textMuted)]">
              <span className="flex items-center gap-1">
                {d.derateRisk ? (
                  <span className="text-[var(--vtx-semanticCritText)] font-bold flex items-center gap-1">
                    <AlertTriangle className="h-3.5 w-3.5" /> Riesgo Derate ECM
                  </span>
                ) : (
                  <span className="text-[var(--vtx-textMuted)]">Sin riesgo de derate</span>
                )}
              </span>
              <span>Límite: {d.maxOperatingHoursBeforeLockout} hrs</span>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
