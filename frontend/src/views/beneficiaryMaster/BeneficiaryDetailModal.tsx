import React from 'react';
import { Plus, Mail, Phone, FileText } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexDataTable,
  VortexStatusBadge, useVortexI18n,
} from '../../components/vortex';
import type {
  BeneficiaryMasterDto,
  BeneficiaryDisbursementAccountDto,
} from '../../types/modular-engine';

interface BeneficiaryDetailModalProps {
  tokens: any;
  isOpen: boolean;
  onClose: () => void;
  beneficiary: BeneficiaryMasterDto | null;
  onOpenAddBank: () => void;
  onOpenAddContact: () => void;
  onOpenAddDoc: () => void;
}

export const BeneficiaryDetailModal: React.FC<BeneficiaryDetailModalProps> = ({
  tokens,
  isOpen,
  onClose,
  beneficiary,
  onOpenAddBank,
  onOpenAddContact,
  onOpenAddDoc,
}) => {
  const { t } = useVortexI18n();
  if (!beneficiary) return null;

  return (
    <VortexModal
      tokens={tokens}
      isOpen={isOpen}
      onClose={onClose}
      title={`Ficha Técnica: ${beneficiary.legalName}`}
      subtitle={`Código: ${beneficiary.beneficiaryCode} | RFC: ${beneficiary.taxId}`}
      maxWidthClass="max-w-4xl"
    >
      <div className="space-y-5">
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 bg-[var(--vtx-bgSurface)] p-4 rounded-lg border border-[var(--vtx-borderDefault)]">
          <div>
            <h4 className="text-xs font-bold text-[var(--vtx-semanticCryoText)] uppercase tracking-wider mb-2">Perfil Fiscal SAT</h4>
            <div className="space-y-1 text-xs text-[var(--vtx-textSecondary)]">
              <div><span className="text-[var(--vtx-textMuted)]">Régimen Fiscal:</span> {beneficiary.fiscalProfile?.fiscalRegimeSat ?? '601'}</div>
              <div><span className="text-[var(--vtx-textMuted)]">Código Postal:</span> {beneficiary.fiscalProfile?.postalCode ?? '64000'}</div>
              <div>
                <span className="text-[var(--vtx-textMuted)]">Domicilio:</span> {beneficiary.fiscalProfile?.street} {beneficiary.fiscalProfile?.externalNumber}, {beneficiary.fiscalProfile?.municipality}, {beneficiary.fiscalProfile?.state}
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)]">Opinión 32-D:</span>{' '}
                <span className={beneficiary.fiscalProfile?.hasPositiveOpinion32D ? 'text-[var(--vtx-semanticOkText)] font-semibold' : 'text-[var(--vtx-semanticWarnText)]'}>
                  {beneficiary.fiscalProfile?.hasPositiveOpinion32D ? 'POSITIVA (VIGENTE)' : 'REQUIERE ACTUALIZACIÓN'}
                </span>
              </div>
            </div>
          </div>
          <div>
            <h4 className="text-xs font-bold text-[var(--vtx-semanticCryoText)] uppercase tracking-wider mb-2">Condiciones Comerciales CXP</h4>
            <div className="space-y-1 text-xs text-[var(--vtx-textSecondary)]">
              <div><span className="text-[var(--vtx-textMuted)]">Días de Crédito:</span> {beneficiary.commercialTerm?.creditDays ?? 30} días</div>
              <div><span className="text-[var(--vtx-textMuted)]">Límite de Crédito:</span> ${(beneficiary.commercialTerm?.creditLimitAmount ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
              <div><span className="text-[var(--vtx-textMuted)]">Método de Pago SAT:</span> {beneficiary.commercialTerm?.paymentMethodDefault ?? 'PPD'}</div>
              <div><span className="text-[var(--vtx-textMuted)]">Cuenta Contable:</span> {beneficiary.commercialTerm?.accountingAccountVendor ?? 'N/A'}</div>
            </div>
          </div>
        </div>

        <div>
          <div className="flex items-center justify-between mb-2">
            <h4 className="text-xs font-bold text-[var(--vtx-textPrimary)] uppercase tracking-wider">
              Cuentas Bancarias Registradas ({beneficiary.bankAccounts.length})
            </h4>
            <VortexButton variant="cryo" size="sm" onClick={onOpenAddBank}>
              <Plus className="w-3.5 h-3.5 mr-1" />
              Agregar Cuenta
            </VortexButton>
          </div>
          <VortexDataTable
            data={beneficiary.bankAccounts}
            rowKey="id"
            emptyText="Sin cuentas bancarias registradas."
            columns={[
              { key: 'bankName', header: 'Banco' },
              {
                key: 'clabeNumber',
                header: 'CLABE',
                render: (acc: BeneficiaryDisbursementAccountDto) => (
                  <span className="font-mono text-[var(--vtx-semanticOkText)]">{acc.clabeNumber}</span>
                ),
              },
              {
                key: 'accountHolderName',
                header: 'Titular',
                render: (acc: BeneficiaryDisbursementAccountDto) => (
                  <span className="truncate max-w-xs block">{acc.accountHolderName}</span>
                ),
              },
              {
                key: 'verificationStatus',
                header: 'Estatus',
                render: (acc: BeneficiaryDisbursementAccountDto) => (
                  <VortexStatusBadge
                    tokens={tokens}
                    status={acc.verificationStatus === 'VERIFICADA' ? 'APPROVED' : 'PENDIENTE'}
                    labelOverride={acc.verificationStatus}
                    size="sm"
                  />
                ),
              },
            ]}
          />
        </div>

        <div>
          <div className="flex items-center justify-between mb-2">
            <h4 className="text-xs font-bold text-[var(--vtx-textPrimary)] uppercase tracking-wider">
              Contactos y Apoderados ({beneficiary.contacts.length})
            </h4>
            <VortexButton variant="ghost" size="sm" onClick={onOpenAddContact}>
              <Plus className="w-3.5 h-3.5 mr-1" />
              Agregar Contacto
            </VortexButton>
          </div>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-2">
            {beneficiary.contacts.map((c) => (
              <div key={c.id} className="p-2.5 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded text-xs space-y-1">
                <div className="font-semibold text-[var(--vtx-textPrimary)] flex items-center justify-between">
                  {c.fullName}
                  {c.isLegalRepresentative && (
                    <span className="text-[10px] text-[var(--vtx-semanticWarnText)] font-bold">APODERADO</span>
                  )}
                </div>
                <div className="text-[var(--vtx-textMuted)]">{c.jobTitle} &mdash; Depto: {c.department}</div>
                <div className="flex items-center gap-2 text-[var(--vtx-textMuted)] text-[11px]">
                  <Mail className="w-3 h-3 text-[var(--vtx-semanticCryoText)]" /> {c.email}
                  <Phone className="w-3 h-3 text-[var(--vtx-semanticOkText)] ml-2" /> {c.phone}
                </div>
              </div>
            ))}
          </div>
        </div>

        <div>
          <div className="flex items-center justify-between mb-2">
            <h4 className="text-xs font-bold text-[var(--vtx-textPrimary)] uppercase tracking-wider">
              Expediente Digital ({beneficiary.documents.length})
            </h4>
            <VortexButton variant="ghost" size="sm" onClick={onOpenAddDoc}>
              <Plus className="w-3.5 h-3.5 mr-1" />
              Cargar Documento
            </VortexButton>
          </div>
          <div className="space-y-1.5">
            {beneficiary.documents.map((d) => (
              <div key={d.id} className="flex items-center justify-between p-2 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded text-xs">
                <div className="flex items-center gap-2">
                  <FileText className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                  <div>
                    <div className="text-[var(--vtx-textPrimary)] font-medium">{d.fileName}</div>
                    <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">
                      
                      {t('Tipo:')} {d.documentType} | Folio: {d.documentFolio}
                    </div>
                  </div>
                </div>
                <VortexStatusBadge
                  tokens={tokens}
                  status={d.verificationStatus === 'VIGENTE' ? 'APPROVED' : 'WARNING'}
                  labelOverride={d.verificationStatus}
                  size="sm"
                />
              </div>
            ))}
          </div>
        </div>
      </div>
    </VortexModal>
  );
};
