import React from 'react';
import { ShieldAlert, CheckCircle } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  ReportWorkshopIncidentRequest,
  ResolveWorkshopIncidentRequest,
  WorkshopMaintenanceIncidentDto,
  MaintenanceWorkshopDto,
} from '../../types/modular-engine';

interface PredictiveMaintenanceIncidentModalsProps {
  showIncidentModal: boolean;
  onCloseIncidentModal: () => void;
  incidentForm: ReportWorkshopIncidentRequest;
  onIncidentFormChange: (form: ReportWorkshopIncidentRequest) => void;
  onSubmitIncident: (e: React.FormEvent) => void;
  workshops: MaintenanceWorkshopDto[];

  showResolveModal: boolean;
  onCloseResolveModal: () => void;
  selectedIncident: WorkshopMaintenanceIncidentDto | null;
  resolveForm: ResolveWorkshopIncidentRequest;
  onResolveFormChange: (form: ResolveWorkshopIncidentRequest) => void;
  onSubmitResolve: (e: React.FormEvent) => void;
}

export const PredictiveMaintenanceIncidentModals: React.FC<PredictiveMaintenanceIncidentModalsProps> = ({
  showIncidentModal,
  onCloseIncidentModal,
  incidentForm,
  onIncidentFormChange,
  onSubmitIncident,
  workshops,

  showResolveModal,
  onCloseResolveModal,
  selectedIncident,
  resolveForm,
  onResolveFormChange,
  onSubmitResolve,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showIncidentModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseIncidentModal}
          title={
            <div className="flex items-center gap-2">
              <ShieldAlert className="h-5 w-5 text-[var(--vtx-semanticCritText)]" />
              <span>Reportar Incidencia de Taller & Falla Mecánica</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitIncident} className="space-y-4 text-sm">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('No. Económico Unidad')}
                required
                value={incidentForm.unitEconomicNumber}
                onChange={(val) => onIncidentFormChange({ ...incidentForm, unitEconomicNumber: val })}
              />
              <VortexInput
                label="Conductor"
                value={incidentForm.operatorName || ''}
                onChange={(val) => onIncidentFormChange({ ...incidentForm, operatorName: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código Falla (SPN / FMI)"
                value={incidentForm.spnFmiCode || ''}
                onChange={(val) => onIncidentFormChange({ ...incidentForm, spnFmiCode: val })}
              />
              <VortexSelect
                label="Sistema Vehicular"
                value={incidentForm.systemCategory}
                onChange={(val) => onIncidentFormChange({ ...incidentForm, systemCategory: val })}
                options={[
                  { value: 'MOTOR', label: 'Motor' },
                  { value: 'EMISIONES_AFTERTREATMENT', label: 'Emisiones / Aftertreatment' },
                  { value: 'TRANSMISION', label: 'Transmisión' },
                  { value: 'FRENOS_ABS', label: 'Frenos ABS' },
                  { value: 'SISTEMA_ELECTRICO', label: 'Sistema Eléctrico' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Lámpara Tablero"
                value={incidentForm.dashLamp}
                onChange={(val) => onIncidentFormChange({ ...incidentForm, dashLamp: val })}
                options={[
                  { value: 'RED_STOP_LAMP', label: 'Red Stop Lamp (Paro Inmediato)' },
                  { value: 'AMBER_WARNING', label: 'Amber Warning (Advertencia)' },
                  { value: 'MIL', label: 'Malfunction Indicator (MIL)' },
                  { value: 'NONE', label: 'Sin Lámpara' },
                ]}
              />
              <VortexSelect
                label="Severidad Declarada"
                value={incidentForm.severityLevel}
                onChange={(val) => onIncidentFormChange({ ...incidentForm, severityLevel: val })}
                options={[
                  { value: 'CRITICA', label: 'Crítica (Bloqueo en Despacho)' },
                  { value: 'ALTA', label: 'Alta' },
                  { value: 'MEDIA', label: 'Media' },
                  { value: 'BAJA', label: 'Baja' },
                ]}
              />
            </div>

            <VortexTextarea
              label="Descripción de la Incidencia"
              required
              rows={2}
              value={incidentForm.incidentDescription}
              onChange={(val) => onIncidentFormChange({ ...incidentForm, incidentDescription: val })}
            />

            <VortexSelect
              label="Taller Asignado"
              value={incidentForm.workshopId || ''}
              onChange={(val) => onIncidentFormChange({ ...incidentForm, workshopId: val ? Number(val) : undefined })}
              options={[
                { value: '', label: 'Sin Taller Asignado (En Ruta)' },
                ...workshops.map((ws) => ({
                  value: ws.id,
                  label: `${ws.workshopCode} - ${ws.workshopName} (${ws.workshopType})`,
                })),
              ]}
            />

            <div className="grid grid-cols-3 gap-2">
              <VortexInput
                type="number"
                label="Mano Obra ($)"
                value={incidentForm.estimatedLaborCost}
                onChange={(val) => onIncidentFormChange({ ...incidentForm, estimatedLaborCost: Number(val) })}
              />
              <VortexInput
                type="number"
                label="Refacciones ($)"
                value={incidentForm.estimatedPartsCost}
                onChange={(val) => onIncidentFormChange({ ...incidentForm, estimatedPartsCost: Number(val) })}
              />
              <VortexInput
                type="number"
                label="Grúa ($)"
                value={incidentForm.estimatedTowingCost}
                onChange={(val) => onIncidentFormChange({ ...incidentForm, estimatedTowingCost: Number(val) })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseIncidentModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="danger"
                type="submit"
              >
                
                {t('Registrar Incidencia')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showResolveModal && selectedIncident && (
        <VortexModal
          isOpen={true}
          onClose={onCloseResolveModal}
          title={
            <div className="flex items-center gap-2">
              <CheckCircle className="h-5 w-5 text-[var(--vtx-semanticOkText)]" />
              <span>Resolver Incidencia & Levantar Bloqueo</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <div className="space-y-4 text-sm">
            <p className="text-xs text-[var(--vtx-textMuted)]">
              
              {t('Unidad')} {selectedIncident.unitEconomicNumber} ({selectedIncident.incidentFolio})
            </p>

            <form onSubmit={onSubmitResolve} className="space-y-4">
              <VortexInput
                label="Folio Orden de Taller"
                required
                value={resolveForm.assignedWorkOrderFolio}
                onChange={(val) => onResolveFormChange({ ...resolveForm, assignedWorkOrderFolio: val })}
              />

              <VortexTextarea
                label="Notas de Resolución y Certificación"
                required
                rows={3}
                placeholder={t('Detalle de trabajos realizados, refacciones cambiadas y pruebas de verificación...')}
                value={resolveForm.resolutionNotes}
                onChange={(val) => onResolveFormChange({ ...resolveForm, resolutionNotes: val })}
              />

              <div className="grid grid-cols-2 gap-3">
                <VortexInput
                  type="number"
                  label="Costo Mano de Obra ($)"
                  value={resolveForm.actualLaborCost}
                  onChange={(val) => onResolveFormChange({ ...resolveForm, actualLaborCost: Number(val) })}
                />
                <VortexInput
                  type="number"
                  label="Costo Refacciones ($)"
                  value={resolveForm.actualPartsCost}
                  onChange={(val) => onResolveFormChange({ ...resolveForm, actualPartsCost: Number(val) })}
                />
              </div>

              <div className="flex justify-end gap-2 pt-3 border-t">
                <VortexButton
                  variant="secondary"
                  onClick={onCloseResolveModal}
                >
                  
                  {t('Cancelar')}
                </VortexButton>
                <VortexButton
                  variant="success"
                  type="submit"
                >
                  Certificar y Liberar Unidad
                </VortexButton>
              </div>
            </form>
          </div>
        </VortexModal>
      )}
    </>
  );
};
