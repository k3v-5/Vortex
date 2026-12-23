import React from 'react';
import {
  CommercialAccountDto,
  CreateCommercialAccountRequest,
  UpdateCommercialAccountCreditRequest,
  RegisterPortalUserAccessRequest,
} from '../../types/modular-engine';
import {
  useVortexTheme,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';

interface CommercialPortalAccountModalsProps {
  showAccountModal: boolean;
  onCloseAccountModal: () => void;
  accountForm: CreateCommercialAccountRequest;
  setAccountForm: (form: CreateCommercialAccountRequest) => void;
  onCreateAccount: (e?: React.FormEvent) => void;

  showCreditModal: boolean;
  onCloseCreditModal: () => void;
  selectedAccountForCredit: CommercialAccountDto | null;
  creditForm: UpdateCommercialAccountCreditRequest;
  setCreditForm: (form: UpdateCommercialAccountCreditRequest) => void;
  onUpdateCredit: (e?: React.FormEvent) => void;

  showUserModal: boolean;
  onCloseUserModal: () => void;
  userForm: RegisterPortalUserAccessRequest;
  setUserForm: (form: RegisterPortalUserAccessRequest) => void;
  onRegisterUser: (e?: React.FormEvent) => void;
}

export const CommercialPortalAccountModals: React.FC<CommercialPortalAccountModalsProps> = ({
  showAccountModal,
  onCloseAccountModal,
  accountForm,
  setAccountForm,
  onCreateAccount,
  showCreditModal,
  onCloseCreditModal,
  selectedAccountForCredit,
  creditForm,
  setCreditForm,
  onUpdateCredit,
  showUserModal,
  onCloseUserModal,
  userForm,
  setUserForm,
  onRegisterUser,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      {/* Modal: Alta de Cuenta */}
      {showAccountModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseAccountModal}
          title={t('Alta de Cuenta Comercial B2B')}
        >
          <div className="space-y-4 text-xs">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Código de Cuenta *
                </label>
                <VortexInput
                  size="sm"
                  placeholder="CLI-ACME-01"
                  value={accountForm.accountCode}
                  onChange={val => setAccountForm({ ...accountForm, accountCode: val })}
                />
              </div>

              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Tipo de Cuenta *
                </label>
                <VortexSelect
                  size="sm"
                  value={accountForm.accountType.toString()}
                  onChange={val => setAccountForm({ ...accountForm, accountType: val as any })}
                  options={[
                    { value: 'Client', label: 'Cliente Comercial' },
                    { value: 'Vendor', label: 'Proveedor de Servicios' },
                    { value: 'Both', label: 'Cliente y Proveedor (Mixto)' },
                  ]}
                />
              </div>
            </div>

            <div>
              <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                Razón Social (SAT) *
              </label>
              <VortexInput
                size="sm"
                placeholder="EMPRESA COMERCIAL DE MEXICO SA DE CV"
                value={accountForm.legalBusinessName}
                onChange={val => setAccountForm({ ...accountForm, legalBusinessName: val })}
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  RFC Fiscal *
                </label>
                <VortexInput
                  size="sm"
                  placeholder="ECM900101XYZ"
                  value={accountForm.taxIdRfc}
                  onChange={val => setAccountForm({ ...accountForm, taxIdRfc: val.toUpperCase() })}
                />
              </div>

              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Límite de Crédito ($)
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(accountForm.creditLimitAmount)}
                  onChange={val => setAccountForm({ ...accountForm, creditLimitAmount: Number(val) })}
                />
              </div>

              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  
                  {t('Días de Crédito')}
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(accountForm.creditDaysAllowed)}
                  onChange={val => setAccountForm({ ...accountForm, creditDaysAllowed: Number(val) })}
                />
              </div>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Contacto Principal
                </label>
                <VortexInput
                  size="sm"
                  placeholder="Lic. Roberto Treviño"
                  value={accountForm.primaryContactName}
                  onChange={val => setAccountForm({ ...accountForm, primaryContactName: val })}
                />
              </div>

              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  
                  {t('Correo Electrónico')}
                </label>
                <VortexInput
                  type="email"
                  size="sm"
                  placeholder="contacto@empresa.com"
                  value={accountForm.primaryEmail}
                  onChange={val => setAccountForm({ ...accountForm, primaryEmail: val })}
                />
              </div>
            </div>

            <div>
              <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                Domicilio Fiscal
              </label>
              <VortexInput
                size="sm"
                placeholder="Av. Parque Industrial 100, Apodaca, NL"
                value={accountForm.fiscalAddress}
                onChange={val => setAccountForm({ ...accountForm, fiscalAddress: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4" style={{ borderTop: `1px solid ${tokens.borderDefault}` }}>
              <VortexButton variant="secondary" onClick={onCloseAccountModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" onClick={onCreateAccount}>
                Guardar Cuenta Comercial
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal: Ajuste de Crédito */}
      {showCreditModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCreditModal}
          title={t('Ajuste de Condiciones de Crédito B2B')}
        >
          <div className="space-y-4 text-xs">
            <div
              className="p-3 rounded text-sm"
              style={{
                background: tokens.bgSurface,
                border: `1px solid ${tokens.borderDefault}`,
              }}
            >
              <span className="font-semibold" style={{ color: tokens.textPrimary }}>{selectedAccountForCredit?.legalBusinessName}</span>
              <div className="text-xs font-mono" style={{ color: tokens.textMuted }}>{t('RFC:')} {selectedAccountForCredit?.taxIdRfc}</div>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Nuevo Límite de Crédito ($)
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(creditForm.creditLimitAmount)}
                  onChange={val => setCreditForm({ ...creditForm, creditLimitAmount: Number(val) })}
                />
              </div>

              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Días de Crédito Autorizados
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(creditForm.creditDaysAllowed)}
                  onChange={val => setCreditForm({ ...creditForm, creditDaysAllowed: Number(val) })}
                />
              </div>
            </div>

            <div className="space-y-2 pt-2">
              <VortexCheckbox
                checked={creditForm.isCreditBlocked}
                onChange={checked => setCreditForm({ ...creditForm, isCreditBlocked: checked })}
                label="Bloquear Crédito de la Cuenta"
              />

              {creditForm.isCreditBlocked && (
                <div>
                  <label className="block font-semibold uppercase mb-1" style={{ color: tokens.semanticCritText }}>
                    Motivo de Bloqueo *
                  </label>
                  <VortexInput
                    size="sm"
                    placeholder={t('Facturas vencidas de más de 45 días o revisión legal')}
                    value={creditForm.creditBlockReason || ''}
                    onChange={val => setCreditForm({ ...creditForm, creditBlockReason: val })}
                  />
                </div>
              )}
            </div>

            <div className="flex justify-end gap-2 pt-4" style={{ borderTop: `1px solid ${tokens.borderDefault}` }}>
              <VortexButton variant="secondary" onClick={onCloseCreditModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" onClick={onUpdateCredit}>
                Actualizar Crédito
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal: Registro de Usuario */}
      {showUserModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseUserModal}
          title="Registro de Usuario para Portal B2B"
        >
          <div className="space-y-4 text-xs">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Nombre de Usuario *
                </label>
                <VortexInput
                  size="sm"
                  placeholder="jgarza"
                  value={userForm.username}
                  onChange={val => setUserForm({ ...userForm, username: val.toLowerCase().trim() })}
                />
              </div>

              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Rol en el Portal *
                </label>
                <VortexSelect
                  size="sm"
                  value={userForm.userRole.toString()}
                  onChange={val => setUserForm({ ...userForm, userRole: val as any })}
                  options={[
                    { value: 'Billing', label: 'Facturación y Pagos' },
                    { value: 'Logistics', label: 'Logística y Monitoreo' },
                    { value: 'Finance', label: 'Finanzas y Crédito' },
                    { value: 'Admin', label: 'Administrador General' },
                  ]}
                />
              </div>
            </div>

            <div>
              <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                Nombre Completo *
              </label>
              <VortexInput
                size="sm"
                placeholder="Juan Garza Morales"
                value={userForm.fullName}
                onChange={val => setUserForm({ ...userForm, fullName: val })}
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Correo Electrónico *
                </label>
                <VortexInput
                  type="email"
                  size="sm"
                  placeholder="jgarza@cliente.com"
                  value={userForm.email}
                  onChange={val => setUserForm({ ...userForm, email: val })}
                />
              </div>

              <div>
                <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
                  Contraseña Inicial
                </label>
                <VortexInput
                  size="sm"
                  value={userForm.initialPassword || ''}
                  onChange={val => setUserForm({ ...userForm, initialPassword: val })}
                />
              </div>
            </div>

            <div className="pt-2">
              <VortexCheckbox
                checked={userForm.isMfaRequired}
                onChange={checked => setUserForm({ ...userForm, isMfaRequired: checked })}
                label="Requerir Autenticación de Dos Factores (MFA)"
              />
            </div>

            <div className="flex justify-end gap-2 pt-4" style={{ borderTop: `1px solid ${tokens.borderDefault}` }}>
              <VortexButton variant="secondary" onClick={onCloseUserModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" onClick={onRegisterUser}>
                Crear Usuario
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
