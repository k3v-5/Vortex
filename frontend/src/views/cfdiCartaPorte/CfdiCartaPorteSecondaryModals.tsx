import React from 'react';
import type { VortexThemeTokens } from '../../components/vortex';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  useVortexI18n,
} from '../../components/vortex';
import type {
  TransitDamageCatalogCodeDto,
  CreateInstructionLetterRequest,
  CreateTransitDamageRecordRequest,
} from '../../types/modular-engine';

interface SecondaryModalsProps {
  tokens: VortexThemeTokens;
  isNewInstructionModalOpen: boolean;
  setIsNewInstructionModalOpen: (open: boolean) => void;
  newInstructionForm: CreateInstructionLetterRequest;
  setNewInstructionForm: React.Dispatch<React.SetStateAction<CreateInstructionLetterRequest>>;
  handleCreateInstruction: () => Promise<void>;
  isNewDamageModalOpen: boolean;
  setIsNewDamageModalOpen: (open: boolean) => void;
  newDamageForm: CreateTransitDamageRecordRequest;
  setNewDamageForm: React.Dispatch<React.SetStateAction<CreateTransitDamageRecordRequest>>;
  damageCodes: TransitDamageCatalogCodeDto[];
  handleCreateDamage: () => Promise<void>;
  actionLoading: boolean;
}

export const CfdiCartaPorteSecondaryModals: React.FC<SecondaryModalsProps> = ({
  tokens,
  isNewInstructionModalOpen,
  setIsNewInstructionModalOpen,
  newInstructionForm,
  setNewInstructionForm,
  handleCreateInstruction,
  isNewDamageModalOpen,
  setIsNewDamageModalOpen,
  newDamageForm,
  setNewDamageForm,
  damageCodes,
  handleCreateDamage,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isNewInstructionModalOpen}
        onClose={() => setIsNewInstructionModalOpen(false)}
        title="Nueva Carta de Instrucciones de Carga y Ruta"
        tokens={tokens}
      >
        <div className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block mb-1 font-semibold">Folio Instrucción</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newInstructionForm.instructionFolio}
                onChange={(val) => setNewInstructionForm({ ...newInstructionForm, instructionFolio: val })}
                placeholder="ej. CI-2026-0082"
              />
            </div>
            <div>
              <label className="block mb-1 font-semibold">Cliente Solicitante</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newInstructionForm.clientName}
                onChange={(val) => setNewInstructionForm({ ...newInstructionForm, clientName: val })}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block mb-1 font-semibold">Tipo de Mercancía</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newInstructionForm.commodityType}
                onChange={(val) => setNewInstructionForm({ ...newInstructionForm, commodityType: val })}
              />
            </div>
            <div>
              <label className="block mb-1 font-semibold">Corredor Autorizado</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newInstructionForm.authorizedRouteCorridor}
                onChange={(val) => setNewInstructionForm({ ...newInstructionForm, authorizedRouteCorridor: val })}
              />
            </div>
          </div>

          <div>
            <label className="block mb-1 font-semibold">Instrucciones Especiales de Manejo</label>
            <VortexTextarea
              tokens={tokens}
              rows={3}
              value={newInstructionForm.handlingInstructions}
              onChange={(val) => setNewInstructionForm({ ...newInstructionForm, handlingInstructions: val })}
            />
          </div>

          <div>
            <VortexCheckbox
              tokens={tokens}
              id="chkArmed"
              checked={newInstructionForm.requiresArmedEscort}
              onChange={(chk) => setNewInstructionForm({ ...newInstructionForm, requiresArmedEscort: chk })}
              label="Requiere Custodia y Acompañamiento Armado en Ruta"
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton tokens={tokens} variant="ghost" size="sm" onClick={() => setIsNewInstructionModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              tokens={tokens}
              variant="primary"
              size="sm"
              onClick={handleCreateInstruction}
              loading={actionLoading} disabled={actionLoading}
            >
              Guardar Instrucción
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isNewDamageModalOpen}
        onClose={() => setIsNewDamageModalOpen(false)}
        title="Registro de Avería o Siniestro en Tránsito"
        tokens={tokens}
      >
        <div className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block mb-1 font-semibold">Folio Siniestro</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newDamageForm.damageFolio}
                onChange={(val) => setNewDamageForm({ ...newDamageForm, damageFolio: val })}
                placeholder="ej. SIN-2026-0091"
              />
            </div>
            <div>
              <label className="block mb-1 font-semibold">Unidad / Eco</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newDamageForm.economicNumber}
                onChange={(val) => setNewDamageForm({ ...newDamageForm, economicNumber: val })}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block mb-1 font-semibold">Código Daño Estándar (AIAG/VW)</label>
              <VortexSelect
                tokens={tokens}
                value={newDamageForm.damageCodeVw}
                onChange={(val) => setNewDamageForm({ ...newDamageForm, damageCodeVw: val })}
              >
                {damageCodes.map((c) => (
                  <option key={c.damageCode} value={c.damageCode}>
                    {c.damageCode} — {c.damageAreaName} ({c.damageTypeName})
                  </option>
                ))}
              </VortexSelect>
            </div>
            <div>
              <label className="block mb-1 font-semibold">{t('Severidad')}</label>
              <VortexSelect
                tokens={tokens}
                value={newDamageForm.severityLevel}
                onChange={(val) => setNewDamageForm({ ...newDamageForm, severityLevel: val })}
              >
                <option value="Leve">Leve</option>
                <option value="Menor">Menor</option>
                <option value="Grave">Grave</option>
                <option value="Pérdida Total">Pérdida Total</option>
              </VortexSelect>
            </div>
          </div>

          <div>
            <label className="block mb-1 font-semibold">Descripción del Daño</label>
            <VortexTextarea
              tokens={tokens}
              rows={2}
              value={newDamageForm.damageDescription}
              onChange={(val) => setNewDamageForm({ ...newDamageForm, damageDescription: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block mb-1 font-semibold">{t('Costo Estimado ($)')}</label>
              <VortexInput
                tokens={tokens}
                type="number"
                value={newDamageForm.estimatedRepairCost}
                onChange={(val) => setNewDamageForm({ ...newDamageForm, estimatedRepairCost: Number(val) || 0 })}
              />
            </div>
            <div>
              <label className="block mb-1 font-semibold">No. Reclamo Aseguradora</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newDamageForm.insuranceClaimNumber || ''}
                onChange={(val) => setNewDamageForm({ ...newDamageForm, insuranceClaimNumber: val })}
                placeholder="ej. QUAL-2026-88"
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton tokens={tokens} variant="ghost" size="sm" onClick={() => setIsNewDamageModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              tokens={tokens}
              variant="primary"
              size="sm"
              onClick={handleCreateDamage}
              loading={actionLoading} disabled={actionLoading}
            >
              Registrar Daño
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
