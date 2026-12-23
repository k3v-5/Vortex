import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  FleetTireMasterDto,
  FleetTireAssignmentDto,
  DismountTirePayload,
  RegisterInspectionPayload,
} from '../../types/modular-engine';

export interface FleetTireLifecycleDismountAndInspectionModalsProps {
  showDismountModal: boolean;
  onCloseDismountModal: () => void;
  selectedAssignment: FleetTireAssignmentDto | null;
  dismountForm: DismountTirePayload;
  setDismountForm: (form: DismountTirePayload) => void;
  onDismountTire: (e: React.FormEvent) => void;

  showInspectionModal: boolean;
  onCloseInspectionModal: () => void;
  inspectionForm: RegisterInspectionPayload;
  setInspectionForm: (form: RegisterInspectionPayload) => void;
  tires: FleetTireMasterDto[];
  onRegisterInspection: (e: React.FormEvent) => void;
}

export function FleetTireLifecycleDismountAndInspectionModals({
  showDismountModal,
  onCloseDismountModal,
  selectedAssignment,
  dismountForm,
  setDismountForm,
  onDismountTire,
  showInspectionModal,
  onCloseInspectionModal,
  inspectionForm,
  setInspectionForm,
  tires,
  onRegisterInspection,
}: FleetTireLifecycleDismountAndInspectionModalsProps) {
  const { t: vt } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showDismountModal}
        onClose={onCloseDismountModal}
        title={vt('Desmontar Neumático de Unidad')}
      >
        <form onSubmit={onDismountTire} className="space-y-4">
          <div className="p-3 bg-vtx-bg rounded-lg border border-vtx-border text-xs space-y-1">
            <div className="font-semibold text-vtx-text-primary">{vt('Neumático:')} {selectedAssignment?.tireCode}</div>
            <div className="text-vtx-text-secondary">
              
              {vt('Unidad:')} {selectedAssignment?.unitEconomicNumber} | Posición: {selectedAssignment?.wheelPosition}
            </div>
            <div className="text-vtx-text-muted">
              Odómetro montaje: {selectedAssignment?.mountOdometerKm.toLocaleString()} km
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Odómetro Desmontaje (km)"
              type="number"
              required
              value={String(dismountForm.dismountOdometerKm)}
              onChange={(val) => setDismountForm({ ...dismountForm, dismountOdometerKm: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Profundidad Rodado (mm)"
              type="number"
              step="0.1"
              required
              value={String(dismountForm.dismountTreadDepthMm)}
              onChange={(val) => setDismountForm({ ...dismountForm, dismountTreadDepthMm: parseFloat(val) || 0 })}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label="Motivo de Desmontaje"
              value={dismountForm.dismountReason}
              onChange={(val) => setDismountForm({ ...dismountForm, dismountReason: val })}
              options={[
                { value: 'ROTACION_PREVENTIVA', label: 'Rotación Preventiva' },
                { value: 'DESGASTE_PARA_RENOVADO', label: 'Desgaste Límite (Enviar a Renovado)' },
                { value: 'REPARACION_PONCHADURA', label: 'Reparación / Ponchadura' },
                { value: 'DESECHO_DANIO_IRREPARABLE', label: 'Desecho por Daño Irreparable' },
              ]}
            />
            <VortexInput
              label="Nuevo Almacén / Destino"
              required
              value={dismountForm.newWarehouseLocation}
              onChange={(val) => setDismountForm({ ...dismountForm, newWarehouseLocation: val })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={onCloseDismountModal}>{vt('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Confirmar Desmontaje</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showInspectionModal}
        onClose={onCloseInspectionModal}
        title="Registrar Inspección de Patio y Semáforo Físico-Mecánica"
      >
        <form onSubmit={onRegisterInspection} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label={vt('Neumático')}
              value={String(inspectionForm.tireId)}
              onChange={(val) => setInspectionForm({ ...inspectionForm, tireId: parseInt(val) || 0 })}
              options={tires.map((t) => ({
                value: String(t.id),
                label: `${t.tireCode} - ${t.brand} ${t.model} (${t.status})`,
              }))}
            />
            <VortexInput
              label="Unidad (Opcional si en rodado)"
              placeholder="Ej. T-501"
              value={inspectionForm.unitEconomicNumber || ''}
              onChange={(val) => setInspectionForm({ ...inspectionForm, unitEconomicNumber: val })}
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label="Prof. Exterior (mm)"
              type="number"
              step="0.1"
              required
              value={String(inspectionForm.outerTreadDepthMm)}
              onChange={(val) => setInspectionForm({ ...inspectionForm, outerTreadDepthMm: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Prof. Centro (mm)"
              type="number"
              step="0.1"
              required
              value={String(inspectionForm.centerTreadDepthMm)}
              onChange={(val) => setInspectionForm({ ...inspectionForm, centerTreadDepthMm: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Prof. Interior (mm)"
              type="number"
              step="0.1"
              required
              value={String(inspectionForm.innerTreadDepthMm)}
              onChange={(val) => setInspectionForm({ ...inspectionForm, innerTreadDepthMm: parseFloat(val) || 0 })}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Presión Medida (PSI)"
              type="number"
              required
              value={String(inspectionForm.measuredPressurePsi)}
              onChange={(val) => setInspectionForm({ ...inspectionForm, measuredPressurePsi: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Inspector Responsable"
              required
              placeholder="Nombre del inspector de patio"
              value={inspectionForm.inspectorWorkerName}
              onChange={(val) => setInspectionForm({ ...inspectionForm, inspectorWorkerName: val })}
            />
          </div>

          <div className="space-y-2">
            <VortexCheckbox
              label="Presenta desgaste irregular (escalonado, punta y talón, orillas)"
              checked={inspectionForm.hasIrregularWear}
              onChange={(checked) => setInspectionForm({ ...inspectionForm, hasIrregularWear: checked })}
            />
            <VortexCheckbox
              label="Presenta corte en costado, chipote o cuerda expuesta (Físico-Mecánica Rechazo Inmediato)"
              checked={inspectionForm.hasSidewallCutOrBulge}
              onChange={(checked) => setInspectionForm({ ...inspectionForm, hasSidewallCutOrBulge: checked })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={onCloseInspectionModal}>{vt('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Evaluar y Guardar Inspección</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
}
