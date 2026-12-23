import React from 'react';
import { CheckCircle2, Download } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexSelect,
  VortexValidatedInput,
 useVortexI18n, } from '../../components/vortex';
import type { ProfitSharingForms } from './useProfitSharingForms';

export interface MarbeteAndDisperseModalsProps {
  forms: ProfitSharingForms;
  fiscalYear: number;
  onRegisterMarbete: () => void;
  onDisperseLayout: () => void;
}

export const MarbeteAndDisperseModals: React.FC<MarbeteAndDisperseModalsProps> = ({
  forms,
  fiscalYear,
  onRegisterMarbete,
  onDisperseLayout,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={forms.isMarbeteModalOpen}
        onClose={() => forms.setIsMarbeteModalOpen(false)}
        title={t('Captura y Resguardo de Marbete Físico de PTU')}
      >
        <div className="space-y-3 text-xs">
          <div className="grid grid-cols-2 gap-2">
            <VortexValidatedInput
              label={t('ID Empleado')}
              value={forms.marbeteEmpId ? String(forms.marbeteEmpId) : ''}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setMarbeteEmpId(Number(val) || 0)}
            />
            <VortexValidatedInput
              label={t('Nómina')}
              value={forms.marbeteEmpNum}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setMarbeteEmpNum(val)}
            />
          </div>
          <VortexValidatedInput
            label={t('Trabajador')}
            value={forms.marbeteEmpName}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setMarbeteEmpName(val)}
          />
          <div className="grid grid-cols-2 gap-2">
            <VortexValidatedInput
              label="Importe Pagado ($)"
              value={forms.marbeteAmount.toString()}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setMarbeteAmount(Number(val) || 0)}
            />
            <div className="space-y-1">
              <label className="text-[11px] font-semibold text-[color:var(--vtx-textMuted)]">Forma de Pago</label>
              <VortexSelect
                value={forms.marbeteMethod}
                onChange={(val) => forms.setMarbeteMethod(val)}
                options={[
                  { value: 'TRANSFER_SPEI', label: 'Transferencia SPEI' },
                  { value: 'CHECK', label: 'Cheque Nominativo' },
                  { value: 'CASH', label: 'Efectivo en Ventanilla' },
                ]}
                size="sm"
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-2">
            <VortexValidatedInput
              label="Lote de Recibos Físicos"
              value={forms.marbeteBatch}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setMarbeteBatch(val)}
            />
            <VortexValidatedInput
              label="Ubicación de Archivero"
              value={forms.marbeteBox}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setMarbeteBox(val)}
            />
          </div>
          <VortexValidatedInput
            label="Testigo / Responsable de Entrega"
            value={forms.marbeteWitness}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setMarbeteWitness(val)}
          />
          <VortexValidatedInput
            label="Notas y Observaciones"
            value={forms.marbeteNotes}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setMarbeteNotes(val)}
          />

          <div className="pt-3 flex justify-end gap-2">
            <VortexButton variant="secondary" size="sm" onClick={() => forms.setIsMarbeteModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" onClick={onRegisterMarbete}>
              Firmar y Resguardar Marbete
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={forms.isDisperseModalOpen}
        onClose={() => forms.setIsDisperseModalOpen(false)}
        title={t('Dispersión Bancaria de PTU por Layout SPEI')}
      >
        <div className="space-y-4 text-xs">
          <p className="text-[color:var(--vtx-textMuted)]">
            Se generará el archivo de dispersión bancaria para todos los recibos con estatus <span className="font-semibold text-[var(--vtx-semanticOkText)]">{t('AUTORIZADO')}</span> correspondientes al ejercicio {fiscalYear}.
          </p>

          <div className="space-y-1">
            <label className="text-[11px] font-semibold text-[color:var(--vtx-textMuted)]">Banco Receptor / Formato</label>
            <VortexSelect
              value={forms.disperseBank}
              onChange={(val) => forms.setDisperseBank(val)}
              options={[
                { value: 'BBVA', label: 'BBVA Pagos Interbancarios' },
                { value: 'BANORTE', label: 'Banorte Pagos Masivos' },
                { value: 'SANTANDER', label: 'Santander Enlace Corporativo' },
              ]}
              size="sm"
            />
          </div>

          {forms.disperseResultToken && (
            <div className="p-3 rounded-lg border border-[var(--vtx-semanticOkBorder)] bg-[var(--vtx-semanticOkBg)] space-y-1">
              <div className="font-bold text-[var(--vtx-semanticOkText)] flex items-center gap-1.5">
                <CheckCircle2 className="w-4 h-4" /> Layout Generado Exitosamente
              </div>
              <div className="text-[11px] text-[color:var(--vtx-textMuted)] font-mono truncate">
                Token HMAC: {forms.disperseResultToken}
              </div>
            </div>
          )}

          <div className="pt-3 flex justify-end gap-2">
            <VortexButton variant="secondary" size="sm" onClick={() => forms.setIsDisperseModalOpen(false)}>
              
              {t('Cerrar')}
            </VortexButton>
            <VortexButton variant="cryo" size="sm" onClick={onDisperseLayout}>
              <Download className="w-3.5 h-3.5 mr-1" /> Generar y Dispersar
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
