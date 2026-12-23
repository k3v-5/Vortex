import React from 'react';
import { Plus, Users } from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSpinner,
  VortexEnterpriseDataGrid,
  VortexDataGridColumn,
 useVortexI18n, } from '../../components/vortex';
import {
  CrmCompanyAccountDto,
  CrmContactPersonDto,
  CrmExecutiveAccountDto,
} from '../../types/modular-engine';

interface CommercialCrmAccountsTabProps {
  accounts: CrmCompanyAccountDto[];
  executives: CrmExecutiveAccountDto[];
  accountColumns: VortexDataGridColumn<CrmCompanyAccountDto>[];
  isLoadingData: boolean;
  selectedAccountForContacts: CrmCompanyAccountDto | null;
  selectedAccountContacts: CrmContactPersonDto[];
  onOpenNewAccountModal: () => void;
  onOpenNewExecutiveModal: () => void;
  onOpenNewContactModal: () => void;
}

export const CommercialCrmAccountsTab: React.FC<CommercialCrmAccountsTabProps> = ({
  accounts,
  executives,
  accountColumns,
  isLoadingData,
  selectedAccountForContacts,
  selectedAccountContacts,
  onOpenNewAccountModal,
  onOpenNewExecutiveModal,
  onOpenNewContactModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">
          Directorio de Clientes Comerciales ({accounts.length} Cuentas, {executives.length} Ejecutivos)
        </h2>
        <div className="flex gap-2">
          <VortexButton variant="secondary" size="sm" onClick={onOpenNewExecutiveModal}>
            <Users className="w-3.5 h-3.5 mr-1" />
            Nuevo Ejecutivo
          </VortexButton>
          <VortexButton variant="primary" size="sm" onClick={onOpenNewAccountModal}>
            <Plus className="w-3.5 h-3.5 mr-1" />
            
            {t('Nueva Cuenta')}
          </VortexButton>
        </div>
      </div>

      <VortexBlockShell businessRulesKey="commercial" title={t('Catálogo de Cuentas Comerciales')}>
        {isLoadingData ? (
          <div className="py-12 flex justify-center">
            <VortexSpinner />
          </div>
        ) : (
          <VortexEnterpriseDataGrid
            columns={accountColumns}
            data={accounts}
            title={t('Cuentas Comerciales')}
            exportFileName="Cuentas_Comerciales_CRM"
          />
        )}
      </VortexBlockShell>

      {selectedAccountForContacts && (
        <VortexBlockShell
          title={`Directorio de Contactos: ${selectedAccountForContacts.legalName} (${selectedAccountForContacts.accountCode})`}
        >
          <div className="flex justify-between items-center mb-3">
            <span className="text-xs text-[var(--vtx-textMuted)]">Contactos clave y decisores registrados</span>
            <VortexButton variant="secondary" size="sm" onClick={onOpenNewContactModal}>
              <Plus className="w-3.5 h-3.5 mr-1" />
              Agregar Contacto
            </VortexButton>
          </div>

          {selectedAccountContacts.length === 0 ? (
            <div className="text-xs text-[var(--vtx-textMuted)] py-4 text-center">
              No hay contactos registrados para esta cuenta.
            </div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-3">
              {selectedAccountContacts.map((c) => (
                <div
                  key={c.id}
                  className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]"
                >
                  <div className="flex justify-between items-start">
                    <div className="font-semibold text-xs text-[var(--vtx-textPrimary)]">
                      {c.firstName} {c.lastName}
                    </div>
                    {c.isPrimaryContact && (
                      <span className="text-[10px] bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] px-1.5 py-0.5 rounded font-semibold">
                        Principal
                      </span>
                    )}
                  </div>
                  <div className="text-[11px] text-[var(--vtx-textMuted)] mt-0.5">
                    {c.jobTitle} - {c.department}
                  </div>
                  <div className="mt-2 text-xs space-y-0.5 font-mono">
                    <div className="text-[var(--vtx-textSecondary)]">{c.emailAddress}</div>
                    <div className="text-[var(--vtx-textMuted)]">
                      {c.phoneNumber} | Cel: {c.mobileNumber}
                    </div>
                    <div className="text-[10px] text-[var(--vtx-semanticCryoText)] uppercase font-semibold">
                      {c.decisionLevel}
                    </div>
                  </div>
                </div>
              ))}
            </div>
          )}
        </VortexBlockShell>
      )}
    </div>
  );
};
