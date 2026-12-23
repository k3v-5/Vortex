import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import {
  PayrollEmployeeSeveranceDto,
  SeveranceEmployerObligationItemDto,
  CreateSeveranceDisbursementRequest,
} from '../../types/modular-engine';
import { AuthFormState, disbursementTypeOptions } from './types';
import { getConceptItemColumns, getObligationColumns } from './severanceReportsColumns';
import { ShieldCheck, DollarSign, FileCheck } from 'lucide-react';

interface AuthorizeSettlementModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedSettlement: PayrollEmployeeSeveranceDto | null;
  authForm: AuthFormState;
  setAuthForm: React.Dispatch<React.SetStateAction<AuthFormState>>;
  onSubmit: (e: React.FormEvent) => void;
  tokens: any;
}

export const AuthorizeSettlementModal: React.FC<AuthorizeSettlementModalProps> = ({
  isOpen,
  onClose,
  selectedSettlement,
  authForm,
  setAuthForm,
  onSubmit,
  tokens,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && authForm.authorizedBy !== sessionAuthorizer) {
      setAuthForm((prev) => ({ ...prev, authorizedBy: sessionAuthorizer }));
    }
  }, [isOpen, sessionAuthorizer, authForm.authorizedBy, setAuthForm]);

  if (!isOpen || !selectedSettlement) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Autorización Formal de Finiquito</>}
      maxWidthClass="max-w-lg"
    >
      <div className="p-3 rounded-xl border text-sm space-y-1" style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}>
        <div><span className="font-semibold">{t('Folio:')}</span> {selectedSettlement.folio}</div>
        <div><span className="font-semibold">Trabajador:</span> {selectedSettlement.employeeFullName}</div>
        <div><span className="font-semibold">Monto Neto a Pagar:</span> <span className="font-bold text-[var(--vtx-semanticOkText)]">${selectedSettlement.totalNetPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span></div>
      </div>

      <form onSubmit={onSubmit} className="space-y-4 text-sm mt-3">
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Autorizado Por')}</label>
          <VortexInput
            required
            readOnly
            disabled
            value={sessionAuthorizer}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Token Criptográfico Autorización (Auditoría)</label>
          <VortexInput
            required
            value={authForm.hmacToken}
            onChange={(val) => setAuthForm({ ...authForm, hmacToken: String(val) })}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Folio Convenio Ratificado CFCRL</label>
          <VortexInput
            placeholder="Requerido en liquidaciones mayores de régimen especializado"
            value={authForm.laborConciliationFolio}
            onChange={(val) => setAuthForm({ ...authForm, laborConciliationFolio: String(val) })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
          <VortexButton
            type="button"
            variant="ghost"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
          >
            <ShieldCheck className="w-4 h-4 mr-1.5" /> Firmar y Autorizar
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface TreasuryDisbursementModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedSettlement: PayrollEmployeeSeveranceDto | null;
  disburseForm: CreateSeveranceDisbursementRequest;
  setDisburseForm: React.Dispatch<React.SetStateAction<CreateSeveranceDisbursementRequest>>;
  onSubmit: (e: React.FormEvent) => void;
  tokens: any;
}

export const TreasuryDisbursementModal: React.FC<TreasuryDisbursementModalProps> = ({
  isOpen,
  onClose,
  selectedSettlement,
  disburseForm,
  setDisburseForm,
  onSubmit,
  tokens,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedSettlement) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Dispersión de Pago en Tesorería</>}
      maxWidthClass="max-w-lg"
    >
      <div className="p-3 rounded-xl border text-sm space-y-1" style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}>
        <div><span className="font-semibold">Finiquito:</span> {selectedSettlement.folio}</div>
        <div><span className="font-semibold">{t('Beneficiario:')}</span> {selectedSettlement.employeeFullName}</div>
        <div><span className="font-semibold">Monto Fiscal:</span> ${selectedSettlement.netFiscalPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
        {selectedSettlement.netNonFiscalPayable > 0 && (
          <div><span className="font-semibold">Monto No Fiscal:</span> ${selectedSettlement.netNonFiscalPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
        )}
      </div>

      <form onSubmit={onSubmit} className="space-y-4 text-sm mt-3">
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Tipo de Dispersión</label>
          <VortexSelect
            value={disburseForm.disbursementType}
            options={disbursementTypeOptions}
            onChange={(val) => setDisburseForm({ ...disburseForm, disbursementType: String(val) })}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Cuenta Bancaria Origen</label>
          <VortexInput
            required
            value={disburseForm.bankAccountSource}
            onChange={(val) => setDisburseForm({ ...disburseForm, bankAccountSource: String(val) })}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>CLABE Interbancaria Destino (SPEI)</label>
          <VortexInput
            required
            maxLength={18}
            value={disburseForm.employeeDestinationClabe}
            onChange={(val) => setDisburseForm({ ...disburseForm, employeeDestinationClabe: String(val) })}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Dispersado Por</label>
          <VortexInput
            required
            value={disburseForm.disbursedBy}
            onChange={(val) => setDisburseForm({ ...disburseForm, disbursedBy: String(val) })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
          <VortexButton
            type="button"
            variant="ghost"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
          >
            <DollarSign className="w-4 h-4 mr-1.5" /> Ejecutar Dispersión SPEI
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface SettlementDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedSettlement: PayrollEmployeeSeveranceDto | null;
  obligations: SeveranceEmployerObligationItemDto[];
  tokens: any;
}

export const SettlementDetailModal: React.FC<SettlementDetailModalProps> = ({
  isOpen,
  onClose,
  selectedSettlement,
  obligations,
  tokens,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedSettlement) return null;

  const conceptItemColumns = getConceptItemColumns(tokens);
  const obligationColumns = getObligationColumns(tokens);

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Expediente Completo de Finiquito</>}
      maxWidthClass="max-w-3xl"
    >
      <div className="space-y-4">
        <div className="grid grid-cols-2 sm:grid-cols-4 gap-3 p-3 rounded-xl border text-xs" style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}>
          <div>
            <div style={{ color: tokens.textSecondary }}>Sueldo Diario:</div>
            <div className="font-bold" style={{ color: tokens.textPrimary }}>${selectedSettlement.dailySalary.toFixed(2)}</div>
          </div>
          <div>
            <div style={{ color: tokens.textSecondary }}>SDI Indemnizatorio:</div>
            <div className="font-bold" style={{ color: tokens.textPrimary }}>${selectedSettlement.integratedDailySalary.toFixed(2)}</div>
          </div>
          <div>
            <div style={{ color: tokens.textSecondary }}>Años de Servicio:</div>
            <div className="font-bold" style={{ color: tokens.textPrimary }}>{selectedSettlement.yearsOfService}  {t('años')}</div>
          </div>
          <div>
            <div style={{ color: tokens.textSecondary }}>{t('Estatus:')}</div>
            <div className="font-bold text-[var(--vtx-semanticOkText)]">{selectedSettlement.settlementStatus}</div>
          </div>
        </div>

        <div>
          <h4 className="text-sm font-bold mb-2" style={{ color: tokens.textPrimary }}>Desglose de Conceptos de Finiquito</h4>
          <VortexDataTable
            data={selectedSettlement.conceptItems || []}
            columns={conceptItemColumns}
            emptyMessage="Sin partidas detalladas registradas."
          />
        </div>

        {obligations.length > 0 && (
          <div>
            <h4 className="text-sm font-bold mb-2" style={{ color: tokens.textPrimary }}>Obligaciones Patronales Provisionales (Carga Social)</h4>
            <VortexDataTable
              data={obligations}
              columns={obligationColumns}
              emptyMessage="Sin obligaciones registradas."
            />
          </div>
        )}

        {selectedSettlement.isStampedCfdi && (
          <div className="p-3 rounded-xl border text-xs space-y-1" style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}>
            <div className="font-bold flex items-center gap-1.5 text-[var(--vtx-semanticCryoText)]">
              <FileCheck className="w-4 h-4" /> Recibo Electrónico de Finiquito Timbrado ante el SAT (CFDI 4.0)
            </div>
            <div><span className="font-semibold">UUID Fiscal:</span> {selectedSettlement.fiscalUuid}</div>
            <div><span className="font-semibold">Proveedor PAC:</span> {selectedSettlement.pacProvider}</div>
            {selectedSettlement.stampedAtUtc && (
              <div><span className="font-semibold">Fecha Timbrado:</span> {selectedSettlement.stampedAtUtc.slice(0, 19).replace('T', ' ')} UTC</div>
            )}
          </div>
        )}

        <div className="flex justify-end pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
          <VortexButton
            type="button"
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cerrar')}
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
