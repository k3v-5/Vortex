import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import { Check, X } from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexCheckbox, useVortexI18n } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { useTireLifecycleAndRetreadState } from './useTireLifecycleAndRetreadState';
import type { useTireLifecycleAndRetreadOperations } from './useTireLifecycleAndRetreadOperations';

interface TireLifecycleInspectionAndScrapModalsProps {
  state: ReturnType<typeof useTireLifecycleAndRetreadState>;
  operations: ReturnType<typeof useTireLifecycleAndRetreadOperations>;
}

export const TireLifecycleInspectionAndScrapModals: React.FC<TireLifecycleInspectionAndScrapModalsProps> = ({
  state,
  operations
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  const {
    showInspectionModal,
    setShowInspectionModal,
    inspectionForm,
    setInspectionForm,
    showDualCheckModal,
    setShowDualCheckModal,
    dualCheckForm,
    setDualCheckForm,
    dualCheckResult,
    showScrapModal,
    setShowScrapModal,
    scrapForm,
    setScrapForm,
    savingAction
  } = state;

  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && scrapForm.authorizedBy !== sessionAuthorizer) {
      setScrapForm({ ...scrapForm, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, scrapForm.authorizedBy]);

  const {
    handleRecordInspection,
    handleCheckDualPairing,
    handleScrapTire
  } = operations;

  return (
    <>
      <VortexModal
        isOpen={showInspectionModal}
        onClose={() => setShowInspectionModal(false)}
        title="Registrar Inspección Técnica y Calibración"
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={handleRecordInspection} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Neumático a Inspeccionar</label>
            <LookupPicker
              lookupKey="pick-llantas-maestro"
              value={inspectionForm.tireId ? String(inspectionForm.tireId) : ''}
              onSelect={(item) => {
                if (item) setInspectionForm({ ...inspectionForm, tireId: Number(item.id) });
              }}
              placeholder={t('Buscar neumático...')}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
            <VortexValidatedInput
              label="Presión (PSI)"
              value={String(inspectionForm.pressurePsi)}
              onChange={(val) => setInspectionForm({ ...inspectionForm, pressurePsi: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Prof. Interna (mm)"
              value={String(inspectionForm.depthInternalMm)}
              onChange={(val) => setInspectionForm({ ...inspectionForm, depthInternalMm: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Prof. Central (mm)"
              value={String(inspectionForm.depthCenterMm)}
              onChange={(val) => setInspectionForm({ ...inspectionForm, depthCenterMm: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Prof. Externa (mm)"
              value={String(inspectionForm.depthExternalMm)}
              onChange={(val) => setInspectionForm({ ...inspectionForm, depthExternalMm: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
          </div>

          <div className="p-3.5 rounded-lg border space-y-3" style={{ borderColor: tokens.borderDefault, backgroundColor: tokens.bgElevated }}>
            <VortexCheckbox
              checked={inspectionForm.hasDamage}
              onChange={(chk) => setInspectionForm({ ...inspectionForm, hasDamage: chk })}
              label="Presenta daño estructural, corte, bola o falla visual"
            />

            {inspectionForm.hasDamage && (
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                  <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Tipo de Daño</label>
                  <LookupPicker
                    lookupKey="pick-danios-llanta"
                    value={inspectionForm.damageTypeId ? String(inspectionForm.damageTypeId) : ''}
                    onSelect={(item) => {
                      if (item) setInspectionForm({ ...inspectionForm, damageTypeId: Number(item.id) });
                    }}
                    placeholder="Seleccionar tipo de daño..."
                  />
                </div>
                <VortexValidatedInput
                  label="Detalle del Daño"
                  value={inspectionForm.damageNotes || ''}
                  onChange={(val) => setInspectionForm({ ...inspectionForm, damageNotes: val })}
                  placeholder={t('Descripción de la afectación...')}
                />
              </div>
            )}
          </div>

          <VortexValidatedInput
            label="Inspector Técnico"
            value={inspectionForm.inspectorName || ''}
            onChange={(val) => setInspectionForm({ ...inspectionForm, inspectorName: val })}
            ruleType="REQUIRED"
          />

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setShowInspectionModal(false)} type="button">
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={savingAction} disabled={savingAction}>
              {savingAction ? 'Guardando...' : 'Guardar Inspección'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showDualCheckModal}
        onClose={() => setShowDualCheckModal(false)}
        title="Verificación Reglamentaria de Pareo Dual"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleCheckDualPairing} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Primer Neumático</label>
            <LookupPicker
              lookupKey="pick-llantas-maestro"
              value={dualCheckForm.tire1Id ? String(dualCheckForm.tire1Id) : ''}
              onSelect={(item) => {
                if (item) setDualCheckForm({ ...dualCheckForm, tire1Id: Number(item.id) });
              }}
              placeholder="Seleccionar neumático 1..."
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Segundo Neumático Gemelo</label>
            <LookupPicker
              lookupKey="pick-llantas-maestro"
              value={dualCheckForm.tire2Id ? String(dualCheckForm.tire2Id) : ''}
              onSelect={(item) => {
                if (item) setDualCheckForm({ ...dualCheckForm, tire2Id: Number(item.id) });
              }}
              placeholder="Seleccionar neumático 2..."
            />
          </div>

          {dualCheckResult && (
            <div
              className={`p-4 rounded-lg border text-sm ${
                dualCheckResult.isValid
                  ? 'border-[var(--vtx-semanticOkBorder)] bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                  : 'border-[var(--vtx-semanticCritBorder)] bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
              }`}
            >
              <div className="flex items-center gap-2 font-bold mb-2">
                {dualCheckResult.isValid ? <Check className="w-5 h-5" /> : <X className="w-5 h-5" />}
                <span>{dualCheckResult.isValid ? 'PAREO DUAL COMPATIBLE' : 'PAREO DUAL NO PERMITIDO'}</span>
              </div>
              <p className="text-xs mb-2">{dualCheckResult.message}</p>
              <div className="grid grid-cols-2 gap-2 text-xs opacity-90 pt-2 border-t border-current/20">
                <div>Profundidad Llanta 1: <strong>{dualCheckResult.tire1DepthMm} mm</strong></div>
                <div>Profundidad Llanta 2: <strong>{dualCheckResult.tire2DepthMm} mm</strong></div>
                <div>Variación Real: <strong>{dualCheckResult.varianceMm} mm</strong></div>
                <div>Tolerancia Máx: <strong>{dualCheckResult.maxAllowedVarianceMm} mm</strong></div>
              </div>
            </div>
          )}

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setShowDualCheckModal(false)} type="button">
              
              {t('Cerrar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={savingAction} disabled={savingAction}>
              {savingAction ? 'Verificando...' : 'Evaluar Tolerancia'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showScrapModal}
        onClose={() => setShowScrapModal(false)}
        title={t('Dar de Baja Definitiva a Desecho')}
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleScrapTire} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Neumático a Desechar</label>
            <LookupPicker
              lookupKey="pick-llantas-maestro"
              value={scrapForm.tireId ? String(scrapForm.tireId) : ''}
              onSelect={(item) => {
                if (item) setScrapForm({ ...scrapForm, tireId: Number(item.id) });
              }}
              placeholder={t('Buscar llanta...')}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Motivo de Baja"
              value={scrapForm.disposalReason}
              onChange={(val) => setScrapForm({ ...scrapForm, disposalReason: val })}
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Autorizado Por')}
              readOnly
              disabled
              value={sessionAuthorizer}
              onChange={() => {}}
              ruleType="REQUIRED"
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Valor de Chatarra Recuperado ($)"
              value={String(scrapForm.scrapValueRecovered)}
              onChange={(val) => setScrapForm({ ...scrapForm, scrapValueRecovered: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Folio Manifiesto Ambiental"
              value={scrapForm.environmentalCertificateFolio || ''}
              onChange={(val) => setScrapForm({ ...scrapForm, environmentalCertificateFolio: val })}
              placeholder="Ej. SEMARNAT-2026-X"
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setShowScrapModal(false)} type="button">
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="danger" type="submit" loading={savingAction} disabled={savingAction}>
              {savingAction ? 'Procesando...' : 'Confirmar Baja a Desecho'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
