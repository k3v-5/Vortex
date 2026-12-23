import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexFileInput,
 useVortexI18n, } from '../../components/vortex';
import {
  UpsertStateTaxConfigPayload,
  GenerateCrossBorderBatchPayload,
  UpsertOperatorSalaryBandPayload,
} from '../../types/modular-engine';

export interface PayrollTaxAndCrossBorderModalsProps {
  showImportConfrontaModal: boolean;
  setShowImportConfrontaModal: (show: boolean) => void;
  employerRegistrationNumber: string;
  setEmployerRegistrationNumber: (val: string) => void;
  suaImportFile: File | null;
  setSuaImportFile: (file: File | null) => void;
  suaImportError: string;
  setSuaImportError: (err: string) => void;
  handleImportConfronta: (e: React.FormEvent) => void;

  showStateTaxModal: boolean;
  setShowStateTaxModal: (show: boolean) => void;
  stateTaxForm: UpsertStateTaxConfigPayload;
  setStateTaxForm: React.Dispatch<React.SetStateAction<UpsertStateTaxConfigPayload>>;
  handleSaveStateTax: (e: React.FormEvent) => void;

  showCrossBorderModal: boolean;
  setShowCrossBorderModal: (show: boolean) => void;
  crossBorderForm: GenerateCrossBorderBatchPayload;
  setCrossBorderForm: React.Dispatch<React.SetStateAction<GenerateCrossBorderBatchPayload>>;
  handleCreateCrossBorder: (e: React.FormEvent) => void;

  showSalaryBandModal: boolean;
  setShowSalaryBandModal: (show: boolean) => void;
  salaryBandForm: UpsertOperatorSalaryBandPayload;
  setSalaryBandForm: React.Dispatch<React.SetStateAction<UpsertOperatorSalaryBandPayload>>;
  handleSaveSalaryBand: (e: React.FormEvent) => void;
}

