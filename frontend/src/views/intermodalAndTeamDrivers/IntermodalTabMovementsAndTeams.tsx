import React from 'react';
import { Plus, ShieldCheck, AlertTriangle } from 'lucide-react';
import {
  VortexButton,
  VortexSelect,
  VortexDataTable,
  VortexStatusBadge,
} from '../../components/vortex';
import { movementColumns, dollyColumns } from './IntermodalColumns';
import {
  ForeignBoxMovementDto,
  TeamDriverCrewDto,
  DollyTrailerLinkDto,
} from './types';

interface IntermodalTabMovementsAndTeamsProps {
  activeTab: 'movements' | 'team-crews' | 'dolly-full';
  movementTypeFilter: string;
  setMovementTypeFilter: (val: string) => void;
  filteredMovements: ForeignBoxMovementDto[];
  onOpenMovementModal: () => void;

  teamCrews: TeamDriverCrewDto[];
  onOpenTeamCrewModal: () => void;

  dollyLinks: DollyTrailerLinkDto[];
  onOpenDollyModal: () => void;
}

export const IntermodalTabMovementsAndTeams: React.FC<IntermodalTabMovementsAndTeamsProps> = ({
  activeTab,
  movementTypeFilter,
  setMovementTypeFilter,
  filteredMovements,
  onOpenMovementModal,
  teamCrews,
  onOpenTeamCrewModal,
  dollyLinks,
  onOpenDollyModal,
}) => {
  if (activeTab === 'movements') {
    return (
      <div className="space-y-4">
        <div className="flex flex-col sm:flex-row justify-between items-center gap-3">
          <div className="flex items-center gap-3">
            <VortexSelect
              value={movementTypeFilter}
              onChange={(val) => setMovementTypeFilter(String(val))}
              options={[
                { value: 'ALL', label: 'Todos los movimientos' },
                { value: 'COLOCACION', label: 'Colocación' },
                { value: 'RECOLECCION', label: 'Recolección' },
                { value: 'CRUCE', label: 'Cruce Binacional' },
                { value: 'INTERCAMBIO_BODEGA', label: 'Intercambio en Bodega' },
                { value: 'DEVOLUCION_VACIO', label: 'Devolución Vacío' },
              ]}
            />
          </div>
          <VortexButton
            variant="primary"
            onClick={onOpenMovementModal}
            icon={Plus}
          >
            Registrar Movimiento de Caja
          </VortexButton>
        </div>

        <VortexDataTable
          columns={movementColumns}
          data={filteredMovements}
          emptyMessage="No existen movimientos de colocación o cruces en el periodo"
        />
      </div>
    );
  }

  if (activeTab === 'team-crews') {
    return (
      <div className="space-y-4">
        <div className="flex justify-between items-center">
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Configuración de doble operador continuo para rutas críticas, nocturnas y cruces transfronterizos.
          </p>
          <VortexButton
            variant="primary"
            onClick={onOpenTeamCrewModal}
            icon={Plus}
          >
            Configurar Cuadrilla Team
          </VortexButton>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {teamCrews.map((tc) => (
            <div
              key={tc.id}
              className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 space-y-4 hover:border-[var(--vtx-borderStrong)] transition-colors"
            >
              <div className="flex justify-between items-start">
                <div>
                  <span className="font-mono text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)] font-semibold">
                    {tc.teamCode}
                  </span>
                  <h3 className="font-semibold text-sm text-[var(--vtx-textPrimary)] mt-1.5">{tc.teamName}</h3>
                </div>
                <VortexStatusBadge
                  status={tc.isActive ? 'success' : 'neutral'}
                  labelOverride={tc.isActive ? 'ACTIVO' : 'INACTIVO'}
                />
              </div>

              <div className="space-y-2 text-xs border-t border-[var(--vtx-borderDefault)] pt-3">
                <div className="flex justify-between text-[var(--vtx-textMuted)]">
                  <span>Operador Titular:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium">{tc.primaryDriverName}</span>
                </div>
                <div className="flex justify-between text-[var(--vtx-textMuted)]">
                  <span>Segundo Operador:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium">{tc.secondaryDriverName}</span>
                </div>
                <div className="flex justify-between text-[var(--vtx-textMuted)]">
                  <span>Tracto Asignado:</span>
                  <span className="text-[var(--vtx-semanticCryoText)] font-mono font-semibold">
                    {tc.assignedTractorEconomicNumber}
                  </span>
                </div>
                <div className="flex justify-between text-[var(--vtx-textMuted)]">
                  <span>Esquema Reparto:</span>
                  <span className="text-[var(--vtx-textPrimary)]">
                    {tc.splitType} ({tc.primaryDriverSplitPercentage}% / {tc.secondaryDriverSplitPercentage}%)
                  </span>
                </div>
              </div>

              <div className="flex flex-wrap gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
                {tc.isCertifiedFastC_TPAT && (
                  <span className="text-[11px] px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)] flex items-center gap-1">
                    <ShieldCheck className="w-3 h-3" /> FAST / Seguridad
                  </span>
                )}
                {tc.isCertifiedHazmat && (
                  <span className="text-[11px] px-2 py-0.5 rounded bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)] flex items-center gap-1">
                    <AlertTriangle className="w-3 h-3" /> Hazmat Certificado
                  </span>
                )}
              </div>
            </div>
          ))}
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <p className="text-xs text-[var(--vtx-textMuted)]">
          Configuración de doble semirremolque articulado (Full) y verificación reglamentaria SCT NOM-012.
        </p>
        <VortexButton
          variant="primary"
          onClick={onOpenDollyModal}
          icon={Plus}
        >
          Registrar Configuración Full / Dolly
        </VortexButton>
      </div>

      <VortexDataTable
        columns={dollyColumns}
        data={dollyLinks}
        emptyMessage="No hay combinaciones Full registradas"
      />
    </div>
  );
};
