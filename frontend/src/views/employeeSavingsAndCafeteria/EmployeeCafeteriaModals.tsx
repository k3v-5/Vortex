import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { CheckCircle } from 'lucide-react';
import {
  CafeteriaMenuItemDto,
  CreateCafeteriaMenuItemRequest,
  IssueMealTicketRequest,
  CalculateOperatorAnnualDeductionRequest,
} from './employeeSavingsAndCafeteriaTypes';

interface EmployeeCafeteriaModalsProps {
  showMenuModal: boolean;
  setShowMenuModal: (show: boolean) => void;
  menuForm: CreateCafeteriaMenuItemRequest;
  setMenuForm: React.Dispatch<React.SetStateAction<CreateCafeteriaMenuItemRequest>>;
  handleCreateMenu: (e: React.FormEvent) => Promise<void>;

  showTicketModal: boolean;
  setShowTicketModal: (show: boolean) => void;
  menuItems: CafeteriaMenuItemDto[];
  ticketForm: IssueMealTicketRequest;
  setTicketForm: React.Dispatch<React.SetStateAction<IssueMealTicketRequest>>;
  handleIssueTicket: (e: React.FormEvent) => Promise<void>;

  showConfirmTicketModal: boolean;
  setShowConfirmTicketModal: (show: boolean) => void;
  confirmTicketToken: string;
  setConfirmTicketToken: React.Dispatch<React.SetStateAction<string>>;
  handleConfirmTicket: (e: React.FormEvent) => Promise<void>;

  showImssCalcModal: boolean;
  setShowImssCalcModal: (show: boolean) => void;
  imssCalcForm: CalculateOperatorAnnualDeductionRequest;
  setImssCalcForm: React.Dispatch<React.SetStateAction<CalculateOperatorAnnualDeductionRequest>>;
  handleCalculateImss: (e: React.FormEvent) => Promise<void>;
}

export const EmployeeCafeteriaModals: React.FC<EmployeeCafeteriaModalsProps> = ({
  showMenuModal,
  setShowMenuModal,
  menuForm,
  setMenuForm,
  handleCreateMenu,
  showTicketModal,
  setShowTicketModal,
  menuItems,
  ticketForm,
  setTicketForm,
  handleIssueTicket,
  showConfirmTicketModal,
  setShowConfirmTicketModal,
  confirmTicketToken,
  setConfirmTicketToken,
  handleConfirmTicket,
  showImssCalcModal,
  setShowImssCalcModal,
  imssCalcForm,
  setImssCalcForm,
  handleCalculateImss,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showMenuModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowMenuModal(false)}
          title={t('Catálogo de Platillos de Comedor')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateMenu} className="space-y-4 text-sm">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Código Platillo"
                type="text"
                value={menuForm.itemCode}
                onChange={(val) => setMenuForm({ ...menuForm, itemCode: val })}
                required
              />
              <VortexSelect
                label="Tiempo / Turno"
                value={menuForm.category}
                onChange={(val) => setMenuForm({ ...menuForm, category: val })}
                options={[
                  { value: 'DESAYUNO', label: 'Desayuno' },
                  { value: 'COMIDA', label: 'Comida' },
                  { value: 'CENA', label: 'Cena' },
                  { value: 'BOX_LUNCH', label: 'Box Lunch Ruta' },
                ]}
              />
            </div>
            <VortexInput
              label={t('Nombre')}
              type="text"
              value={menuForm.name}
              onChange={(val) => setMenuForm({ ...menuForm, name: val })}
              required
            />
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Precio Base ($)"
                type="number"
                value={menuForm.basePrice}
                onChange={(val) => setMenuForm({ ...menuForm, basePrice: parseFloat(val) || 0 })}
                required
              />
              <VortexInput
                label="Subsidio Empresa (%)"
                type="number"
                value={menuForm.employerSubsidyPercentage}
                onChange={(val) => setMenuForm({ ...menuForm, employerSubsidyPercentage: parseFloat(val) || 0 })}
                required
              />
            </div>
            <div className="flex justify-end space-x-3 pt-4">
              <VortexButton variant="secondary" onClick={() => setShowMenuModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Guardar Platillo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showTicketModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowTicketModal(false)}
          title={t('Emisión de Boleto de Comedor')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleIssueTicket} className="space-y-4 text-sm">
            <VortexSelect
              label="Platillo / Menú"
              value={ticketForm.menuItemId}
              onChange={(val) => setTicketForm({ ...ticketForm, menuItemId: parseInt(val) || 1 })}
              options={menuItems.map((m) => ({
                value: m.id,
                label: `${m.name} - $${m.basePrice} (Cargo: $${m.employeePrice})`,
              }))}
            />
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Cantidad')}
                type="number"
                min={1}
                max={5}
                value={ticketForm.quantity}
                onChange={(val) => setTicketForm({ ...ticketForm, quantity: parseInt(val) || 1 })}
                required
              />
              <VortexInput
                label="Comedor / Patio"
                type="text"
                value={ticketForm.diningHallLocation}
                onChange={(val) => setTicketForm({ ...ticketForm, diningHallLocation: val })}
              />
            </div>
            <div className="flex justify-end space-x-3 pt-4">
              <VortexButton variant="secondary" onClick={() => setShowTicketModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Emitir Boleto
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showConfirmTicketModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowConfirmTicketModal(false)}
          title="Validación y Confirmación de Consumo"
          maxWidthClass="max-w-lg"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Escanee el código QR o ingrese el token único del comensal.</p>
          <form onSubmit={handleConfirmTicket} className="space-y-4 text-sm">
            <VortexInput
              label="Token de Boleto o Código QR"
              type="text"
              placeholder="ej. TCK-2026-000001 o token"
              value={confirmTicketToken}
              onChange={(val) => setConfirmTicketToken(val)}
              required
              autoFocus
            />
            <div className="flex justify-end space-x-3 pt-4">
              <VortexButton variant="secondary" onClick={() => setShowConfirmTicketModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" icon={CheckCircle}>
                Confirmar Consumo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showImssCalcModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowImssCalcModal(false)}
          title={t('Conciliación Anual de Seguridad Social y Previsión')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCalculateImss} className="space-y-4 text-sm">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Ejercicio Fiscal')}
                type="number"
                value={imssCalcForm.fiscalYear}
                onChange={(val) => setImssCalcForm({ ...imssCalcForm, fiscalYear: parseInt(val) || 2026 })}
                required
              />
              <VortexInput
                label="Días Laborados"
                type="number"
                value={imssCalcForm.totalDaysWorked}
                onChange={(val) => setImssCalcForm({ ...imssCalcForm, totalDaysWorked: parseFloat(val) || 0 })}
                required
              />
            </div>
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Salario Diario Base"
                type="number"
                value={imssCalcForm.dailyBaseWage}
                onChange={(val) => setImssCalcForm({ ...imssCalcForm, dailyBaseWage: parseFloat(val) || 0 })}
                required
              />
              <VortexInput
                label="SBC Diario Integrado"
                type="number"
                value={imssCalcForm.dailyIntegratedWageSbc}
                onChange={(val) => setImssCalcForm({ ...imssCalcForm, dailyIntegratedWageSbc: parseFloat(val) || 0 })}
                required
              />
            </div>
            <div className="flex justify-end space-x-3 pt-4">
              <VortexButton variant="secondary" onClick={() => setShowImssCalcModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Calcular Deducción
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
