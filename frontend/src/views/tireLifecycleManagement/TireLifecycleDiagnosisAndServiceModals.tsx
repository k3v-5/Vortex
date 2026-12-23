import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateTireDamageDiagnosisDto,
  CreateRoadsideEmergencyServiceDto,
  CreateRetreadBatchItemDto,
} from '../../types/modular-engine';
import { AlertTriangle, Wrench, RefreshCw } from 'lucide-react';

interface TireLifecycleDiagnosisAndServiceModalsProps {
  showDamageModal: boolean;
  setShowDamageModal: (show: boolean) => void;
  showRoadsideModal: boolean;
  setShowRoadsideModal: (show: boolean) => void;
  showRetreadModal: boolean;
  setShowRetreadModal: (show: boolean) => void;
  damageForm: CreateTireDamageDiagnosisDto;
  setDamageForm: React.Dispatch<React.SetStateAction<CreateTireDamageDiagnosisDto>>;
  roadsideForm: CreateRoadsideEmergencyServiceDto;
  setRoadsideForm: React.Dispatch<React.SetStateAction<CreateRoadsideEmergencyServiceDto>>;
  retreadForm: CreateRetreadBatchItemDto;
  setRetreadForm: React.Dispatch<React.SetStateAction<CreateRetreadBatchItemDto>>;
  loading: boolean;
  onSaveDamage: (e: React.FormEvent) => Promise<void>;
  onSaveRoadside: (e: React.FormEvent) => Promise<void>;
  onSaveRetread: (e: React.FormEvent) => Promise<void>;
}

