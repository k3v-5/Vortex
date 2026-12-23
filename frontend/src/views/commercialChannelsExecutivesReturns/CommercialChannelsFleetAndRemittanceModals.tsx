import React from 'react';
import { CheckCircle2 } from 'lucide-react';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { LookupItem } from '../../types/modular-engine';
import type {
  RemittanceFormState,
  FuelCardFormState,
  KmFormState,
  TraineePeriodFormState,
} from './types';

interface FleetAndRemittanceModalsProps {
  selectedCompanyId: number;
  isSubmitting: boolean;
  modalError?: string | null;
  onClearError?: () => void;
  isNewRemittanceModalOpen: boolean;
  setIsNewRemittanceModalOpen: (open: boolean) => void;
  remittanceForm: RemittanceFormState;
  setRemittanceForm: React.Dispatch<React.SetStateAction<RemittanceFormState>>;
  handleCreateRemittance: () => Promise<void>;
  isAssignFuelCardModalOpen: boolean;
  setIsAssignFuelCardModalOpen: (open: boolean) => void;
  fuelCardForm: FuelCardFormState;
  setFuelCardForm: React.Dispatch<React.SetStateAction<FuelCardFormState>>;
  handleAssignFuelCard: () => Promise<void>;
  isLogKmModalOpen: boolean;
  setIsLogKmModalOpen: (open: boolean) => void;
  kmForm: KmFormState;
  setKmForm: React.Dispatch<React.SetStateAction<KmFormState>>;
  handleLogWeeklyKm: () => Promise<void>;
  isNewTraineePeriodModalOpen: boolean;
  setIsNewTraineePeriodModalOpen: (open: boolean) => void;
  traineePeriodForm: TraineePeriodFormState;
  setTraineePeriodForm: React.Dispatch<React.SetStateAction<TraineePeriodFormState>>;
  handleCreateTraineePeriod: () => Promise<void>;
}

