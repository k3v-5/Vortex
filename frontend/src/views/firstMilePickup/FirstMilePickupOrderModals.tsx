import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  CheckCircle,
} from 'lucide-react';
import type { useFirstMilePickupState } from './useFirstMilePickupState';
import type { useFirstMilePickupOperations } from './useFirstMilePickupOperations';
import { getStatusBadge } from './firstMilePickupColumns';
import type { PickupIncidentType } from '../../types/modular-engine';

export interface FirstMilePickupOrderModalsProps {
  state: ReturnType<typeof useFirstMilePickupState>;
  ops: ReturnType<typeof useFirstMilePickupOperations>;
}

export const FirstMilePickupOrderModals: React.FC<FirstMilePickupOrderModalsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const {
    showCompleteModal,
    setShowCompleteModal,
    showIncidentModal,
    setShowIncidentModal,
    showDetailModal,
    setShowDetailModal,
    selectedOrder,
    completeReceiverName,
    setCompleteReceiverName,
    completePodToken,
    setCompletePodToken,
    incidentType,
    setIncidentType,
    incidentDesc,
    setIncidentDesc,
    incidentDelayMinutes,
    setIncidentDelayMinutes,
  } = state;

  const {
    handleCompletePickup,
    handleReportIncident,
    handleScanPackage,
  } = ops;

  return (
    <>
      {showCompleteModal && selectedOrder && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCompleteModal(false)}
          title="Prueba de Entrega Digital (POD)"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCompletePickup} className="space-y-4">
            <div className="bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] p-3 rounded-lg text-xs space-y-1 text-[var(--vtx-semanticCryoText)]">
              <p><span className="font-bold">{t('Orden:')}</span> {selectedOrder.pickupFolio}</p>
              <p><span className="font-bold">{t('Cliente:')}</span> {selectedOrder.customerBusinessName}</p>
              <p><span className="font-bold">Bultos amparados:</span> {selectedOrder.packages.length} bulto(s)</p>
            </div>

            <VortexInput
              label="Nombre de Quien Entrega en Sitio"
              required
              placeholder={t('Ej. Ing. Miguel Ángel Peña (Almacén Embarques)')}
              value={completeReceiverName}
              onChange={(val) => setCompleteReceiverName(val)}
            />

            <VortexInput
              label="Token de Firma Digital POD"
              required
              value={completePodToken}
              onChange={(val) => setCompletePodToken(val)}
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowCompleteModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="success"
              >
                Certificar y Finalizar Recolección
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showIncidentModal && selectedOrder && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowIncidentModal(false)}
          title="Reportar Incidencia / Demora en Sitio"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleReportIncident} className="space-y-4">
            <VortexSelect
              label={t('Tipo de Incidencia')}
              value={incidentType}
              onChange={(val) => setIncidentType(val as PickupIncidentType)}
              options={[
                { value: 'CargoNotReady', label: 'Mercancía no lista en muelle' },
                { value: 'ClientClosedOrAbsent', label: 'Cliente cerrado o ausente' },
                { value: 'ExcessWeightOrVolume', label: 'Exceso de peso o volumen no convenido' },
                { value: 'DamagedPackagingPreExisting', label: 'Embalaje dañado pre-existente' },
                { value: 'IncompleteFiscalDocuments', label: 'Documentación fiscal incompleta' },
                { value: 'AccessRestrictedNoPermit', label: 'Acceso restringido sin pase o EPP' },
                { value: 'Other', label: 'Otro motivo operativo' },
              ]}
            />

            <VortexInput
              type="number"
              label="Minutos de Demora Estimados"
              value={String(incidentDelayMinutes)}
              onChange={(val) => setIncidentDelayMinutes(Number(val))}
            />

            <VortexTextarea
              label="Descripción Detallada"
              rows={3}
              required
              value={incidentDesc}
              onChange={(val) => setIncidentDesc(val)}
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowIncidentModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                
                {t('Registrar Incidencia')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDetailModal && selectedOrder && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDetailModal(false)}
          title={selectedOrder.pickupFolio}
          subtitle={selectedOrder.customerBusinessName}
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-3 text-xs bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-3 rounded-lg text-[var(--vtx-textSecondary)]">
              <div>
                <span className="text-[var(--vtx-textMuted)]">{t('Origen:')}</span>
                <p className="font-medium text-[var(--vtx-textPrimary)]">{selectedOrder.originAddress}</p>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)]">Contacto:</span>
                <p className="font-medium text-[var(--vtx-textPrimary)]">{selectedOrder.contactPerson} ({selectedOrder.contactPhone})</p>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)]">{t('Estatus:')}</span>
                <p>{getStatusBadge(selectedOrder.status)}</p>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)]">POD Token:</span>
                <p className="font-mono text-[var(--vtx-textPrimary)]">{selectedOrder.digitalProofOfDeliveryPodToken || 'Pendiente'}</p>
              </div>
            </div>

            <div>
              <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-2">Bultos Amparados ({selectedOrder.packages.length})</h4>
              <div className="space-y-2">
                {selectedOrder.packages.map((pkg) => (
                  <div key={pkg.id} className="border border-[var(--vtx-borderDefault)] rounded-lg p-3 flex items-center justify-between text-xs">
                    <div>
                      <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{pkg.waybillTrackingCode}</span>
                      <p className="font-medium text-[var(--vtx-textPrimary)] mt-0.5">{pkg.productDescription}</p>
                      <p className="text-[var(--vtx-textMuted)] mt-0.5 font-mono">{pkg.lengthCm}×{pkg.widthCm}×{pkg.heightCm} cm | {pkg.grossWeightKg} kg bruto | {pkg.volumetricWeightKg} kg vol.</p>
                    </div>
                    <div className="text-right">
                      {pkg.isScannedAtPickup ? (
                        <span className="inline-flex items-center text-[var(--vtx-semanticOkText)] font-semibold gap-1 bg-[var(--vtx-semanticOkBg)] px-2 py-1 rounded">
                          <CheckCircle className="w-3.5 h-3.5" /> Escaneado
                        </span>
                      ) : (
                        <VortexButton
                          size="xs"
                          variant="primary"
                          onClick={() => handleScanPackage(pkg.id)}
                        >
                          Escanear en Sitio
                        </VortexButton>
                      )}
                    </div>
                  </div>
                ))}
              </div>
            </div>

            <div className="flex justify-end pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowDetailModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
