import React from 'react';
import { Cpu, AlertTriangle } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  CreateDiagnosticTroubleCodeRequest,
  RecordEcmTelematicsRequest,
} from '../../types/modular-engine';

interface PredictiveMaintenanceTelematicsAndDtcModalProps {
  showDtcModal: boolean;
  onCloseDtcModal: () => void;
  dtcForm: CreateDiagnosticTroubleCodeRequest;
  onDtcFormChange: (form: CreateDiagnosticTroubleCodeRequest) => void;
  onSubmitDtc: (e: React.FormEvent) => void;

  showTelematicsModal: boolean;
  onCloseTelematicsModal: () => void;
  telematicsForm: RecordEcmTelematicsRequest;
  onTelematicsFormChange: (form: RecordEcmTelematicsRequest) => void;
  onSubmitTelematics: (e: React.FormEvent) => void;
}

export const PredictiveMaintenanceTelematicsAndDtcModal: React.FC<PredictiveMaintenanceTelematicsAndDtcModalProps> = ({
  showDtcModal,
  onCloseDtcModal,
  dtcForm,
  onDtcFormChange,
  onSubmitDtc,

  showTelematicsModal,
  onCloseTelematicsModal,
  telematicsForm,
  onTelematicsFormChange,
  onSubmitTelematics,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showTelematicsModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseTelematicsModal}
          title={
            <div className="flex items-center gap-2">
              <Cpu className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Simular Ingesta Telemática ECM J1939</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitTelematics} className="space-y-4 text-sm">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('No. Económico')}
                required
                value={telematicsForm.unitEconomicNumber}
                onChange={(val) => onTelematicsFormChange({ ...telematicsForm, unitEconomicNumber: val })}
              />
              <VortexSelect
                label="Proveedor GPS"
                value={telematicsForm.telematicsProvider}
                onChange={(val) => onTelematicsFormChange({ ...telematicsForm, telematicsProvider: val })}
                options={[
                  { value: 'SAMSARA', label: 'Samsara' },
                  { value: 'GEOTAB', label: 'Geotab' },
                  { value: 'OMNITRACS', label: 'Omnitracs' },
                  { value: 'ZONAR', label: 'Zonar' },
                ]}
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                type="number"
                label="Odómetro ECM (km)"
                required
                value={telematicsForm.odometerKm}
                onChange={(val) => onTelematicsFormChange({ ...telematicsForm, odometerKm: Number(val) })}
              />
              <VortexInput
                type="number"
                label="Horas Motor"
                value={telematicsForm.engineHours}
                onChange={(val) => onTelematicsFormChange({ ...telematicsForm, engineHours: Number(val) })}
              />
              <VortexInput
                type="number"
                min={0}
                max={100}
                label="Nivel Urea DEF (%)"
                value={telematicsForm.defLevelPercentage}
                onChange={(val) => onTelematicsFormChange({ ...telematicsForm, defLevelPercentage: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                type="number"
                step="0.01"
                label="Rendimiento (km/l)"
                value={telematicsForm.instantFuelEconomyKmPerLiter}
                onChange={(val) => onTelematicsFormChange({ ...telematicsForm, instantFuelEconomyKmPerLiter: Number(val) })}
              />
              <VortexInput
                type="number"
                label="Temp Motor (°C)"
                value={telematicsForm.engineCoolantTempCelsius}
                onChange={(val) => onTelematicsFormChange({ ...telematicsForm, engineCoolantTempCelsius: Number(val) })}
              />
              <VortexInput
                type="number"
                label="Presión Aceite (PSI)"
                value={telematicsForm.engineOilPressurePsi}
                onChange={(val) => onTelematicsFormChange({ ...telematicsForm, engineOilPressurePsi: Number(val) })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseTelematicsModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Procesar Ingesta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDtcModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseDtcModal}
          title={
            <div className="flex items-center gap-2">
              <AlertTriangle className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Nuevo Código DTC SAE J1939</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitDtc} className="space-y-4 text-sm">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                type="number"
                label="Código SPN"
                required
                value={dtcForm.spnCode}
                onChange={(val) => onDtcFormChange({ ...dtcForm, spnCode: Number(val) })}
              />
              <VortexInput
                type="number"
                label="Código FMI"
                required
                value={dtcForm.fmiCode}
                onChange={(val) => onDtcFormChange({ ...dtcForm, fmiCode: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Sistema"
                value={dtcForm.systemCategory}
                onChange={(val) => onDtcFormChange({ ...dtcForm, systemCategory: val })}
                options={[
                  { value: 'MOTOR', label: 'Motor' },
                  { value: 'EMISIONES_AFTERTREATMENT', label: 'Emisiones / Aftertreatment' },
                  { value: 'TRANSMISION', label: 'Transmisión' },
                  { value: 'FRENOS_ABS', label: 'Frenos ABS' },
                  { value: 'SISTEMA_ELECTRICO', label: 'Sistema Eléctrico' },
                ]}
              />
              <VortexSelect
                label="Lámpara"
                value={dtcForm.dashLamp}
                onChange={(val) => onDtcFormChange({ ...dtcForm, dashLamp: val })}
                options={[
                  { value: 'RED_STOP_LAMP', label: 'Red Stop Lamp' },
                  { value: 'AMBER_WARNING', label: 'Amber Warning' },
                  { value: 'MALFUNCTION_INDICATOR_MIL', label: 'MIL' },
                  { value: 'PROTECT_LAMP', label: 'Protect Lamp' },
                ]}
              />
            </div>

            <VortexInput
              label="Descripción Falla"
              required
              value={dtcForm.description}
              onChange={(val) => onDtcFormChange({ ...dtcForm, description: val })}
            />

            <VortexInput
              label="Acción Recomendada"
              value={dtcForm.recommendedAction || ''}
              onChange={(val) => onDtcFormChange({ ...dtcForm, recommendedAction: val })}
            />

            <VortexCheckbox
              label="Riesgo de Reducción de Potencia (Engine Derate por ECM)"
              checked={dtcForm.derateRisk}
              onChange={(checked) => onDtcFormChange({ ...dtcForm, derateRisk: checked })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseDtcModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Código
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