export const TireLifecycleDiagnosisAndServiceModals: React.FC<TireLifecycleDiagnosisAndServiceModalsProps> = ({
  showDamageModal,
  setShowDamageModal,
  showRoadsideModal,
  setShowRoadsideModal,
  showRetreadModal,
  setShowRetreadModal,
  damageForm,
  setDamageForm,
  roadsideForm,
  setRoadsideForm,
  retreadForm,
  setRetreadForm,
  loading,
  onSaveDamage,
  onSaveRoadside,
  onSaveRetread,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showDamageModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDamageModal(false)}
          title={
            <div className="flex items-center gap-2">
              <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              <span>Emitir Dictamen Pericial de Daño</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSaveDamage} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-semibold mb-1">Código Llanta *</label>
                <VortexInput
                  required
                  value={damageForm.tireCode}
                  onChange={(val) => setDamageForm({ ...damageForm, tireCode: val })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Unidad / Placa *</label>
                <VortexInput
                  required
                  value={damageForm.unitPlate}
                  onChange={(val) => setDamageForm({ ...damageForm, unitPlate: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-semibold mb-1">Zona Afectada *</label>
                <VortexSelect
                  value={damageForm.affectedZone}
                  onChange={(val) => setDamageForm({ ...damageForm, affectedZone: String(val) })}
                  options={[
                    { value: 'BANDA_DE_RODAMIENTO', label: 'Banda de Rodamiento' },
                    { value: 'HOMBRO_LATERAL', label: 'Hombro Lateral' },
                    { value: 'COSTADO_FLANCO', label: 'Costado / Flanco' },
                    { value: 'CEJA_TALON_RIN', label: 'Ceja / Talón de Rin' },
                    { value: 'LINER_INTERNO', label: 'Liner Interior / Sellador' },
                  ]}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Tipo de Daño *</label>
                <VortexInput
                  required
                  value={damageForm.damageType}
                  onChange={(val) => setDamageForm({ ...damageForm, damageType: val })}
                />
              </div>
            </div>

            <div>
              <label className="block font-semibold mb-1">Causa Raíz Determinada *</label>
              <VortexTextarea
                rows={2}
                required
                value={damageForm.rootCause}
                onChange={(val) => setDamageForm({ ...damageForm, rootCause: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-semibold mb-1">Veredicto Pericial</label>
                <VortexSelect
                  value={damageForm.technicalVerdict}
                  onChange={(val) => setDamageForm({ ...damageForm, technicalVerdict: String(val) })}
                  options={[
                    { value: 'REPARABLE_SECCION_Y_PARCHE', label: 'Reparable (Sección y Parche)' },
                    { value: 'APTO_PARA_RENOVADO', label: 'Apto para Renovado (Casco Íntegro)' },
                    { value: 'SCRAP_DESECHO_TOTAL', label: 'Scrap / Desecho Total Irreversible' },
                  ]}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Valor Residual Casco ($)</label>
                <VortexInput
                  type="number"
                  value={damageForm.residualCasqueValue}
                  onChange={(val) => setDamageForm({ ...damageForm, residualCasqueValue: Number(val) })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowDamageModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                {loading ? 'Emitiendo...' : 'Firmar Dictamen'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showRoadsideModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRoadsideModal(false)}
          title={
            <div className="flex items-center gap-2">
              <Wrench className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              <span>Registrar Auxilio Vial y Talacha en Carretera</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSaveRoadside} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-semibold mb-1">Código Llanta *</label>
                <VortexInput
                  required
                  value={roadsideForm.tireCode}
                  onChange={(val) => setRoadsideForm({ ...roadsideForm, tireCode: val })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Unidad / Placas *</label>
                <VortexInput
                  required
                  value={roadsideForm.unitPlate}
                  onChange={(val) => setRoadsideForm({ ...roadsideForm, unitPlate: val })}
                />
              </div>
            </div>

            <div>
              <label className="block font-semibold mb-1">Ubicación Tramo Carretero *</label>
              <VortexInput
                required
                placeholder={t('Ej. Autopista MEX-57D Km 182+500')}
                value={roadsideForm.routeLocation}
                onChange={(val) => setRoadsideForm({ ...roadsideForm, routeLocation: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-semibold mb-1">Proveedor / Talachera *</label>
                <VortexInput
                  required
                  value={roadsideForm.serviceProviderName}
                  onChange={(val) => setRoadsideForm({ ...roadsideForm, serviceProviderName: val })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Costo Servicio MXN *</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={roadsideForm.serviceCost}
                  onChange={(val) => setRoadsideForm({ ...roadsideForm, serviceCost: Number(val) })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-semibold mb-1">Presión Antes (PSI)</label>
                <VortexInput
                  type="number"
                  value={roadsideForm.pressureBeforePsi}
                  onChange={(val) => setRoadsideForm({ ...roadsideForm, pressureBeforePsi: Number(val) })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Presión Después (PSI)</label>
                <VortexInput
                  type="number"
                  value={roadsideForm.pressureAfterPsi}
                  onChange={(val) => setRoadsideForm({ ...roadsideForm, pressureAfterPsi: Number(val) })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowRoadsideModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                {loading ? 'Registrando...' : 'Guardar Auxilio'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showRetreadModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRetreadModal(false)}
          title={
            <div className="flex items-center gap-2">
              <RefreshCw className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              <span>{t('Enviar Casco a Planta de Renovado')}</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSaveRetread} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-semibold mb-1">Folio del Lote *</label>
                <VortexInput
                  required
                  value={retreadForm.batchFolio}
                  onChange={(val) => setRetreadForm({ ...retreadForm, batchFolio: val })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Código Neumático *</label>
                <VortexInput
                  required
                  placeholder="Ej. LL-MIC-9021"
                  value={retreadForm.tireCode}
                  onChange={(val) => setRetreadForm({ ...retreadForm, tireCode: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-semibold mb-1">Planta de Renovado *</label>
                <VortexInput
                  required
                  value={retreadForm.retreadPlantName}
                  onChange={(val) => setRetreadForm({ ...retreadForm, retreadPlantName: val })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Diseño de Banda *</label>
                <VortexInput
                  required
                  value={retreadForm.appliedTreadPattern}
                  onChange={(val) => setRetreadForm({ ...retreadForm, appliedTreadPattern: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="block font-semibold mb-1">Ciclo (# R)</label>
                <VortexInput
                  type="number"
                  min={1}
                  max={4}
                  required
                  value={retreadForm.retreadCycleNumber}
                  onChange={(val) => setRetreadForm({ ...retreadForm, retreadCycleNumber: Number(val) })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Milímetros Banda</label>
                <VortexInput
                  type="number"
                  step="0.5"
                  required
                  value={retreadForm.appliedTreadDepthMm}
                  onChange={(val) => setRetreadForm({ ...retreadForm, appliedTreadDepthMm: Number(val) })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1">Costo Unitario MXN</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={retreadForm.retreadUnitCost}
                  onChange={(val) => setRetreadForm({ ...retreadForm, retreadUnitCost: Number(val) })}
                />
              </div>
            </div>

            <div>
              <label className="block font-semibold mb-1">Veredicto Shearography / Ultrasonido Casco</label>
              <VortexSelect
                value={retreadForm.casingAcceptanceVerdict}
                onChange={(val) => setRetreadForm({ ...retreadForm, casingAcceptanceVerdict: String(val) })}
                options={[
                  { value: 'APROBADO_INSPECCION_SHEAROGRAPHY', label: 'Aprobado Ultrasonido / Shearography (Casco Libre de Separación)' },
                  { value: 'RECHAZADO_CINTURONES_OXIDADOS', label: 'Rechazado (Cinturones de Acero Oxidados)' },
                  { value: 'RECHAZADO_CEJA_DEFORMADA', label: 'Rechazado (Ceja o Talón Deformado)' },
                ]}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowRetreadModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                {loading ? 'Procesando...' : 'Enviar Casco a Renovado'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
