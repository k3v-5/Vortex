import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  SaveTripCostMatrixDto,
  SaveTripClosureTypeDto,
} from '../../types/modular-engine';
import { Layers, Tag } from 'lucide-react';

interface Props {
  showMatrixModal: boolean;
  onCloseMatrixModal: () => void;
  matrixForm: SaveTripCostMatrixDto;
  onMatrixFormChange: (form: SaveTripCostMatrixDto) => void;
  onSaveMatrix: (e: React.FormEvent) => void;
  showClosureTypeModal: boolean;
  onCloseClosureTypeModal: () => void;
  closureTypeForm: SaveTripClosureTypeDto;
  onClosureTypeFormChange: (form: SaveTripClosureTypeDto) => void;
  onSaveClosureType: (e: React.FormEvent) => void;
  loading: boolean;
}

export const TripProfitabilityConfigModals: React.FC<Props> = ({
  showMatrixModal,
  onCloseMatrixModal,
  matrixForm,
  onMatrixFormChange,
  onSaveMatrix,
  showClosureTypeModal,
  onCloseClosureTypeModal,
  closureTypeForm,
  onClosureTypeFormChange,
  onSaveClosureType,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showMatrixModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseMatrixModal}
          title={
            <div className="flex items-center gap-2">
              <Layers className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Nueva Regla de Matriz de Tarifas</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSaveMatrix} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Configuración:</label>
                <VortexSelect
                  value={matrixForm.vehicleConfiguration}
                  onChange={(v) => onMatrixFormChange({ ...matrixForm, vehicleConfiguration: v })}
                  options={[
                    { value: 'T3S2', label: 'T3S2 (Tracto Sencillo)' },
                    { value: 'T3S2R4', label: 'T3S2R4 (Full / Doble Remolque)' },
                    { value: 'C3', label: 'C3 (Camión Pesado)' },
                    { value: 'C2', label: 'C2 (Rabón / Camión Mediano)' },
                  ]}
                />
              </div>

              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Categoría Operador:</label>
                <VortexSelect
                  value={matrixForm.operatorCategory}
                  onChange={(v) => onMatrixFormChange({ ...matrixForm, operatorCategory: v })}
                  options={[
                    { value: 'SeniorForaneo', label: 'Senior Foráneo' },
                    { value: 'JuniorForaneo', label: 'Junior Foráneo' },
                    { value: 'OperadorLocal', label: 'Operador Local' },
                    { value: 'FulleroCertificado', label: 'Fullero Certificado' },
                  ]}
                />
              </div>

              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Tarifa Cargado / Km ($):</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(matrixForm.loadedRatePerKm)}
                  onChange={(v) => onMatrixFormChange({ ...matrixForm, loadedRatePerKm: Number(v) })}
                  required
                />
              </div>

              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Tarifa Vacío / Km ($):</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(matrixForm.emptyRatePerKm)}
                  onChange={(v) => onMatrixFormChange({ ...matrixForm, emptyRatePerKm: Number(v) })}
                  required
                />
              </div>

              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Full Cargado / Km ($):</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(matrixForm.loadedRateFullPerKm)}
                  onChange={(v) => onMatrixFormChange({ ...matrixForm, loadedRateFullPerKm: Number(v) })}
                  required
                />
              </div>

              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Tarifa Local Flat ($):</label>
                <VortexInput
                  type="number"
                  value={String(matrixForm.localTripFlatRate)}
                  onChange={(v) => onMatrixFormChange({ ...matrixForm, localTripFlatRate: Number(v) })}
                  required
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseMatrixModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Guardar en Matriz
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showClosureTypeModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseClosureTypeModal}
          title={
            <div className="flex items-center gap-2">
              <Tag className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Nuevo Tipo de Cierre de Viaje</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSaveClosureType} className="space-y-4 text-xs">
            <div>
              <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Código del Tipo:</label>
              <VortexInput
                value={closureTypeForm.code}
                onChange={(v) => onClosureTypeFormChange({ ...closureTypeForm, code: v })}
                required
              />
            </div>

            <div>
              <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Nombre Descriptivo:</label>
              <VortexInput
                value={closureTypeForm.name}
                onChange={(v) => onClosureTypeFormChange({ ...closureTypeForm, name: v })}
                required
              />
            </div>

            <div>
              <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Descripción / Regla:</label>
              <VortexTextarea
                value={closureTypeForm.description}
                onChange={(v) => onClosureTypeFormChange({ ...closureTypeForm, description: v })}
                rows={2}
                required
              />
            </div>

            <div className="space-y-2 p-3 bg-[var(--vtx-bgSurface)] rounded border border-[var(--vtx-borderDefault)]">
              <VortexCheckbox
                checked={closureTypeForm.requiresSupervisorApproval}
                onChange={(checked) => onClosureTypeFormChange({ ...closureTypeForm, requiresSupervisorApproval: checked })}
                label="Requiere autorización explícita de supervisor de operaciones"
              />

              <VortexCheckbox
                checked={closureTypeForm.deductsOperatingBonus}
                onChange={(checked) => onClosureTypeFormChange({ ...closureTypeForm, deductsOperatingBonus: checked })}
                label="Aplica penalización / deducción en bono de productividad del operador"
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseClosureTypeModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Guardar Tipo de Cierre
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
