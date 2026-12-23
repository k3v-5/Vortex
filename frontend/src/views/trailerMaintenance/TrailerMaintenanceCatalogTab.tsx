import React from 'react';
import {
  VortexDataTable,
  VortexButton,
} from '../../components/vortex';
import { TowingEquipmentDto } from '../../types/modular-engine';
import { getEquipmentColumns } from './trailerMaintenanceColumns';

interface TrailerMaintenanceCatalogTabProps {
  equipments: TowingEquipmentDto[];
  selectedEquipment: TowingEquipmentDto | null;
  onSelectEquipment: (eq: TowingEquipmentDto) => void;
  onOpenInspectionModal: () => void;
  onOpenTelemetryModal: () => void;
}

export const TrailerMaintenanceCatalogTab: React.FC<TrailerMaintenanceCatalogTabProps> = ({
  equipments,
  selectedEquipment,
  onSelectEquipment,
  onOpenInspectionModal,
  onOpenTelemetryModal,
}) => {
  return (
    <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
      <div className="lg:col-span-2">
        <VortexDataTable<TowingEquipmentDto>
          data={equipments}
          columns={getEquipmentColumns()}
          onRowClick={onSelectEquipment}
          emptyMessage="No se encontraron equipos de arrastre con los filtros aplicados."
        />
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-5 space-y-4">
        <h2 className="text-sm font-bold uppercase tracking-wider text-[var(--vtx-textMuted)]">
          Detalle Técnico del Equipo
        </h2>
        {selectedEquipment ? (
          <div className="space-y-4 text-xs">
            <div className="p-4 rounded-xl bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)]">
              <div className="flex items-center justify-between">
                <span className="text-lg font-bold text-[var(--vtx-textPrimary)]">{selectedEquipment.equipmentCode}</span>
                <span className="px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
                  {selectedEquipment.equipmentType}
                </span>
              </div>
              <p className="text-[var(--vtx-textMuted)] mt-1">{selectedEquipment.brand} - Modelo {selectedEquipment.modelYear}</p>
            </div>

            <div className="grid grid-cols-2 gap-3 text-[var(--vtx-textSecondary)]">
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Número de Serie (VIN):</span>
                <strong className="font-mono text-[11px] text-[var(--vtx-textPrimary)]">{selectedEquipment.serialNumber}</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Placas y Permiso SCT:</span>
                <strong className="font-mono text-[11px] text-[var(--vtx-semanticWarnText)]">{selectedEquipment.licensePlate}</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Ejes / Llantas:</span>
                <strong>{selectedEquipment.axleCount} Ejes ({selectedEquipment.tireCount} Neumáticos)</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Suspensión:</span>
                <strong>{selectedEquipment.suspensionType}</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Dibujo Mínimo Llantas:</span>
                <strong className="text-[var(--vtx-semanticOkText)]">{selectedEquipment.minimumTireTreadDepthMm} mm</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Ubicación Actual:</span>
                <strong>{selectedEquipment.currentLocationYard}</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Kilómetros Actuales:</span>
                <strong>{selectedEquipment.currentKilometers.toLocaleString()} km</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Próximo Mtto Programado:</span>
                <strong className="text-[var(--vtx-semanticCryoText)]">{selectedEquipment.nextScheduledMaintenanceKm.toLocaleString()} km</strong>
              </div>
            </div>

            {selectedEquipment.hasReeferUnit && (
              <div className="p-3 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-xl space-y-2">
                <span className="font-bold text-[var(--vtx-semanticCryoText)] flex items-center gap-2">
                  ❄️ Unidad de Refrigeración {selectedEquipment.reeferBrand}
                </span>
                <div className="grid grid-cols-2 gap-2 text-[11px]">
                  <div>
                    <span className="text-[var(--vtx-textMuted)] block">Modelo Termógrafo:</span>
                    <strong className="text-[var(--vtx-textPrimary)]">{selectedEquipment.reeferModel}</strong>
                  </div>
                  <div>
                    <span className="text-[var(--vtx-textMuted)] block">Horas de Motor Frío:</span>
                    <strong className="text-[var(--vtx-semanticCryoText)]">{selectedEquipment.reeferEngineHours} hrs</strong>
                  </div>
                  <div>
                    <span className="text-[var(--vtx-textMuted)] block">Set-Point Temperatura:</span>
                    <strong className="text-[var(--vtx-textPrimary)]">{selectedEquipment.targetSetPointTemperatureCelsius} °C</strong>
                  </div>
                  <div>
                    <span className="text-[var(--vtx-textMuted)] block">Próximo Servicio Frío:</span>
                    <strong className="text-[var(--vtx-semanticCryoText)]">{selectedEquipment.nextScheduledReeferServiceHours} hrs</strong>
                  </div>
                </div>
              </div>
            )}

            <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-xl space-y-1">
              <span className="text-[10px] text-[var(--vtx-textMuted)] uppercase tracking-wider block font-bold">
                Sello Digital Criptográfico Control
              </span>
              <p className="font-mono text-[10px] text-[var(--vtx-semanticCryoText)] break-all">
                {selectedEquipment.securityDigitalSealSha256 || 'Pendiente de certificación'}
              </p>
            </div>

            <div className="pt-2 flex gap-2">
              <VortexButton
                variant="success"
                size="sm"
                className="flex-1"
                onClick={onOpenInspectionModal}
              >
                📋 Registrar Inspección
              </VortexButton>
              {selectedEquipment.hasReeferUnit && (
                <VortexButton
                  variant="secondary"
                  size="sm"
                  className="flex-1"
                  onClick={onOpenTelemetryModal}
                >
                  📡 Simular Frío
                </VortexButton>
              )}
            </div>
          </div>
        ) : (
          <p className="text-sm text-[var(--vtx-textMuted)]">Seleccione un equipo para ver su ficha técnica.</p>
        )}
      </div>
    </div>
  );
};
