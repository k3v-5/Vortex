import React from 'react';
import {
  PodTripMasterDto,
  PodDocumentFileDto,
  PodAuditStatus,
} from '../../types/modular-engine';
import { VortexButton } from '../../components/vortex';
import {
  PlusCircle,
  CheckCircle2,
  XCircle,
  Clock,
  CheckSquare,
} from 'lucide-react';

interface PodControlDocumentsTabProps {
  selectedDossier: PodTripMasterDto | null;
  onOpenUpload: (d: PodTripMasterDto) => void;
  onOpenAudit: (f: PodDocumentFileDto) => void;
}

export const PodControlDocumentsTab: React.FC<PodControlDocumentsTabProps> = ({
  selectedDossier,
  onOpenUpload,
  onOpenAudit,
}) => {
  return (
    <div className="mt-4 space-y-4">
      <div className="flex items-center justify-between bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderDefault)] text-xs">
        <div>
          <span className="text-[var(--vtx-textMuted)]">Evidencias del Expediente: </span>
          <strong className="text-[var(--vtx-textPrimary)] font-mono">{selectedDossier?.folio}</strong>
          <span className="text-[var(--vtx-textMuted)] ml-2">({selectedDossier?.customerName})</span>
        </div>
        <VortexButton
          size="xs"
          variant="primary"
          icon={PlusCircle}
          onClick={() => {
            if (selectedDossier) onOpenUpload(selectedDossier);
          }}
        >
          Subir Nueva Evidencia
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {selectedDossier?.files && selectedDossier.files.length > 0 ? (
          selectedDossier.files.map((file) => (
            <div key={file.id} className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-xl p-4 flex flex-col justify-between">
              <div>
                <div className="flex items-center justify-between mb-2">
                  <span className="text-[10px] font-mono px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]">
                    {file.documentTypeName}
                  </span>
                  {file.auditStatus === PodAuditStatus.AprobadoParaFacturacion ? (
                    <span className="px-2 py-0.5 rounded-full text-[10px] bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)] flex items-center gap-1 font-semibold">
                      <CheckCircle2 className="w-3 h-3" /> APROBADO
                    </span>
                  ) : file.auditStatus === PodAuditStatus.RechazadoPorIlegible ? (
                    <span className="px-2 py-0.5 rounded-full text-[10px] bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] flex items-center gap-1 font-semibold">
                      <XCircle className="w-3 h-3" /> ILEGIBLE
                    </span>
                  ) : (
                    <span className="px-2 py-0.5 rounded-full text-[10px] bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)] flex items-center gap-1 font-semibold">
                      <Clock className="w-3 h-3" /> POR AUDITAR
                    </span>
                  )}
                </div>

                <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)] truncate" title={file.fileName}>{file.fileName}</h4>
                <p className="text-[11px] text-[var(--vtx-textMuted)] mt-0.5">Tamaño: {(file.fileSizeBytes / 1024 / 1024).toFixed(2)} MB</p>

                <div className="mt-3 space-y-1.5 text-xs bg-[var(--vtx-bgSurface)] p-2.5 rounded-lg border border-[var(--vtx-borderDefault)]">
                  <div className="flex items-center justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Legibilidad:</span>
                    <span className={file.isLegible ? 'text-[var(--vtx-semanticOkText)] font-medium' : 'text-[var(--vtx-textMuted)]'}>
                      {file.isLegible ? '100% Legible' : 'Pendiente / No'}
                    </span>
                  </div>
                  <div className="flex items-center justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Sello Cliente:</span>
                    <span className={file.hasOfficialStamp ? 'text-[var(--vtx-semanticOkText)] font-medium' : 'text-[var(--vtx-textMuted)]'}>
                      {file.hasOfficialStamp ? 'Sello Presente' : 'Sin Sello'}
                    </span>
                  </div>
                  <div className="flex items-center justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Firma Receptor:</span>
                    <span className={file.hasRecipientSignature ? 'text-[var(--vtx-semanticOkText)] font-medium' : 'text-[var(--vtx-textMuted)]'}>
                      {file.hasRecipientSignature ? 'Firma Válida' : 'Sin Firma'}
                    </span>
                  </div>
                  <div className="pt-1 border-t border-[var(--vtx-borderDefault)]">
                    <span className="text-[var(--vtx-textMuted)] text-[10px]">Receptor:</span>
                    <p className="text-[11px] text-[var(--vtx-textSecondary)] truncate">{file.recipientFullName || 'No especificado'}</p>
                  </div>
                </div>
              </div>

              <div className="mt-4 pt-3 border-t border-[var(--vtx-borderStrong)] flex items-center justify-between">
                <span className="text-[10px] text-[var(--vtx-textMuted)] font-mono">ID: {file.id}</span>
                <VortexButton
                  size="xs"
                  variant="primary"
                  icon={CheckSquare}
                  onClick={() => onOpenAudit(file)}
                >
                  Auditar Calidad
                </VortexButton>
              </div>
            </div>
          ))
        ) : (
          <div className="col-span-full text-center py-12 text-[var(--vtx-textMuted)] text-xs">
            No hay evidencias adjuntas para el expediente seleccionado. Haz clic en "Subir Nueva Evidencia".
          </div>
        )}
      </div>
    </div>
  );
};
