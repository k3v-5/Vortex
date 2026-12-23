import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n } from '../../components/vortex';
import {
  ContainerFormState,
  ServiceRequestFormState,
  AssemblyBundleFormState
} from './equipmentChecklistTypes';

interface EquipmentChecklistYardModalsProps {
  showNewContainerModal: boolean;
  onCloseNewContainerModal: () => void;
  handleCreateContainer: (e: React.FormEvent) => void;
  containerForm: ContainerFormState;
  setContainerForm: React.Dispatch<React.SetStateAction<ContainerFormState>>;

  showNewServiceRequestModal: boolean;
  onCloseNewServiceRequestModal: () => void;
  handleCreateServiceRequest: (e: React.FormEvent) => void;
  serviceRequestForm: ServiceRequestFormState;
  setServiceRequestForm: React.Dispatch<React.SetStateAction<ServiceRequestFormState>>;

  showNewAssemblyBundleModal: boolean;
  onCloseNewAssemblyBundleModal: () => void;
  handleCreateAssemblyBundle: (e: React.FormEvent) => void;
  assemblyBundleForm: AssemblyBundleFormState;
  setAssemblyBundleForm: React.Dispatch<React.SetStateAction<AssemblyBundleFormState>>;
}

export const EquipmentChecklistYardModals: React.FC<EquipmentChecklistYardModalsProps> = ({
  showNewContainerModal,
  onCloseNewContainerModal,
  handleCreateContainer,
  containerForm,
  setContainerForm,
  showNewServiceRequestModal,
  onCloseNewServiceRequestModal,
  handleCreateServiceRequest,
  serviceRequestForm,
  setServiceRequestForm,
  showNewAssemblyBundleModal,
  onCloseNewAssemblyBundleModal,
  handleCreateAssemblyBundle,
  assemblyBundleForm,
  setAssemblyBundleForm
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showNewContainerModal && (
        <VortexModal
          title="Registrar Entrada e Inspección de Contenedor en Patio"
          isOpen={showNewContainerModal}
          onClose={onCloseNewContainerModal}
        >
          <form onSubmit={handleCreateContainer} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Número de Contenedor"
                type="text"
                required
                placeholder="MSKU-982314-2"
                className="uppercase"
                value={containerForm.containerNumber}
                onChange={(val) => setContainerForm({ ...containerForm, containerNumber: val.toUpperCase() })}
              />
              <VortexSelect
                label="Tipo de Contenedor"
                value={containerForm.containerType}
                onChange={(val) => setContainerForm({ ...containerForm, containerType: val })}
              >
                <option value="40HC">40 High Cube</option>
                <option value="40DC">40 Dry Cargo</option>
                <option value="20DC">20 Dry Cargo</option>
                <option value="40RF">40 Reefer Refrigerado</option>
              </VortexSelect>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Línea Naviera / Propietario"
                type="text"
                required
                placeholder="MAERSK, MSC, CMA-CGM"
                className="uppercase"
                value={containerForm.shippingLineOwner}
                onChange={(val) => setContainerForm({ ...containerForm, shippingLineOwner: val.toUpperCase() })}
              />
              <VortexInput
                label="Ubicación en Patio (Bahía)"
                type="text"
                required
                placeholder="PATIO-NORTE-B12"
                className="uppercase"
                value={containerForm.yardBayLocation}
                onChange={(val) => setContainerForm({ ...containerForm, yardBayLocation: val.toUpperCase() })}
              />
            </div>

            <VortexSelect
              label="Condición de Entrada"
              value={containerForm.entryCondition}
              onChange={(val) => setContainerForm({ ...containerForm, entryCondition: val })}
            >
              <option value="EXCELENTE">Excelente</option>
              <option value="BUENO">Bueno</option>
              <option value="REGULAR">Regular</option>
              <option value="DANADO">Dañado / Con Observaciones</option>
            </VortexSelect>

            <VortexCheckbox
              label="Presenta daño estructural (golpes, fisuras o remaches dañados)"
              checked={containerForm.hasStructuralDamage}
              onChange={(checked) => setContainerForm({ ...containerForm, hasStructuralDamage: checked })}
            />

            {containerForm.hasStructuralDamage && (
              <VortexTextarea
                label="Descripción Detallada del Daño"
                rows={2}
                required
                value={containerForm.damageDescription}
                onChange={(val) => setContainerForm({ ...containerForm, damageDescription: val })}
              />
            )}

            <VortexInput
              label="Inspector en Patio"
              type="text"
              required
              value={containerForm.inspectedBy}
              onChange={(val) => setContainerForm({ ...containerForm, inspectedBy: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={onCloseNewContainerModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Registrar Contenedor
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showNewServiceRequestModal && (
        <VortexModal
          title="Nueva Solicitud de Auxilio Mecánico y Servicio"
          isOpen={showNewServiceRequestModal}
          onClose={onCloseNewServiceRequestModal}
        >
          <form onSubmit={handleCreateServiceRequest} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Unidad Afectada"
                type="text"
                required
                value={serviceRequestForm.equipmentEconomicNumber}
                onChange={(val) => setServiceRequestForm({ ...serviceRequestForm, equipmentEconomicNumber: val })}
              />
              <VortexSelect
                label="Categoría de Falla"
                value={serviceRequestForm.serviceCategory}
                onChange={(val) => setServiceRequestForm({ ...serviceRequestForm, serviceCategory: val })}
              >
                <option value="MECANICO">Mecánico General</option>
                <option value="ELECTRICO">Sistema Eléctrico</option>
                <option value="NEUMATICO">Neumático / Frenos</option>
                <option value="LLANTAS">Llantas y Ponchaduras</option>
                <option value="MOTOR">Motor / Enfriamiento</option>
              </VortexSelect>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label={t('Prioridad')}
                value={serviceRequestForm.priority}
                onChange={(val) => setServiceRequestForm({ ...serviceRequestForm, priority: val })}
              >
                <option value="CRITICA">Crítica (Unidad Parada)</option>
                <option value="ALTA">{t('Alta')}</option>
                <option value="MEDIA">{t('Media')}</option>
                <option value="BAJA">{t('Baja')}</option>
              </VortexSelect>
              <VortexInput
                label="Ubicación Actual o Km"
                type="text"
                required
                placeholder={t('Carretera 57 km 142 o Patio Central')}
                value={serviceRequestForm.currentLocationOrKm}
                onChange={(val) => setServiceRequestForm({ ...serviceRequestForm, currentLocationOrKm: val })}
              />
            </div>

            <VortexTextarea
              label="Descripción de la Falla Reportada"
              rows={3}
              required
              value={serviceRequestForm.failureDescription}
              onChange={(val) => setServiceRequestForm({ ...serviceRequestForm, failureDescription: val })}
            />

            <VortexInput
              label="Reportado Por (Operador / Despacho)"
              type="text"
              required
              value={serviceRequestForm.reportedBy}
              onChange={(val) => setServiceRequestForm({ ...serviceRequestForm, reportedBy: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={onCloseNewServiceRequestModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Enviar Solicitud
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showNewAssemblyBundleModal && (
        <VortexModal
          title="Preparar Paquete de Armado de Componentes"
          isOpen={showNewAssemblyBundleModal}
          onClose={onCloseNewAssemblyBundleModal}
        >
          <form onSubmit={handleCreateAssemblyBundle} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Código de Paquete"
                type="text"
                required
                placeholder="BNDL-BRK-01"
                className="uppercase"
                value={assemblyBundleForm.bundleCode}
                onChange={(val) => setAssemblyBundleForm({ ...assemblyBundleForm, bundleCode: val.toUpperCase() })}
              />
              <VortexSelect
                label="Tipo de Componente"
                value={assemblyBundleForm.componentType}
                onChange={(val) => setAssemblyBundleForm({ ...assemblyBundleForm, componentType: val })}
              >
                <option value="FRENOS">Frenos y Balatas</option>
                <option value="SUSPENSION">Suspensión y Bolsas de Aire</option>
                <option value="TRANSMISION">Transmisión y Diferencial</option>
                <option value="QUINTA_RUEDA">Quinta Rueda y Kingpin</option>
              </VortexSelect>
            </div>

            <VortexInput
              label="Nombre del Paquete"
              type="text"
              required
              placeholder={t('Kit Prearmado de Balatas y Tambores Eje Delantero')}
              value={assemblyBundleForm.name}
              onChange={(val) => setAssemblyBundleForm({ ...assemblyBundleForm, name: val })}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Costo Total Estimado (MXN)"
                type="number"
                step="100"
                min="0"
                required
                value={assemblyBundleForm.totalCostMxn}
                onChange={(val) => setAssemblyBundleForm({ ...assemblyBundleForm, totalCostMxn: parseFloat(val) || 0 })}
              />
              <VortexInput
                label="Número de Piezas"
                type="number"
                min="1"
                required
                value={assemblyBundleForm.piecesCount}
                onChange={(val) => setAssemblyBundleForm({ ...assemblyBundleForm, piecesCount: parseInt(val) || 0 })}
              />
            </div>

            <VortexTextarea
              label="Especificaciones Técnicas de Ensamble"
              rows={2}
              value={assemblyBundleForm.technicalSpecifications}
              onChange={(val) => setAssemblyBundleForm({ ...assemblyBundleForm, technicalSpecifications: val })}
            />

            <VortexInput
              label="Técnico Armador"
              type="text"
              required
              value={assemblyBundleForm.preparedByTechnician}
              onChange={(val) => setAssemblyBundleForm({ ...assemblyBundleForm, preparedByTechnician: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={onCloseNewAssemblyBundleModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Guardar Paquete
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
