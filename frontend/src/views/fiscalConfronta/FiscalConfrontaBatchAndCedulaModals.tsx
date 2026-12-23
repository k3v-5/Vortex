import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  ImssConfrontaDiscrepancyDto,
  ImssDeterminationCedulaDto,
} from '../../types/modular-engine';

interface FiscalConfrontaBatchAndCedulaModalsProps {
  isBatchModalOpen: boolean;
  setIsBatchModalOpen: (open: boolean) => void;
  batchFiscalYear: number;
  setBatchFiscalYear: (val: number) => void;
  batchFiscalMonth: number;
  setBatchFiscalMonth: (val: number) => void;
  batchType: string;
  setBatchType: (val: string) => void;
  batchFileName: string;
  setBatchFileName: (val: string) => void;
  batchRecordsCount: number;
  setBatchRecordsCount: (val: number) => void;
  batchDiscrepanciesCount: number;
  setBatchDiscrepanciesCount: (val: number) => void;
  batchErpSbc: number;
  setBatchErpSbc: (val: number) => void;
  batchImssSbc: number;
  setBatchImssSbc: (val: number) => void;
  batchNotes: string;
  setBatchNotes: (val: string) => void;
  handleCreateBatch: () => void;

  isResolveModalOpen: boolean;
  setIsResolveModalOpen: (open: boolean) => void;
  selectedDiscrepancy: ImssConfrontaDiscrepancyDto | null;
  resolveNotes: string;
  setResolveNotes: (val: string) => void;
  resolvedBy: string;
  setResolvedBy: (val: string) => void;
  handleResolveDiscrepancy: () => void;

  isCedulaModalOpen: boolean;
  setIsCedulaModalOpen: (open: boolean) => void;
  cedulaYear: number;
  setCedulaYear: (val: number) => void;
  cedulaBimester: number;
  setCedulaBimester: (val: number) => void;
  employerReg: string;
  setEmployerReg: (val: string) => void;
  workersCount: number;
  setWorkersCount: (val: number) => void;
  fixedPatronal: number;
  setFixedPatronal: (val: number) => void;
  excedentQuota: number;
  setExcedentQuota: (val: number) => void;
  cashBenefits: number;
  setCashBenefits: (val: number) => void;
  disabilityLife: number;
  setDisabilityLife: (val: number) => void;
  severanceOldAge: number;
  setSeveranceOldAge: (val: number) => void;
  daycare: number;
  setDaycare: (val: number) => void;
  occupationalRisk: number;
  setOccupationalRisk: (val: number) => void;
  infonavitAmort: number;
  setInfonavitAmort: (val: number) => void;
  handleCreateCedula: () => void;

  isPayCedulaModalOpen: boolean;
  setIsPayCedulaModalOpen: (open: boolean) => void;
  selectedCedula: ImssDeterminationCedulaDto | null;
  bankRef: string;
  setBankRef: (val: string) => void;
  handleRegisterPayment: () => void;
}

