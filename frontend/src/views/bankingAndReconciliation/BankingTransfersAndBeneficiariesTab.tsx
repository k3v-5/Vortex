import React from 'react';
import { Plus, ArrowRightLeft, Users } from 'lucide-react';
import { VortexButton, VortexDataTable } from '../../components/vortex';
import { InterbankTransferDto, BeneficiaryBankAccountDto } from '../../types/modular-engine';
import { transferColumns, beneficiaryColumns } from './bankingColumns';

interface BankingTransfersAndBeneficiariesTabProps {
  activeTab: 'transfers' | 'beneficiaries';
  transfers: InterbankTransferDto[];
  beneficiaries: BeneficiaryBankAccountDto[];
  onOpenTransferModal: () => void;
  onOpenBeneficiaryModal: () => void;
}

export const BankingTransfersAndBeneficiariesTab: React.FC<BankingTransfersAndBeneficiariesTabProps> = ({
  activeTab,
  transfers,
  beneficiaries,
  onOpenTransferModal,
  onOpenBeneficiaryModal,
}) => {
  if (activeTab === 'transfers') {
    return (
      <div className="space-y-4">
        <div className="flex justify-between items-center">
          <div>
            <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <ArrowRightLeft className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              Bitácora de Transferencias Interbancarias
            </h2>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Control de traspasos de fondos con validación de comisiones bancarias e IVA
            </p>
          </div>
          <VortexButton
            variant="primary"
            size="sm"
            icon={Plus}
            onClick={onOpenTransferModal}
          >
            Nuevo Traspaso
          </VortexButton>
        </div>

        <VortexDataTable
          columns={transferColumns}
          data={transfers}
          emptyMessage="No se encontraron transferencias registradas."
        />
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <div>
          <h2 className="text-base font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <Users className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
            Directorio de Cuentas Bancarias de Beneficiarios & Propietarios
          </h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Cuentas para dispersión masiva de pagos a proveedores, liquidaciones de operadores y permisionarios
          </p>
        </div>
        <VortexButton
          variant="primary"
          size="sm"
          icon={Plus}
          onClick={onOpenBeneficiaryModal}
        >
          Alta de Cuenta Beneficiario
        </VortexButton>
      </div>

      <VortexDataTable
        columns={beneficiaryColumns}
        data={beneficiaries}
        emptyMessage="No se encontraron cuentas de beneficiarios registradas."
      />
    </div>
  );
};
