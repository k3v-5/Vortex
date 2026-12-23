import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  CorporateBankAccountDto,
  GenerateTreasuryDispersalLayoutPayload,
  DisperseTreasuryLayoutPayload,
  RegisterWorkerDisabilityPayload,
  RegisterSuaDisabilityIncidentPayload,
} from '../../types/modular-engine';

interface Props {
  accounts: CorporateBankAccountDto[];

  showGenerateLayoutModal: boolean;
  onCloseGenerateLayoutModal: () => void;
  layoutForm: GenerateTreasuryDispersalLayoutPayload;
  setLayoutForm: React.Dispatch<React.SetStateAction<GenerateTreasuryDispersalLayoutPayload>>;
  handleGenerateLayout: (e: React.FormEvent) => void;

  showDisperseLayoutModal: boolean;
  onCloseDisperseLayoutModal: () => void;
  disperseLayoutForm: DisperseTreasuryLayoutPayload;
  setDisperseLayoutForm: React.Dispatch<React.SetStateAction<DisperseTreasuryLayoutPayload>>;
  handleDisperseLayout: (e: React.FormEvent) => void;

  showRegisterDisabilityModal: boolean;
  onCloseRegisterDisabilityModal: () => void;
  disabilityForm: RegisterWorkerDisabilityPayload;
  setDisabilityForm: React.Dispatch<React.SetStateAction<RegisterWorkerDisabilityPayload>>;
  handleRegisterDisability: (e: React.FormEvent) => void;

  showSuaModal: boolean;
  onCloseSuaModal: () => void;
  suaForm: RegisterSuaDisabilityIncidentPayload;
  setSuaForm: React.Dispatch<React.SetStateAction<RegisterSuaDisabilityIncidentPayload>>;
  handleRegisterSua: (e: React.FormEvent) => void;
}

