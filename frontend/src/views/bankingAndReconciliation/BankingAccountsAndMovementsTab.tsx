import React from 'react';
import { Search, Plus, Landmark, ArrowRightLeft, FileText } from 'lucide-react';
import { VortexInput, VortexButton, VortexDataTable, useVortexI18n } from '../../components/vortex';
import { CorporateBankAccountDto, BankingInstitutionDto, TreasuryMovementDto } from '../../types/modular-engine';
import { formatCurrency, institutionColumns, movementColumns } from './bankingColumns';

interface BankingAccountsAndMovementsTabProps {
  activeTab: 'accounts' | 'movements';
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  accounts: CorporateBankAccountDto[];
  institutions: BankingInstitutionDto[];
  movements: TreasuryMovementDto[];
  onOpenBankModal: () => void;
  onOpenAccountModal: () => void;
  onOpenMovementModal: () => void;
  onTransferAccount: (acc: CorporateBankAccountDto) => void;
}

export const BankingAccountsAndMovementsTab: React.FC<BankingAccountsAndMovementsTabProps> = ({
  activeTab,
  searchTerm,
  setSearchTerm,
  accounts,
  institutions,
  movements,
  onOpenBankModal,
  onOpenAccountModal,
  onOpenMovementModal,
  onTransferAccount,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'accounts') {
    return (
      <div className="space-y-6">
        <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3">
          <div className="w-80">
            <VortexInput
              size="sm"
              placeholder={t('Buscar cuenta por alias o número...')}
              value={searchTerm}
              onChange={(val) => setSearchTerm(val)}
              leadingIcon={Search}
            />
          </div>
          <div className="flex gap-2">
            <VortexButton
              variant="secondary"
              size="sm"
              icon={Plus}
              onClick={onOpenBankModal}
            >
              Nuevo Banco SAT
            </VortexButton>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenAccountModal}
            >
              Nueva Cuenta Bancaria
            </VortexButton>
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
          {accounts
            .filter((a) => a.alias.toLowerCase().includes(searchTerm.toLowerCase()) || a.accountNumber.includes(searchTerm))
            .map((acc) => (
              <div
                key={acc.id}
                className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-5 shadow-lg hover:border-[var(--vtx-accentPrimary)] transition-all flex flex-col justify-between"
              >
                <div>
                  <div className="flex justify-between items-start">
                    <div className="flex items-center gap-2.5">
                      <div className="p-2.5 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded-lg font-bold text-xs">
                        {acc.bankCode}
                      </div>
                      <div>
                        <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">{acc.alias}</h3>
                        <span className="text-xs text-[var(--vtx-textMuted)]">{acc.bankName}</span>
                      </div>
                    </div>
                    <span className="text-xs px-2 py-0.5 rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
                      {acc.status}
                    </span>
                  </div>

                  <div className="mt-4 pt-4 border-t border-[var(--vtx-borderStrong)] space-y-2 text-xs">
                    <div className="flex justify-between">
                      <span className="text-[var(--vtx-textMuted)]">No. Cuenta:</span>
                      <span className="font-mono text-[var(--vtx-textPrimary)]">{acc.accountNumber}</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-[var(--vtx-textMuted)]">CLABE:</span>
                      <span className="font-mono text-[var(--vtx-textSecondary)]">{acc.clabe}</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-[var(--vtx-textMuted)]">Cta. Contable:</span>
                      <span className="font-mono text-[var(--vtx-semanticCryoText)]">{acc.accountingAccount}</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-[var(--vtx-textMuted)]">{t('Tipo:')}</span>
                      <span className="text-[var(--vtx-textSecondary)]">{acc.accountType} ({acc.currency})</span>
                    </div>
                  </div>
                </div>

                <div className="mt-5 pt-4 border-t border-[var(--vtx-borderStrong)] flex justify-between items-end">
                  <div>
                    <span className="text-xs text-[var(--vtx-textMuted)] block">Saldo en Libros</span>
                    <span className="text-lg font-extrabold text-[var(--vtx-textPrimary)]">
                      {formatCurrency(acc.currentBalance, acc.currency)}
                    </span>
                  </div>
                  <VortexButton
                    size="xs"
                    variant="secondary"
                    icon={ArrowRightLeft}
                    onClick={() => onTransferAccount(acc)}
                  >
                    Traspasar
                  </VortexButton>
                </div>
              </div>
            ))}
        </div>

        <div className="mt-8 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderStrong)] p-5 space-y-3">
          <h3 className="font-semibold text-[var(--vtx-textPrimary)] text-sm flex items-center gap-2">
            <Landmark className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
            Instituciones Bancarias Registradas (Catálogo SAT Anexo 24)
          </h3>
          <VortexDataTable
            columns={institutionColumns}
            data={institutions}
            emptyMessage="No se encontraron instituciones bancarias registradas."
          />
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
          <FileText className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
          Auxiliar de Movimientos Bancarios y Libro Mayor
        </h2>
        <VortexButton
          variant="primary"
          size="sm"
          icon={Plus}
          onClick={onOpenMovementModal}
        >
          
          {t('Registrar Movimiento')}
        </VortexButton>
      </div>

      <VortexDataTable
        columns={movementColumns}
        data={movements}
        emptyMessage="No se encontraron movimientos de tesorería registrados."
      />
    </div>
  );
};
