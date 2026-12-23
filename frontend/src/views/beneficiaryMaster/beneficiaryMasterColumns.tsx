import { Eye, ShieldCheck } from 'lucide-react';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';
import type { BeneficiaryMasterDto } from '../../types/modular-engine';

export function createBeneficiaryColumns(
  tokens: any,
  onDetail: (b: BeneficiaryMasterDto) => void
): VortexGridColumnConfig<BeneficiaryMasterDto>[] {
  return [
    {
      key: 'beneficiaryCode',
      header: 'Código',
      width: 110,
      render: (b) => <span className="font-mono font-semibold text-xs text-[var(--vtx-semanticCryoText)]">{b.beneficiaryCode}</span>,
    },
    {
      key: 'taxId',
      header: 'RFC / Tax ID',
      width: 140,
      render: (b) => <span className="font-mono text-xs font-medium text-[var(--vtx-textPrimary)]">{b.taxId}</span>,
    },
    {
      key: 'legalName',
      header: 'Razón Social / Nombre',
      width: 280,
      render: (b) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)] text-sm truncate">{b.legalName}</div>
          {b.commercialName && b.commercialName !== b.legalName && (
            <div className="text-xs text-[var(--vtx-textMuted)] truncate">{b.commercialName}</div>
          )}
        </div>
      ),
    },
    {
      key: 'classification',
      header: 'Clasificación',
      width: 180,
      render: (b) => (
        <div className="flex flex-wrap gap-1">
          {b.isCarrierPartner && (
            <span className="px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
              LÍNEA FLETERA
            </span>
          )}
          {b.isVendor && (
            <span className="px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
              PROVEEDOR
            </span>
          )}
          {b.isCreditor && (
            <span className="px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
              ACREEDOR
            </span>
          )}
        </div>
      ),
    },
    {
      key: 'commercialTerms',
      header: 'Términos CXP',
      width: 150,
      render: (b) => (
        <div className="text-xs text-[var(--vtx-textSecondary)]">
          <div>
            <span className="text-[var(--vtx-textMuted)]">Crédito:</span> {b.commercialTerm?.creditDays ?? 30} días
          </div>
          <div className="text-[11px] text-[var(--vtx-textMuted)]">
            Límite: ${(b.commercialTerm?.creditLimitAmount ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </div>
        </div>
      ),
    },
    {
      key: 'fiscalStatus',
      header: 'SAT 32-D',
      width: 120,
      render: (b) => {
        const positive = b.fiscalProfile?.hasPositiveOpinion32D;
        return (
          <VortexStatusBadge
            tokens={tokens}
            status={positive ? 'APPROVED' : 'WARNING'}
            labelOverride={positive ? 'POSITIVA' : 'PENDIENTE'}
            size="sm"
          />
        );
      },
    },
    {
      key: 'status',
      header: 'Estatus',
      width: 100,
      render: (b) => (
        <VortexStatusBadge
          tokens={tokens}
          status={b.status === 'ACTIVO' ? 'APPROVED' : 'REJECTED'}
          labelOverride={b.status}
          size="sm"
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      width: 140,
      render: (b) => (
        <div className="flex items-center gap-1.5">
          <VortexButton
            variant="cryo"
            size="sm"
            onClick={() => onDetail(b)}
          >
            <Eye className="w-3.5 h-3.5 mr-1" />
            Detalle
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function createBankAccountColumns(
  tokens: any,
  onVerify: (acc: any) => void
): VortexGridColumnConfig<any>[] {
  return [
    {
      key: 'beneficiary',
      header: 'Beneficiario',
      width: 240,
      render: (a) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)] text-xs truncate">{a.beneficiaryName}</div>
          <div className="text-[11px] text-[var(--vtx-textMuted)] font-mono">{a.beneficiaryTaxId}</div>
        </div>
      ),
    },
    {
      key: 'bankName',
      header: 'Institución Bancaria',
      width: 160,
      render: (a) => (
        <div>
          <div className="text-xs font-semibold text-[var(--vtx-textPrimary)]">{a.bankName}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">SAT: {a.bankCodeSat}</div>
        </div>
      ),
    },
    {
      key: 'clabeNumber',
      header: 'Cuenta CLABE (18 dígitos)',
      width: 210,
      render: (a) => (
        <span className="font-mono text-xs font-semibold tracking-wider text-[var(--vtx-semanticOkText)]">
          {a.clabeNumber}
        </span>
      ),
    },
    {
      key: 'accountHolder',
      header: 'Titular Registrado',
      width: 200,
      render: (a) => <span className="text-xs text-[var(--vtx-textSecondary)] truncate">{a.accountHolderName}</span>,
    },
    {
      key: 'isDefault',
      header: 'Tipo',
      width: 100,
      render: (a) => (
        <span
          className={`px-2 py-0.5 rounded text-[10px] font-bold ${
            a.isDefault ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textMuted)]'
          }`}
        >
          {a.isDefault ? 'PRINCIPAL' : 'SECUNDARIA'}
        </span>
      ),
    },
    {
      key: 'verificationStatus',
      header: 'Estatus Dispersión',
      width: 130,
      render: (a) => (
        <VortexStatusBadge
          tokens={tokens}
          status={
            a.verificationStatus === 'VERIFICADA'
              ? 'APPROVED'
              : a.verificationStatus === 'RECHAZADA'
              ? 'REJECTED'
              : 'PENDIENTE'
          }
          labelOverride={a.verificationStatus}
          size="sm"
        />
      ),
    },
    {
      key: 'actions',
      header: 'Dictamen',
      width: 120,
      render: (a) => (
        <VortexButton
          variant="ghost"
          size="sm"
          onClick={() => onVerify(a)}
        >
          <ShieldCheck className="w-3.5 h-3.5 mr-1 text-[var(--vtx-semanticOkText)]" />
          Dictaminar
        </VortexButton>
      ),
    },
  ];
}

export function createDocumentColumns(tokens: any): VortexGridColumnConfig<any>[] {
  return [
    {
      key: 'beneficiaryName',
      header: 'Beneficiario',
      width: 240,
      render: (d) => <span className="text-xs font-medium text-[var(--vtx-textPrimary)] truncate">{d.beneficiaryName}</span>,
    },
    {
      key: 'documentType',
      header: 'Tipo Documental',
      width: 180,
      render: (d) => (
        <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-bgElevated)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-borderStrong)]">
          {d.documentType}
        </span>
      ),
    },
    {
      key: 'documentFolio',
      header: 'Folio / Ref.',
      width: 150,
      render: (d) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{d.documentFolio}</span>,
    },
    {
      key: 'fileName',
      header: 'Archivo Digital',
      width: 220,
      render: (d) => <span className="text-xs text-[var(--vtx-textSecondary)] truncate">{d.fileName}</span>,
    },
    {
      key: 'fileHashSha256',
      header: 'Integridad Verificada',
      width: 180,
      render: (d) => (
        <span className="font-mono text-[10px] text-[var(--vtx-textMuted)] truncate" title={d.fileHashSha256}>
          {d.fileHashSha256 ? d.fileHashSha256.substring(0, 16) + '...' : 'SIN HASH'}
        </span>
      ),
    },
    {
      key: 'verificationStatus',
      header: 'Vigencia',
      width: 120,
      render: (d) => (
        <VortexStatusBadge
          tokens={tokens}
          status={d.verificationStatus === 'VIGENTE' ? 'APPROVED' : 'WARNING'}
          labelOverride={d.verificationStatus}
          size="sm"
        />
      ),
    },
  ];
}
