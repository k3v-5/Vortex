import React from 'react';
import { RotateCw, CheckCircle, Trash2 } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { useYardTireState } from './useYardTireState';

type YardTireState = ReturnType<typeof useYardTireState>;

interface YardTireRetreadModalsProps {
  state: YardTireState;
  handleCreateRetreadShipment: (e: React.FormEvent) => Promise<void>;
  handleReceiveRetreadOrder: (e: React.FormEvent) => Promise<void>;
  handleRecordScrap: (e: React.FormEvent) => Promise<void>;
}

export const YardTireRetreadModals: React.FC<YardTireRetreadModalsProps> = ({
  state,
  handleCreateRetreadShipment,
  handleReceiveRetreadOrder,
  handleRecordScrap,
}) => {
  const { t: vt } = useVortexI18n();
  const {
    showRetreadShipModal,
    setShowRetreadShipModal,
    shipForm,
    setShipForm,
    tires,
    showRetreadRecModal,
    setShowRetreadRecModal,
    selectedRetreadOrder,
    recForm,
    setRecForm,
    showScrapModal,
    setShowScrapModal,
    scrapForm,
    setScrapForm,
    ids,
  } = state;

  return (
    <>
      {showRetreadShipModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRetreadShipModal(false)}
          title={
            <>
              <RotateCw className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              
              {vt('Enviar Casco a Planta de Renovado')}
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateRetreadShipment} className="space-y-3">
            <VortexSelect
              id={ids.modalShipTireId}
              label="Seleccionar Casco"
              required
              value={String(shipForm.tireInventoryId)}
              onChange={(val) => setShipForm({ ...shipForm, tireInventoryId: Number(val) })}
              options={[
                { value: '0', label: 'Seleccione casco...' },
                ...tires
                  .filter((t) => t.status === 'EN_PATIO_STOCK' || t.tireCondition === 'CASCO_USADO')
                  .map((t) => ({
                    value: String(t.id),
                    label: `${t.tireCode} - ${t.brand} ${t.model} (${t.retreadCycleCount} renovados previos)`,
                  })),
              ]}
            />

            <VortexInput
              id={ids.modalShipPlantId}
              label="Planta Renovadora"
              value={shipForm.retreadPlantName}
              onChange={(val) => setShipForm({ ...shipForm, retreadPlantName: val })}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalShipGuideId}
                label="No. Guía / Folio Envío"
                required
                value={shipForm.shipmentGuideNumber}
                onChange={(val) => setShipForm({ ...shipForm, shipmentGuideNumber: val })}
              />
              <VortexSelect
                id={ids.modalShipCycleId}
                label="Ciclo Recubrimiento"
                value={shipForm.retreadCycleIndex}
                onChange={(val) => setShipForm({ ...shipForm, retreadCycleIndex: val })}
                options={[
                  { value: 'R1', label: 'R1 (Primer Renovado)' },
                  { value: 'R2', label: 'R2 (Segundo Renovado)' },
                  { value: 'R3', label: 'R3 (Tercer Renovado)' },
                ]}
              />
            </div>

            <VortexInput
              id={ids.modalShipPatternId}
              label="Dibujo / Banda Autorizada"
              required
              value={shipForm.approvedRetreadTreadPattern}
              onChange={(val) => setShipForm({ ...shipForm, approvedRetreadTreadPattern: val })}
            />

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowRetreadShipModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Despachar Casco
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showRetreadRecModal && selectedRetreadOrder && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRetreadRecModal(false)}
          title={
            <>
              <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              Recepción de Neumático Renovado: {selectedRetreadOrder.tireCode}
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleReceiveRetreadOrder} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalRecTreadId}
                label="Milimetraje Nuevo (mm)"
                type="number"
                step="0.1"
                required
                value={recForm.postRetreadTreadDepthMm}
                onChange={(val) => setRecForm({ ...recForm, postRetreadTreadDepthMm: Number(val) })}
              />
              <VortexInput
                id={ids.modalRecCostId}
                label="Costo Renovado ($)"
                type="number"
                required
                value={recForm.retreadCost}
                onChange={(val) => setRecForm({ ...recForm, retreadCost: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalRecWarrantyId}
                label="Garantía (Meses)"
                type="number"
                required
                value={recForm.warrantyPeriodMonths}
                onChange={(val) => setRecForm({ ...recForm, warrantyPeriodMonths: Number(val) })}
              />
              <VortexSelect
                id={ids.modalRecDecisionId}
                label="Dictamen Calidad"
                value={recForm.isApproved ? 'APROBADO' : 'RECHAZADO'}
                onChange={(val) => setRecForm({ ...recForm, isApproved: val === 'APROBADO' })}
                options={[
                  { value: 'APROBADO', label: 'APROBADO (Aceptar en Stock)' },
                  { value: 'RECHAZADO', label: 'RECHAZADO (Mandar a Scrap)' },
                ]}
              />
            </div>

            <VortexInput
              id={ids.modalRecInspectorId}
              label="Inspector Receptor"
              required
              value={recForm.receptionQualityInspector}
              onChange={(val) => setRecForm({ ...recForm, receptionQualityInspector: val })}
            />

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowRetreadRecModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Procesar Recepción
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showScrapModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowScrapModal(false)}
          title={
            <>
              <Trash2 className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              Dictamen Técnico de Scrap & Baja Ecológica
            </>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRecordScrap} className="space-y-3">
            <VortexSelect
              id={ids.modalScrapTireId}
              label="Seleccionar Neumático"
              required
              value={String(scrapForm.tireInventoryId)}
              onChange={(val) => setScrapForm({ ...scrapForm, tireInventoryId: Number(val) })}
              options={[
                { value: '0', label: 'Seleccione llanta...' },
                ...tires
                  .filter((t) => t.status !== 'BAJA_DESECHO')
                  .map((t) => ({
                    value: String(t.id),
                    label: `${t.tireCode} - ${t.brand} ${t.model} (${t.treadDepthMm} mm)`,
                  })),
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                id={ids.modalScrapDamageId}
                label="Clasificación Daño"
                value={scrapForm.damageClassification}
                onChange={(val) => setScrapForm({ ...scrapForm, damageClassification: val })}
                options={[
                  { value: 'ROTURA_CEJA_TALON', label: 'ROTURA_CEJA_TALON' },
                  { value: 'IMPACTO_CORTE_CINTURON_ACERO', label: 'IMPACTO_CORTE_CINTURON_ACERO' },
                  { value: 'SEPARACION_BANDA_RODADO', label: 'SEPARACION_BANDA_RODADO' },
                  { value: 'DEFORMACION_RADIAL_HERNIA', label: 'DEFORMACION_RADIAL_HERNIA' },
                  { value: 'FIN_VIDA_R3', label: 'FIN_VIDA_R3 (Vida Útil Concluida)' },
                ]}
              />
              <VortexInput
                id={ids.modalScrapTreadId}
                label="Milimetraje Final (mm)"
                type="number"
                step="0.1"
                required
                value={scrapForm.finalTreadDepthMm}
                onChange={(val) => setScrapForm({ ...scrapForm, finalTreadDepthMm: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalScrapCertId}
                label="Certificado SEMARNAT"
                required
                value={scrapForm.ecologicalDisposalCertificateNumber}
                onChange={(val) => setScrapForm({ ...scrapForm, ecologicalDisposalCertificateNumber: val })}
              />
              <VortexInput
                id={ids.modalScrapAmountId}
                label="Recuperación Scrap ($)"
                type="number"
                required
                value={scrapForm.salvageRecoveryAmount}
                onChange={(val) => setScrapForm({ ...scrapForm, salvageRecoveryAmount: Number(val) })}
              />
            </div>

            <VortexInput
              id={ids.modalScrapFacilityId}
              label="Recicladora Autorizada"
              required
              value={scrapForm.scrapRecyclingFacilityName}
              onChange={(val) => setScrapForm({ ...scrapForm, scrapRecyclingFacilityName: val })}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={ids.modalScrapTechId}
                label="Técnico Dictaminador"
                required
                value={scrapForm.certifiedTechnicianName}
                onChange={(val) => setScrapForm({ ...scrapForm, certifiedTechnicianName: val })}
              />
              <VortexInput
                id={ids.modalScrapMgrId}
                label="Gerente Autorizador"
                required
                value={scrapForm.authorizingManagerName}
                onChange={(val) => setScrapForm({ ...scrapForm, authorizingManagerName: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowScrapModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="danger"
                type="submit"
              >
                Emitir Dictamen
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
