import React from 'react';
import {
  VortexButton,
  VortexEmptyState, useVortexI18n,
} from '../../components/vortex';
import {
  Plus,
} from 'lucide-react';
import type { FleetForeignUnitTransferDto } from '../../types/modular-engine';
import type { FleetTeamCrewState } from './useFleetTeamCrewState';

interface FleetTeamCrewForeignTabProps {
  state: FleetTeamCrewState;
}

export const FleetTeamCrewForeignTab: React.FC<FleetTeamCrewForeignTabProps> = ({ state }) => {
  const { t } = useVortexI18n();
  const {
    foreignUnits,
    setForeignForm,
    setIsForeignModalOpen,
  } = state;

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
        <div>
          <h3 className="font-semibold text-[var(--vtx-textPrimary)]">
            Padrón de Unidades Extranjeras y Flota Transfer Transfronteriza (US-MX)
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Control de autorizaciones SCT, números DOT, MC, placas estadounidenses y trazabilidad de cabotaje
          </p>
        </div>
        <VortexButton
          variant="primary"
          onClick={() => {
            setForeignForm({
              id: null,
              unitEconomicNumber: '',
              vin: '',
              usDotNumber: '',
              mcNumber: '',
              foreignPlateState: 'TX',
              foreignPlateNumber: '',
              sctCrossBorderPermit: '',
              carrierOwner: '',
              crossBorderStatus: 'Vigente',
              notes: '',
            });
            setIsForeignModalOpen(true);
          }}
          className="flex items-center gap-1.5"
        >
          <Plus className="w-4 h-4" />
          Registrar Unidad Transfer
        </VortexButton>
      </div>

      {foreignUnits.length === 0 ? (
        <VortexEmptyState
          title="No hay unidades extranjeras registradas"
          description="Agregue las unidades habilitadas para cruce fronterizo transfer con sus permisos SCT y DOT."
        />
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {foreignUnits.map((fu: FleetForeignUnitTransferDto) => (
            <div
              key={fu.id}
              className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] p-5 shadow-sm space-y-3"
            >
              <div className="flex justify-between items-start">
                <div>
                  <span className="text-xs font-mono font-bold text-[var(--vtx-semanticCryoText)]">
                    {fu.unitEconomicNumber}
                  </span>
                  <h4 className="font-bold text-[var(--vtx-textPrimary)] text-sm mt-0.5">
                    {fu.carrierOwner || 'Carrier Extranjero'}
                  </h4>
                </div>
                <span
                  className={`text-xs px-2 py-0.5 rounded font-medium ${
                    fu.crossBorderStatus === 'Vigente'
                      ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                      : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
                  }`}
                >
                  {fu.crossBorderStatus}
                </span>
              </div>

              <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-lg text-xs space-y-1 font-mono">
                <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                  <span>VIN:</span>
                  <span className="text-[var(--vtx-textPrimary)]">{fu.vin}</span>
                </div>
                <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                  <span>Regulación Vial:</span>
                  <span>{fu.usDotNumber || '—'}</span>
                </div>
                <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                  <span>MC Number:</span>
                  <span>{fu.mcNumber || '—'}</span>
                </div>
                <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                  <span>Placa USA:</span>
                  <span>
                    {fu.foreignPlateNumber} ({fu.foreignPlateState})
                  </span>
                </div>
                <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                  <span>Permiso SCT:</span>
                  <span className="text-[var(--vtx-semanticOkText)] font-bold">
                    {fu.sctCrossBorderPermit || '—'}
                  </span>
                </div>
              </div>

              <div className="pt-2 border-t border-[var(--vtx-borderDefault)] flex justify-between items-center text-xs text-[var(--vtx-textMuted)]">
                <span>{t('Vence:')} {fu.permitExpirationDateUtc ? new Date(fu.permitExpirationDateUtc).toLocaleDateString() : 'Indefinido'}</span>
                <VortexButton
                  variant="ghost"
                  onClick={() => {
                    setForeignForm({
                      id: fu.id,
                      unitEconomicNumber: fu.unitEconomicNumber,
                      vin: fu.vin,
                      usDotNumber: fu.usDotNumber,
                      mcNumber: fu.mcNumber,
                      foreignPlateState: fu.foreignPlateState,
                      foreignPlateNumber: fu.foreignPlateNumber,
                      sctCrossBorderPermit: fu.sctCrossBorderPermit,
                      carrierOwner: fu.carrierOwner,
                      crossBorderStatus: fu.crossBorderStatus,
                      notes: fu.notes,
                    });
                    setIsForeignModalOpen(true);
                  }}
                  className="text-xs"
                >
                  
                  {t('Editar')}
                </VortexButton>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};