export const FiscalConfrontaBatchAndCedulaModals: React.FC<FiscalConfrontaBatchAndCedulaModalsProps> = (props) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={props.isBatchModalOpen}
        onClose={() => props.setIsBatchModalOpen(false)}
        title="Procesar Lote de Confronta IMSS vs SUA"
      >
        <div className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              type="number"
              label={t('Año Fiscal')}
              value={String(props.batchFiscalYear)}
              onChange={val => props.setBatchFiscalYear(Number(val))}
            />
            <VortexInput
              type="number"
              label="Mes Fiscal"
              min={1}
              max={12}
              value={String(props.batchFiscalMonth)}
              onChange={val => props.setBatchFiscalMonth(Number(val))}
            />
          </div>
          <VortexSelect
            label="Tipo de Confronta"
            value={props.batchType}
            onChange={val => props.setBatchType(val)}
            options={[
              { value: 'IMSS_EMISION_MENSUAL', label: 'Emisión Mensual IMSS' },
              { value: 'IMSS_EMISION_BIMESTRAL', label: 'Emisión Bimestral IMSS' },
              { value: 'SUA_AUTOLIQUIDACION', label: 'Autoliquidación SUA' },
            ]}
          />
          <VortexInput
            label="Nombre Archivo Origen"
            value={props.batchFileName}
            onChange={val => props.setBatchFileName(val)}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              type="number"
              label="Registros Procesados"
              value={String(props.batchRecordsCount)}
              onChange={val => props.setBatchRecordsCount(Number(val))}
            />
            <VortexInput
              type="number"
              label="Discrepancias"
              value={String(props.batchDiscrepanciesCount)}
              onChange={val => props.setBatchDiscrepanciesCount(Number(val))}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              type="number"
              label="SBC ERP Total (MXN)"
              value={String(props.batchErpSbc)}
              onChange={val => props.setBatchErpSbc(Number(val))}
            />
            <VortexInput
              type="number"
              label="SBC IMSS Total (MXN)"
              value={String(props.batchImssSbc)}
              onChange={val => props.setBatchImssSbc(Number(val))}
            />
          </div>
          <VortexTextarea
            label="Notas de Auditoría"
            rows={2}
            value={props.batchNotes}
            onChange={val => props.setBatchNotes(val)}
          />
          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => props.setIsBatchModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={props.handleCreateBatch}>
              Guardar Lote
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={props.isResolveModalOpen}
        onClose={() => props.setIsResolveModalOpen(false)}
        title={`Resolver Discrepancia: ${props.selectedDiscrepancy?.discrepancyFolio || ''}`}
      >
        <div className="space-y-4 text-xs">
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded border border-[var(--vtx-borderDefault)] space-y-1">
            <p><strong>Trabajador:</strong> {props.selectedDiscrepancy?.employeeFullName}</p>
            <p><strong>NSS:</strong> {props.selectedDiscrepancy?.socialSecurityNumber}</p>
            <p><strong>{t('Tipo:')}</strong> {props.selectedDiscrepancy?.discrepancyType}</p>
            <p><strong>Variación:</strong> ${props.selectedDiscrepancy?.varianceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</p>
          </div>
          <VortexTextarea
            label="Notas de Remediación Legal y Operativa"
            rows={3}
            placeholder={t('Explique la causa de la diferencia y la acción tomada (ej. mod salario retroactiva aplicada en SUA)...')}
            value={props.resolveNotes}
            onChange={val => props.setResolveNotes(val)}
          />
          <VortexInput
            label={t('Auditor Responsable')}
            value={props.resolvedBy}
            onChange={val => props.setResolvedBy(val)}
          />
          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => props.setIsResolveModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={props.handleResolveDiscrepancy}>
              Confirmar Resolución
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={props.isCedulaModalOpen}
        onClose={() => props.setIsCedulaModalOpen(false)}
        title="Nueva Cédula de Determinación Bimestral"
      >
        <div className="space-y-4 text-xs">
          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              type="number"
              label={t('Año')}
              value={String(props.cedulaYear)}
              onChange={val => props.setCedulaYear(Number(val))}
            />
            <VortexSelect
              label="Bimestre"
              value={String(props.cedulaBimester)}
              onChange={val => props.setCedulaBimester(Number(val))}
              options={[
                { value: '1', label: '1 (Ene-Feb)' },
                { value: '2', label: '2 (Mar-Abr)' },
                { value: '3', label: '3 (May-Jun)' },
                { value: '4', label: '4 (Jul-Ago)' },
                { value: '5', label: '5 (Sep-Oct)' },
                { value: '6', label: '6 (Nov-Dic)' },
              ]}
            />
            <VortexInput
              type="number"
              label="Trabajadores"
              value={String(props.workersCount)}
              onChange={val => props.setWorkersCount(Number(val))}
            />
          </div>
          <VortexInput
            label="Registro Patronal"
            value={props.employerReg}
            onChange={val => props.setEmployerReg(val)}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              type="number"
              label="Cuota Fija Patronal"
              value={String(props.fixedPatronal)}
              onChange={val => props.setFixedPatronal(Number(val))}
            />
            <VortexInput
              type="number"
              label="Excedente Obrero"
              value={String(props.excedentQuota)}
              onChange={val => props.setExcedentQuota(Number(val))}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              type="number"
              label="Prestaciones en Dinero"
              value={String(props.cashBenefits)}
              onChange={val => props.setCashBenefits(Number(val))}
            />
            <VortexInput
              type="number"
              label="Invalidez y Vida"
              value={String(props.disabilityLife)}
              onChange={val => props.setDisabilityLife(Number(val))}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              type="number"
              label="Cesantía y Vejez (RCV)"
              value={String(props.severanceOldAge)}
              onChange={val => props.setSeveranceOldAge(Number(val))}
            />
            <VortexInput
              type="number"
              label="Riesgo de Trabajo"
              value={String(props.occupationalRisk)}
              onChange={val => props.setOccupationalRisk(Number(val))}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              type="number"
              label="Guarderías y Prestaciones"
              value={String(props.daycare)}
              onChange={val => props.setDaycare(Number(val))}
            />
            <VortexInput
              type="number"
              label="Amortización Infonavit"
              value={String(props.infonavitAmort)}
              onChange={val => props.setInfonavitAmort(Number(val))}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => props.setIsCedulaModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={props.handleCreateCedula}>
              Guardar Cédula
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={props.isPayCedulaModalOpen}
        onClose={() => props.setIsPayCedulaModalOpen(false)}
        title={`Registrar Liquidación de Cédula: ${props.selectedCedula?.cedulaFolio || ''}`}
      >
        <div className="space-y-4 text-xs">
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded border border-[var(--vtx-borderDefault)]">
            <p><strong>Monto Total a Liquidar:</strong> ${props.selectedCedula?.totalAmountPayableMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</p>
          </div>
          <VortexInput
            label="Referencia Bancaria / Línea de Captura SIPARE"
            value={props.bankRef}
            onChange={val => props.setBankRef(val)}
          />
          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => props.setIsPayCedulaModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={props.handleRegisterPayment}>
              Confirmar Liquidación
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
