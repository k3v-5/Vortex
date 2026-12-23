import { Users, ShieldCheck, CheckCircle } from 'lucide-react';
import {
  VortexDataGridColumn,
  VortexStatusBadge,
  VortexButton,
  VortexCopyChip,
} from '../../components/vortex';
import {
  CrmCompanyAccountDto,
  CommercialFreightQuotationDto,
  CommercialSalesAgreementDto,
} from '../../types/modular-engine';

export function getAccountColumns(
  onSelectAccountForContacts: (acc: CrmCompanyAccountDto) => void
): VortexDataGridColumn<CrmCompanyAccountDto>[] {
  return [
    {
      key: 'accountCode',
      header: 'Código',
      width: 120,
      render: (r) => <span className="font-mono text-xs font-semibold">{r.accountCode}</span>,
    },
    {
      key: 'legalName',
      header: 'Cliente / Razón Social',
      width: 250,
      render: (r) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{r.legalName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)] font-mono">RFC: {r.taxIdRfc}</div>
        </div>
      ),
    },
    {
      key: 'industryGiro',
      header: 'Giro Industrial',
      width: 180,
      render: (r) => <span className="text-xs">{r.industryGiro}</span>,
    },
    {
      key: 'assignedExecutiveName',
      header: 'Ejecutivo Asignado',
      width: 160,
      render: (r) => <span className="text-xs">{r.assignedExecutiveName || 'No asignado'}</span>,
    },
    {
      key: 'creditTermsDays',
      header: 'Crédito',
      width: 140,
      render: (r) => (
        <div className="text-xs">
          <span>{r.creditTermsDays} días</span>
          <div className="text-[var(--vtx-textMuted)] font-mono">
            ${r.creditLimitAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </div>
        </div>
      ),
    },
    {
      key: 'accountStatus',
      header: 'Estatus',
      width: 130,
      render: (r) => (
        <VortexStatusBadge
          status={r.accountStatus}
          labelOverride={r.accountStatus}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      width: 130,
      align: 'center',
      render: (r) => (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onSelectAccountForContacts(r)}
        >
          <Users className="w-3.5 h-3.5 mr-1" />
          Contactos
        </VortexButton>
      ),
    },
  ];
}

export function getQuotationColumns(
  onAuthorizeQuotation: (q: CommercialFreightQuotationDto) => void
): VortexDataGridColumn<CommercialFreightQuotationDto>[] {
  return [
    {
      key: 'folioNumber',
      header: 'Folio',
      width: 140,
      render: (r) => <VortexCopyChip value={r.folioNumber} label={r.folioNumber} />,
    },
    {
      key: 'accountName',
      header: 'Cliente & Ruta',
      width: 260,
      render: (r) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{r.accountName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">
            {r.originCity} ➔ {r.destinationCity} ({r.distanceKm} km)
          </div>
        </div>
      ),
    },
    {
      key: 'breakdown',
      header: 'Costos Diésel / Casetas',
      width: 180,
      render: (r) => (
        <div className="text-xs font-mono">
          <div>Diésel: ${r.estimatedDieselCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
          <div className="text-[var(--vtx-textMuted)]">Casetas: ${r.estimatedTollsCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
        </div>
      ),
    },
    {
      key: 'marginPercentage',
      header: 'Margen',
      width: 120,
      align: 'center',
      render: (r) => (
        <span
          className={`text-xs font-bold font-mono ${
            r.marginPercentage >= 20
              ? 'text-[var(--vtx-semanticOkText)]'
              : 'text-[var(--vtx-semanticWarnText)]'
          }`}
        >
          {r.marginPercentage.toFixed(1)}%
        </span>
      ),
    },
    {
      key: 'totalAmount',
      header: 'Total MXN (SAT)',
      width: 160,
      align: 'right',
      render: (r) => (
        <div className="font-mono text-xs font-bold text-[var(--vtx-textPrimary)]">
          ${r.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-normal">
            Subtotal: ${r.subtotalAmount.toLocaleString('es-MX')}
          </div>
        </div>
      ),
    },
    {
      key: 'quotationStatus',
      header: 'Estatus',
      width: 130,
      render: (r) => (
        <VortexStatusBadge
          status={r.quotationStatus}
          labelOverride={r.quotationStatus}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Autorización',
      width: 150,
      align: 'center',
      render: (r) =>
        r.quotationStatus !== 'AUTORIZADA' ? (
          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => onAuthorizeQuotation(r)}
          >
            <ShieldCheck className="w-3.5 h-3.5 mr-1" />
            Autorizar
          </VortexButton>
        ) : (
          <span className="text-[11px] font-mono text-[var(--vtx-semanticOkText)] flex items-center justify-center">
            <CheckCircle className="w-3.5 h-3.5 mr-1" />
            {r.authorizedBy}
          </span>
        ),
    },
  ];
}

export function getAgreementColumns(
  onAuthorizeAgreement: (a: CommercialSalesAgreementDto) => void
): VortexDataGridColumn<CommercialSalesAgreementDto>[] {
  return [
    {
      key: 'agreementFolio',
      header: 'Folio Convenio',
      width: 140,
      render: (r) => <VortexCopyChip value={r.agreementFolio} label={r.agreementFolio} />,
    },
    {
      key: 'agreementTitle',
      header: 'Título & Cliente',
      width: 250,
      render: (r) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{r.agreementTitle}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{r.accountName}</div>
        </div>
      ),
    },
    {
      key: 'validity',
      header: 'Vigencia',
      width: 180,
      render: (r) => (
        <div className="text-xs font-mono">
          {new Date(r.validFrom).toLocaleDateString()} ➔ {new Date(r.validTo).toLocaleDateString()}
        </div>
      ),
    },
    {
      key: 'agreedFreightRate',
      header: 'Tarifa Pactada',
      width: 160,
      render: (r) => (
        <div className="font-mono text-xs font-bold text-[var(--vtx-textPrimary)]">
          ${r.agreedFreightRate.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-normal">{r.rateType}</div>
        </div>
      ),
    },
    {
      key: 'cofepris',
      header: 'COFEPRIS / Sectorial',
      width: 170,
      render: (r) =>
        r.requiresCofeprisValidation ? (
          <div className="text-xs">
            <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{r.cofeprisSector}</span>
            <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{r.sanitaryRegistrationNumber}</div>
          </div>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">No aplica</span>
        ),
    },
    {
      key: 'agreementStatus',
      header: 'Estatus',
      width: 130,
      render: (r) => (
        <VortexStatusBadge
          status={r.agreementStatus}
          labelOverride={r.agreementStatus}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Aprobación',
      width: 140,
      align: 'center',
      render: (r) =>
        r.agreementStatus !== 'APROBADO' ? (
          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => onAuthorizeAgreement(r)}
          >
            <ShieldCheck className="w-3.5 h-3.5 mr-1" />
            Aprobar
          </VortexButton>
        ) : (
          <span className="text-[11px] font-mono text-[var(--vtx-semanticOkText)] flex items-center justify-center">
            <CheckCircle className="w-3.5 h-3.5 mr-1" />
            {r.approvedBy}
          </span>
        ),
    },
  ];
}
