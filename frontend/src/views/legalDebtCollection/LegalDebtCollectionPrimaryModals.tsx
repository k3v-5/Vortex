import React from 'react';
import {
  CommercialLitigationCase,
  PrecautionaryEmbargoAsset,
  CreateLitigationCasePayload,
  RegisterPrecautionaryEmbargoPayload,
  ReleasePrecautionaryEmbargoPayload,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';

interface LegalDebtCollectionPrimaryModalsProps {
  showCaseModal: boolean;
  setShowCaseModal: (open: boolean) => void;
  newCaseForm: CreateLitigationCasePayload;
  setNewCaseForm: React.Dispatch<React.SetStateAction<CreateLitigationCasePayload>>;
  handleCreateCase: (e: React.FormEvent) => Promise<void>;

  showEmbargoModal: boolean;
  setShowEmbargoModal: (open: boolean) => void;
  selectedCaseForAction: CommercialLitigationCase | null;
  newEmbargoForm: RegisterPrecautionaryEmbargoPayload;
  setNewEmbargoForm: React.Dispatch<React.SetStateAction<RegisterPrecautionaryEmbargoPayload>>;
  handleRegisterEmbargo: (e: React.FormEvent) => Promise<void>;

  showReleaseEmbargoModal: boolean;
  setShowReleaseEmbargoModal: (open: boolean) => void;
  selectedEmbargoForAction: PrecautionaryEmbargoAsset | null;
  releaseEmbargoForm: ReleasePrecautionaryEmbargoPayload;
  setReleaseEmbargoForm: React.Dispatch<React.SetStateAction<ReleasePrecautionaryEmbargoPayload>>;
  handleReleaseEmbargo: (e: React.FormEvent) => Promise<void>;
}

export const LegalDebtCollectionPrimaryModals: React.FC<LegalDebtCollectionPrimaryModalsProps> = ({
  showCaseModal,
  setShowCaseModal,
  newCaseForm,
  setNewCaseForm,
  handleCreateCase,
  showEmbargoModal,
  setShowEmbargoModal,
  selectedCaseForAction,
  newEmbargoForm,
  setNewEmbargoForm,
  handleRegisterEmbargo,
  showReleaseEmbargoModal,
  setShowReleaseEmbargoModal,
  selectedEmbargoForAction,
  releaseEmbargoForm,
  setReleaseEmbargoForm,
  handleReleaseEmbargo,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCaseModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCaseModal(false)}
          title={<><span>⚖️</span> Radicar Nueva Demanda Ejecutiva Mercantil</>}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateCase} className="space-y-4">
            <div className="grid grid-cols-2 gap-3 text-xs">
              <VortexInput
                label={t('Razón Social del Cliente')}
                required
                value={newCaseForm.customerName}
                onChange={(val) => setNewCaseForm({ ...newCaseForm, customerName: val })}
              />

              <VortexInput
                label="RFC del Deudor"
                required
                value={newCaseForm.customerRfc}
                onChange={(val) => setNewCaseForm({ ...newCaseForm, customerRfc: val })}
              />

              <VortexInput
                label="Juzgado de Radicación"
                required
                value={newCaseForm.courtJurisdiction}
                onChange={(val) => setNewCaseForm({ ...newCaseForm, courtJurisdiction: val })}
              />

              <VortexInput
                label="Número de Expediente Judicial"
                required
                value={newCaseForm.docketNumber}
                onChange={(val) => setNewCaseForm({ ...newCaseForm, docketNumber: val })}
              />

              <VortexInput
                label="Capital Reclamado (MXN)"
                type="number"
                step="0.01"
                required
                value={newCaseForm.totalDebtClaimedMxn}
                onChange={(val) => setNewCaseForm({ ...newCaseForm, totalDebtClaimedMxn: Number(val) })}
              />

              <VortexInput
                label="Tasa Interés Moratorio Mensual (%)"
                type="number"
                step="0.1"
                required
                value={newCaseForm.interestRateMoratoriaMonthlyPercentage}
                onChange={(val) => setNewCaseForm({ ...newCaseForm, interestRateMoratoriaMonthlyPercentage: Number(val) })}
              />

              <div className="col-span-2">
                <VortexInput
                  label="Despacho Jurídico / Abogado Postulante"
                  required
                  value={newCaseForm.lawFirmOrAttorneyName}
                  onChange={(val) => setNewCaseForm({ ...newCaseForm, lawFirmOrAttorneyName: val })}
                />
              </div>

              <div className="col-span-2">
                <VortexTextarea
                  label="Estrategia Jurídica / Títulos Fundatorios"
                  rows={2}
                  value={newCaseForm.legalStrategyNotes}
                  onChange={(val) => setNewCaseForm({ ...newCaseForm, legalStrategyNotes: val })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowCaseModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Radicar Demanda
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showEmbargoModal && selectedCaseForAction && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowEmbargoModal(false)}
          title={<><span>🔒</span> Trabar Embargo Precautorio — {selectedCaseForAction.caseFolio}</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRegisterEmbargo} className="space-y-4">
            <div className="space-y-3 text-xs">
              <VortexSelect
                label="Tipo de Bien a Asegurar"
                value={newEmbargoForm.assetType}
                onChange={(val) => setNewEmbargoForm({ ...newEmbargoForm, assetType: val })}
                options={[
                  { value: 'BANK_ACCOUNT', label: 'Cuentas Bancarias / Fondos Líquidos' },
                  { value: 'VEHICLE', label: 'Vehículos / Unidades de Flota' },
                  { value: 'REAL_ESTATE', label: 'Bienes Inmuebles / Predios' },
                  { value: 'COMMERCIAL_CREDITS', label: 'Cuentas por Cobrar de Terceros' },
                ]}
              />

              <VortexInput
                label="Descripción Detallada del Bien Asegurado"
                required
                value={newEmbargoForm.assetDescription}
                onChange={(val) => setNewEmbargoForm({ ...newEmbargoForm, assetDescription: val })}
              />

              <div className="grid grid-cols-2 gap-3">
                <VortexInput
                  label="Valor Avalúo Estimado (MXN)"
                  type="number"
                  step="0.01"
                  required
                  value={newEmbargoForm.estimatedAssetValueMxn}
                  onChange={(val) => setNewEmbargoForm({ ...newEmbargoForm, estimatedAssetValueMxn: Number(val) })}
                />

                <VortexInput
                  label="Oficio Judicial de Aseguramiento"
                  required
                  value={newEmbargoForm.courtOrderFolio}
                  onChange={(val) => setNewEmbargoForm({ ...newEmbargoForm, courtOrderFolio: val })}
                />
              </div>

              <div className="grid grid-cols-2 gap-3">
                <VortexInput
                  label="Actuario Judicial"
                  required
                  value={newEmbargoForm.officialActuatorName}
                  onChange={(val) => setNewEmbargoForm({ ...newEmbargoForm, officialActuatorName: val })}
                />

                <VortexInput
                  label="Depositario Judicial Designado"
                  required
                  value={newEmbargoForm.depositaryTrusteeName}
                  onChange={(val) => setNewEmbargoForm({ ...newEmbargoForm, depositaryTrusteeName: val })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowEmbargoModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="cryo"
              >
                Registrar Embargo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReleaseEmbargoModal && selectedEmbargoForAction && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowReleaseEmbargoModal(false)}
          title={<><span>🔓</span> Levantar Embargo — {selectedEmbargoForAction.embargoFolio}</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleReleaseEmbargo} className="space-y-4">
            <div className="space-y-3 text-xs">
              <VortexInput
                label="Oficio Judicial de Levantamiento"
                required
                value={releaseEmbargoForm.releaseCourtOrderFolio}
                onChange={(val) => setReleaseEmbargoForm({ ...releaseEmbargoForm, releaseCourtOrderFolio: val })}
              />

              <VortexTextarea
                label="Justificación del Levantamiento"
                rows={3}
                required
                value={releaseEmbargoForm.justificationReason}
                onChange={(val) => setReleaseEmbargoForm({ ...releaseEmbargoForm, justificationReason: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowReleaseEmbargoModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="success"
              >
                Confirmar Levantamiento
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
