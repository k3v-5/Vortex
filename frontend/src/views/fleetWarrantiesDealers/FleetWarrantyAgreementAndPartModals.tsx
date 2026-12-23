import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type { FleetWarrantyState } from './useFleetWarrantyState';
import type { FleetWarrantyOperations } from './useFleetWarrantyOperations';

interface FleetWarrantyAgreementAndPartModalsProps {
  state: FleetWarrantyState;
  ops: FleetWarrantyOperations;
}

export const FleetWarrantyAgreementAndPartModals: React.FC<FleetWarrantyAgreementAndPartModalsProps> = ({
  state,
  ops,
}) => {
  const { t } = useVortexI18n();
  const {
    showAgreementModal,
    setShowAgreementModal,
    agreementForm,
    setAgreementForm,
    showRecoveredPartModal,
    setShowRecoveredPartModal,
    recoveredPartForm,
    setRecoveredPartForm,
    showInspectModal,
    setShowInspectModal,
    selectedPartForInspect,
    inspectForm,
    setInspectForm,
    showVinModal,
    setShowVinModal,
    vinForm,
    setVinForm,
  } = state;

  const {
    handleCreateAgreement,
    handleCreateRecoveredPart,
    handleInspectPart,
    handleCreateVinAssignment,
  } = ops;

  return (
    <>
      {/* 5. Modal Crear Acuerdo SLA */}
      <VortexModal
        isOpen={showAgreementModal}
        onClose={() => setShowAgreementModal(false)}
        title={t('Crear Acuerdo de Servicio (SLA) con Agencia')}
      >
        <form onSubmit={handleCreateAgreement} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Folio del Acuerdo"
              required
              value={agreementForm.agreementFolio}
              onChange={(val) => setAgreementForm({ ...agreementForm, agreementFolio: val })}
              placeholder="SLA-KW-2026-01"
            />
            <VortexSelect
              label="Marca OEM"
              value={agreementForm.brandOem}
              onChange={(val) => setAgreementForm({ ...agreementForm, brandOem: val })}
              options={[
                { value: 'KENWORTH', label: 'KENWORTH' },
                { value: 'FREIGHTLINER', label: 'FREIGHTLINER' },
                { value: 'INTERNATIONAL', label: 'INTERNATIONAL' },
                { value: 'VOLVO', label: 'VOLVO' },
              ]}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Tarifa Mano de Obra / Hora MXN"
              type="number"
              step="0.01"
              required
              value={agreementForm.agreedLaborHourlyRateMxn}
              onChange={(val) =>
                setAgreementForm({
                  ...agreementForm,
                  agreedLaborHourlyRateMxn: parseFloat(val) || 0,
                })
              }
            />
            <VortexInput
              label="Descuento Refacciones (0.0 - 1.0)"
              type="number"
              step="0.01"
              required
              value={agreementForm.originalPartsDiscountPercent}
              onChange={(val) =>
                setAgreementForm({
                  ...agreementForm,
                  originalPartsDiscountPercent: parseFloat(val) || 0,
                })
              }
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="SLA Auxilio Carretero (Horas)"
              type="number"
              required
              value={agreementForm.roadsideAssistanceSlaHours}
              onChange={(val) =>
                setAgreementForm({
                  ...agreementForm,
                  roadsideAssistanceSlaHours: parseInt(val) || 0,
                })
              }
            />
            <VortexInput
              label="Descuento Grúa / Arrastre (0.0 - 1.0)"
              type="number"
              step="0.01"
              required
              value={agreementForm.towingDiscountPercent}
              onChange={(val) =>
                setAgreementForm({
                  ...agreementForm,
                  towingDiscountPercent: parseFloat(val) || 0,
                })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => setShowAgreementModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Acuerdo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* 6. Modal Registrar Pieza Recuperada */}
      <VortexModal
        isOpen={showRecoveredPartModal}
        onClose={() => setShowRecoveredPartModal(false)}
        title="Registrar Pieza o Casco Recuperado en Taller"
      >
        <form onSubmit={handleCreateRecoveredPart} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Folio Recuperación"
              required
              value={recoveredPartForm.recoveryFolio}
              onChange={(val) => setRecoveredPartForm({ ...recoveredPartForm, recoveryFolio: val })}
              placeholder="REC-2026-0040"
            />
            <VortexInput
              label="Unidad Origen"
              required
              value={recoveredPartForm.sourceUnitNumber}
              onChange={(val) => setRecoveredPartForm({ ...recoveredPartForm, sourceUnitNumber: val })}
              placeholder="TR-104"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Número de Parte"
              required
              value={recoveredPartForm.partNumber}
              onChange={(val) => setRecoveredPartForm({ ...recoveredPartForm, partNumber: val })}
              placeholder="ALT-160A-DELCO"
            />
            <VortexSelect
              label="Categoría Componente"
              value={recoveredPartForm.componentCategory}
              onChange={(val) => setRecoveredPartForm({ ...recoveredPartForm, componentCategory: val })}
              options={[
                { value: 'MOTOR', label: 'Motor / Inyección' },
                { value: 'SISTEMA_ELECTRICO', label: 'Sistema Eléctrico (Alternador/Marcha)' },
                { value: 'FRENOS_NEUMATICOS', label: 'Frenos y Neumática' },
                { value: 'SUSPENSION', label: 'Suspensión y Dirección' },
                { value: 'TRANSMISION', label: 'Transmisión / Embrague' },
              ]}
            />
          </div>

          <VortexInput
            label="Descripción de la Refacción"
            required
            value={recoveredPartForm.partDescription}
            onChange={(val) => setRecoveredPartForm({ ...recoveredPartForm, partDescription: val })}
            placeholder={t('Alternador Delco Remy 28SI 160 Amp')}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Valor Estimado Reacondicionado MXN"
              type="number"
              step="0.01"
              required
              value={recoveredPartForm.estimatedRefurbishedValueMxn}
              onChange={(val) =>
                setRecoveredPartForm({
                  ...recoveredPartForm,
                  estimatedRefurbishedValueMxn: parseFloat(val) || 0,
                })
              }
            />
            <VortexInput
              label="Ubicación en Almacén / Bahía"
              value={recoveredPartForm.warehouseBinLocation || ''}
              onChange={(val) => setRecoveredPartForm({ ...recoveredPartForm, warehouseBinLocation: val })}
              placeholder="RACK-CORE-02"
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => setShowRecoveredPartModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Pieza
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* 7. Modal Inspección de Calidad */}
      <VortexModal
        isOpen={showInspectModal}
        onClose={() => setShowInspectModal(false)}
        title={`Inspección de Calidad: ${selectedPartForInspect?.partNumber || ''}`}
      >
        <form onSubmit={handleInspectPart} className="space-y-4">
          <VortexSelect
            label="Dictamen de Calidad / Condición Física"
            value={inspectForm.physicalCondition}
            onChange={(val) => setInspectForm({ ...inspectForm, physicalCondition: val })}
            options={[
              { value: 'REFURBISHED_IN_STOCK', label: 'Reacondicionado Listo en Stock Taller' },
              { value: 'RETURNED_TO_OEM_CORE', label: 'Casco Retornado para Crédito Core OEM' },
              { value: 'REFURBISHABLE', label: 'Reacondicionable (Requiere Refacciones Menores)' },
              { value: 'SCRAP', label: 'Chatarra / Desecho (No Reparable)' },
            ]}
          />

          <VortexInput
            label="Valor Final Valuado MXN"
            type="number"
            step="0.01"
            required
            value={inspectForm.finalRefurbishedValueMxn}
            onChange={(val) =>
              setInspectForm({
                ...inspectForm,
                finalRefurbishedValueMxn: parseFloat(val) || 0,
              })
            }
          />

          <VortexTextarea
            label="Notas del Inspector de Calidad"
            rows={3}
            required
            value={inspectForm.qualityInspectorNotes}
            onChange={(val) => setInspectForm({ ...inspectForm, qualityInspectorNotes: val })}
            placeholder="Pruebas realizadas en banco de prueba, reemplazo de componentes internos y certificación de operatividad..."
          />

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => setShowInspectModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              
              {t('Guardar Dictamen')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* 8. Modal Asignar VIN */}
      <VortexModal
        isOpen={showVinModal}
        onClose={() => setShowVinModal(false)}
        title={t('Asignar Cobertura de Garantía a Número de Serie (VIN)')}
      >
        <form onSubmit={handleCreateVinAssignment} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Número de Serie (VIN - 17 caracteres)"
              required
              maxLength={17}
              value={vinForm.vehicleVin}
              onChange={(val) => setVinForm({ ...vinForm, vehicleVin: val.toUpperCase() })}
              placeholder="1FUJGLDR8GL983412"
            />
            <VortexInput
              label={t('Económico de Unidad')}
              required
              value={vinForm.unitNumber}
              onChange={(val) => setVinForm({ ...vinForm, unitNumber: val })}
              placeholder="TR-110"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Marca y Modelo"
              required
              value={vinForm.brandModel}
              onChange={(val) => setVinForm({ ...vinForm, brandModel: val })}
              placeholder="Freightliner Cascadia DD15"
            />
            <VortexSelect
              label="Tipo de Unidad"
              value={vinForm.unitType}
              onChange={(val) => setVinForm({ ...vinForm, unitType: val })}
              options={[
                { value: 'TRACTOCAMION', label: 'Tractocamión' },
                { value: 'REMOLQUE_CAJA', label: 'Remolque Caja' },
                { value: 'DOLLY', label: 'Dolly H-Type' },
              ]}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Fecha Inicio Garantía"
              type="date"
              required
              value={vinForm.warrantyStartDateUtc}
              onChange={(val) => setVinForm({ ...vinForm, warrantyStartDateUtc: val })}
            />
            <VortexInput
              label="Fecha Fin Garantía"
              type="date"
              required
              value={vinForm.warrantyEndDateUtc}
              onChange={(val) => setVinForm({ ...vinForm, warrantyEndDateUtc: val })}
            />
          </div>

          <div className="pt-1">
            <VortexCheckbox
              label="Incluye Póliza de Cobertura Extendida (Tren Motriz + Emisiones)"
              checked={vinForm.extendedWarrantyCovered}
              onChange={(checked) => setVinForm({ ...vinForm, extendedWarrantyCovered: checked })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => setShowVinModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Asignar Garantía
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
