import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { FleetEquipmentTaxonomyState } from './useFleetEquipmentTaxonomyState';
import { FleetEquipmentTaxonomyOperations } from './useFleetEquipmentTaxonomyOperations';

export interface FleetEquipmentTaxonomyOemModalsProps {
  state: FleetEquipmentTaxonomyState;
  operations: FleetEquipmentTaxonomyOperations;
}

export const FleetEquipmentTaxonomyOemModals: React.FC<FleetEquipmentTaxonomyOemModalsProps> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={state.showMModal}
        onClose={() => state.setShowMModal(false)}
        title="Registrar Fabricante OEM"
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={operations.handleCreateManufacturer} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Fabricante"
              required
              value={state.mForm.code}
              onChange={(val) => state.setMForm({ ...state.mForm, code: val.toUpperCase() })}
              placeholder="ej. VOLVO, CUMMINS"
            />
            <VortexSelect
              label={t('Categoría')}
              value={state.mForm.category}
              onChange={(val) => state.setMForm({ ...state.mForm, category: val })}
              options={[
                { value: 'OEM_TRUCKS', label: 'Tractocamiones y Vehículos Pesados' },
                { value: 'OEM_TRAILERS', label: 'Semirremolques, Cajas y Dollies' },
                { value: 'TIER_1_POWERTRAIN', label: 'Motores y Tren Motriz Tier 1' },
                { value: 'TIER_1_COMPONENTS', label: 'Sistemas de Frenos, Ejes y Componentes' },
                { value: 'TELEMATICS_IOT', label: 'Telemetría, GPS y Cómputo Móvil' },
              ]}
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Nombre / Razón Social"
              required
              value={state.mForm.name}
              onChange={(val) => state.setMForm({ ...state.mForm, name: val })}
              placeholder="Nombre comercial o fiscal del fabricante"
            />
            <VortexInput
              label="País de Origen (ISO 3)"
              required
              value={state.mForm.countryOfOrigin}
              onChange={(val) => state.setMForm({ ...state.mForm, countryOfOrigin: val.toUpperCase() })}
              placeholder="MEX, USA, DEU, SWE"
            />
          </div>
          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="RFC / Tax ID"
              value={state.mForm.taxId || ''}
              onChange={(val) => state.setMForm({ ...state.mForm, taxId: val.toUpperCase() })}
              placeholder="RFC o EIN"
            />
            <VortexInput
              label="Teléfono Soporte"
              value={state.mForm.supportPhone || ''}
              onChange={(val) => state.setMForm({ ...state.mForm, supportPhone: val })}
              placeholder="800-000-0000"
            />
            <VortexInput
              label="Correo Contacto"
              type="email"
              value={state.mForm.contactEmail || ''}
              onChange={(val) => state.setMForm({ ...state.mForm, contactEmail: val })}
              placeholder="soporte@oem.com"
            />
          </div>
          <div className="space-y-2 pt-2">
            <VortexCheckbox
              checked={state.mForm.requiresCertifiedTechnicians}
              onChange={(chk) => state.setMForm({ ...state.mForm, requiresCertifiedTechnicians: chk })}
              label="Requiere técnicos certificados por el fabricante para intervenciones"
            />
            <VortexCheckbox
              checked={state.mForm.hasDirectWarrantyChannel}
              onChange={(chk) => state.setMForm({ ...state.mForm, hasDirectWarrantyChannel: chk })}
              label="Canal directo de reclamación de garantías de planta activo"
            />
          </div>
          <VortexTextarea
            label="Notas de Homologación"
            value={state.mForm.notes || ''}
            onChange={(val) => state.setMForm({ ...state.mForm, notes: val })}
            placeholder={t('Especificaciones o acuerdos de nivel de servicio (SLA)...')}
            rows={2}
          />
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={() => state.setShowMModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Fabricante
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={state.showBModal}
        onClose={() => state.setShowBModal(false)}
        title="Registrar Marca de Equipo"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={operations.handleCreateBrand} className="space-y-4">
          <VortexSelect
            label="Fabricante OEM"
            value={state.bForm.manufacturerId}
            onChange={(val) => state.setBForm({ ...state.bForm, manufacturerId: parseInt(val) })}
            options={state.manufacturers.map((m) => ({
              value: m.id,
              label: `${m.name} (${m.code})`,
            }))}
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Marca"
              required
              value={state.bForm.code}
              onChange={(val) => state.setBForm({ ...state.bForm, code: val.toUpperCase() })}
              placeholder="ej. KW, FL, GD"
            />
            <VortexSelect
              label="Segmento"
              value={state.bForm.segment}
              onChange={(val) => state.setBForm({ ...state.bForm, segment: val })}
              options={[
                { value: 'CLASS_8_HEAVY', label: 'Clase 8 Pesado' },
                { value: 'CLASS_7_MEDIUM', label: 'Clase 7 Mediano' },
                { value: 'DRY_VAN', label: 'Cajas Secas' },
                { value: 'REFRIGERATED', label: 'Refrigerados' },
                { value: 'POWERTRAIN', label: 'Tren Motriz' },
                { value: 'AFTERMARKET_PARTS', label: 'Refacciones Aftermarket' },
              ]}
            />
          </div>
          <VortexInput
            label="Nombre Comercial de la Marca"
            required
            value={state.bForm.name}
            onChange={(val) => state.setBForm({ ...state.bForm, name: val })}
            placeholder="ej. Kenworth, Freightliner, Great Dane"
          />
          <VortexInput
            label={t('Descripción')}
            value={state.bForm.description || ''}
            onChange={(val) => state.setBForm({ ...state.bForm, description: val })}
            placeholder={t('Descripción operativa del segmento')}
          />
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={() => state.setShowBModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Marca
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
