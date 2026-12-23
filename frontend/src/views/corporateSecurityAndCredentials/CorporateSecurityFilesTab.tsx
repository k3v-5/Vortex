import React from 'react';
import {
  VortexButton,
  VortexStatusBadge, useVortexI18n,
} from '../../components/vortex';
import { CorporateFileRepositoryItemDto } from '../../types/modular-engine';
import { UploadCloud, Eye } from 'lucide-react';

export interface CorporateSecurityFilesTabProps {
  files: CorporateFileRepositoryItemDto[];
  setShowUploadModal: (show: boolean) => void;
  setSelectedFilePreview: (file: CorporateFileRepositoryItemDto | null) => void;
}

export const CorporateSecurityFilesTab: React.FC<CorporateSecurityFilesTabProps> = ({
  files,
  setShowUploadModal,
  setSelectedFilePreview,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
            Repositorio Central de Archivos Multimedia, Logos y FTP
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Almacenamiento seguro, hashes criptográficos Control e integración con visor de imágenes y documentos.
          </p>
        </div>
        <VortexButton
          variant="primary"
          icon={UploadCloud}
          onClick={() => setShowUploadModal(true)}
        >
          Subir Archivo
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {files.map((file) => (
          <div
            key={file.id}
            className="flex flex-col justify-between rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] p-4 shadow-sm transition hover:shadow-md"
          >
            <div className="space-y-3">
              <div className="flex items-center justify-between">
                <span className="font-mono text-xs font-semibold text-[var(--vtx-semanticCryoText)]">
                  {file.fileCode}
                </span>
                <VortexStatusBadge
                  status={file.isCompanyLogo ? 'completed' : 'in_progress'}
                  labelOverride={file.category}
                />
              </div>

              <div>
                <h4 className="font-semibold text-[var(--vtx-textPrimary)] truncate">
                  {file.fileName}
                </h4>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Original: {file.originalFileName} ({(file.fileSizeBytes / 1024).toFixed(1)} KB)
                </p>
              </div>

              <div className="rounded bg-[var(--vtx-bgElevated)] p-2 text-xs font-mono text-[var(--vtx-textSecondary)] bg-[var(--vtx-bgCanvas)] text-[var(--vtx-textMuted)] truncate">
                Control: {file.sha256Checksum.slice(0, 16)}...
              </div>
            </div>

            <div className="mt-4 flex items-center justify-between border-t border-[var(--vtx-borderDefault)] pt-3">
              <span className="text-xs text-[var(--vtx-textMuted)]">
                {new Date(file.createdAtUtc).toLocaleDateString('es-MX')}
              </span>
              <VortexButton
                variant="ghost"
                icon={Eye}
                onClick={() => setSelectedFilePreview(file)}
              >
                
                {t('Ver Detalle')}
              </VortexButton>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
