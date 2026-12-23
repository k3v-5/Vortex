import { useMemo } from 'react';
import {
  CommercialLitigationCase,
  PrecautionaryEmbargoAsset,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';

interface UseLegalDebtCollectionLitigationColumnsProps {
  setSelectedCaseForAction: (c: CommercialLitigationCase) => void;
  setShowEmbargoModal: (open: boolean) => void;
  setSelectedEmbargoForAction: (e: PrecautionaryEmbargoAsset) => void;
  setShowReleaseEmbargoModal: (open: boolean) => void;
}

export function useLegalDebtCollectionLitigationColumns({
  setSelectedCaseForAction,
  setShowEmbargoModal,
  setSelectedEmbargoForAction,
  setShowReleaseEmbargoModal,
}: UseLegalDebtCollectionLitigationColumnsProps) {
  const litigationColumns = useMemo<VortexDataTableColumn<CommercialLitigationCase>[]>(() => [
    {
      key: 'caseFolio',
      header: 'Folio Demanda',
      render: (c) => (
        <span className="font-medium font-mono">
          {c.caseFolio}
          <span className="block text-[10px] text-[var(--vtx-textMuted)]">{new Date(c.filingDateUtc).toLocaleDateString()}</span>
        </span>
      ),
    },
    {
      key: 'customer',
      header: 'Cliente / RFC',
      render: (c) => (
        <div>
          <span className="font-semibold">{c.customerName}</span>
          <span className="block text-[10px] text-[var(--vtx-textMuted)] font-mono">{c.customerRfc}</span>
        </div>
      ),
    },
    {
      key: 'court',
      header: 'Juzgado / Expediente',
      render: (c) => (
        <div>
          <span className="block">{c.courtJurisdiction}</span>
          <span className="text-[10px] text-[var(--vtx-semanticCryoText)] font-mono">Exp: {c.docketNumber}</span>
        </div>
      ),
    },
    {
      key: 'capital',
      header: 'Capital Reclamado',
      align: 'right',
      render: (c) => (
        <span className="font-mono font-semibold text-[var(--vtx-semanticWarnText)]">
          ${c.totalDebtClaimedMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'interest',
      header: 'Intereses Mora',
      align: 'right',
      render: (c) => (
        <span className="font-mono text-[var(--vtx-semanticCritText)]">
          +${c.accumulatedMoratoriumInterestMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          <span className="block text-[10px] text-[var(--vtx-textMuted)]">({c.interestRateMoratoriaMonthlyPercentage}% mes)</span>
        </span>
      ),
    },
    {
      key: 'stage',
      header: 'Etapa Procesal',
      align: 'center',
      render: (c) => (
        <VortexStatusBadge
          status={
            c.litigationStage === 'SentenceAwarded' ? 'APROBADO' :
            c.litigationStage === 'JudicialSettlement' ? 'INFO' :
            c.litigationStage === 'EmbargoExecuted' ? 'CRYO' : 'ALERTA'
          }
          labelOverride={c.litigationStage}
        />
      ),
    },
    {
      key: 'counts',
      header: 'Facturas / Embargos',
      align: 'center',
      render: (c) => (
        <div className="text-[11px] text-[var(--vtx-textMuted)]">
          <span>📄 {c.invoicesCount} fac</span> · <span>🔒 {c.embargoesCount} emb</span>
        </div>
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (c) => (
        <VortexButton
          size="xs"
          variant="secondary"
          onClick={() => {
            setSelectedCaseForAction(c);
            setShowEmbargoModal(true);
          }}
          title="Trabar embargo precautorio"
        >
          🔒 Trabar Embargo
        </VortexButton>
      ),
    },
  ], [setSelectedCaseForAction, setShowEmbargoModal]);

  const embargoColumns = useMemo<VortexDataTableColumn<PrecautionaryEmbargoAsset>[]>(() => [
    {
      key: 'embargoFolio',
      header: 'Folio Embargo',
      render: (e) => <span className="font-mono font-medium">{e.embargoFolio}</span>,
    },
    {
      key: 'assetType',
      header: 'Tipo de Bien',
      render: (e) => <span className="font-semibold">{e.assetType}</span>,
    },
    {
      key: 'assetDescription',
      header: 'Descripción / Aseguramiento',
      render: (e) => <span className="max-w-xs truncate block" title={e.assetDescription}>{e.assetDescription}</span>,
    },
    {
      key: 'estimatedAssetValueMxn',
      header: 'Valor Avalúo MXN',
      align: 'right',
      render: (e) => (
        <span className="font-mono font-semibold text-[var(--vtx-semanticOkText)]">
          ${e.estimatedAssetValueMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'officials',
      header: 'Depositario / Actuario',
      render: (e) => (
        <div className="text-[11px]">
          <div>Act: {e.officialActuatorName}</div>
          <div className="text-[var(--vtx-textMuted)]">Dep: {e.depositaryTrusteeName}</div>
        </div>
      ),
    },
    {
      key: 'courtOrderFolio',
      header: 'Mandamiento Judicial',
      render: (e) => <span className="font-mono text-[11px] text-[var(--vtx-semanticCryoText)]">{e.courtOrderFolio}</span>,
    },
    {
      key: 'status',
      header: 'Estado',
      align: 'center',
      render: (e) => (
        <VortexStatusBadge
          status={e.status === 'SECURED' ? 'ALERTA' : 'APROBADO'}
          labelOverride={e.status}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (e) => (
        e.status === 'SECURED' ? (
          <VortexButton
            size="xs"
            variant="secondary"
            onClick={() => {
              setSelectedEmbargoForAction(e);
              setShowReleaseEmbargoModal(true);
            }}
          >
            🔓 Levantar
          </VortexButton>
        ) : null
      ),
    },
  ], [setSelectedEmbargoForAction, setShowReleaseEmbargoModal]);

  return {
    litigationColumns,
    embargoColumns,
  };
}
