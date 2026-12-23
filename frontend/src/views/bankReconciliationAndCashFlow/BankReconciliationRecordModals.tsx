import React from 'react';
import { Lock } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  BankReconciliationRecordItem,
  CreateBankReconciliationRecordPayload,
  CloseReconciliationPayload,
} from '../../types/modular-engine';

interface BankReconciliationRecordModalsProps {
  tokens: any;
  loading: boolean;
  showCreateRecordModal: boolean;
  setShowCreateRecordModal: (s: boolean) => void;
  newRecord: CreateBankReconciliationRecordPayload;
  setNewRecord: React.Dispatch<React.SetStateAction<CreateBankReconciliationRecordPayload>>;
  handleCreateRecord: (e?: React.FormEvent | React.MouseEvent) => Promise<void>;
  showDetailRecordModal: boolean;
  setShowDetailRecordModal: (s: boolean) => void;
  selectedRecord: BankReconciliationRecordItem | null;
  showCloseRecordModal: boolean;
  setShowCloseRecordModal: (s: boolean) => void;
  closePayload: CloseReconciliationPayload;
  setClosePayload: React.Dispatch<React.SetStateAction<CloseReconciliationPayload>>;
  handleCloseRecord: () => Promise<void>;
}

export const BankReconciliationRecordModals: React.FC<BankReconciliationRecordModalsProps> = ({
  tokens,
  loading,
  showCreateRecordModal,
  setShowCreateRecordModal,
  newRecord,
  setNewRecord,
  handleCreateRecord,
  showDetailRecordModal,
  setShowDetailRecordModal,
  selectedRecord,
  showCloseRecordModal,
  setShowCloseRecordModal,
  closePayload,
  setClosePayload,
  handleCloseRecord,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Modal: Create Monthly Record */}
      {showCreateRecordModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateRecordModal(false)}
          title={t('Abrir Expediente Mensual de Conciliación Bancaria')}
          subtitle={t('Definición de saldos iniciales y periodo contable de auditoría')}
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowCreateRecordModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={handleCreateRecord}
                loading={loading} disabled={loading}
              >
                Abrir Expediente
              </VortexButton>
            </div>
          }
        >
          <form onSubmit={handleCreateRecord} className="space-y-4 text-xs">
            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                Alias de la Cuenta Bancaria
              </label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newRecord.bankAccountAlias}
                onChange={(val) => setNewRecord({ ...newRecord, bankAccountAlias: val })}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  
                  {t('Año Fiscal')}
                </label>
                <VortexInput
                  tokens={tokens}
                  type="number"
                  value={newRecord.periodYear}
                  onChange={(val) => setNewRecord({ ...newRecord, periodYear: parseInt(val) || 2026 })}
                  required
                />
              </div>
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Mes (1-12)
                </label>
                <VortexInput
                  tokens={tokens}
                  type="number"
                  min="1"
                  max="12"
                  value={newRecord.periodMonth}
                  onChange={(val) => setNewRecord({ ...newRecord, periodMonth: parseInt(val) || 1 })}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Saldo Final en Extracto Bancario
                </label>
                <VortexInput
                  tokens={tokens}
                  type="number"
                  step="0.01"
                  value={newRecord.finalStatementBalance}
                  onChange={(val) => setNewRecord({ ...newRecord, finalStatementBalance: parseFloat(val) || 0 })}
                  required
                />
              </div>
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Saldo Final en Libros Auxiliares
                </label>
                <VortexInput
                  tokens={tokens}
                  type="number"
                  step="0.01"
                  value={newRecord.finalBookBalance}
                  onChange={(val) => setNewRecord({ ...newRecord, finalBookBalance: parseFloat(val) || 0 })}
                  required
                />
              </div>
            </div>

            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                Notas de Auditoría Contable
              </label>
              <VortexTextarea
                tokens={tokens}
                value={newRecord.auditNotes}
                onChange={(val) => setNewRecord({ ...newRecord, auditNotes: val })}
                rows={2}
              />
            </div>
          </form>
        </VortexModal>
      )}

      {/* Modal: Record Details */}
      {showDetailRecordModal && selectedRecord && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDetailRecordModal(false)}
          title={`Expediente de Conciliación: ${selectedRecord.folio}`}
          subtitle={`${selectedRecord.bankAccountAlias} (${selectedRecord.periodYear}-${String(selectedRecord.periodMonth).padStart(2, '0')})`}
          maxWidthClass="max-w-lg"
          footer={
            <div className="flex justify-end">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowDetailRecordModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4 text-xs">
            <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
              <div className="p-3 rounded-[6px] border" style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}>
                <div style={{ color: tokens.textSecondary }}>Extracto Bancario</div>
                <div className="text-sm font-bold font-mono mt-1" style={{ color: tokens.textPrimary }}>
                  ${selectedRecord.finalStatementBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-3 rounded-[6px] border" style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}>
                <div style={{ color: tokens.textSecondary }}>Libros Auxiliares</div>
                <div className="text-sm font-bold font-mono mt-1" style={{ color: tokens.textPrimary }}>
                  ${selectedRecord.finalBookBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-3 rounded-[6px] border" style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}>
                <div style={{ color: tokens.textSecondary }}>{t('Diferencia')}</div>
                <div
                  className="text-sm font-bold font-mono mt-1"
                  style={{
                    color: selectedRecord.differenceAmount === 0 ? tokens.semanticOkText : tokens.semanticCritText,
                  }}
                >
                  ${selectedRecord.differenceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-3 rounded-[6px] border" style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}>
                <div style={{ color: tokens.textSecondary }}>{t('Estado')}</div>
                <div className="text-xs font-bold mt-1" style={{ color: tokens.accentPrimary }}>
                  {selectedRecord.status}
                </div>
              </div>
            </div>

            <div>
              <h4 className="text-xs font-semibold uppercase tracking-wider mb-2" style={{ color: tokens.textSecondary }}>
                Partidas Conciliadas ({selectedRecord.matches.length})
              </h4>
              {selectedRecord.matches.length === 0 ? (
                <div
                  className="p-4 rounded-[6px] border text-center text-xs"
                  style={{
                    backgroundColor: tokens.bgElevated,
                    borderColor: tokens.borderDefault,
                    color: tokens.textSecondary,
                  }}
                >
                  No existen partidas conciliadas en este expediente todavía.
                </div>
              ) : (
                <VortexDataTable
                  tokens={tokens}
                  data={selectedRecord.matches}
                  rowKey="id"
                  columns={[
                    {
                      key: 'statementAmount',
                      header: 'Monto Extracto',
                      render: (m: any) => (
                        <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
                          ${m.statementAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                        </span>
                      ),
                    },
                    {
                      key: 'bookAmount',
                      header: 'Monto Libros',
                      render: (m: any) => (
                        <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
                          ${m.bookAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                        </span>
                      ),
                    },
                    {
                      key: 'varianceAmount',
                      header: 'Variación',
                      render: (m: any) => (
                        <span className="font-mono font-bold" style={{ color: tokens.semanticOkText }}>
                          ${m.varianceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                        </span>
                      ),
                    },
                    {
                      key: 'matchType',
                      header: 'Tipo de Cruce',
                      render: (m: any) => <span style={{ color: tokens.textSecondary }}>{m.matchType}</span>,
                    },
                    {
                      key: 'authorizedBy',
                      header: 'Autorizado Por',
                      render: (m: any) => <span style={{ color: tokens.textSecondary }}>{m.authorizedBy}</span>,
                    },
                  ]}
                />
              )}
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal: Close Record */}
      {showCloseRecordModal && selectedRecord && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCloseRecordModal(false)}
          title={t('Cierre Formal de Periodo de Auditoría')}
          subtitle={`Expediente: ${selectedRecord.folio}`}
          maxWidthClass="max-w-sm"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowCloseRecordModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Lock}
                onClick={handleCloseRecord}
                loading={loading} disabled={loading}
              >
                Confirmar y Certificar
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4 text-xs">
            <div
              className="p-3 border rounded-[6px]"
              style={{
                backgroundColor: tokens.semanticWarnBg,
                borderColor: tokens.semanticWarnBorder,
                color: tokens.semanticWarnText,
              }}
            >
              Diferencia no conciliada actual: <strong>${selectedRecord.differenceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</strong>.
            </div>

            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                Auditor Líder Certificador
              </label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={closePayload.closedBy}
                onChange={(val) => setClosePayload({ ...closePayload, closedBy: val })}
                required
              />
            </div>

            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                Dictamen y Notas de Auditoría
              </label>
              <VortexTextarea
                tokens={tokens}
                value={closePayload.auditNotes}
                onChange={(val) => setClosePayload({ ...closePayload, auditNotes: val })}
                rows={3}
                required
              />
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