export const TreasuryAndDisabilitiesLayoutAndDisabilityModals: React.FC<Props> = ({
  accounts,
  showGenerateLayoutModal,
  onCloseGenerateLayoutModal,
  layoutForm,
  setLayoutForm,
  handleGenerateLayout,
  showDisperseLayoutModal,
  onCloseDisperseLayoutModal,
  disperseLayoutForm,
  setDisperseLayoutForm,
  handleDisperseLayout,
  showRegisterDisabilityModal,
  onCloseRegisterDisabilityModal,
  disabilityForm,
  setDisabilityForm,
  handleRegisterDisability,
  showSuaModal,
  onCloseSuaModal,
  suaForm,
  setSuaForm,
  handleRegisterSua,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showGenerateLayoutModal}
        onClose={onCloseGenerateLayoutModal}
        title={t('Generar Layout de Dispersión Bancaria')}
      >
        <form onSubmit={handleGenerateLayout} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Cuenta Bancaria de Cargo</label>
              <VortexSelect
                value={String(layoutForm.corporateBankAccountId)}
                onChange={(val) => setLayoutForm({ ...layoutForm, corporateBankAccountId: Number(val) })}
                options={accounts.map((a) => ({
                  value: String(a.id),
                  label: `${a.bankName} - ${a.accountNumber}`,
                }))}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Protocolo Bancario</label>
              <VortexSelect
                value={layoutForm.bankDestinationProtocol}
                onChange={(val) => setLayoutForm({ ...layoutForm, bankDestinationProtocol: val })}
                options={[
                  { value: 'BANORTE_PAYW', label: 'Banorte PayW / Enlace Empresarial' },
                  { value: 'BBVA_CASH', label: 'BBVA Net Cash / H2H' },
                  { value: 'SANTANDER_ENLACE', label: 'Santander Enlace / Conexión Directa' },
                ]}
              />
            </div>
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Fecha de Ejecución de Dispersión</label>
            <VortexInput
              type="date"
              required
              value={layoutForm.executionDate}
              onChange={(val) => setLayoutForm({ ...layoutForm, executionDate: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={onCloseGenerateLayoutModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Generar Archivo de Dispersión
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showDisperseLayoutModal}
        onClose={onCloseDisperseLayoutModal}
        title={t('Confirmar Dispersión Bancaria')}
      >
        <form onSubmit={handleDisperseLayout} className="space-y-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Usuario Responsable</label>
            <VortexInput
              required
              value={disperseLayoutForm.dispersedBy}
              onChange={(val) => setDisperseLayoutForm({ ...disperseLayoutForm, dispersedBy: val })}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Código / Acuse de Rastreo Bancario</label>
            <VortexInput
              required
              value={disperseLayoutForm.bankTrackingCode}
              onChange={(val) => setDisperseLayoutForm({ ...disperseLayoutForm, bankTrackingCode: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={onCloseDisperseLayoutModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              
              {t('Confirmar Dispersión')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showRegisterDisabilityModal}
        onClose={onCloseRegisterDisabilityModal}
        title="Registrar Incapacidad Médica IMSS"
      >
        <form onSubmit={handleRegisterDisability} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Folio Certificado IMSS</label>
              <VortexInput
                required
                placeholder="Ej. IMSS-RT-2026-001"
                value={disabilityForm.certificateFolioImss}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, certificateFolioImss: val })}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Número de Seguro Social (NSS - 11 dígitos)</label>
              <VortexInput
                required
                maxLength={11}
                value={disabilityForm.nss}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, nss: val })}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Nombre del Trabajador</label>
              <VortexInput
                required
                value={disabilityForm.employeeName}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, employeeName: val })}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Ramo de Riesgo</label>
              <VortexSelect
                value={String(disabilityForm.riskBranch)}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, riskBranch: Number(val) })}
                options={[
                  { value: '1', label: 'Riesgo de Trabajo (Accidente)' },
                  { value: '2', label: 'Riesgo de Trabajo (Trayecto)' },
                  { value: '3', label: 'Enfermedad General' },
                  { value: '4', label: 'Maternidad (Prenatal)' },
                  { value: '5', label: 'Maternidad (Postnatal)' },
                ]}
              />
            </div>
          </div>
          <div className="grid grid-cols-3 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{t('Fecha Inicio')}</label>
              <VortexInput
                type="date"
                required
                value={disabilityForm.startDate}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, startDate: val })}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Fecha Término</label>
              <VortexInput
                type="date"
                required
                value={disabilityForm.endDate}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, endDate: val })}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Días Autorizados</label>
              <VortexInput
                type="number"
                min={1}
                required
                value={String(disabilityForm.daysAuthorized)}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, daysAuthorized: parseInt(val) || 1 })}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Salario Base Cotización ($)</label>
              <VortexInput
                type="number"
                step="0.01"
                required
                value={String(disabilityForm.baseDailySalary)}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, baseDailySalary: parseFloat(val) || 0 })}
              />
            </div>
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Porcentaje de Subsidio (%)</label>
              <VortexInput
                type="number"
                value={String(disabilityForm.subsidyPercentage)}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, subsidyPercentage: parseFloat(val) || 100 })}
              />
            </div>
          </div>
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] space-y-2">
            <span className="text-[11px] font-semibold text-[var(--vtx-semanticOkText)] block">Evidencia Digital de Certificado Médico IMSS (Dictamen ST-7 / ST-2):</span>
            <VortexInput
              placeholder="URL de Documento Escaneado"
              value={disabilityForm.evidenceDocumentUrl || ''}
              onChange={(val) => setDisabilityForm({ ...disabilityForm, evidenceDocumentUrl: val })}
            />
            <VortexInput
              placeholder={t('Folio de Certificado o Sello Digital')}
              value={disabilityForm.evidenceSha256 || ''}
              onChange={(val) => setDisabilityForm({ ...disabilityForm, evidenceSha256: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={onCloseRegisterDisabilityModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Incapacidad
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showSuaModal}
        onClose={onCloseSuaModal}
        title="Vincular Incidencia al Sistema Único de Autodeterminación (SUA)"
      >
        <form onSubmit={handleRegisterSua} className="space-y-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">Folio de Movimiento en SUA / IDSE</label>
            <VortexInput
              required
              value={suaForm.suaIncidentRegistrationFolio}
              onChange={(val) => setSuaForm({ ...suaForm, suaIncidentRegistrationFolio: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={onCloseSuaModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Confirmar Registro SUA
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
