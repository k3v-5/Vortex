import React from 'react';
import { VortexModal, VortexButton, VortexInput, VortexSelect, useVortexI18n } from '../../components/vortex';
import {
  IssueMealVoucherDto,
  RedeemMealVoucherDto,
  IndustrialDiningFacilityResponseDto
} from './employeeDiningTypes';

interface EmployeeDiningVoucherModalsProps {
  showIssueModal: boolean;
  setShowIssueModal: (show: boolean) => void;
  showRedeemModal: boolean;
  setShowRedeemModal: (show: boolean) => void;
  facilities: IndustrialDiningFacilityResponseDto[];
  issueForm: IssueMealVoucherDto;
  setIssueForm: React.Dispatch<React.SetStateAction<IssueMealVoucherDto>>;
  redeemForm: RedeemMealVoucherDto;
  setRedeemForm: React.Dispatch<React.SetStateAction<RedeemMealVoucherDto>>;
  handleIssueVoucher: (e: React.FormEvent) => Promise<void>;
  handleRedeemVoucher: (e: React.FormEvent) => Promise<void>;
}

export const EmployeeDiningVoucherModals: React.FC<EmployeeDiningVoucherModalsProps> = ({
  showIssueModal,
  setShowIssueModal,
  showRedeemModal,
  setShowRedeemModal,
  facilities,
  issueForm,
  setIssueForm,
  redeemForm,
  setRedeemForm,
  handleIssueVoucher,
  handleRedeemVoucher
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showIssueModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowIssueModal(false)}
          title={t('Emitir Cupón Digital de Alimentos')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleIssueVoucher} className="p-1 space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('No. Empleado')}
                required
                value={issueForm.employeeNumber}
                onChange={(val) => setIssueForm({ ...issueForm, employeeNumber: val })}
              />
              <VortexInput
                label={t('Nombre Completo')}
                required
                value={issueForm.employeeFullName}
                onChange={(val) => setIssueForm({ ...issueForm, employeeFullName: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Puesto de Trabajo"
                required
                value={issueForm.jobPosition}
                onChange={(val) => setIssueForm({ ...issueForm, jobPosition: val })}
              />
              <VortexSelect
                label="¿Operador Foráneo?"
                value={issueForm.isLongHaulDriver ? 'true' : 'false'}
                onChange={(val) => setIssueForm({ ...issueForm, isLongHaulDriver: val === 'true' })}
                options={[
                  { value: 'true', label: 'Sí (Foráneo / Ruta)' },
                  { value: 'false', label: 'No (Local / Patio)' }
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Tipo de Servicio"
                value={String(issueForm.serviceType)}
                onChange={(val) => setIssueForm({ ...issueForm, serviceType: Number(val) })}
                options={[
                  { value: '1', label: 'Desayuno' },
                  { value: '2', label: 'Comida' },
                  { value: '3', label: 'Cena' },
                  { value: '4', label: 'Box Lunch Ruta' }
                ]}
              />
              <VortexInput
                label="Precio Platillo ($)"
                type="number"
                step="0.01"
                required
                value={issueForm.mealPrice}
                onChange={(val) => setIssueForm({ ...issueForm, mealPrice: Number(val) })}
              />
            </div>

            <VortexSelect
              label="Comedor Industrial Destino"
              value={String(issueForm.diningFacilityId)}
              onChange={(val) => setIssueForm({ ...issueForm, diningFacilityId: Number(val) })}
              options={facilities.map((f) => ({
                value: String(f.id),
                label: `${f.facilityCode} - ${f.facilityName}`
              }))}
            />

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowIssueModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Emitir y Generar QR
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showRedeemModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRedeemModal(false)}
          title={t('Canjear Vale Digital en Caja')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleRedeemVoucher} className="p-1 space-y-4 text-xs">
            <VortexInput
              label="Token QR de Seguridad"
              required
              placeholder="Ej. QR-1-A1B2C3D4E5F6"
              value={redeemForm.qrSecurityToken}
              onChange={(val) => setRedeemForm({ ...redeemForm, qrSecurityToken: val.toUpperCase() })}
            />

            <VortexSelect
              label="Comedor de Canje"
              value={String(redeemForm.diningFacilityId)}
              onChange={(val) => setRedeemForm({ ...redeemForm, diningFacilityId: Number(val) })}
              options={facilities.map((f) => ({
                value: String(f.id),
                label: f.facilityName
              }))}
            />

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowRedeemModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Validar y Canjear
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