export const PayrollTaxAndCrossBorderModals: React.FC<PayrollTaxAndCrossBorderModalsProps> = ({
  showImportConfrontaModal,
  setShowImportConfrontaModal,
  employerRegistrationNumber,
  setEmployerRegistrationNumber,
  suaImportFile,
  setSuaImportFile,
  suaImportError,
  setSuaImportError,
  handleImportConfronta,
  showStateTaxModal,
  setShowStateTaxModal,
  stateTaxForm,
  setStateTaxForm,
  handleSaveStateTax,
  showCrossBorderModal,
  setShowCrossBorderModal,
  crossBorderForm,
  setCrossBorderForm,
  handleCreateCrossBorder,
  showSalaryBandModal,
  setShowSalaryBandModal,
  salaryBandForm,
  setSalaryBandForm,
  handleSaveSalaryBand,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showImportConfrontaModal}
        onClose={() => setShowImportConfrontaModal(false)}
        title={t('Importar Cédula SUA / EBA')}
        subtitle={t('Conciliación de pagos obrero-patronales y créditos Infonavit')}
        badgeCode="SUA-IMP"
        maxWidthClass="max-w-md"
      >
        <form onSubmit={handleImportConfronta} className="space-y-4">
          <div>
            <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Registro Patronal IMSS</label>
            <VortexInput
              value={employerRegistrationNumber}
              onChange={setEmployerRegistrationNumber}
              className="mt-1"
              required
            />
          </div>
          <VortexFileInput
            label="Archivo CSV SUA / EBA"
            accept=".csv,text/csv"
            file={suaImportFile}
            onFileChange={(file) => {
              setSuaImportFile(file);
              setSuaImportError('');
            }}
            required
            hint="Columnas: employeeId, employeeNumber, employeeName, nss, infonavitCreditNumber, internalPayrollAmount, suaEmittedAmount, imssCedulaAmount, infonavitEbaAmount, explanationNotes."
          />
          {suaImportError && (
            <p className="text-xs text-[var(--vtx-semanticCritText)]">{suaImportError}</p>
          )}
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" onClick={() => setShowImportConfrontaModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" disabled={!suaImportFile}>
              Importar Confronta
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showStateTaxModal}
        onClose={() => setShowStateTaxModal(false)}
        title={t('Configuración de Impuesto Estatal s/ Nómina (ISN)')}
        subtitle="Parámetros fiscales de la entidad federativa"
        badgeCode="ISN-CFG"
        maxWidthClass="max-w-md"
      >
        <form onSubmit={handleSaveStateTax} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Código Estado</label>
              <VortexInput
                value={stateTaxForm.stateCode}
                onChange={(val) => setStateTaxForm({ ...stateTaxForm, stateCode: val })}
                className="mt-1"
                required
              />
            </div>
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Nombre Estado</label>
              <VortexInput
                value={stateTaxForm.stateName}
                onChange={(val) => setStateTaxForm({ ...stateTaxForm, stateName: val })}
                className="mt-1"
                required
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Tasa Base (%)</label>
              <VortexInput
                type="number"
                step="0.01"
                value={stateTaxForm.taxRatePercentage}
                onChange={(val) => setStateTaxForm({ ...stateTaxForm, taxRatePercentage: Number(val) })}
                className="mt-1"
                required
              />
            </div>
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Sobretasa / Ecológica (%)</label>
              <VortexInput
                type="number"
                step="0.01"
                value={stateTaxForm.surchargeOrEcologicalRatePercentage}
                onChange={(val) => setStateTaxForm({ ...stateTaxForm, surchargeOrEcologicalRatePercentage: Number(val) })}
                className="mt-1"
              />
            </div>
          </div>
          <div>
            <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Clave Oficial Tesorería</label>
            <VortexInput
              value={stateTaxForm.legalTreasuryKey}
              onChange={(val) => setStateTaxForm({ ...stateTaxForm, legalTreasuryKey: val })}
              className="mt-1"
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" onClick={() => setShowStateTaxModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Configuración
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showCrossBorderModal}
        onClose={() => setShowCrossBorderModal(false)}
        title="Nuevo Lote de Nómina USA (USD)"
        subtitle={t('Cruces internacionales y despacho transfer')}
        badgeCode="USA-NEW"
        maxWidthClass="max-w-md"
      >
        <form onSubmit={handleCreateCrossBorder} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">{t('Ejercicio Fiscal')}</label>
              <VortexInput
                type="number"
                value={crossBorderForm.fiscalYear}
                onChange={(val) => setCrossBorderForm({ ...crossBorderForm, fiscalYear: Number(val) })}
                className="mt-1"
                required
              />
            </div>
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Semana / Periodo</label>
              <VortexInput
                type="number"
                value={crossBorderForm.periodNumber}
                onChange={(val) => setCrossBorderForm({ ...crossBorderForm, periodNumber: Number(val) })}
                className="mt-1"
                required
              />
            </div>
          </div>
          <div>
            <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Tipo de Cambio DOF (USD/MXN)</label>
            <VortexInput
              type="number"
              step="0.0001"
              value={crossBorderForm.exchangeRateUsdMxn}
              onChange={(val) => setCrossBorderForm({ ...crossBorderForm, exchangeRateUsdMxn: Number(val) })}
              className="mt-1"
              required
            />
          </div>
          <div>
            <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">{t('Descripción')}</label>
            <VortexInput
              value={crossBorderForm.description}
              onChange={(val) => setCrossBorderForm({ ...crossBorderForm, description: val })}
              className="mt-1"
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" onClick={() => setShowCrossBorderModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Generar Lote USA
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showSalaryBandModal}
        onClose={() => setShowSalaryBandModal(false)}
        title="Nueva Categoría Salarial de Operador"
        subtitle="Tabulador de kilometraje y bonos de rendimiento"
        badgeCode="TAB-NEW"
        maxWidthClass="max-w-md"
      >
        <form onSubmit={handleSaveSalaryBand} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Código Categoría</label>
              <VortexInput
                value={salaryBandForm.categoryCode}
                onChange={(val) => setSalaryBandForm({ ...salaryBandForm, categoryCode: val })}
                className="mt-1"
                required
              />
            </div>
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Nombre Categoría</label>
              <VortexInput
                value={salaryBandForm.categoryName}
                onChange={(val) => setSalaryBandForm({ ...salaryBandForm, categoryName: val })}
                className="mt-1"
                required
              />
            </div>
          </div>
          <div>
            <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Tipo de Operación</label>
            <VortexInput
              value={salaryBandForm.operationType}
              onChange={(val) => setSalaryBandForm({ ...salaryBandForm, operationType: val })}
              className="mt-1"
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Sueldo Base Semanal</label>
              <VortexInput
                type="number"
                value={salaryBandForm.baseSalaryWeekly}
                onChange={(val) => setSalaryBandForm({ ...salaryBandForm, baseSalaryWeekly: Number(val) })}
                className="mt-1"
                required
              />
            </div>
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Tarifa por Km</label>
              <VortexInput
                type="number"
                step="0.01"
                value={salaryBandForm.ratePerKilometer}
                onChange={(val) => setSalaryBandForm({ ...salaryBandForm, ratePerKilometer: Number(val) })}
                className="mt-1"
                required
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Meta Diésel (km/L)</label>
              <VortexInput
                type="number"
                step="0.01"
                value={salaryBandForm.performanceFuelBonusTarget}
                onChange={(val) => setSalaryBandForm({ ...salaryBandForm, performanceFuelBonusTarget: Number(val) })}
                className="mt-1"
                required
              />
            </div>
            <div>
              <label className="text-xs font-medium text-[var(--vtx-textSecondary)]">Importe Bono ($)</label>
              <VortexInput
                type="number"
                value={salaryBandForm.fuelBonusAmountPerTarget}
                onChange={(val) => setSalaryBandForm({ ...salaryBandForm, fuelBonusAmountPerTarget: Number(val) })}
                className="mt-1"
                required
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" onClick={() => setShowSalaryBandModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Categoría
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
