import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  AutoMatchResult,
  BankReconciliationRecordItem,
  CreateBankStatementItemPayload,
  ManualMatchPayload,
} from '../../types/modular-engine';

interface BankReconciliationMatchingModalsProps {
  tokens: any;
  loading: boolean;
  showAutoMatchResultModal: boolean;
  setShowAutoMatchResultModal: (s: boolean) => void;
  autoMatchResult: AutoMatchResult | null;
  showCreateStatementModal: boolean;
  setShowCreateStatementModal: (s: boolean) => void;
  newStatement: CreateBankStatementItemPayload;
  setNewStatement: React.Dispatch<React.SetStateAction<CreateBankStatementItemPayload>>;
  handleCreateStatement: (e?: React.FormEvent | React.MouseEvent) => Promise<void>;
  showManualMatchModal: boolean;
  setShowManualMatchModal: (s: boolean) => void;
  selectedRecord: BankReconciliationRecordItem | null;
  manualMatchTargetStmtId: number | null;
  manualMatchPayload: ManualMatchPayload;
  setManualMatchPayload: React.Dispatch<React.SetStateAction<ManualMatchPayload>>;
  handleManualMatchSubmit: (e?: React.FormEvent | React.MouseEvent) => Promise<void>;
}

export const BankReconciliationMatchingModals: React.FC<BankReconciliationMatchingModalsProps> = ({
  tokens,
  loading,
  showAutoMatchResultModal,
  setShowAutoMatchResultModal,
  autoMatchResult,
  showCreateStatementModal,
  setShowCreateStatementModal,
  newStatement,
  setNewStatement,
  handleCreateStatement,
  showManualMatchModal,
  setShowManualMatchModal,
  selectedRecord,
  manualMatchTargetStmtId,
  manualMatchPayload,
  setManualMatchPayload,
  handleManualMatchSubmit,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && manualMatchPayload.authorizedBy !== sessionAuthorizer) {
      setManualMatchPayload({ ...manualMatchPayload, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, manualMatchPayload.authorizedBy]);

  return (
    <>
      {/* Modal: Auto-Match Results */}
      {showAutoMatchResultModal && autoMatchResult && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAutoMatchResultModal(false)}
          title="Resultado de Conciliación Algorítmica"
          subtitle={`Política aplicada: ${autoMatchResult.policyApplied}`}
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end">
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setShowAutoMatchResultModal(false)}
              >
                Aceptar
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4 text-xs">
            <div className="grid grid-cols-3 gap-3 text-center">
              <div
                className="p-3 rounded-[6px] border"
                style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
              >
                <div style={{ color: tokens.textSecondary }}>Procesados</div>
                <div className="text-lg font-bold mt-1" style={{ color: tokens.textPrimary }}>
                  {autoMatchResult.totalProcessedCount}
                </div>
              </div>
              <div
                className="p-3 rounded-[6px] border"
                style={{ backgroundColor: tokens.semanticOkBg, borderColor: tokens.semanticOkBorder }}
              >
                <div style={{ color: tokens.semanticOkText }}>Conciliados</div>
                <div className="text-lg font-bold mt-1" style={{ color: tokens.semanticOkText }}>
                  {autoMatchResult.matchedCount}
                </div>
              </div>
              <div
                className="p-3 rounded-[6px] border"
                style={{ backgroundColor: tokens.semanticWarnBg, borderColor: tokens.semanticWarnBorder }}
              >
                <div style={{ color: tokens.semanticWarnText }}>Sin Coincidencia</div>
                <div className="text-lg font-bold mt-1" style={{ color: tokens.semanticWarnText }}>
                  {autoMatchResult.unmatchedCount}
                </div>
              </div>
            </div>

            <div
              className="p-3 rounded-[6px] border text-xs"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
                color: tokens.textPrimary,
              }}
            >
              Monto Total Conciliado: <strong>${autoMatchResult.totalMatchedAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</strong>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal: Create Statement Line */}
      {showCreateStatementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateStatementModal(false)}
          title="Registrar Movimiento de Estado de Cuenta Bancario"
          subtitle={t('Captura de partida oficial emitida por la institución bancaria')}
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowCreateStatementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={handleCreateStatement}
                loading={loading} disabled={loading}
              >
                
                {t('Guardar Partida')}
              </VortexButton>
            </div>
          }
        >
          <form onSubmit={handleCreateStatement} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  
                  {t('Tipo de Movimiento')}
                </label>
                <VortexSelect
                  tokens={tokens}
                  value={newStatement.movementType}
                  onChange={(val) => setNewStatement({ ...newStatement, movementType: val })}
                >
                  <option value="ABONO">ABONO / DEPÓSITO (Ingreso)</option>
                  <option value="CARGO">CARGO / RETIRO (Egreso)</option>
                </VortexSelect>
              </div>
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Monto (MXN)
                </label>
                <VortexInput
                  tokens={tokens}
                  type="number"
                  step="0.01"
                  value={newStatement.amount}
                  onChange={(val) => setNewStatement({ ...newStatement, amount: parseFloat(val) || 0 })}
                  required
                  className="font-mono font-bold"
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  
                  {t('Referencia Bancaria')}
                </label>
                <VortexInput
                  tokens={tokens}
                  type="text"
                  value={newStatement.bankReference}
                  onChange={(val) => setNewStatement({ ...newStatement, bankReference: val })}
                  placeholder="ej. DEP-SPEI-001"
                  required
                  className="font-mono"
                />
              </div>
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Clave de Rastreo SPEI
                </label>
                <VortexInput
                  tokens={tokens}
                  type="text"
                  value={newStatement.speiTrackingKey}
                  onChange={(val) => setNewStatement({ ...newStatement, speiTrackingKey: val })}
                  placeholder="ej. SPEI-BBVA-8821004"
                  className="font-mono"
                />
              </div>
            </div>

            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                Concepto Bancario
              </label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newStatement.concept}
                onChange={(val) => setNewStatement({ ...newStatement, concept: val })}
                placeholder="ej. Transferencia electrónica de cliente por flete"
                required
              />
            </div>
          </form>
        </VortexModal>
      )}

      {/* Modal: Manual Match */}
      {showManualMatchModal && selectedRecord && manualMatchTargetStmtId && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowManualMatchModal(false)}
          title={t('Conciliación Manual de Transacciones')}
          subtitle={`Expediente: ${selectedRecord.folio}`}
          maxWidthClass="max-w-sm"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowManualMatchModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={handleManualMatchSubmit}
                loading={loading} disabled={loading}
              >
                Confirmar Conciliación
              </VortexButton>
            </div>
          }
        >
          <form onSubmit={handleManualMatchSubmit} className="space-y-4 text-xs">
            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                ID de Movimiento en Libros Auxiliares
              </label>
              <VortexInput
                tokens={tokens}
                type="number"
                value={manualMatchPayload.bankMovementId || ''}
                onChange={(val) => setManualMatchPayload({ ...manualMatchPayload, bankMovementId: parseInt(val) || 0 })}
                placeholder={t('ID en BankMovement (ej. 1)')}
                required
                className="font-mono"
              />
            </div>

            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                
                {t('Auditor Responsable')}
              </label>
              <VortexInput
                tokens={tokens}
                type="text"
                readOnly
                disabled
                value={sessionAuthorizer}
                required
              />
            </div>

            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                Justificación Contable de Auditoría
              </label>
              <VortexTextarea
                tokens={tokens}
                value={manualMatchPayload.matchReason}
                onChange={(val) => setManualMatchPayload({ ...manualMatchPayload, matchReason: val })}
                rows={2}
                required
              />
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
