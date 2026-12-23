import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateCartaPorteComprobanteDto,
  StampCartaPorte31Dto,
  CancelCartaPorte31Dto,
} from './cartaPorte31Types';

interface CartaPorte31ComprobanteModalsProps {
  showCreateModal: boolean;
  setShowCreateModal: (open: boolean) => void;
  createForm: CreateCartaPorteComprobanteDto;
  setCreateForm: React.Dispatch<React.SetStateAction<CreateCartaPorteComprobanteDto>>;
  handleCreateComprobante: (e?: React.FormEvent) => Promise<void>;

  showStampModal: boolean;
  setShowStampModal: (open: boolean) => void;
  stampForm: StampCartaPorte31Dto;
  setStampForm: React.Dispatch<React.SetStateAction<StampCartaPorte31Dto>>;
  handleStampWithPac: (e?: React.FormEvent) => Promise<void>;

  showCancelModal: boolean;
  setShowCancelModal: (open: boolean) => void;
  cancelForm: CancelCartaPorte31Dto;
  setCancelForm: React.Dispatch<React.SetStateAction<CancelCartaPorte31Dto>>;
  handleCancelCartaPorte: (e?: React.FormEvent) => Promise<void>;

  loading: boolean;
}

export const CartaPorte31ComprobanteModals: React.FC<CartaPorte31ComprobanteModalsProps> = ({
  showCreateModal,
  setShowCreateModal,
  createForm,
  setCreateForm,
  handleCreateComprobante,
  showStampModal,
  setShowStampModal,
  stampForm,
  setStampForm,
  handleStampWithPac,
  showCancelModal,
  setShowCancelModal,
  cancelForm,
  setCancelForm,
  handleCancelCartaPorte,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateModal(false)}
          title="Nuevo Comprobante Fiscal Carta Porte 3.1"
          maxWidthClass="max-w-3xl"
          footer={
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                loading={loading}
                onClick={() => handleCreateComprobante()}
              >
                Crear Comprobante 3.1
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4 text-xs">
            <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
              <VortexSelect
                label="Tipo Comprobante"
                value={createForm.tipoComprobante}
                onChange={(val) => setCreateForm({ ...createForm, tipoComprobante: val })}
                options={[
                  { value: 'I', label: 'Ingreso (Flete comercial cobrado)' },
                  { value: 'T', label: 'Traslado (Movimiento interno sin cobro)' },
                ]}
              />

              <VortexInput
                label="RFC Cliente SAT"
                value={createForm.customerRfc}
                onChange={(val) => setCreateForm({ ...createForm, customerRfc: val.toUpperCase() })}
                required
              />

              <VortexInput
                label={t('Razón Social Cliente')}
                value={createForm.customerLegalName}
                onChange={(val) => setCreateForm({ ...createForm, customerLegalName: val })}
                required
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
              <VortexInput
                label="Origen (Planta / CEDIS)"
                value={createForm.originLocationName}
                onChange={(val) => setCreateForm({ ...createForm, originLocationName: val })}
                required
              />

              <VortexInput
                label="Destino Final"
                value={createForm.destinationLocationName}
                onChange={(val) => setCreateForm({ ...createForm, destinationLocationName: val })}
                required
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
              <VortexInput
                label={t('Distancia Total (km)')}
                type="number"
                value={String(createForm.totalDistanceKm)}
                onChange={(val) => setCreateForm({ ...createForm, totalDistanceKm: Number(val) })}
                required
              />

              <VortexInput
                label="Peso de Carga (kg)"
                type="number"
                value={String(createForm.totalWeightKg)}
                onChange={(val) => setCreateForm({ ...createForm, totalWeightKg: Number(val) })}
                required
              />

              <VortexInput
                label="Peso Bruto Vehicular (kg)"
                type="number"
                value={String(createForm.totalGrossVehicleWeightKg)}
                onChange={(val) => setCreateForm({ ...createForm, totalGrossVehicleWeightKg: Number(val) })}
                required
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
              <VortexSelect
                label="Configuración Vehicular SAT"
                value={createForm.vehicleConfigurationSat}
                onChange={(val) => setCreateForm({ ...createForm, vehicleConfigurationSat: val })}
                options={[
                  { value: 'T3S2', label: 'T3S2 (Tractocamión 3 ejes con Semirremolque 2 ejes)' },
                  { value: 'T3S3', label: 'T3S3 (Tractocamión 3 ejes con Semirremolque 3 ejes)' },
                  { value: 'T3S2R4', label: 'T3S2R4 (Doble Articulado / Full)' },
                  { value: 'C2', label: 'C2 (Camión Unitario 2 ejes)' },
                  { value: 'C3', label: 'C3 (Camión Unitario 3 ejes)' },
                ]}
              />

              <VortexInput
                label="Código Tractor"
                value={createForm.tractorUnitCode}
                onChange={(val) => setCreateForm({ ...createForm, tractorUnitCode: val })}
                required
              />

              <VortexInput
                label={t('Placas Tractor')}
                value={createForm.tractorLicensePlate}
                onChange={(val) => setCreateForm({ ...createForm, tractorLicensePlate: val.toUpperCase() })}
                required
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
              <VortexInput
                label="Subtotal Flete (MXN)"
                type="number"
                value={String(createForm.subtotal)}
                onChange={(val) => setCreateForm({ ...createForm, subtotal: Number(val) })}
                required
              />

              <VortexInput
                label="Aseguradora Responsabilidad Civil"
                value={createForm.civilLiabilityInsurer}
                onChange={(val) => setCreateForm({ ...createForm, civilLiabilityInsurer: val })}
                required
              />

              <VortexInput
                label="No. Póliza RC"
                value={createForm.civilLiabilityPolicyNumber}
                onChange={(val) => setCreateForm({ ...createForm, civilLiabilityPolicyNumber: val })}
                required
              />
            </div>

            <div className="p-3 bg-[color:var(--vtx-bgSubtle)] border border-[color:var(--vtx-borderDefault)] rounded-lg">
              <span className="font-bold text-[color:var(--vtx-textPrimary)] block mb-1">
                Pólizas Adicionales (Medio Ambiente / Carga)
              </span>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-3 mt-2">
                <VortexInput
                  label="Aseguradora Medio Ambiente (HazMat)"
                  placeholder={t('Aseguradora ambiental / Ecológica')}
                  value={createForm.environmentalInsurer || ''}
                  onChange={(val) => setCreateForm({ ...createForm, environmentalInsurer: val })}
                />

                <VortexInput
                  label="Póliza Ambiental"
                  placeholder="POL-ECO-HAZMAT-..."
                  value={createForm.environmentalPolicyNumber || ''}
                  onChange={(val) => setCreateForm({ ...createForm, environmentalPolicyNumber: val })}
                />
              </div>
            </div>
          </div>
        </VortexModal>
      )}

      {showStampModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowStampModal(false)}
          title="Timbrar Comprobante con PAC"
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowStampModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                loading={loading}
                onClick={() => handleStampWithPac()}
              >
                Confirmar Timbrado SAT
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <VortexInput
              label="API Key / Token PAC"
              value={stampForm.pacUsernameOrApiKey}
              onChange={(val) => setStampForm({ ...stampForm, pacUsernameOrApiKey: val })}
              required
            />

            <VortexInput
              label="Usuario Timbrador"
              value={stampForm.stampedByUser}
              onChange={(val) => setStampForm({ ...stampForm, stampedByUser: val })}
              required
            />
          </div>
        </VortexModal>
      )}

      {showCancelModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCancelModal(false)}
          title={t('Cancelación Fiscal SAT (Anexo 20)')}
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCancelModal(false)}
              >
                
                {t('Volver')}
              </VortexButton>
              <VortexButton
                variant="danger"
                loading={loading}
                onClick={() => handleCancelCartaPorte()}
              >
                
                {t('Confirmar Cancelación')}
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <VortexSelect
              label={t('Motivo de Cancelación SAT')}
              value={cancelForm.cancellationReasonCode}
              onChange={(val) => setCancelForm({ ...cancelForm, cancellationReasonCode: val })}
              options={[
                { value: '01', label: '01 - Comprobante emitido con errores con relación' },
                { value: '02', label: '02 - Comprobante emitido con errores sin relación' },
                { value: '03', label: '03 - No se llevó a cabo la operación' },
                { value: '04', label: '04 - Operación nominativa relacionada en una factura global' },
              ]}
            />

            {cancelForm.cancellationReasonCode === '01' && (
              <VortexInput
                label="UUID Fiscal de Sustitución"
                value={cancelForm.replacementUuid || ''}
                onChange={(val) => setCancelForm({ ...cancelForm, replacementUuid: val.toUpperCase() })}
                placeholder="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX"
                required
              />
            )}

            <VortexInput
              label="Usuario que Cancela"
              value={cancelForm.cancelledByUser}
              onChange={(val) => setCancelForm({ ...cancelForm, cancelledByUser: val })}
              required
            />

            <VortexTextarea
              label="Observaciones / Justificación"
              value={cancelForm.notes || ''}
              onChange={(val) => setCancelForm({ ...cancelForm, notes: val })}
              rows={2}
            />
          </div>
        </VortexModal>
      )}
    </>
  );
};
