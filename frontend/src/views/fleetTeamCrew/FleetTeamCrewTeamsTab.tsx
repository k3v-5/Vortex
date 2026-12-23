import React from 'react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexEmptyState,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  Truck,
  Search,
  Clock,
} from 'lucide-react';
import type { FleetTeamCrewDto } from '../../types/modular-engine';
import type { FleetTeamCrewState } from './useFleetTeamCrewState';
import type { FleetTeamCrewOperations } from './useFleetTeamCrewOperations';

interface FleetTeamCrewTeamsTabProps {
  state: FleetTeamCrewState;
  ops: FleetTeamCrewOperations;
}

export const FleetTeamCrewTeamsTab: React.FC<FleetTeamCrewTeamsTabProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const {
    teams,
    teamSearch,
    setTeamSearch,
    teamStatusFilter,
    setTeamStatusFilter,
    setShiftForm,
    setIsShiftModalOpen,
    setReassignForm,
    setActiveTab,
    setTeamForm,
    setIsTeamModalOpen,
  } = state;

  const { filteredTeams, handleDeactivateTeam } = ops;

  return (
    <div className="space-y-4">
      <div className="flex flex-col md:flex-row justify-between items-center gap-4 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
        <div className="w-full md:w-96">
          <VortexInput
            leadingIcon={Search}
            placeholder={t('Buscar por código, cuadrilla, tractor u operador...')}
            value={teamSearch}
            onChange={(val) => setTeamSearch(val)}
          />
        </div>

        <div className="flex items-center gap-3 w-full md:w-auto">
          <VortexSelect
            value={teamStatusFilter}
            onChange={(val) => setTeamStatusFilter(val)}
            options={[
              { value: 'ALL', label: 'Todos los Estatus' },
              { value: 'Activo', label: 'Activos' },
              { value: 'EnRuta', label: 'En Ruta' },
              { value: 'Descanso', label: 'En Descanso' },
              { value: 'Inactivo', label: 'Inactivos' },
            ]}
          />

          <VortexButton
            variant="cryo"
            onClick={() => {
              setShiftForm({
                teamId: teams[0]?.id || 0,
                tripId: null,
                activeOperatorId: teams[0]?.primaryOperatorId || 0,
                activeOperatorName: teams[0]?.primaryOperatorName || '',
                shiftStartUtc: new Date().toISOString().slice(0, 16),
                shiftEndUtc: new Date().toISOString().slice(0, 16),
                drivingHours: 0,
                odometerStart: 0,
                odometerEnd: 0,
                startLocation: '',
                endLocation: '',
                notes: '',
              });
              setIsShiftModalOpen(true);
            }}
            className="flex items-center gap-1.5"
          >
            <Clock className="w-4 h-4" />
            Registrar Relevo
          </VortexButton>
        </div>
      </div>

      {filteredTeams.length === 0 ? (
        <VortexEmptyState
          title="No se encontraron tripulaciones"
          description="No hay registros que coincidan con los criterios de búsqueda o empresa seleccionada."
        />
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {filteredTeams.map((team: FleetTeamCrewDto) => (
            <div
              key={team.id}
              className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] p-5 shadow-sm hover:border-[var(--vtx-accentPrimary)] hover:border-[var(--vtx-accentPrimary)] transition-all flex flex-col justify-between"
            >
              <div className="space-y-3">
                <div className="flex justify-between items-start gap-2">
                  <div>
                    <span className="text-xs font-mono font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
                      {team.teamCode}
                    </span>
                    <h3 className="font-bold text-[var(--vtx-textPrimary)] mt-1 text-base">
                      {team.name}
                    </h3>
                  </div>
                  <VortexStatusBadge status={team.status} />
                </div>

                <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-lg text-xs space-y-1.5">
                  <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                    <span className="font-medium flex items-center gap-1">
                      <Truck className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)]" /> Tractor:
                    </span>
                    <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
                      {team.tractorUnitEconomicNumber}
                    </span>
                  </div>
                  <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                    <span>Remolque 1:</span>
                    <span className="font-mono text-[var(--vtx-textPrimary)]">
                      {team.trailer1EconomicNumber || '—'}
                    </span>
                  </div>
                  {team.trailer2EconomicNumber && (
                    <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                      <span>Remolque 2 / Full:</span>
                      <span className="font-mono text-[var(--vtx-textPrimary)]">
                        {team.trailer2EconomicNumber}
                      </span>
                    </div>
                  )}
                  {team.dollyEconomicNumber && (
                    <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                      <span>Dolly Convertidor:</span>
                      <span className="font-mono text-[var(--vtx-textPrimary)]">
                        {team.dollyEconomicNumber}
                      </span>
                    </div>
                  )}
                </div>

                <div className="space-y-1 text-xs">
                  <div className="flex items-center gap-1.5 text-[var(--vtx-textSecondary)] text-[var(--vtx-textPrimary)]">
                    <span className="px-1.5 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] font-semibold text-[10px]">
                      DRIVER 1 (Titular)
                    </span>
                    <span className="font-medium truncate">{team.primaryOperatorName}</span>
                  </div>
                  <div className="flex items-center gap-1.5 text-[var(--vtx-textSecondary)] text-[var(--vtx-textPrimary)]">
                    <span className="px-1.5 py-0.5 rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] font-semibold text-[10px]">
                      DRIVER 2 (Copiloto)
                    </span>
                    <span className="font-medium truncate">
                      {team.secondaryOperatorName || 'No asignado'}
                    </span>
                  </div>
                </div>

                <div className="flex flex-wrap gap-1.5 pt-1">
                  {team.isRefrigeratedCertified && (
                    <span className="text-[10px] px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
                      Cadena Fría
                    </span>
                  )}
                  {team.isSpecializedHazmat && (
                    <span className="text-[10px] px-2 py-0.5 rounded bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
                      Hazmat Cert.
                    </span>
                  )}
                  {team.operatingBaseName && (
                    <span className="text-[10px] px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">
                      {team.operatingBaseName}
                    </span>
                  )}
                </div>
              </div>

              <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-2">
                <VortexButton
                  variant="ghost"
                  onClick={() => {
                    setReassignForm({
                      tripId: null,
                      orderId: null,
                      teamId: team.id,
                      newUnitId: team.tractorUnitId,
                      newUnitEconomicNumber: team.tractorUnitEconomicNumber,
                      newPrimaryOperatorId: team.primaryOperatorId,
                      newPrimaryOperatorName: team.primaryOperatorName,
                      newSecondaryOperatorId: team.secondaryOperatorId,
                      newSecondaryOperatorName: team.secondaryOperatorName,
                      newTrailer1Id: team.trailer1Id,
                      newTrailer1EconomicNumber: team.trailer1EconomicNumber,
                      newTrailer2Id: team.trailer2Id,
                      newTrailer2EconomicNumber: team.trailer2EconomicNumber,
                      reason: 'Reasignación operativa',
                      notes: '',
                    });
                    setActiveTab('reassign');
                  }}
                  className="text-xs"
                >
                  Sustituir
                </VortexButton>

                <VortexButton
                  variant="secondary"
                  onClick={() => {
                    setTeamForm({
                      id: team.id,
                      teamCode: team.teamCode,
                      name: team.name,
                      tractorUnitId: team.tractorUnitId,
                      tractorUnitEconomicNumber: team.tractorUnitEconomicNumber,
                      primaryOperatorId: team.primaryOperatorId,
                      primaryOperatorName: team.primaryOperatorName,
                      secondaryOperatorId: team.secondaryOperatorId,
                      secondaryOperatorName: team.secondaryOperatorName,
                      trailer1Id: team.trailer1Id,
                      trailer1EconomicNumber: team.trailer1EconomicNumber,
                      trailer2Id: team.trailer2Id,
                      trailer2EconomicNumber: team.trailer2EconomicNumber,
                      dollyId: team.dollyId,
                      dollyEconomicNumber: team.dollyEconomicNumber,
                      operatingBaseId: team.operatingBaseId,
                      operatingBaseName: team.operatingBaseName,
                      projectId: team.projectId,
                      projectName: team.projectName,
                      isMultipleTripsAllowed: team.isMultipleTripsAllowed,
                      isSpecializedHazmat: team.isSpecializedHazmat,
                      isRefrigeratedCertified: team.isRefrigeratedCertified,
                      status: team.status,
                      comments: team.comments,
                    });
                    setIsTeamModalOpen(true);
                  }}
                  className="text-xs"
                >
                  
                  {t('Editar')}
                </VortexButton>

                {team.status === 'Activo' && (
                  <VortexButton
                    variant="danger"
                    onClick={() => handleDeactivateTeam(team.id)}
                    className="text-xs"
                  >
                    Desactivar
                  </VortexButton>
                )}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};