export const CommercialChannelsFleetAndRemittanceModals: React.FC<FleetAndRemittanceModalsProps> = ({
  selectedCompanyId,
  isSubmitting,
  modalError,
  onClearError,
  isNewRemittanceModalOpen,
  setIsNewRemittanceModalOpen,
  remittanceForm,
  setRemittanceForm,
  handleCreateRemittance,
  isAssignFuelCardModalOpen,
  setIsAssignFuelCardModalOpen,
  fuelCardForm,
  setFuelCardForm,
  handleAssignFuelCard,
  isLogKmModalOpen,
  setIsLogKmModalOpen,
  kmForm,
  setKmForm,
  handleLogWeeklyKm,
  isNewTraineePeriodModalOpen,
  setIsNewTraineePeriodModalOpen,
  traineePeriodForm,
  setTraineePeriodForm,
  handleCreateTraineePeriod,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isNewRemittanceModalOpen}
        onClose={() => setIsNewRemittanceModalOpen(false)}
        title="Registrar Envío de Remesa Operativa"
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <div className="space-y-4">
          <VortexValidatedInput
            label="Folio de Remesa"
            value={remittanceForm.remittanceFolio}
            onChange={(val) => setRemittanceForm((prev) => ({ ...prev, remittanceFolio: val }))}
            placeholder="REM-2026-0042"
            ruleType="REQUIRED"
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Terminal Origen"
              value={remittanceForm.originTerminalName}
              onChange={(val) => setRemittanceForm((prev) => ({ ...prev, originTerminalName: val }))}
              placeholder="Terminal México Norte"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Terminal Destino"
              value={remittanceForm.destinationTerminalName}
              onChange={(val) => setRemittanceForm((prev) => ({ ...prev, destinationTerminalName: val }))}
              placeholder="Terminal Guadalajara"
              ruleType="REQUIRED"
            />
          </div>
          <VortexValidatedInput
            label="Monto Total a Remesar (MXN)"
            value={remittanceForm.totalAmountMxn}
            onChange={(val) => setRemittanceForm((prev) => ({ ...prev, totalAmountMxn: val }))}
            placeholder="25000.00"
            ruleType="DECIMAL"
          />
          <VortexValidatedInput
            label="Número de Guía o Referencia de Custodia"
            value={remittanceForm.courierTrackingReference}
            onChange={(val) => setRemittanceForm((prev) => ({ ...prev, courierTrackingReference: val }))}
            placeholder="VAL-SEPROBAN-98741"
            ruleType="REQUIRED"
          />
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsNewRemittanceModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateRemittance} icon={CheckCircle2} loading={isSubmitting} disabled={isSubmitting}>
              Despachar Remesa
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isAssignFuelCardModalOpen}
        onClose={() => setIsAssignFuelCardModalOpen(false)}
        title={t('Asignar Tarjeta Electrónica de Combustible')}
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <div className="space-y-4">
          <VortexValidatedInput
            label="Número de Tarjeta Enmascarada"
            value={fuelCardForm.cardNumberMasked}
            onChange={(val) => setFuelCardForm((prev) => ({ ...prev, cardNumberMasked: val }))}
            placeholder="****-****-****-5541"
            ruleType="REQUIRED"
          />
          <div className="space-y-1">
            <label className="block text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider">
              Proveedor Monedero Electrónico
            </label>
            <VortexSelect
              value={fuelCardForm.cardProviderName}
              onChange={(val) => setFuelCardForm((prev) => ({ ...prev, cardProviderName: String(val) }))}
              options={[
                { value: 'EDENRED', label: 'Edenred Ticket Car' },
                { value: 'EFICCARD', label: 'Eficard Combustible' },
                { value: 'SODEXO', label: 'Sodexo Wizeo' },
                { value: 'ULTRAGAS', label: 'Ultragas Corporativo' },
                { value: 'INBURSA', label: 'Inbursa Gaspass' },
              ]}
              size="sm"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <LookupPicker
              lookupKey="unidades-tracto"
              label="Número Económico Tractor"
              companyId={selectedCompanyId}
              value={fuelCardForm.assignedEconomicNumber}
              placeholder="Seleccionar tractor..."
              onSelect={(item: LookupItem | null) =>
                setFuelCardForm((prev) => ({
                  ...prev,
                  assignedEconomicNumber: item ? (item.code || item.description || item.id) : '',
                  assignedTractorPlates: item?.additionalData?.Placas
                    ? String(item.additionalData.Placas)
                    : prev.assignedTractorPlates,
                }))
              }
            />
            <VortexValidatedInput
              label="Placas del Tractor"
              value={fuelCardForm.assignedTractorPlates}
              onChange={(val) => setFuelCardForm((prev) => ({ ...prev, assignedTractorPlates: val }))}
              placeholder="88-AA-1Z"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Límite Mensual (MXN)"
              value={fuelCardForm.monthlySpendingLimitMxn}
              onChange={(val) => setFuelCardForm((prev) => ({ ...prev, monthlySpendingLimitMxn: val }))}
              placeholder="65000.00"
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Fecha de Vencimiento"
              value={fuelCardForm.expirationDateUtc}
              onChange={(val) => setFuelCardForm((prev) => ({ ...prev, expirationDateUtc: val }))}
              placeholder="YYYY-MM-DD"
              ruleType="REQUIRED"
            />
          </div>
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsAssignFuelCardModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleAssignFuelCard} icon={CheckCircle2} loading={isSubmitting} disabled={isSubmitting}>
              Asignar Tarjeta
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isLogKmModalOpen}
        onClose={() => setIsLogKmModalOpen(false)}
        title="Registrar Bitácora Semanal de Kilómetros y Diésel"
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-3 gap-4">
            <LookupPicker
              lookupKey="unidades-tracto"
              label={t('No. Económico')}
              companyId={selectedCompanyId}
              value={kmForm.tractorEconomicNumber}
              placeholder="Seleccionar tractor..."
              onSelect={(item: LookupItem | null) =>
                setKmForm((prev) => ({ ...prev, tractorEconomicNumber: item ? (item.code || item.description || item.id) : '' }))
              }
            />
            <VortexValidatedInput
              label="Semana del Año"
              value={kmForm.calendarWeekNumber}
              onChange={(val) => setKmForm((prev) => ({ ...prev, calendarWeekNumber: val }))}
              placeholder="42"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Año Calendario"
              value={kmForm.calendarYear}
              onChange={(val) => setKmForm((prev) => ({ ...prev, calendarYear: val }))}
              placeholder="2026"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Odómetro Inicial (Km)"
              value={kmForm.startOdometerKm}
              onChange={(val) => setKmForm((prev) => ({ ...prev, startOdometerKm: val }))}
              placeholder="120500"
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Odómetro Final (Km)"
              value={kmForm.endOdometerKm}
              onChange={(val) => setKmForm((prev) => ({ ...prev, endOdometerKm: val }))}
              placeholder="124100"
              ruleType="DECIMAL"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Litros Diésel Consumidos"
              value={kmForm.litersConsumedDiesel}
              onChange={(val) => setKmForm((prev) => ({ ...prev, litersConsumedDiesel: val }))}
              placeholder="1440"
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Corredor o Ruta Principal"
              value={kmForm.routeCorridor}
              onChange={(val) => setKmForm((prev) => ({ ...prev, routeCorridor: val }))}
              placeholder="MÉXICO - MONTERREY"
              ruleType="REQUIRED"
            />
          </div>
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsLogKmModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleLogWeeklyKm} icon={CheckCircle2} loading={isSubmitting} disabled={isSubmitting}>
              Guardar Bitácora
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isNewTraineePeriodModalOpen}
        onClose={() => setIsNewTraineePeriodModalOpen(false)}
        title={t('Apertura Periodo Capacitación Academia (Escuelita)')}
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <div className="space-y-4">
          <VortexValidatedInput
            label="Código de Periodo Formativo"
            value={traineePeriodForm.periodCode}
            onChange={(val) => setTraineePeriodForm((prev) => ({ ...prev, periodCode: val }))}
            placeholder="ESC-2026-B"
            ruleType="REQUIRED"
          />
          <div className="space-y-1">
            <label className="block text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider">
              Programa de Formación
            </label>
            <VortexSelect
              value={traineePeriodForm.trainingProgramType}
              onChange={(val) => setTraineePeriodForm((prev) => ({ ...prev, trainingProgramType: String(val) }))}
              options={[
                { value: 'TRACTOCAMION_FULL', label: 'Operador Tractocamión Articulado (Full)' },
                { value: 'TRACTOCAMION_SENCILLO', label: 'Operador Tractocamión Sencillo' },
                { value: 'AMARRADORES_PLATAFORMAS', label: 'Maniobrista y Amarrador de Plataformas' },
                { value: 'MANEJO_DEFENSIVO_CERT', label: 'Manejo Defensivo y Normatividad SCT' },
                { value: 'MATERIALES_PELIGROSOS', label: 'Especialidad Materiales Peligrosos (Hazmat)' },
              ]}
              size="sm"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label={t('Fecha de Inicio')}
              value={traineePeriodForm.startDateUtc}
              onChange={(val) => setTraineePeriodForm((prev) => ({ ...prev, startDateUtc: val }))}
              placeholder="YYYY-MM-DD"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Fecha de Graduación Prevista"
              value={traineePeriodForm.endDateUtc}
              onChange={(val) => setTraineePeriodForm((prev) => ({ ...prev, endDateUtc: val }))}
              placeholder="YYYY-MM-DD"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-3 gap-4">
            <VortexValidatedInput
              label="Aspirantes Inscritos"
              value={traineePeriodForm.enrolledTraineesCount}
              onChange={(val) => setTraineePeriodForm((prev) => ({ ...prev, enrolledTraineesCount: val }))}
              placeholder="15"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Nómina Total (MXN)"
              value={traineePeriodForm.totalDisbursedPayrollMxn}
              onChange={(val) => setTraineePeriodForm((prev) => ({ ...prev, totalDisbursedPayrollMxn: val }))}
              placeholder="45000.00"
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Calificación Promedio"
              value={traineePeriodForm.averageGraduationGrade}
              onChange={(val) => setTraineePeriodForm((prev) => ({ ...prev, averageGraduationGrade: val }))}
              placeholder="88.5"
              ruleType="DECIMAL"
            />
          </div>
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsNewTraineePeriodModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateTraineePeriod} icon={CheckCircle2} loading={isSubmitting} disabled={isSubmitting}>
              Registrar Periodo
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
