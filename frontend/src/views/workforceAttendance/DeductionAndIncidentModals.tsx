import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea
} from '../../components/vortex';
import { DeductionFormState, IncidentFormState } from './types';

interface DeductionAndIncidentModalsProps {
  showDeductionModal: boolean;
  onCloseDeduction: () => void;
  deductionForm: DeductionFormState;
  setDeductionForm: React.Dispatch<React.SetStateAction<DeductionFormState>>;
  onSubmitDeduction: (e: React.FormEvent) => Promise<void>;

  showIncidentModal: boolean;
  onCloseIncident: () => void;
  incidentForm: IncidentFormState;
  setIncidentForm: React.Dispatch<React.SetStateAction<IncidentFormState>>;
  onSubmitIncident: (e: React.FormEvent) => Promise<void>;
}

export const DeductionAndIncidentModals: React.FC<DeductionAndIncidentModalsProps> = ({
  showDeductionModal,
  onCloseDeduction,
  deductionForm,
  setDeductionForm,
  onSubmitDeduction,
  showIncidentModal,
  onCloseIncident,
  incidentForm,
  setIncidentForm,
  onSubmitIncident
}) => (
  <>
    <VortexModal isOpen={showDeductionModal} onClose={onCloseDeduction} title="Nueva Deducción de Nómina">
      <form onSubmit={onSubmitDeduction} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Código"
            value={deductionForm.code}
            onChange={(val) => setDeductionForm({ ...deductionForm, code: val })}
            placeholder="DED-..."
            required
          />
          <VortexInput
            label="Concepto"
            value={deductionForm.conceptName}
            onChange={(val) => setDeductionForm({ ...deductionForm, conceptName: val })}
            required
          />
        </div>
        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label="Clave SAT"
            value={deductionForm.satDeductionCode}
            onChange={(val) => setDeductionForm({ ...deductionForm, satDeductionCode: val })}
            required
          />
          <VortexInput
            label="% Default"
            type="number"
            step="0.01"
            value={deductionForm.defaultPercentage}
            onChange={(val) => setDeductionForm({ ...deductionForm, defaultPercentage: Number(val) })}
          />
          <VortexInput
            label="Monto Fijo (MXN)"
            type="number"
            step="0.01"
            value={deductionForm.defaultAmountMxn}
            onChange={(val) => setDeductionForm({ ...deductionForm, defaultAmountMxn: Number(val) })}
          />
        </div>
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onCloseDeduction}>Cancelar</VortexButton>
          <VortexButton variant="primary" type="submit">Guardar Deducción</VortexButton>
        </div>
      </form>
    </VortexModal>

    <VortexModal isOpen={showIncidentModal} onClose={onCloseIncident} title="Reportar Incidencia Operativa">
      <form onSubmit={onSubmitIncident} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexSelect
            label="Tipo Incidencia"
            value={incidentForm.incidentType}
            onChange={(val) => setIncidentForm({ ...incidentForm, incidentType: val })}
            options={[
              { value: 'TRAFFIC_DELAY', label: 'Demora en Ruta / Tráfico' },
              { value: 'MECHANICAL_FAILURE', label: 'Falla Mecánica en Camino' },
              { value: 'ACCIDENT', label: 'Accidente o Colisión' },
              { value: 'LOGISTIC_DEVIATION', label: 'Desviación de Ruta No Autorizada' },
              { value: 'CONDUCT', label: 'Falta Operativa / Conducta' }
            ]}
          />
          <VortexSelect
            label="Severidad"
            value={incidentForm.severity}
            onChange={(val) => setIncidentForm({ ...incidentForm, severity: val })}
            options={[
              { value: 'LOW', label: 'Baja (Informativa)' },
              { value: 'MEDIUM', label: 'Media (Seguimiento)' },
              { value: 'HIGH', label: 'Alta (Atención Inmediata)' },
              { value: 'CRITICAL', label: 'Crítica (Riesgo Flota / Seguridad)' }
            ]}
          />
        </div>
        <VortexTextarea
          label="Descripción del Suceso"
          rows={3}
          value={incidentForm.description}
          onChange={(val) => setIncidentForm({ ...incidentForm, description: val })}
          placeholder="Detalles del evento, ubicación, unidad y afectación"
          required
        />
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onCloseIncident}>Cancelar</VortexButton>
          <VortexButton variant="primary" type="submit">Reportar Incidencia</VortexButton>
        </div>
      </form>
    </VortexModal>
  </>
);
