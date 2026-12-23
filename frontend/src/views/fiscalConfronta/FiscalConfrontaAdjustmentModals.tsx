import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';

interface FiscalConfrontaAdjustmentModalsProps {
  isAdjustmentModalOpen: boolean;
  setIsAdjustmentModalOpen: (open: boolean) => void;
  adjYear: number;
  setAdjYear: (val: number) => void;
  adjPeriod: string;
  setAdjPeriod: (val: string) => void;
  adjEmpNo: string;
  setAdjEmpNo: (val: string) => void;
  adjRfc: string;
  setAdjRfc: (val: string) => void;
  adjEmpName: string;
  setAdjEmpName: (val: string) => void;
  adjTaxable: number;
  setAdjTaxable: (val: number) => void;
  adjExempt: number;
  setAdjExempt: (val: number) => void;
  adjWithheld: number;
  setAdjWithheld: (val: number) => void;
  adjCalculated: number;
  setAdjCalculated: (val: number) => void;
  adjPresentsOwn: boolean;
  setAdjPresentsOwn: (val: boolean) => void;
  handleCreateAdjustment: () => void;

  isTaxModalOpen: boolean;
  setIsTaxModalOpen: (open: boolean) => void;
  taxCode: string;
  setTaxCode: (val: string) => void;
  taxSatCode: string;
  setTaxSatCode: (val: string) => void;
  taxName: string;
  setTaxName: (val: string) => void;
  taxTypeForm: string;
  setTaxTypeForm: (val: string) => void;
  taxRate: number;
  setTaxRate: (val: number) => void;
  taxAppliesFreight: boolean;
  setTaxAppliesFreight: (val: boolean) => void;
  taxDesc: string;
  setTaxDesc: (val: string) => void;
  handleCreateTax: () => void;
}

export const FiscalConfrontaAdjustmentModals: React.FC<FiscalConfrontaAdjustmentModalsProps> = (props) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={props.isAdjustmentModalOpen}
        onClose={() => props.setIsAdjustmentModalOpen(false)}
        title="Registrar Ajuste Anual de ISR (Art. 97 LISR)"
      >
        <div className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('Ejercicio Fiscal')}
              type="number"
              value={props.adjYear}
              onChange={val => props.setAdjYear(Number(val))}
            />
            <VortexInput
              label="Periodo Nómina Aplicación"
              type="text"
              value={props.adjPeriod}
              onChange={val => props.setAdjPeriod(val)}
              className="font-mono"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('No. Empleado')}
              type="text"
              value={props.adjEmpNo}
              onChange={val => props.setAdjEmpNo(val)}
              className="font-mono"
            />
            <VortexInput
              label={t('RFC')}
              type="text"
              value={props.adjRfc}
              onChange={val => props.setAdjRfc(val.toUpperCase())}
              className="font-mono"
            />
          </div>
          <VortexInput
            label="Nombre Completo del Trabajador"
            type="text"
            value={props.adjEmpName}
            onChange={val => props.setAdjEmpName(val)}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Ingresos Gravados Anuales"
              type="number"
              value={props.adjTaxable}
              onChange={val => props.setAdjTaxable(Number(val))}
              className="font-mono"
            />
            <VortexInput
              label="Ingresos Exentos"
              type="number"
              value={props.adjExempt}
              onChange={val => props.setAdjExempt(Number(val))}
              className="font-mono"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="ISR Retenido en el Año"
              type="number"
              value={props.adjWithheld}
              onChange={val => props.setAdjWithheld(Number(val))}
              className="font-mono"
            />
            <VortexInput
              label="ISR Anual Calculado"
              type="number"
              value={props.adjCalculated}
              onChange={val => props.setAdjCalculated(Number(val))}
              className="font-mono"
            />
          </div>
          <div className="flex items-center gap-2">
            <VortexCheckbox
              checked={props.adjPresentsOwn}
              onChange={checked => props.setAdjPresentsOwn(checked)}
              label="El trabajador notificó que presentará su declaración anual por cuenta propia"
            />
          </div>
          <div className="flex justify-end gap-2 pt-2 border-t">
            <VortexButton variant="secondary" onClick={() => props.setIsAdjustmentModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={props.handleCreateAdjustment}>
              Calcular y Guardar
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={props.isTaxModalOpen}
        onClose={() => props.setIsTaxModalOpen(false)}
        title={t('Configurar Nuevo Impuesto Fiscal')}
      >
        <div className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('Código')}
              type="text"
              value={props.taxCode}
              onChange={val => props.setTaxCode(val.toUpperCase())}
              className="font-mono"
            />
            <VortexInput
              label="Clave SAT (001, 002, 003)"
              type="text"
              value={props.taxSatCode}
              onChange={val => props.setTaxSatCode(val)}
              className="font-mono"
            />
          </div>
          <VortexInput
            label={t('Nombre')}
            type="text"
            value={props.taxName}
            onChange={val => props.setTaxName(val)}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label="Tipo de Impuesto"
              value={props.taxTypeForm}
              onChange={val => props.setTaxTypeForm(val)}
              options={[
                { value: 'TRASLADADO', label: 'Trasladado' },
                { value: 'RETENIDO', label: 'Retenido' },
                { value: 'LOCAL', label: 'Impuesto Local' },
              ]}
            />
            <VortexInput
              label="Tasa Porcentaje (%)"
              type="number"
              step="0.01"
              value={props.taxRate}
              onChange={val => props.setTaxRate(Number(val))}
              className="font-mono"
            />
          </div>
          <div className="flex items-center gap-2">
            <VortexCheckbox
              checked={props.taxAppliesFreight}
              onChange={checked => props.setTaxAppliesFreight(checked)}
              label="Aplica a servicios de Autotransporte Federal (Flete / Maniobras)"
            />
          </div>
          <VortexTextarea
            label={t('Descripción')}
            rows={2}
            value={props.taxDesc}
            onChange={val => props.setTaxDesc(val)}
          />
          <div className="flex justify-end gap-2 pt-2 border-t">
            <VortexButton variant="secondary" onClick={() => props.setIsTaxModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={props.handleCreateTax}>
              Guardar Impuesto
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
